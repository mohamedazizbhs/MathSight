using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ModeRouter : MonoBehaviour
{
    [Header("UI")]
    public GameObject mode1UI;
    public GameObject mode2UI;
    public GameObject quizUI;

    [Header("Scripts")]
    public MonoBehaviour mode1Placement;
    public MonoBehaviour mode2ImageTracking;

    [Header("AR Managers")]
    public ARTrackedImageManager trackedImageManager; // <-- AJOUT

    void Start()
    {
        int mode = PlayerPrefs.GetInt("mode", 1);

        bool isMode1 = (mode == 1);
        bool isMode2 = (mode == 2);
        bool isQuiz  = (mode == 3);

        if (mode1UI) mode1UI.SetActive(isMode1);
        if (mode2UI) mode2UI.SetActive(isMode2);
        if (quizUI)  quizUI.SetActive(isQuiz);

        if (mode1Placement) mode1Placement.enabled = (isMode1 || isQuiz);
        if (mode2ImageTracking) mode2ImageTracking.enabled = isMode2;

        // IMPORTANT : pas de scan d'image en Quiz/Mode1
        if (trackedImageManager) trackedImageManager.enabled = isMode2;

        Debug.Log("ModeRouter: mode = " + mode);
    }
}