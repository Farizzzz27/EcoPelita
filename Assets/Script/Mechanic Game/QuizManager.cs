using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Question
{
    public string questionText;
    public string[] answers;
    public int correctAnswerIndex;
}

public class QuizManager : MonoBehaviour
{
    [Header("UI Text")]
    public Text levelText;
    public Text questionText;
    public Text[] answerTexts;
    public Text scoreText;   // UI untuk score selama main

    [Header("Soal")]
    public Question[] questions;
    private int currentQuestion = 0;

    [Header("Feedback Manager")]
    public FeedbackManager feedbackManager;

    [Header("Game Flow Manager")]
    public GameFlowManager gameFlowManager;

    private int score = 0; // poin

    void Start()
    {
        ShowQuestion();
        UpdateScoreUI();
    }

    void ShowQuestion()
    {
        if (currentQuestion >= questions.Length)
        {
            Debug.Log("Soal habis!");

            if (gameFlowManager != null)
                gameFlowManager.FinishSoal(score); // kirim score ke GameFlowManager

            return;
        }

        if (levelText != null)
            levelText.text = (currentQuestion + 1).ToString();

        if (questionText != null)
            questionText.text = questions[currentQuestion].questionText;

        for (int i = 0; i < answerTexts.Length; i++)
        {
            if (i < questions[currentQuestion].answers.Length)
                answerTexts[i].text = questions[currentQuestion].answers[i];
            else
                answerTexts[i].text = "";
        }
    }

    public void Answer(int index)
    {
        bool correct = index == questions[currentQuestion].correctAnswerIndex;
        bool isLastQuestion = currentQuestion == questions.Length - 1;

        if (correct)
        {
            Debug.Log("Jawaban benar!");
            score += 20;
            UpdateScoreUI();

            feedbackManager.ShowFeedback(true, () =>
            {
                currentQuestion++;
                if (isLastQuestion)
                {
                    if (gameFlowManager != null)
                        gameFlowManager.FinishSoal(score); // Win Panel
                }
                else
                {
                    ShowQuestion();
                }
            }, playSfx: true); // <-- selalu true, jangan matikan SFX di soal terakhir
        }
        else
        {
            Debug.Log("Jawaban salah!");

            feedbackManager.ShowFeedback(false, () =>
            {
                currentQuestion++;
                if (isLastQuestion)
                {
                    if (gameFlowManager != null)
                        gameFlowManager.FinishSoal(score);
                }
                else
                {
                    ShowQuestion();
                }
            }, playSfx: true); // <-- sama juga
        }
    }


    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
