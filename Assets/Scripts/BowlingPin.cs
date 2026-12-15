using UnityEngine;

// À mettre sur chaque quille (avec Rigidbody + Collider).
// Retient sa position de départ et sait dire si elle est tombée.
[RequireComponent(typeof(Rigidbody))]
public class BowlingPin : MonoBehaviour
{
    public bool IsDown { get; set; }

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
    }

    // Tombée = penchée de plus de maxTilt degrés, ou tombée hors de la piste
    public bool IsFallen(float maxTilt)
    {
        Vector3 up = transform.TransformDirection(localUp);
        if (Vector3.Angle(up, Vector3.up) > maxTilt) return true;
        return transform.position.y < startPos.y - 0.3f;
    }

    public void ResetPin()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPos, startRot);
        IsDown = false;
    }
}
