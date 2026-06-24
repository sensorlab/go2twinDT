using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class PartLogic : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void SendPartClick(string id);

    [SerializeField] private string thingId = "SS-module1";
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0f, 1f);
    [SerializeField] [Range(0f, 1f)] private float highlightBlend = 0.85f;

    public string ThingId => thingId;

    private readonly List<MaterialSlot> materialSlots = new List<MaterialSlot>();

    private struct MaterialSlot
    {
        public Renderer Renderer;
        public int MaterialIndex;
        public Color OriginalColor;
    }

    void Awake()
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<Renderer>(true);

        CacheOriginalColors();
    }

    void OnMouseDown()
    {
        SelectionManager.Instance.Select(this);
#if !UNITY_EDITOR
        SendPartClick(thingId);
#endif
    }

    public void Highlight()
    {
        foreach (MaterialSlot slot in materialSlots)
        {
            if (slot.Renderer == null) continue;
            Material[] materials = slot.Renderer.materials;
            if (slot.MaterialIndex >= materials.Length) continue;
            Material material = materials[slot.MaterialIndex];
            if (material != null && material.HasProperty("_Color"))
                material.color = Color.Lerp(slot.OriginalColor, highlightColor, highlightBlend);
        }
    }

    public void Unhighlight()
    {
        foreach (MaterialSlot slot in materialSlots)
        {
            if (slot.Renderer == null) continue;
            Material[] materials = slot.Renderer.materials;
            if (slot.MaterialIndex >= materials.Length) continue;
            Material material = materials[slot.MaterialIndex];
            if (material != null && material.HasProperty("_Color"))
                material.color = slot.OriginalColor;
        }
    }

    void CacheOriginalColors()
    {
        materialSlots.Clear();

        foreach (Renderer targetRenderer in targetRenderers)
        {
            if (targetRenderer == null)
                continue;

            Material[] materials = targetRenderer.sharedMaterials;
            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null || !material.HasProperty("_Color"))
                    continue;

                materialSlots.Add(new MaterialSlot
                {
                    Renderer = targetRenderer,
                    MaterialIndex = materialIndex,
                    OriginalColor = material.color
                });
            }
        }
    }
}
