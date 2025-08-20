using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteractable : MonoBehaviour
{

    public void Interact()
    {
        RoomGenerator.instance.GenerateRoom(DetermineSpawnPosition());
        Destroy(gameObject);
    }

    private Vector3 DetermineSpawnPosition()
    {
        if (transform.rotation.eulerAngles.z == 0)
        {
            return transform.position + (Vector3.up * RoomGenerator.instance.chunkSize / 2f);
        }
        else if (transform.rotation.eulerAngles.z == 90)
        {
            return transform.position + (Vector3.left * RoomGenerator.instance.chunkSize / 2f);
        }
        else if (transform.rotation.eulerAngles.z == 180)
        {
            return transform.position + (Vector3.down * RoomGenerator.instance.chunkSize / 2f);
        }
        else
        {
            return transform.position + (Vector3.right * RoomGenerator.instance.chunkSize / 2f);
        }
    }
}
