using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Machine à griffe "jeu de chance" : le joueur actionne le levier ou le bouton, la pince descend,
// se ferme, remonte, puis un tirage au sort décide si le joueur gagne un lot.
// Aucune physique de saisie : le résultat est un simple tirage aléatoire.
public class ClawMachine : MonoBehaviour
{
    [Header("Pince (partie qui descend et remonte)")]
    public Transform clawHead;            // ex : Claw_Piston_02 (les pinces sont ses enfants)
    public float dropDistance = 0.4f;     // distance de descente en mètres
    public float speed = 0.3f;            // vitesse en m/s
    public float pauseAtBottom = 0.6f;    // pause en bas, en secondes

    [Header("Doigts de la pince (facultatif)")]
    public Transform[] claws;             // ex : Claw_01, Claw_01.001, Claw_01.002
    public Vector3 closeRotation = new Vector3(20f, 0f, 0f); // rotation par défaut si aucune valeur individuelle n’est définie
    public Vector3[] closeRotations; // optionnel : une rotation locale propre à chaque doigt (ordre identique à Claws)
    public float closeTime = 0.5f;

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
    Quaternion[] clawOpenRot;
    readonly Queue<GameObject> spawned = new Queue<GameObject>();

    void Start()
    {
        if (messageText) messageText.text = "";
        if (winsText) winsText.text = "Gagnés : 0";
        CacheOpenRotations();
    }

    void CacheOpenRotations()
    {
        if (claws == null)
        {
            clawOpenRot = null;
            return;
        }

        clawOpenRot = new Quaternion[claws.Length];
        for (int i = 0; i < claws.Length; i++)
            if (claws[i] != null) clawOpenRot[i] = claws[i].localRotation;
    }

    // À appeler depuis le levier ou le bouton
    public void Play()
    {
        if (busy || clawHead == null) return;
        StartCoroutine(PlayRoutine());
    }

    // Pour tester sans casque : en mode Play, clic sur les 3 points du composant > "Tester la pince"
    [ContextMenu("Tester la pince")]
    void TestPlay() { Play(); }

    IEnumerator PlayRoutine()
    {
        busy = true;
        if (messageText) messageText.text = "";

        if (clawOpenRot == null || clawOpenRot.Length != (claws == null ? 0 : claws.Length))
            CacheOpenRotations();

        Vector3 top = clawHead.position;
        Vector3 bottom = top + Vector3.down * Mathf.Max(0f, dropDistance);

        yield return MoveTo(bottom);
        yield return RotateClaws(true);
        yield return new WaitForSeconds(pauseAtBottom);
        yield return MoveTo(top);
        yield return RotateClaws(false);

        if (Random.value < winChance) Win(); else Lose();
        busy = false;
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while ((clawHead.position - target).sqrMagnitude > 0.0001f)
        {
            clawHead.position = Vector3.MoveTowards(clawHead.position, target, Mathf.Max(0.01f, speed) * Time.deltaTime);
            yield return null;
        }
        clawHead.position = target;
    }

    IEnumerator RotateClaws(bool closed)
    {
        if (claws == null || claws.Length == 0 || clawOpenRot == null) yield break;

        Quaternion[] from = new Quaternion[claws.Length];
        Quaternion[] to = new Quaternion[claws.Length];
        for (int i = 0; i < claws.Length; i++)
        {
            if (claws[i] == null) continue;
            from[i] = claws[i].localRotation;
            Vector3 rotation = closeRotations != null && i < closeRotations.Length ? closeRotations[i] : closeRotation;
            to[i] = closed ? clawOpenRot[i] * Quaternion.Euler(rotation) : clawOpenRot[i];
        }

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, closeTime);
            for (int i = 0; i < claws.Length; i++)
                if (claws[i] != null) claws[i].localRotation = Quaternion.Slerp(from[i], to[i], t);
            yield return null;
        }
        for (int i = 0; i < claws.Length; i++)
            if (claws[i] != null) claws[i].localRotation = to[i];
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
