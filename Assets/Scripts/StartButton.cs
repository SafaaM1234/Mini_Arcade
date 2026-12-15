using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// À mettre sur l'objet "StartButton" (un cube ou un cylindre avec un Collider).
// Ajoute aussi un composant XR Simple Interactable sur le même objet.
// Version pour XR Interaction Toolkit 2.x (namespace UnityEngine.XR.Interaction.Toolkit).
[RequireComponent(typeof(XRSimpleInteractable))]
public class StartButton : MonoBehaviour
{
    public GameManager manager;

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
        if (manager != null) manager.StartGame();
    }
}
