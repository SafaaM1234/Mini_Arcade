using UnityEngine;

// À mettre sur chaque balle : la ramène à sa position de départ si elle tombe.
[RequireComponent(typeof(Rigidbody))]
public class BallReset : MonoBehaviour
{
    public float minHeight = -1f;

    Vector3 startPos;
    Rigidbody rb;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (transform.position.y < minHeight) ResetBall();
    }

    public void ResetBall()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPos;
    }
}
