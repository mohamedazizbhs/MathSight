using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Collections.Generic;
using TMPro;

public class ARPlacement : MonoBehaviour
{
    [Header("Références")]
    public GameObject graphPrefab;
    public TextMeshProUGUI debugText;
    public SliderController sliderController;
    public FunctionController functionController;

    [Header("AR")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    [Header("Placement")]
    [Tooltip("Décalage vertical pour éviter que le mesh rentre dans le plan")]
    public float yOffset = 0.01f;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject spawnedGraph;
    private bool graphPlaced = false;
    private bool surfaceReady = false;

    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Update()
    {
        CheckSurfaceReady();

        if (graphPlaced) return;
        if (!surfaceReady) return;

        var activeTouches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        if (activeTouches.Count == 0) return;

        var touch = activeTouches[0];
        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) return;

        // Ignore si on clique l’UI (avant placement)
        if (IsTouchOverUI(touch.screenPosition)) return;

        if (raycastManager == null)
        {
            if (debugText != null) debugText.text = "❌ raycastManager NULL!";
            return;
        }

        if (raycastManager.Raycast(touch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hits[0].pose;

            spawnedGraph = Instantiate(
                graphPrefab,
                pose.position + Vector3.up * yOffset,
                Quaternion.identity
            );

            // IMPORTANT : On ne scale plus ici !
            spawnedGraph.transform.localScale = Vector3.one;

            graphPlaced = true;
            if (debugText != null) debugText.text = "✅ Graphe placé !";

            StartCoroutine(ConnectAfterFrame());
        }
    }

    private System.Collections.IEnumerator ConnectAfterFrame()
    {
        yield return null; // attend 1 frame

        GraphGenerator gen = spawnedGraph != null
            ? spawnedGraph.GetComponentInChildren<GraphGenerator>()
            : null;

        if (gen != null)
        {
            if (sliderController != null)
                sliderController.ShowWithGraph(gen);

            if (functionController != null)
                functionController.ConnectGraph(gen);

            Debug.Log("✅ Tout connecté !");
        }
        else
        {
            Debug.LogError("❌ GraphGenerator introuvable dans le prefab !");
        }

        HidePlanes();
    }

    void CheckSurfaceReady()
    {
        if (graphPlaced) return;
        if (planeManager == null)
        {
            if (debugText != null) debugText.text = "❌ planeManager NULL!";
            return;
        }

        int planeCount = 0;
        foreach (var plane in planeManager.trackables)
        {
            if (plane.gameObject.activeInHierarchy)
                planeCount++;
        }

        surfaceReady = planeCount > 0;

        if (debugText != null)
        {
            debugText.text = surfaceReady
                ? "✅ Surface prête — Touchez pour placer"
                : "📷 Bougez la caméra pour détecter une surface...";
        }
    }

    void HidePlanes()
    {
        if (planeManager == null) return;

        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(false);

        planeManager.enabled = false;
    }

    public void ResetGraph()
    {
        if (spawnedGraph != null)
            Destroy(spawnedGraph);

        graphPlaced = false;

        if (planeManager != null)
            planeManager.enabled = true;

        if (sliderController != null)
            sliderController.Hide();

        if (debugText != null)
            debugText.text = "🔄 Reset — bougez la caméra...";
    }

    private bool IsTouchOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        return results.Count > 0;
    }
}