using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    private InputAction interactAction;
    private Collider2D collider;
    private ContactFilter2D contactFilter = new ContactFilter2D();

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        collider = GetComponent<Collider2D>();

        contactFilter.SetLayerMask(LayerMask.GetMask("Interactable"));
    }

    void Update()
    {
        if (interactAction.WasPressedThisFrame())
        {
            List<Collider2D> collisions = new List<Collider2D>();

            int numCollisions = collider.Overlap(contactFilter, collisions);

            if (numCollisions > 0)
            {
                collisions.Sort(delegate (Collider2D c1, Collider2D c2)
                {
                    if (Vector3.Distance(transform.position, c1.transform.position) > Vector3.Distance(transform.position, c2.transform.position)) return 1;
                    return -1;

                });

                collisions[0].GetComponent<Interactable>().Interact();
                Debug.Log(collisions[0].name);
            }
        }
    }
}
