using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ImageTrackingManager : MonoBehaviour
{
    [Header("AR")]
    public ARTrackedImageManager trackedImageManager;

    [Header("Références")]
    public GameObject graphPrefab;
    public TMP_Text statusText;
    public GameObject controlsPanel;

    [Header("Controllers")]
    public SliderController sliderController;
    public FunctionController functionController;
    public CustomFunctionController customFunctionController;

    public float offsetFromImage = 0.02f;

    private Dictionary<string, GameObject> spawnedGraphs = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;

        if (controlsPanel) controlsPanel.SetActive(false);
        if (statusText) statusText.text = "Scannez la fiche…";
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var image in args.added)
            CreateIfTarget(image);

        foreach (var image in args.updated)
            UpdateTarget(image);

        foreach (var image in args.removed)
            HideTarget(image);
    }

    void CreateIfTarget(ARTrackedImage image)
    {
        if (image.referenceImage.name != "math_formula") return;

        if (spawnedGraphs.ContainsKey(image.referenceImage.name)) return;

        GameObject go = Instantiate(graphPrefab);
        spawnedGraphs[image.referenceImage.name] = go;

        StartCoroutine(ConnectAfterFrame(go));

        if (statusText) statusText.text = "Fiche détectée ✅";
        if (controlsPanel) controlsPanel.SetActive(true);
    }

    void UpdateTarget(ARTrackedImage image)
    {
        if (!spawnedGraphs.TryGetValue(image.referenceImage.name, out var go) || go == null)
            return;

        if (image.trackingState != TrackingState.Tracking)
        {
            go.SetActive(false);
            if (statusText) statusText.text = "Fiche perdue — rapprochez la caméra…";
            if (controlsPanel) controlsPanel.SetActive(false);
            return;
        }

        go.SetActive(true);
        go.transform.position = image.transform.position + image.transform.up * offsetFromImage;

        if (statusText) statusText.text = "Fiche détectée ✅";
        if (controlsPanel) controlsPanel.SetActive(true);
    }

    void HideTarget(ARTrackedImage image)
    {
        if (!spawnedGraphs.TryGetValue(image.referenceImage.name, out var go) || go == null)
            return;

        go.SetActive(false);
        if (statusText) statusText.text = "Scannez la fiche…";
        if (controlsPanel) controlsPanel.SetActive(false);
    }

    IEnumerator ConnectAfterFrame(GameObject graph)
    {
        yield return null;

        GraphGenerator gen = graph.GetComponentInChildren<GraphGenerator>();
        if (gen == null)
        {
            Debug.LogError("❌ GraphGenerator introuvable !");
            yield break;
        }

        sliderController?.ShowWithGraph(gen);
        customFunctionController?.ConnectGraph(gen);
        functionController?.ConnectGraph(gen);
    }
}