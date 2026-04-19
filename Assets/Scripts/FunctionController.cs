using UnityEngine;
using TMPro;

public class FunctionController : MonoBehaviour
{
    public GraphGenerator graphGenerator;

    [Header("UI")]
    public TMP_Text functionLabel; // <- glisse ici ton texte TMP (ex: FunctionLabel)

    public void SetParaboloid()
    {
        if (!Check()) return;
        graphGenerator.SetFunction(GraphGenerator.FunctionType.Paraboloid);
        UpdateLabel(GraphGenerator.FunctionType.Paraboloid);
    }

    public void SetSaddle()
    {
        if (!Check()) return;
        graphGenerator.SetFunction(GraphGenerator.FunctionType.Saddle);
        UpdateLabel(GraphGenerator.FunctionType.Saddle);
    }

    public void SetWave()
    {
        if (!Check()) return;
        graphGenerator.SetFunction(GraphGenerator.FunctionType.Wave);
        UpdateLabel(GraphGenerator.FunctionType.Wave);
    }

    public void ConnectGraph(GraphGenerator gen)
    {
        graphGenerator = gen;
        Debug.Log("✅ FunctionController connecté au graphe");

        // Optionnel : afficher la fonction actuelle dès la connexion
        UpdateLabel(graphGenerator.currentFunction);
    }

    void UpdateLabel(GraphGenerator.FunctionType type)
    {
        if (functionLabel == null || graphGenerator == null) return;

        float a = graphGenerator.a;

        switch (type)
        {
            case GraphGenerator.FunctionType.Paraboloid:
                functionLabel.text = $"Paraboloïde\nf(x,z) = a(x² + z²)   |   a = {a:0.00}";
                break;

            case GraphGenerator.FunctionType.Saddle:
                functionLabel.text = $"Selle\nf(x,z) = a(x² − z²)   |   a = {a:0.00}";
                break;

            case GraphGenerator.FunctionType.Wave:
                functionLabel.text = $"Onde\nf(x,z) = sin(kx) · cos(kz)   |   a = {a:0.00}";
                break;

            default:
                functionLabel.text = $"Fonction : {type}   |   a = {a:0.00}";
                break;
        }
    }

    bool Check()
    {
        if (graphGenerator == null)
        {
            Debug.LogError("❌ graphGenerator NULL — placez d'abord le graphe !");
            return false;
        }
        return true;
    }
}