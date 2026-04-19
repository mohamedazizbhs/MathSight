using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARPlacementPremium : MonoBehaviour
{
    [Header("AR")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public QuizManager quizManager;
    public ARAnchorManager anchorManager;
    public CustomFunctionController customFunctionController;

    [Header("Prefabs")]
    public GameObject graphPrefab;

    [Tooltip("Optional: a simple semi-transparent preview prefab (can be same as graphPrefab).")]
    public GameObject previewPrefab;

    [Header("UI")]
    public Mode1UIController ui;

    [Header("Connectors")]
    public SliderController sliderController;
    public FunctionController functionController;

    [Header("Placement")]
    public float yOffset = 0.01f;
    public bool rotateToCamera = true;

    private readonly List<ARRaycastHit> hits = new();
    private Pose placementPose;
    private bool poseValid;

    private GameObject previewObj;
    private GameObject spawnedGraph;
    private bool placed;

    void Start()
    {
        ui?.SetState(Mode1UIController.State.Scanning);

        // Create preview object (hidden at first)
        if (previewPrefab != null)
        {
            previewObj = Instantiate(previewPrefab);
            previewObj.SetActive(false);
        }
    }

    void Update()
    {
        if (placed) return;

        bool surfaceReady = IsAnyPlaneActive();
        if (!surfaceReady)
        {
            ui?.SetState(Mode1UIController.State.Scanning);
            HidePreview();
            return;
        }

        UpdatePlacementPose();

        if (poseValid)
        {
            ui?.SetState(Mode1UIController.State.ReadyToPlace);
            ShowPreviewAtPose();
        }
        else
        {
            ui?.SetState(Mode1UIController.State.Scanning);
            HidePreview();
        }
    }

    void UpdatePlacementPose()
    {
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        poseValid = raycastManager != null &&
                    raycastManager.Raycast(center, hits, TrackableType.PlaneWithinPolygon);

        if (poseValid)
            placementPose = hits[0].pose;
    }

    bool IsAnyPlaneActive()
    {
        if (planeManager == null) return false;

        foreach (var p in planeManager.trackables)
            if (p.gameObject.activeInHierarchy) return true;

        return false;
    }

    void ShowPreviewAtPose()
    {
        if (previewObj == null) return;

        previewObj.SetActive(true);
        previewObj.transform.position = placementPose.position + Vector3.up * yOffset;

        // Keep preview horizontal
        previewObj.transform.rotation = Quaternion.identity;

        if (rotateToCamera)
            FaceCameraYaw(previewObj.transform);

        previewObj.transform.localScale = Vector3.one;
    }

    void HidePreview()
    {
        if (previewObj != null) previewObj.SetActive(false);
    }

    void FaceCameraYaw(Transform t)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 dir = t.position - cam.transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        t.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
    }

    // --- Called by PlaceButton ---
    public void Place()
    {
        if (placed) return;
        if (!poseValid) return;
        var anchor = anchorManager.AddAnchor(new Pose(
            placementPose.position + Vector3.up * yOffset,
            Quaternion.identity
        ));
        spawnedGraph = Instantiate(graphPrefab, anchor.transform);
        spawnedGraph.transform.localPosition = Vector3.zero;
        spawnedGraph.transform.localRotation = Quaternion.identity;
        spawnedGraph.transform.localScale = Vector3.one;

        if (rotateToCamera)
            FaceCameraYaw(spawnedGraph.transform);

        spawnedGraph.transform.localScale = Vector3.one;

        placed = true;

        HidePreview();
        HidePlanes();
        ui?.SetState(Mode1UIController.State.Placed);

        StartCoroutine(ConnectAfterFrame());
    }

    System.Collections.IEnumerator ConnectAfterFrame()
    {
        yield return null;

        if (spawnedGraph == null) yield break;

        GraphGenerator gen = spawnedGraph.GetComponentInChildren<GraphGenerator>();
        if (gen == null)
        {
            Debug.LogError("❌ GraphGenerator introuvable dans le prefab !");
            yield break;
        }
        if (PlayerPrefs.GetInt("mode", 1) == 3)
        {
            quizManager?.StartQuiz(gen);
            yield break; // important: ne connecte pas slider/function libre
        }

        sliderController?.ShowWithGraph(gen);
        functionController?.ConnectGraph(gen);
        customFunctionController?.ConnectGraph(gen);
    }

    void HidePlanes()
    {
        if (planeManager == null) return;

        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(false);

        planeManager.enabled = false;
    }

    // --- Called by Reset button ---
    public void ResetGraph()
    {
        if (spawnedGraph != null) Destroy(spawnedGraph);
        placed = false;

        if (planeManager != null)
            planeManager.enabled = true;

        ui?.SetState(Mode1UIController.State.Scanning);
        sliderController?.Hide();
    }
}