using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// À mettre sur chaque balle : la ramène à sa position de départ si elle tombe.
[RequireComponent(typeof(Rigidbody))]
public class BallReset : MonoBehaviour
{
    public float minHeight = -1f;
    [Tooltip("Keeps basketballs on their rack until the player grabs them.")]
    public bool holdUntilGrabbed = false;

    Vector3 startPos;
    Rigidbody rb;
    XRGrabInteractable grab;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();

        if (holdUntilGrabbed)
        {
            rb.useGravity = false;
            grab = GetComponent<XRGrabInteractable>();
            if (grab != null)
            {
                grab.selectEntered.AddListener(OnGrabbed);
                grab.selectExited.AddListener(OnReleased);
            }
        }
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (rb != null) rb.useGravity = false;
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (rb != null) rb.useGravity = true;
    }

    void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrabbed);
            grab.selectExited.RemoveListener(OnReleased);
        }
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
        if (holdUntilGrabbed) rb.useGravity = false;
    }
}
