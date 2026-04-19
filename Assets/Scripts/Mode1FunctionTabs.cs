using UnityEngine;

public class Mode1FunctionTabs : MonoBehaviour
{
    public GameObject presetPanel;
    public GameObject customPanel;

    void OnEnable()
    {
        // Always default to Presets when ControlsPanel becomes active
        ShowPreset();
    }

    public void ShowPreset()
    {
        if (presetPanel) presetPanel.SetActive(true);
        if (customPanel) customPanel.SetActive(false);
    }

    public void ShowCustom()
    {
        if (presetPanel) presetPanel.SetActive(false);
        if (customPanel) customPanel.SetActive(true);
    }
}