using TMPro;
using UnityEngine;

public class CustomFunctionController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown termADropdown;
    public TMP_Dropdown opDropdown;
    public TMP_Dropdown termBDropdown;

    [Header("Optional labels")]
    public TMP_Text previewText; // ex: "f(x,z)= A + B"

    private GraphGenerator graph;
    private CustomFunctionProvider provider;

    void Start()
    {
        // Remplit les dropdowns une fois
        FillDropdowns();
        HookUI();
        UpdatePreview();
    }

    public void ConnectGraph(GraphGenerator gen)
    {
        graph = gen;
        provider = (graph != null) ? graph.customProvider : null;

        // si le provider n'existe pas sur le prefab, on le crée
        if (graph != null && provider == null)
            provider = graph.gameObject.AddComponent<CustomFunctionProvider>();

        if (graph != null)
            graph.customProvider = provider;
    }

    public void ActivateCustom()
    {
        if (graph == null || provider == null) return;
        graph.SetFunction(GraphGenerator.FunctionType.Custom);
    }

    void FillDropdowns()
    {
        if (termADropdown == null || termBDropdown == null || opDropdown == null) return;

        termADropdown.ClearOptions();
        termBDropdown.ClearOptions();
        opDropdown.ClearOptions();

        var termNames = System.Enum.GetNames(typeof(CustomFunctionProvider.Term));
        termADropdown.AddOptions(new System.Collections.Generic.List<string>(termNames));
        termBDropdown.AddOptions(new System.Collections.Generic.List<string>(termNames));

        opDropdown.AddOptions(new System.Collections.Generic.List<string> { "+", "-", "×" });

        termADropdown.value = 2; // X2
        termBDropdown.value = 3; // Z2
        opDropdown.value = 0;    // +
    }

    void HookUI()
    {
        if (termADropdown != null) termADropdown.onValueChanged.AddListener(_ => Apply());
        if (termBDropdown != null) termBDropdown.onValueChanged.AddListener(_ => Apply());
        if (opDropdown != null) opDropdown.onValueChanged.AddListener(_ => Apply());
    }

    void Apply()
    {
        if (provider == null || graph == null) { UpdatePreview(); return; }

        provider.termA = (CustomFunctionProvider.Term)termADropdown.value;
        provider.termB = (CustomFunctionProvider.Term)termBDropdown.value;

        provider.op = opDropdown.value switch
        {
            0 => CustomFunctionProvider.Op.Add,
            1 => CustomFunctionProvider.Op.Sub,
            2 => CustomFunctionProvider.Op.Mul,
            _ => CustomFunctionProvider.Op.Add
        };

        graph.SetFunction(GraphGenerator.FunctionType.Custom);
        UpdatePreview();
    }

    void UpdatePreview()
    {
        if (previewText == null) return;

        string A = termADropdown != null ? termADropdown.options[termADropdown.value].text : "A";
        string B = termBDropdown != null ? termBDropdown.options[termBDropdown.value].text : "B";
        string op = opDropdown != null ? opDropdown.options[opDropdown.value].text : "+";

        previewText.text = $"f(x,z) = {A} {op} {B}";
    }
}