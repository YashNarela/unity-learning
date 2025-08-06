// RoadPiece.cs
using UnityEngine;

public class RoadPiece : MonoBehaviour
{
    public Transform EndPoint;
}



// RoadPoolManager.cs
using UnityEngine;
using System.Collections.Generic;

public class RoadPoolManager : MonoBehaviour
{
    public static RoadPoolManager Instance;
    public RoadPiece straightRoadPrefab;
    public int poolSize = 10;

    private Queue<RoadPiece> pool = new Queue<RoadPiece>();

    void Awake()
    {
        Instance = this;
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(straightRoadPrefab, Vector3.zero, Quaternion.identity, transform);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public RoadPiece GetRoadPiece()
    {
        if (pool.Count == 0)
        {
            var obj = Instantiate(straightRoadPrefab, Vector3.zero, Quaternion.identity, transform);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
        var piece = pool.Dequeue();
        piece.gameObject.SetActive(true);
        return piece;
    }

    public void ReturnRoadPiece(RoadPiece piece)
    {
        piece.gameObject.SetActive(false);
        pool.Enqueue(piece);
    }
}


//  EndlessRoadSpawner.cs

using UnityEngine;
using System.Collections.Generic;

public class EndlessRoadSpawner : MonoBehaviour
{
    public Transform player;
    public float spawnDistance = 40f;
    public int initialPieces = 7;

    private List<RoadPiece> activePieces = new List<RoadPiece>();
    private Transform lastEndPoint;

    void Start()
    {
        // Spawn the first piece at the origin
        RoadPiece firstPiece = RoadPoolManager.Instance.GetRoadPiece();
        firstPiece.transform.position = Vector3.zero;
        firstPiece.transform.rotation = Quaternion.identity;
        activePieces.Add(firstPiece);
        lastEndPoint = firstPiece.EndPoint;

        // Spawn the rest in a line
        for (int i = 1; i < initialPieces; i++)
            SpawnNextPiece();
    }

    void Update()
    {
        // If player is near the end, spawn the next piece
        if (Vector3.Distance(player.position, lastEndPoint.position) < spawnDistance)
            SpawnNextPiece();

        // Recycle pieces far behind the player
        if (activePieces.Count > initialPieces)
        {
            var first = activePieces[0];
            if (player.position.z - first.transform.position.z > 40f)
            {
                RoadPoolManager.Instance.ReturnRoadPiece(first);
                activePieces.RemoveAt(0);
            }
        }
    }

    void SpawnNextPiece()
    {
        RoadPiece nextPiece = RoadPoolManager.Instance.GetRoadPiece();

        // Align the next piece's position so its start aligns with lastEndPoint
        Vector3 offset = lastEndPoint.position - nextPiece.transform.position;
        nextPiece.transform.position += offset;
        nextPiece.transform.rotation = Quaternion.identity;

        activePieces.Add(nextPiece);
        lastEndPoint = nextPiece.EndPoint;
    }
}