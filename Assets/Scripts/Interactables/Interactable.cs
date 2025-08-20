using System;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Serializable]
    public class InteractionEvent : UnityEvent { }

    [SerializeField]
    private InteractionEvent m_OnInteract = new InteractionEvent();

    public void Interact()
    {
        m_OnInteract.Invoke();
    }
}
