using UnityEngine;
using TMPro;

public class Mode2UIController : MonoBehaviour
{
    public TMP_Text statusText;
    public GameObject controlsPanel;
    public GameObject guidedPanel;

    public enum State { Scanning, Detected, Lost }

    public void SetState(State s)
    {
        switch (s)
        {
            case State.Scanning:
                if (statusText) statusText.text = "Scannez la fiche…";
                if (controlsPanel) controlsPanel.SetActive(false);
                if (guidedPanel) guidedPanel.SetActive(false);
                break;

            case State.Detected:
                if (statusText) statusText.text = "Fiche détectée ✅";
                if (controlsPanel) controlsPanel.SetActive(true);
                if (guidedPanel) guidedPanel.SetActive(true);
                break;

            case State.Lost:
                if (statusText) statusText.text = "Fiche perdue — rapprochez la caméra…";
                if (controlsPanel) controlsPanel.SetActive(false);
                if (guidedPanel) guidedPanel.SetActive(false);
                break;
        }
    }
}