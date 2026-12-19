using UnityEngine;

// À mettre sur chaque quille (avec Rigidbody + Collider).
// Retient sa position de départ et sait dire si elle est tombée.
[RequireComponent(typeof(Rigidbody))]
public class BowlingPin : MonoBehaviour
{
    public bool IsDown { get; set; }
    public bool WasHit { get; private set; }

    Vector3 startPos;
    Quaternion startRot;
    Vector3 localUp; // axe local de la quille qui pointe vers le haut au départ
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;
        localUp = transform.InverseTransformDirection(Vector3.up);

        // Les quilles restent immobiles au démarrage.
        // Elles deviennent physiques uniquement lorsqu'une boule dynamique les touche.
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (rb == null || !rb.isKinematic) return;

        // Un contact avec la boule (ou une autre quille déjà en mouvement)
        // active la physique de cette quille.
        Rigidbody other = collision.rigidbody;
        if (other != null && !other.isKinematic)
            WasHit = true;
    }

    // Tombée = penchée de plus de maxTilt degrés, ou tombée hors de la piste
    public bool IsFallen(float maxTilt)
    {
        Vector3 up = transform.TransformDirection(localUp);
        if (Vector3.Angle(up, Vector3.up) > maxTilt) return true;
        return transform.position.y < startPos.y - 0.3f;
    }

    public void EnablePhysics()
    {
        if (rb != null) rb.isKinematic = false;
    }

    public void ResetPin()
    {
        // Geler avant de replacer pour éviter toute dérive physique.
        rb.isKinematic = true;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPos, startRot);
        rb.Sleep();
        IsDown = false;
        WasHit = false;
    }
}
