using UnityEngine;
using TMPro;

public class Mode1UIController : MonoBehaviour
{
    public GameObject topHintBar;
    public TMP_Text hintText;

    public GameObject placePanel;
    public GameObject controlsPanel;
    public GameObject reticle;
    public GameObject presetPanel;
    public GameObject customPanel;

    public enum State { Scanning, ReadyToPlace, Placed }

    void Start() => SetState(State.Scanning);

    public void SetState(State s)
    {
        if (s == State.Placed)
{
    // On montre le ControlsPanel (qui contient TabsRow)
    if (controlsPanel) controlsPanel.SetActive(true);

    // On cache les contenus au début => il reste juste les tabs visibles
    if (presetPanel) presetPanel.SetActive(false);
    if (customPanel) customPanel.SetActive(false);
}
        if (topHintBar) topHintBar.SetActive(true);
        if (placePanel) placePanel.SetActive(s == State.ReadyToPlace);
        if (controlsPanel) controlsPanel.SetActive(s == State.Placed);
        if (reticle) reticle.SetActive(s == State.ReadyToPlace);

        if (hintText)
        {
            hintText.text = s switch
            {
                State.Scanning => "Bougez votre téléphone pour détecter une surface…",
                State.ReadyToPlace => "Surface détectée — appuyez sur Placer",
                State.Placed => "Utilisez le curseur et les boutons. Pincez pour zoomer, glissez pour déplacer.",
                _ => hintText.text
            };
        }
    }
}