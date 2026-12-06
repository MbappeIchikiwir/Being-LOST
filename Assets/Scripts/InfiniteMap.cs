using UnityEngine;

public class InfiniteMap : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject chunkPrefab;

    [Header("Map Settings")]
    [SerializeField] private float chunkSize = 20f;

    private Transform[,] chunks = new Transform[3,3];

    void Start()
    {
        if (chunkPrefab == null || chunkSize <= 0f) return;

        for( int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3 spawnPos = new Vector3(x * chunkSize, y * chunkSize, 0f);
                GameObject newChunk = Instantiate(chunkPrefab, spawnPos, Quaternion.identity, transform);
                newChunk.name = $"Chunk_{x}_{y}";
                chunks[x + 1, y + 1] = newChunk.transform;
            }
        }
    }

    void Update()
    {
        if (player == null || chunkSize <= 0f) return;

        float threshold = chunkSize * 1.5f;
        float totalGridSize = chunkSize * 3f;

        foreach (Transform chunk in chunks)
        {
            Vector3 chunkPos = chunk.position;
            float diffX = player.position.x - chunkPos.x;
            float diffY = player.position.y - chunkPos.y;
            bool moved = false;

            while (diffX > threshold)
            {
                 chunkPos.x += totalGridSize;
                diffX = player.position.x - chunkPos.x;
                moved = true;
            }
            while (diffX < -threshold)
            {
                chunkPos.x -= totalGridSize;
                diffX = player.position.x - chunkPos.x;
                moved = true;
            }

            while (diffY > threshold)
            {
                chunkPos.y += totalGridSize;
                diffY = player.position.y - chunkPos.y;
                moved = true;
            }
            while (diffY < -threshold)
            {
                chunkPos.y -= totalGridSize;
                diffY = player.position.y - chunkPos.y;
                moved = true;
            }

            if (moved)
            {
                chunk.position = chunkPos;
            }
        }
    }
}
