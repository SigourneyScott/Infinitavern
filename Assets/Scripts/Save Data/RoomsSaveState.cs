using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RoomSaveState", menuName = "Scriptable Objects/RoomSaveState")]

public class RoomsSaveState : ScriptableObject
{
    public List<RoomChunk> chunks = new List<RoomChunk>();
}
