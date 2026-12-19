using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// À mettre sur l'objet parent "Pins" qui contient les 10 quilles.
// Compte les points pendant une partie lancée par le GameManager.
public class BowlingManager : MonoBehaviour
{
    public GameManager gameManager;
    public List<BowlingPin> pins = new List<BowlingPin>();

    public int pointsPerPin = 10;
    public int strikeBonus = 50;       // bonus quand les 10 quilles sont tombées
    public float maxTiltAngle = 45f;   // angle à partir duquel une quille est tombée
    public float resetDelay = 2f;      // pause avant de remettre les quilles

    bool wasRunning;
    bool resetting;
    int fallenCount;

    // Appelé automatiquement quand on ajoute le script : remplit la liste avec les enfants
    void Reset() { FindPins(); }

    [ContextMenu("Trouver les quilles enfants")]
    void FindPins()
    {
        pins.Clear();
        pins.AddRange(GetComponentsInChildren<BowlingPin>());
    }

    void Update()
    {
        if (gameManager == null) return;

        bool running = gameManager.IsRunning;
        if (running && !wasRunning) ResetAllPins(); // nouvelle partie : quilles remises
        wasRunning = running;

        if (!running || resetting) return;

        // Dès qu'une quille est touchée par la boule, activer la physique de tout le groupe.
        // Cela permet aux quilles de se renverser les unes les autres.
        bool firstHit = false;
        foreach (BowlingPin pin in pins)
        {
            if (pin != null && pin.WasHit)
            {
                firstHit = true;
                break;
            }
        }
        if (firstHit)
        {
            foreach (BowlingPin pin in pins)
                if (pin != null) pin.EnablePhysics();
        }

        foreach (BowlingPin pin in pins)
        {
            if (pin.IsDown) continue;
            if (pin.IsFallen(maxTiltAngle))
            {
                pin.IsDown = true;
                fallenCount++;
                gameManager.AddScore(pointsPerPin);
            }
        }

        if (pins.Count > 0 && fallenCount >= pins.Count)
            StartCoroutine(StrikeRoutine());
    }

    IEnumerator StrikeRoutine()
    {
        resetting = true;
        gameManager.AddScore(strikeBonus);
        yield return new WaitForSeconds(resetDelay);
        ResetAllPins();
        resetting = false;
    }

    public void ResetAllPins()
    {
        fallenCount = 0;
        foreach (BowlingPin pin in pins) pin.ResetPin();
    }
}
