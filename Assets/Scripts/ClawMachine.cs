using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Machine à griffe "jeu de chance" : le joueur appuie sur un bouton, la pince descend,
// remonte, puis un tirage au sort décide si le joueur gagne un lot.
// Aucune physique de saisie : le résultat est un simple tirage aléatoire.
public class ClawMachine : MonoBehaviour
{
    [Header("Pince")]
    public Transform clawHead;            // la partie qui descend et remonte
    public float dropDistance = 0.4f;     // distance de descente en mètres
    public float speed = 0.3f;            // vitesse en m/s
    public float pauseAtBottom = 0.6f;    // pause en bas, en secondes

    [Header("Chance")]
    [Range(0f, 1f)] public float winChance = 0.3f;   // 0.3 = 30 % de chances de gagner

    [Header("Lot")]
    public GameObject[] prizePrefabs;     // peluches (avec Rigidbody + Collider)
    public Transform prizeSpawnPoint;     // point dans le bac de sortie
    public int maxPrizesInScene = 5;      // les plus anciennes disparaissent

    [Header("Affichage et sons (facultatif)")]
    public TMP_Text messageText;
    public TMP_Text winsText;
    public AudioClip winSound;
    public AudioClip loseSound;

    bool busy;
    int wins;
    readonly Queue<GameObject> spawned = new Queue<GameObject>();

    void Start()
    {
        if (messageText) messageText.text = "";
        if (winsText) winsText.text = "Gagnés : 0";
    }

    // À appeler depuis le bouton
    public void Play()
    {
        if (busy || clawHead == null) return;
        StartCoroutine(PlayRoutine());
    }

    IEnumerator PlayRoutine()
    {
        busy = true;
        if (messageText) messageText.text = "";

        Vector3 top = clawHead.position;
        Vector3 bottom = top + Vector3.down * dropDistance;

        yield return MoveTo(bottom);
        yield return new WaitForSeconds(pauseAtBottom);
        yield return MoveTo(top);

        if (Random.value < winChance) Win(); else Lose();
        busy = false;
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while ((clawHead.position - target).sqrMagnitude > 0.0001f)
        {
            clawHead.position = Vector3.MoveTowards(clawHead.position, target, speed * Time.deltaTime);
            yield return null;
        }
        clawHead.position = target;
    }

    void Win()
    {
        wins++;
        if (winsText) winsText.text = "Gagnés : " + wins;
        if (messageText) messageText.text = "Gagné !";
        if (winSound) AudioSource.PlayClipAtPoint(winSound, transform.position);

        if (prizePrefabs != null && prizePrefabs.Length > 0 && prizeSpawnPoint != null)
        {
            GameObject prefab = prizePrefabs[Random.Range(0, prizePrefabs.Length)];
            GameObject prize = Instantiate(prefab, prizeSpawnPoint.position, prizeSpawnPoint.rotation);
            spawned.Enqueue(prize);

            while (spawned.Count > maxPrizesInScene)
            {
                GameObject old = spawned.Dequeue();
                if (old != null) Destroy(old);
            }
        }
    }

    void Lose()
    {
        if (messageText) messageText.text = "Raté, réessaie !";
        if (loseSound) AudioSource.PlayClipAtPoint(loseSound, transform.position);
    }
}
