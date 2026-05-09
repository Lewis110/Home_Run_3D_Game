using UnityEngine;
using System.Collections.Generic;

public class TrackManager : MonoBehaviour
{
    [Header("Tile Settings")]
    public GameObject tilePrefab;
    public int numberOfTiles = 8;
    public float tileLength = 15f;

    [Header("Spawning")]
    public Transform playerTransform;
    public float spawnAheadDistance = 110f;

    [Header("Obstacle & Collectible Spawning")]
    public GameObject[] obstaclePrefabs;
    public GameObject[] collectiblePrefabs;

    private List<GameObject> activeTiles = new List<GameObject>();
    private float nextSpawnZ = 0f;

    void Start()
    {
        // Spawn initial pool of tiles
        for (int i = 0; i < numberOfTiles; i++)
        {
            SpawnTile();
        }
    }

    // void Update()
    // {
    //     // If the player is getting close to the end of spawned tiles, recycle
    //     if (playerTransform.position.z + spawnAheadDistance* > nextSpawnZ)
    //     {
    //         RecycleOldestTile();
    //     }
    // }

    void Update()
    {
        if (playerTransform == null) return;

        // Keep recycling until all passed tiles are moved to front
        bool recycled = true;
        while (recycled)
        {
            recycled = false;
            if (activeTiles.Count > 0)
            {
                GameObject oldestTile = activeTiles[0];
                float tileEndZ = oldestTile.transform.position.z + tileLength / 2 + 3;
                if (playerTransform.position.z > tileEndZ)
                {
                    RecycleOldestTile();
                    recycled = true;
                }
            }
        }
    }
    void SpawnTile()
    {
        GameObject tile = Instantiate(tilePrefab, new Vector3(0, 0, nextSpawnZ), Quaternion.identity);
        tile.transform.parent = this.transform;
        activeTiles.Add(tile);
        PopulateTile(tile); // add this line
        nextSpawnZ += tileLength;
    }

    void RecycleOldestTile()
    {
        // Grab the tile furthest behind the player
        GameObject oldTile = activeTiles[0];
        activeTiles.RemoveAt(0);

        // Move it to the front
        oldTile.transform.position = new Vector3(0, 0, nextSpawnZ);
        nextSpawnZ += tileLength;

        // Clear old obstacles/collectibles and place new ones
        ClearTileChildren(oldTile);
        PopulateTile(oldTile);

        activeTiles.Add(oldTile);
    }

    void ClearTileChildren(GameObject tile)
    {
        // Destroy all spawned obstacles/collectibles on this tile
        foreach (Transform child in tile.transform)
        {
            Destroy(child.gameObject);
        }
    }

    void PopulateTile(GameObject tile)
    {
        float[] lanePositions = new float[] { -4.75f, 0f, 4.75f };
        int numberOfRows = 3;
        float rowSpacing = tileLength / (numberOfRows + 1);

        int obstacleCount = GetObstacleCount();

        for (int row = 0; row < numberOfRows; row++)
        {
            float zPos = tile.transform.position.z
                    - tileLength / 2f
                    + (row + 1) * rowSpacing;

            // Randomly decide how many obstacles in this row (0 to 3)
            int obstaclesInRow = Random.Range(0, obstacleCount + 1);

            // Shuffle lanes so we pick without repetition
            int[] shuffledLanes = ShuffleLanes();

            // Track which obstacle types are used in this row
            List<int> usedObstacleTypes = new List<int>();

            for (int i = 0; i < obstaclesInRow; i++)
            {
                int lane = shuffledLanes[i];
                float xPos = lanePositions[lane];

                // Pick obstacle type not already used in this row
                int obsIndex = GetUniqueObstacleIndex(usedObstacleTypes);
                if (obsIndex == -1) break; // all types used

                usedObstacleTypes.Add(obsIndex);
                
                float yOffset = 0.5f;
                ObstacleOffset settings = obstaclePrefabs[obsIndex]
                    .GetComponent<ObstacleOffset>();
                if (settings != null)
                    yOffset = settings.spawnYOffset;
                GameObject obs = Instantiate(
                    obstaclePrefabs[obsIndex],
                    new Vector3(xPos, yOffset, zPos),
                    Quaternion.identity
                );
                obs.transform.parent = tile.transform;
            }
        }

        // Collectibles — 1/6 chance per row, random power-up type
        for (int row = 0; row < numberOfRows; row++)
        {
            if (collectiblePrefabs.Length == 0) break;

            // 1 in 6 chance
            if (Random.Range(0, 6) != 0) continue;

            float zPos = tile.transform.position.z
                    - tileLength / 2f
                    + (row + 1) * rowSpacing;

            int lane = Random.Range(0, 3);
            float xPos = lanePositions[lane];

            // Pick random collectible type
            int colIndex = Random.Range(0, collectiblePrefabs.Length);

            GameObject col = Instantiate(
                collectiblePrefabs[colIndex],
                new Vector3(xPos, 1f, zPos),
                Quaternion.identity
            );
            col.transform.parent = tile.transform;
        }
    }

    int[] ShuffleLanes()
    {
        int[] lanes = new int[] { 0, 1, 2 };

        // Fisher-Yates shuffle
        for (int i = 2; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = lanes[i];
            lanes[i] = lanes[j];
            lanes[j] = temp;
        }

        return lanes;
    }

    int GetUniqueObstacleIndex(List<int> usedTypes)
    {
        // Build list of unused obstacle type indices
        List<int> available = new List<int>();
        for (int i = 0; i < obstaclePrefabs.Length; i++)
        {
            if (!usedTypes.Contains(i))
                available.Add(i);
        }

        if (available.Count == 0) return -1;
        return available[Random.Range(0, available.Count)];
    }

    

    int GetObstacleCount()
    {
        if (playerTransform == null) return 1;
        float distance = playerTransform.position.z;

        if (distance < 30f)  return 1;  
        if (distance < 150f) return 2;    
        return 3;
    }


}