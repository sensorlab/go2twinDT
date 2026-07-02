# go2twinDT

This project combines a Unity 3D scene with Grafana dashboards to create an interactive digital twin interface. A 3D model of an object (e.g. a solar panel) is embedded in Grafana — clicking on it selects the corresponding digital twin in Eclipse Ditto, and the connected dashboards update to show its live data.

---

### CREATE UNITY SCENE

Start by creating a Unity project with your 3D object (e.g. a solar panel). The scene needs two-way communication with Grafana: Unity sends a `thingId` when the user clicks an object, and receives data back to update the visual state (optional).

In Assets, create the folder `/Plugins/WebGL/` and place `GrafanaBridge.jslib` inside it. This bridge enables communication between the Unity WebGL build and Grafana.

Create a `/my_scripts` folder in the Project area. Each C# script controls one aspect of object behaviour — create one via right click → Create → Scripting → Empty C# Script. The key function to implement is `onMouseDown` (triggers when the user clicks the object, returns its `thingId` and highlights it). You can use the already written script `PartLogic` for that.

To attach a script to an object, select the object → Inspector → Add Component. For click detection to work, also add a **Box Collider** component. Each object's `thingId` is a `[SerializeField]` — set it directly in the Inspector per object.

For camera rotation around the scene, select the Main Camera, add the `OrbitCamera` script via Inspector, and set the Target to your object. Two additional scripts handle the rest: `SelectionManager` for visual highlighting on click, and `NameLabel` for showing the object name.

### BUILD

Once the scene is ready, build it for the web. Go to File → Build Profiles, select **Web** as the platform, and make sure your scene is added. In Player Settings, set Compression Format to **Disabled** (required for Grafana to load the files) and enable **Run In Background** so the scene stays active when the Grafana panel loses focus. Then build.

---

### RUN GRAFANA WITH DOCKER

Grafana is run as a Docker container with two volume mounts. The mounts are important: one exposes your local plugins folder to Grafana (containing the Unity panel plugin), and the other makes your WebGL build accessible via Grafana's public file server.  
Before running the container, create two local folders: `grafana-plugins` (contains the Unity panel plugin cloned from https://github.com/ertis-research/grafana-panel-unity.git) and `grafana-public` (will hold the Unity WebGL build output).

```bash
docker run -d \
  -p 3000:3000 \
  --name grafana \
  -v <path-to-grafana-plugins>:/var/lib/grafana/plugins \
  -v <path-to-grafana-public>:/usr/share/grafana/public/unity \
  -e GF_DEFAULT_APP_MODE=development \
  -e GF_INSTALL_PLUGINS=yesoreyeram-infinity-datasource \
  grafana/grafana
```

Once running, Grafana is available at `http://localhost:3000`.

---

### CONNECT DITTO TO GRAFANA

Grafana reads digital twin data from Eclipse Ditto using the **Infinity** datasource plugin, which allows Grafana to make HTTP requests to any REST API.

In Grafana, go to Connections → Data sources → Add data source → **Infinity**. Name it `Ditto` and enable Basic Authentication with credentials `ditto / ditto`. Add `http://host.docker.internal:8080/api/2/things/*` to the allowed hosts so Grafana can query any thing in Ditto. Save & Test.

To make the Unity WebGL build accessible, copy the build output into Grafana's public folder:
```
grafana-public/WebGL/
```
Grafana serves this folder at the URL path `/public/unity/WebGL/` — this is how the Unity panel plugin will load the scene.

---

### UNITY PANEL IN GRAFANA

In Grafana create a new dashboard and add a panel with the **Unity** visualization. In the Unity model settings, set Mode to `Grafana public folder` and fill in the WebGL file paths:
- `.data`: `/public/unity/WebGL/Build/WebGL.data`
- (set remaining paths accordingly: `.wasm`, `.js`, `.loader.js`)

To capture which object the user clicked, first add a dashboard variable: Dashboard → Settings → Variables → New variable, Type: **Textbox**, Name: `thingId`, Label: `selectedThing`. Then in the panel, configure the Receive data from Unity section:
- Event name: `partClicked` (must match the name in `GrafanaBridge.jslib`)
- Type: `text`
- Mode: `store value in Grafana variable`
- Variable name: `selectedThing`

Save the dashboard. At this point, clicking an object in the Unity scene should highlight it and update the `selectedThing` variable with its `thingId`.

---

### VISUALIZE STATS IN GRAFANA

To display thing data, there are two panel options. A **Stat** panel can be used if all your things share the same features. Use a **Table** panel if your things have different or unknown features, as it dynamically shows all properties without any manual configuration, but does not support per-field unit formatting.

In both add query datasource **Ditto** with Method: `GET` and URL: `http://host.docker.internal:8080/api/2/things/${thingId}`.

**Option 1 — Stat panel** (when all things have the same features): add a **Stat** panel and manually define each column in Parsing options & Results field. To set units: editor → Add field override → Fields with name → add override property → **Unit**.

**Option 2 — Table panel** (works for any thing structure): add a **Table** panel and use the following JSONata expression in Parsing options → Rows/Root to dynamically flatten all feature properties into rows:
```jsonata
[$merge($each($.features, function($v, $k) {
  $merge($each($v.properties, function($pv, $pk) {
    {$pk: $pv}
  }))
}))]
```
 