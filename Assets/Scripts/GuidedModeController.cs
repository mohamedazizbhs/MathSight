using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GuidedModeController : MonoBehaviour
{
    [Header("UI Guidée")]
    public GameObject guidedPanel;
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI formulaText;
    public Button nextButton;

    [Header("Quiz")]
    public GameObject quizPanel;
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI scoreText;

    private GraphGenerator graphGenerator;
    private int currentStep = 0;
    private int score = 0;

    // ✅ Étapes du mode guidé selon votre cahier des charges
    private string[] steps = new string[]
    {
        "1️⃣ Voici la fonction z = a(x² + y²)\nC'est un paraboloïde — une surface en forme de bol.",
        "2️⃣ x et y sont les coordonnées horizontales.\nPlus x et y sont grands, plus z est élevé.",
        "3️⃣ Le graphe se construit point par point\nselon la valeur de chaque coordonnée.",
        "4️⃣ Le paramètre a contrôle la forme.\nGlissez le slider pour observer le changement !",
        "5️⃣ Quand a augmente → le bol devient plus profond.\nQuand a diminue → la surface s'aplatit."
    };

    void Start()
    {
        guidedPanel.SetActive(false);
        quizPanel.SetActive(false);
        nextButton.onClick.AddListener(NextStep);
    }

    public void StartGuidedMode(GraphGenerator gen)
    {
        graphGenerator = gen;
        currentStep = 0;
        score = 0;

        guidedPanel.SetActive(true);
        quizPanel.SetActive(false);

        formulaText.text = "z = a(x² + y²)";
        ShowStep(0);
    }

    void ShowStep(int step)
    {
        if (step >= steps.Length)
        {
            // ✅ Toutes les étapes terminées → lancer le quiz
            StartQuiz();
            return;
        }

        stepText.text = steps[step];

        // ✅ À l'étape 4, activer le slider automatiquement
        if (step == 3 && graphGenerator != null)
        {
            StartCoroutine(AnimateA());
        }

        nextButton.GetComponentInChildren<TextMeshProUGUI>().text =
            step == steps.Length - 1 ? "Passer au Quiz →" : "Suivant →";
    }

    public void NextStep()
    {
        currentStep++;
        ShowStep(currentStep);
    }

    // ✅ Animation automatique de a pour montrer l'effet
    IEnumerator AnimateA()
    {
        if (graphGenerator == null) yield break;

        float[] values = { 0.2f, 0.5f, 1f, 1.5f, 2f, 1f };

        foreach (float val in values)
        {
            graphGenerator.SetParameterA(val);
            yield return new WaitForSeconds(0.8f);
        }
    }

    // ─── QUIZ ───────────────────────────────────────────

    void StartQuiz()
    {
        guidedPanel.SetActive(false);
        quizPanel.SetActive(true);
        score = 0;

        ShowQuestion(0);
    }

    // ✅ Questions selon votre cahier des charges
    void ShowQuestion(int index)
    {
        if (index == 0)
        {
            questionText.text = "Lorsque a augmente,\nque devient la surface ?";
            SetAnswers(
                new string[] { "Plus plate", "Plus abrupte", "Elle disparaît" },
                correctIndex: 1
            );
        }
        else if (index == 1)
        {
            questionText.text = "Quelle valeur rend\nla surface la plus plate ?";
            SetAnswers(
                new string[] { "a = 2", "a = 1", "a = 0.1" },
                correctIndex: 2
            );
        }
    }

    void SetAnswers(string[] answers, int correctIndex)
    {
        feedbackText.text = "";

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int idx = i;
            int correct = correctIndex;

            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = answers[i];
            answerButtons[i].onClick.RemoveAllListeners();

            // Couleur neutre
            answerButtons[i].GetComponent<Image>().color = Color.white;

            answerButtons[i].onClick.AddListener(() => OnAnswer(idx, correct));
        }
    }

    private int questionIndex = 0;

    void OnAnswer(int chosen, int correct)
    {
        if (chosen == correct)
        {
            score++;
            feedbackText.text = "✅ Bonne réponse !";
            answerButtons[chosen].GetComponent<Image>().color = Color.green;
        }
        else
        {
            feedbackText.text = "❌ Pas tout à fait !";
            answerButtons[chosen].GetComponent<Image>().color = Color.red;
            answerButtons[correct].GetComponent<Image>().color = Color.green;
        }

        questionIndex++;
        StartCoroutine(NextQuestionAfterDelay());
    }

    IEnumerator NextQuestionAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);

        if (questionIndex < 2)
        {
            ShowQuestion(questionIndex);
        }
        else
        {
            ShowResult();
        }
    }

    void ShowResult()
    {
        questionText.text = "Quiz terminé !";
        feedbackText.text = "";

        foreach (var btn in answerButtons)
            btn.gameObject.SetActive(false);

        int percent = (score * 100) / 2;
        scoreText.text = $"Score : {percent}%\n" +
                         (percent >= 50 ? "✅ Concept compris !" : "📖 Révisez encore !");
    }
}