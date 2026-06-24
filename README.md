# go2twinDT

---

### CREATE UNITY SCENE

**Project setup:**
1. Create a new Unity project
2. Drag your object of choice (e.g. solar panel) into the scene
3. In the Project area, create folder `/my_scripts`

**Scripts:**
- Right click in Project area → Create → Scripting → Empty C# Script
- Each script defines object behaviour:
  - `onMouseDown` — when clicked, object returns its `thingId` and gets visually highlighted
  - `UpdateFromGrafana` — receives and applies data sent from Grafana
- Attach script to object: select object → Inspector → Add Component → select script
- For click detection: Inspector → Add Component → **Box Collider**
- `thingId` is a `[SerializeField]` — set it per object in the Inspector

**Camera rotation:**
1. Select Main Camera
2. Inspector → Add Component → `OrbitCamera` script
3. Set Target → SolarPanel

**Additional scripts:**
- `SelectionManager` — handles object highlighting on click
- `NameLabel` — displays object name

---

### BUILD

1. File → Build Profiles
2. Platform: **Web**
3. Add open scene if not already listed
4. Player Settings → Publishing Settings → Compression Format: **Disabled** 
5. Player Settings → Resolution and Presentation → Run In Background: **ON**
6. Build

---

### CONNECT DITTO TO GRAFANA

1. In Grafana: Connections → Data sources → Add data source → **Infinity**
2. Name: `Ditto`
3. Authentication → Basic Authentication:
   - User Name: `ditto`
   - Password: `ditto`
4. Allowed hosts: `http://host.docker.internal:8080/api/2/things/*`
5. Save & Test

**Mount WebGL files:**
Grafana can serve files placed in its `/public` folder. Copy the WebGL build output into that folder:
```
grafana-public/unity/WebGL/
```
This maps to the URL path `/public/unity/WebGL/` inside Grafana.

---

### UNITY PANEL IN GRAFANA

1. New dashboard → Add visualization → search all: **Unity**
2. Unity model settings:
   - Mode: `Grafana public folder`
   - `.data`: `/public/unity/WebGL/Build/WebGL.data`
   - (set remaining WebGL paths accordingly: `.wasm`, `.js`, `.loader.js`)

3. Query — select datasource **Ditto**:
   - Method: `GET`
   - URL: `http://host.docker.internal:8080/api/2/things/org.eclipse.ditto:pv-panel-01`
   - Test in Query Inspector — you should see the thing's data from Ditto

4. Send data to Unity:
   - Id game object: `SolarPanel` (must match the object name in your Unity scene)
   - Unity function: `UpdateFromGrafana`

5. Receive data from Unity (thingId on click):
   - Dashboard → Settings → Variables → New variable
   - Type: **Textbox**, Name: `thingId` ← name must match what Unity sends

6. Save dashboard and set auto-refresh interval

---

### INTERACTIVE GRAPHS IN GRAFANA

Create a new Grafana dashboard.

1. Query — select datasource **Ditto**:
   - Method: `GET`
   - URL: `http://host.docker.internal:8080/api/2/things/${thingId}` ← uses the variable from the Unity panel

2. Parsing options & Results field:
   - Set each column you want to display (when using stats)
   - To change unit: editor → Add field override → Fields with name → add override property → **Unit**
