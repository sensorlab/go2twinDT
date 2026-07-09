using UnityEngine;
using TMPro;

public class NameLabel : MonoBehaviour
{
    [SerializeField] private float yOffset = -1.5f;
    [SerializeField] private float fontSize = 2f;
    [SerializeField] private Color textColor = Color.white;

    private Transform labelTransform;

    void Start()
    {
        GameObject labelObj = new GameObject("NameLabel");
        labelObj.transform.SetParent(transform);
        labelObj.transform.localPosition = new Vector3(0f, yOffset, 0f);

        TextMeshPro tmp = labelObj.AddComponent<TextMeshPro>();
        tmp.text = gameObject.name;
        tmp.fontSize = fontSize;
        tmp.color = textColor;
        tmp.alignment = TextAlignmentOptions.Center;

        labelTransform = labelObj.transform;
    }

    void Update()
    {
        if (Camera.main != null)
            labelTransform.forward = Camera.main.transform.forward;
    }
}
