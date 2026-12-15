using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// À mettre sur le bouton de la machine à griffe (avec un Collider et un XR Simple Interactable).
// Version pour XR Interaction Toolkit 2.x.
[RequireComponent(typeof(XRSimpleInteractable))]
public class ClawButton : MonoBehaviour
{
    public ClawMachine machine;

    XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnSelect);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnSelect);
    }

    void OnSelect(SelectEnterEventArgs args)
    {
        if (machine != null) machine.Play();
    }
}
