using UnityEngine;
using TMPro;

// Gère le score, le timer et la fin de partie.
// À mettre sur un objet vide "GameManager". Réutilisable pour le bowling.
// La partie ne démarre que quand StartGame() est appelée (bouton START).
public class GameManager : MonoBehaviour
{
    public float gameDuration = 60f;
    public bool autoStart = false;          // coché = démarre tout seul (pour tester)
    public bool resetBallsOnStart = true;   // remet les balles à leur place au départ

    [Header("Affichage")]
    public GameObject hudRoot;              // parent des 3 textes, caché avant le départ
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text messageText;

    int score;
    float timeLeft;
    bool running;

    public bool IsRunning { get { return running; } }

    void Start()
    {
        if (autoStart) StartGame();
        else if (hudRoot) hudRoot.SetActive(false);
    }

    public void StartGame()
    {
        if (running) return; // ignore un appui pendant une partie

        score = 0;
        timeLeft = gameDuration;
        running = true;

        if (hudRoot) hudRoot.SetActive(true);
        if (messageText) messageText.text = "";

        if (resetBallsOnStart)
        {
            foreach (BallReset b in FindObjectsOfType<BallReset>())
                b.ResetBall();
        }
        UpdateUI();
    }

    public void AddScore(int points)
    {
        if (!running) return;
        score += points;
        UpdateUI();
    }

    void Update()
    {
        if (!running) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
            if (messageText) messageText.text = "Fin ! Score : " + score;
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score : " + score;
        if (timerText) timerText.text = "Temps : " + Mathf.CeilToInt(timeLeft);
    }
}
