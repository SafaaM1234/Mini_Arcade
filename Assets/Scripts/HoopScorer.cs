using System.Collections.Generic;
using UnityEngine;

// À mettre sur l'objet parent du panier.
// Un point est compté seulement si la balle traverse TopZone puis BottomZone.
public class HoopScorer : MonoBehaviour
{
    public GameManager manager;
    public int points = 2;

    readonly HashSet<Rigidbody> passedTop = new HashSet<Rigidbody>();

    public void Report(Rigidbody rb, bool isTop)
    {
        if (rb == null) return;
        if (isTop) passedTop.Add(rb);
        else if (passedTop.Remove(rb)) manager.AddScore(points);
    }

    public void Forget(Rigidbody rb)
    {
        if (rb != null) passedTop.Remove(rb);
    }
}
