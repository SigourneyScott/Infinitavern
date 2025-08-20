using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //public static PlayerController instance { get; private set; }

    [SerializeField] float speed;
    [SerializeField] float sprintSpeed;
    private Rigidbody2D rigidBody;
    private InputAction moveAction;
    private InputAction sprintAction;

    void Start()
    {
        //if (instance != null && instance != this) Destroy(this);
        //else instance = this;

        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (sprintAction.IsPressed())
        {
            rigidBody.linearVelocity = sprintSpeed * moveAction.ReadValue<Vector2>();
        }
        else
        {
            rigidBody.linearVelocity = speed * moveAction.ReadValue<Vector2>();
        }
    }
}
