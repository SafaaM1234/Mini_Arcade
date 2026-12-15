using UnityEngine;

// À mettre sur TopZone (Is Top coché) et BottomZone (Is Top décoché).
// Chaque zone a un Box Collider avec Is Trigger coché.
public class HoopZone : MonoBehaviour
{
    public HoopScorer scorer;
    public bool isTop;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        scorer.Report(other.attachedRigidbody, isTop);
    }

    void OnTriggerExit(Collider other)
    {
        if (!isTop || !other.CompareTag("Ball")) return;
        Rigidbody rb = other.attachedRigidbody;
        // La balle ressort par le haut : on annule
        if (rb != null && rb.velocity.y > 0f) scorer.Forget(rb);
    }
}
