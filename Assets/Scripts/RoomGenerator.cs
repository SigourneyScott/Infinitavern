using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class RoomGenerator : MonoBehaviour
{
    public static RoomGenerator instance { get; private set; }

    [SerializeField] RoomsSaveState generatedChunks;

    [SerializeField] int maxRoomSize;
    public float chunkSize;
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] GameObject closedWallPrefab;
    [SerializeField] GameObject openWallPrefab;
    [SerializeField] GameObject doorPrefab;
    [SerializeField] RoomChunk startingChunk;

    [SerializeField] GameObject[] items;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        generatedChunks.chunks.Add(startingChunk);
        chunkSize = 9;
        Debug.Log(chunkSize);
    }

    private void OnDestroy()
    {
        generatedChunks.chunks.Clear();
    }

    private RoomChunk GenerateEdge(RoomChunk chunk, int edgeIdx, Transform room)
    {
        RoomChunk placeholderChunk = null;

        int adjEdgeIdx = (edgeIdx + 2) % 4;

        Vector3 adjChunkPos = chunk.transform.position + new Vector3(chunkSize * (edgeIdx % 2) * (edgeIdx - 2), -chunkSize * ((edgeIdx + 1) % 2) * (edgeIdx - 1), 0);

        RoomChunk adjChunk = generatedChunks.chunks.Find(c => c.transform.position == adjChunkPos);

        if (adjChunk != null)
        {
            //connect to placeholder chunks to prevent internal walls
            if (adjChunk.placeholder)
            {
                chunk.edges[edgeIdx] = RoomChunk.Edge.Open;
            }
            //match adjacent edge
            else
            {
                chunk.edges[edgeIdx] = adjChunk.edges[adjEdgeIdx];
            }
        }
        else
        {
            if (room.childCount < maxRoomSize)
            {
                //don't create an open edge and new placeholder chunk if it would be created next to a chunk in the same room with a wall to prevent internal walls
                List<RoomChunk> roomChunks = room.GetComponentsInChildren<RoomChunk>().ToList();
                RoomChunk aboveAdjChunk = roomChunks.Find(c => c.transform.position == adjChunkPos + new Vector3(0, chunkSize, 0));
                RoomChunk belowAdjChunk = roomChunks.Find(c => c.transform.position == adjChunkPos + new Vector3(0, -chunkSize, 0));
                RoomChunk leftAdjChunk = roomChunks.Find(c => c.transform.position == adjChunkPos + new Vector3(-chunkSize, 0, 0));
                RoomChunk rightAdjChunk = roomChunks.Find(c => c.transform.position == adjChunkPos + new Vector3(chunkSize, 0, 0));


                if (
                    (aboveAdjChunk != null && aboveAdjChunk.edges[2] != RoomChunk.Edge.Open) || 
                    (belowAdjChunk != null && belowAdjChunk.edges[0] != RoomChunk.Edge.Open) || 
                    (leftAdjChunk != null && leftAdjChunk.edges[3] != RoomChunk.Edge.Open) || 
                    (rightAdjChunk != null && rightAdjChunk.edges[1] != RoomChunk.Edge.Open))
                {
                    //close off to prevent internal walls
                    if (Random.value < 0.2)
                    {
                        chunk.edges[edgeIdx] = RoomChunk.Edge.OpenWall;
                    }
                    else
                    {
                        chunk.edges[edgeIdx] = RoomChunk.Edge.ClosedWall;
                    }
                }
                else
                {
                    //pick at random
                    if (Random.value < 0.8f)
                    {
                        chunk.edges[edgeIdx] = RoomChunk.Edge.Open;
                        placeholderChunk = Instantiate(chunkPrefab, adjChunkPos, Quaternion.identity, room).GetComponent<RoomChunk>();
                    }
                    else
                    {
                        if (Random.value < 0.2)
                        {
                            chunk.edges[edgeIdx] = RoomChunk.Edge.OpenWall;
                        }
                        else
                        {
                            chunk.edges[edgeIdx] = RoomChunk.Edge.ClosedWall;
                        }
                    }
                }
            }
            //close off room
            else
            {
                if (Random.value < 0.2)
                {
                    chunk.edges[edgeIdx] = RoomChunk.Edge.OpenWall;
                }
                else
                {
                    chunk.edges[edgeIdx] = RoomChunk.Edge.ClosedWall;
                }
            }
        }

        //place walls and doors
        if (chunk.edges[edgeIdx] == RoomChunk.Edge.OpenWall)
        {
            if (adjChunk == null || adjChunk.placeholder)
            {
                Instantiate(doorPrefab, chunk.transform.position, Quaternion.Euler(0, 0, 90 * edgeIdx), transform);
            }
            Instantiate(openWallPrefab, chunk.transform.position, Quaternion.Euler(0, 0, 90 * edgeIdx), chunk.transform);
        }
        else if (chunk.edges[edgeIdx] == RoomChunk.Edge.ClosedWall)
        {
            Instantiate(closedWallPrefab, chunk.transform.position, Quaternion.Euler(0, 0, 90 * edgeIdx), chunk.transform);
        }

        return placeholderChunk;
    }

    public void GenerateRoom(Vector3 startPos)
    {
        startPos.z = 0;

        if (generatedChunks.chunks.Find(c => c.transform.position == startPos) != null)
        {
            return;
        }

        List<RoomChunk> chunkQueue = new();

        Transform room = new GameObject("Room").transform;
        room.SetParent(transform);

        RoomChunk chunk = Instantiate(chunkPrefab, startPos, Quaternion.identity, room).GetComponent<RoomChunk>();
        chunkQueue.Add(chunk);
        generatedChunks.chunks.Add(chunk);

        while (chunkQueue.Count > 0)
        {
            RoomChunk workingChunk = chunkQueue[0];

            //generate edges
            for(int i = 0; i < 4; i++)
            {
                RoomChunk placeholderChunk = GenerateEdge(workingChunk, i, room);
                if(placeholderChunk != null)
                {
                    chunkQueue.Add(placeholderChunk);
                    generatedChunks.chunks.Add(placeholderChunk);
                }
            }

            //add material
            if (Random.value < 0.1)
            {
                Instantiate(items[Random.Range(0, items.Length)], workingChunk.transform);
            }

            workingChunk.placeholder = false;

            chunkQueue.RemoveAt(0);

            List<RoomChunk> shuffledQueue = new();
            while (chunkQueue.Count > 0)
            {
                int idx = Random.Range(0, chunkQueue.Count);
                shuffledQueue.Add(chunkQueue[idx]);
                chunkQueue.RemoveAt(idx);
            }
            chunkQueue = shuffledQueue;

            if(room.childCount > maxRoomSize)
            {
                Debug.Log("exceeded room size");
                break;
            }
        }
    }
}
