using UnityEngine;

public class WallFollower : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;

    [Header("Settings")]
    public float wallX = 14f;        // how far left/right of centre
    public float wallY = 5f;         // height centre of wall
    public float wallLength = 200f;  // how long the wall is
    public float wallHeight = 12f;   // how tall the wall is
    public float wallThickness = 1f;

    [Header("Materials")]
    public Material wallMaterial;

    private GameObject leftWall;
    private GameObject rightWall;

    void Start()
    {
        CreateWalls();
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Wall follows player on Z so it always appears behind side objects
        float targetZ = playerTransform.position.z + wallLength / 4;

        leftWall.transform.position = new Vector3(
            -wallX,
            wallY,
            targetZ
        );

        rightWall.transform.position = new Vector3(
            wallX,
            wallY,
            targetZ
        );
    }

    void CreateWalls()
    {
        // Left wall
        leftWall = CreateWall("LeftBackgroundWall");
        leftWall.transform.position = new Vector3(-wallX, wallY, 0);

        // Right wall
        rightWall = CreateWall("RightBackgroundWall");
        rightWall.transform.position = new Vector3(wallX, wallY, 0);
    }

    GameObject CreateWall(string wallName)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = wallName;

        // Scale to be a long flat vertical wall
        wall.transform.localScale = new Vector3(
            wallThickness,
            wallHeight,
            wallLength
        );

        // Apply material
        if (wallMaterial != null)
        {
            Renderer r = wall.GetComponent<Renderer>();
            r.material = wallMaterial;
        }

        // Remove collider so player cant interact
        Destroy(wall.GetComponent<Collider>());

        return wall;
    }
}