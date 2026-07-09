using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }

    private PartLogic selectedPart;

    void Awake() => Instance = this;

    public void Select(PartLogic part)
    {
        if (selectedPart == part)
        {
            selectedPart.Unhighlight();
            selectedPart = null;
            return;
        }

        if (selectedPart != null)
            selectedPart.Unhighlight();

        selectedPart = part;
        selectedPart.Highlight();
    }
}
