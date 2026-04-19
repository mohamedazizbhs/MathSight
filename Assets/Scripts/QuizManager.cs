using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject placePanelQuiz;      // panel avec bouton Place
    public GameObject quizControlsPanel;   // panel avec question + réponses
    public GameObject finalPanelQuiz;      // panel final score

    [Header("Top bar")]
    public TMP_Text progressText;          // "Question 1/10"
    public TMP_Text scoreText;             // "Score 0/10 | a 0%"

    [Header("Main UI")]
    public TMP_Text questionText;
    public TMP_Text feedbackText;

    public Slider aSlider;
    public TMP_Text aValueText;

    public Button paraboloidBtn;
    public Button saddleBtn;
    public Button waveBtn;

    public Button validateBtn;
    public Button nextBtn;

    [Header("Final UI")]
    public TMP_Text finalScoreText;
    public Button restartBtn;              // optional
    public Button menuBtn;                 // optional (ou tu utilises ton BackToMenu)

    [Header("Quiz Settings")]
    public int totalQuestions = 10;

    [Header("A Settings")]
    public float minA = 0.1f;
    public float maxA = 2.0f;

    [Tooltip("Erreur tolérée pour considérer 'a' très proche (sert pour calculer % précision)")]
    public float toleranceA = 0.25f;

    private GraphGenerator graph;

    private int qIndex;           // 0..totalQuestions-1
    private int scoreFunc;        // 0..10
    private float aAccuracySum;   // somme des précisions (0..1) par question

    private GraphGenerator.FunctionType answerFunc;
    private float answerA;

    private GraphGenerator.FunctionType? guessFunc;
    private float guessA;

    void Awake()
    {
        // état UI au démarrage
        if (placePanelQuiz) placePanelQuiz.SetActive(true);
        if (quizControlsPanel) quizControlsPanel.SetActive(false);
        if (finalPanelQuiz) finalPanelQuiz.SetActive(false);

        if (feedbackText) feedbackText.text = "";

        // slider
        if (aSlider)
        {
            aSlider.minValue = minA;
            aSlider.maxValue = maxA;

            aSlider.onValueChanged.RemoveAllListeners();
            aSlider.onValueChanged.AddListener(v =>
            {
                guessA = v;
                if (aValueText) aValueText.text = $"a = {v:0.00}";
            });
        }

        // boutons fonction
        paraboloidBtn.onClick.RemoveAllListeners();
        saddleBtn.onClick.RemoveAllListeners();
        waveBtn.onClick.RemoveAllListeners();

        paraboloidBtn.onClick.AddListener(() => SelectFunction(GraphGenerator.FunctionType.Paraboloid));
        saddleBtn.onClick.AddListener(() => SelectFunction(GraphGenerator.FunctionType.Saddle));
        waveBtn.onClick.AddListener(() => SelectFunction(GraphGenerator.FunctionType.Wave));

        // validate / next
        validateBtn.onClick.RemoveAllListeners();
        nextBtn.onClick.RemoveAllListeners();

        validateBtn.onClick.AddListener(Validate);
        nextBtn.onClick.AddListener(NextQuestion);

        // boutons finaux
        if (restartBtn != null)
        {
            restartBtn.onClick.RemoveAllListeners();
            restartBtn.onClick.AddListener(RestartQuiz);
        }
    }

    // appelé par ARPlacementPremium après placement
    public void StartQuiz(GraphGenerator gen)
    {
        graph = gen;

        if (placePanelQuiz) placePanelQuiz.SetActive(false);
        if (quizControlsPanel) quizControlsPanel.SetActive(true);
        if (finalPanelQuiz) finalPanelQuiz.SetActive(false);

        qIndex = 0;
        scoreFunc = 0;
        aAccuracySum = 0f;

        NewQuestion();
    }

    void NewQuestion()
    {
        if (graph == null) return;

        if (qIndex >= totalQuestions)
        {
            ShowFinal();
            return;
        }

        // reset choix utilisateur
        guessFunc = null;
        validateBtn.interactable = false;
        nextBtn.gameObject.SetActive(false);

        if (feedbackText) feedbackText.text = "";
        if (questionText) questionText.text = "Choisis la fonction, règle a, puis Valider.";

        // génère la “bonne réponse” cachée
        answerFunc = (GraphGenerator.FunctionType)Random.Range(0, 3);
        answerA = Random.Range(minA, maxA);

        // affiche le graphe (le joueur doit deviner)
        graph.SetFunction(answerFunc);
        graph.SetParameterA(answerA);

        // slider au milieu (valeur de départ)
        if (aSlider)
        {
            aSlider.value = (minA + maxA) * 0.5f;
            guessA = aSlider.value;
            if (aValueText) aValueText.text = $"a = {guessA:0.00}";
        }

        UpdateTopBar();
    }

    void UpdateTopBar()
    {
        if (progressText) progressText.text = $"Question {qIndex + 1}/{totalQuestions}";

        float aPercent = (qIndex == 0) ? 0f : (aAccuracySum / qIndex) * 100f;
        if (scoreText) scoreText.text = $"Score {scoreFunc}/{totalQuestions} | a {aPercent:0}%";
    }

    void SelectFunction(GraphGenerator.FunctionType type)
    {
        guessFunc = type;
        validateBtn.interactable = true;

        if (feedbackText)
            feedbackText.text = $"Choix: {type}. Ajuste a puis Valider.";
    }

    void Validate()
    {
        if (graph == null) return;

        if (guessFunc == null)
        {
            if (feedbackText) feedbackText.text = "Choisis une fonction d'abord.";
            return;
        }

        bool okFunc = (guessFunc.Value == answerFunc);
        if (okFunc) scoreFunc += 1;

        // précision a (0..1)
        float err = Mathf.Abs(guessA - answerA);
        float aAcc = Mathf.Clamp01(1f - (err / toleranceA));
        aAccuracySum += aAcc;

        // feedback
        if (feedbackText)
        {
            string funcMsg = okFunc ? "✅ Fonction correcte (+1)" : $"❌ Faux (c’était {answerFunc})";
            string aMsg = $"a cible ≈ {answerA:0.00} | ton a = {guessA:0.00} | précision {aAcc * 100f:0}%";
            feedbackText.text = funcMsg + "\n" + aMsg;
        }

        // bouton next
        nextBtn.gameObject.SetActive(true);
        nextBtn.GetComponentInChildren<TMP_Text>().text = (qIndex == totalQuestions - 1) ? "Terminer" : "Suivant";

        UpdateTopBar();
    }

    void NextQuestion()
    {
        qIndex++;
        NewQuestion();
    }

    void ShowFinal()
    {
        if (quizControlsPanel) quizControlsPanel.SetActive(false);
        if (finalPanelQuiz) finalPanelQuiz.SetActive(true);

        float aPercent = (aAccuracySum / Mathf.Max(1, totalQuestions)) * 100f;

        if (finalScoreText)
        {
            finalScoreText.text =
                $"Résultat final\n\n" +
                $"Fonctions: {scoreFunc}/{totalQuestions}\n" +
                $"Précision a: {aPercent:0}%";
        }

        if (scoreText) scoreText.text = $"Score {scoreFunc}/{totalQuestions} | a {aPercent:0}%";
        if (progressText) progressText.text = "Terminé";
    }

    public void RestartQuiz()
    {
        if (finalPanelQuiz) finalPanelQuiz.SetActive(false);
        if (quizControlsPanel) quizControlsPanel.SetActive(true);

        qIndex = 0;
        scoreFunc = 0;
        aAccuracySum = 0f;

        NewQuestion();
    }
}