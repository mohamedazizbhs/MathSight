using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderController : MonoBehaviour
{
    [Header("UI")]
    public GameObject root;          // the whole slider panel (optional)
    public Slider slider;            // your UI Slider
    public TMP_Text valueText;       // optional text "a = ..."

    [Header("A Range")]
    public float minA = 0.1f;
    public float maxA = 2.0f;

    private GraphGenerator graph;

    void Awake()
    {
        if (root == null) root = gameObject;
        Hide();
    }

    public void ShowWithGraph(GraphGenerator gen)
    {
        graph = gen;

        if (root != null) root.SetActive(true);
        if (slider == null)
        {
            Debug.LogError("❌ SliderController: slider is not assigned!");
            return;
        }

        // Reset listeners to avoid duplicates
        slider.onValueChanged.RemoveAllListeners();

        slider.minValue = minA;
        slider.maxValue = maxA;
        slider.value = gen != null ? gen.a : 1f;

        UpdateValueText(slider.value);

        slider.onValueChanged.AddListener(v =>
        {
            UpdateValueText(v);
            if (graph != null) graph.SetParameterA(v);
        });

        Debug.Log("✅ SliderController connected to graph");
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }

    void UpdateValueText(float v)
    {
        if (valueText != null) valueText.text = $"a = {v:0.00}";
    }
}