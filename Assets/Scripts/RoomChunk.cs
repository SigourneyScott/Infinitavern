using UnityEngine;



public class RoomChunk : MonoBehaviour
{
    public bool placeholder = true;
    
    public enum Edge
    {
        Open,
        OpenWall,
        ClosedWall
    }

    //top, left, bottom, right
    public Edge[] edges = new Edge[] { Edge.Open, Edge.Open, Edge.Open, Edge.Open };
}
