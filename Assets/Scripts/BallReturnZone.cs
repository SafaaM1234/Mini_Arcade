using System.Collections;
using UnityEngine;

// À mettre sur une zone trigger derrière les quilles.
// Quand la boule y entre, elle revient à sa position de départ après un délai.
public class BallReturnZone : MonoBehaviour
{
    public float delay = 1.5f;

    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;
        BallReset ball = rb.GetComponent<BallReset>();
        if (ball != null) StartCoroutine(ReturnAfterDelay(ball));
    }

    IEnumerator ReturnAfterDelay(BallReset ball)
    {
        yield return new WaitForSeconds(delay);
        ball.ResetBall();
    }
}
