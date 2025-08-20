using UnityEngine;
using UnityEngine.InputSystem;

public class MapController : MonoBehaviour
{
    private Camera camera;
    private InputAction mapAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GetComponent<Camera>();
        mapAction = InputSystem.actions.FindAction("Map");
    }

    // Update is called once per frame
    void Update()
    {
        if (mapAction.WasPressedThisFrame())
        {
            camera.depth *= -1;
        }
    }
}
