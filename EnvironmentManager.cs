using UnityEngine;
using System.Collections.Generic;

public class EnvironmentManager : MonoBehaviour
{
    public static EnvironmentManager Instance;

    [Header("Environment Prefabs")]
    public GameObject[] leftSidePrefabs;
    public GameObject[] rightSidePrefabs;

    [Header("Tile Materials")]
    public Material[] tileMaterials;

    [Header("Skyboxes")]
    public Material[] skyboxMaterials;

    [Header("Fog Settings")]
    public Color[] fogColours;
    public float[] fogDensities;

    [Header("Lighting")]
    public Light directionalLight;
    public Color[] lightColours;
    public float[] lightIntensities;

    [Header("Transition Settings")]
    public float transitionDuration = 3f;

    [Header("Side Spawn Settings")]
    public float sideSpawnInterval = 5f;
    public float sideObjectDistance = 10f;
    public float spawnLookAhead = 60f;

    [Header("References")]
    public TrackManager trackManager;

    // Current environment state
    private int currentEnvironment = 0;
    private float nextSideSpawnZ = 0f;
    private Transform playerTransform;

    // Transition state
    private bool isTransitioning = false;
    private float transitionStartTime = 0f;
    private int targetEnvironment = 0;

    // Transition start values
    private Color startFogColour;
    private float startFogDensity;
    private Color startLightColour;
    private float startLightIntensity;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            playerTransform = player.transform;

        // Apply starting environment instantly
        ApplyEnvironmentInstant(0);
    }

    void Update()
    {
        if (playerTransform == null) return;
        HandleSideSpawning();

        // Handle smooth transition
        if (isTransitioning)
            HandleTransition();
    }

    // -----------------------------------------------
    // Called by XPManager on level up
    // -----------------------------------------------
    public void OnLevelChanged(int newLevel)
    {
        int envIndex = Mathf.Clamp(newLevel - 1, 0, tileMaterials.Length - 1);

        if (envIndex != currentEnvironment)
        {
            StartTransition(envIndex);
        }
    }

    // -----------------------------------------------
    // Instant apply — used on game start
    // -----------------------------------------------
    void ApplyEnvironmentInstant(int index)
    {
        currentEnvironment = index;
        ApplyTileMaterial(index);
        ApplySkybox(index);

        if (index < fogColours.Length)
        {
            RenderSettings.fogColor = fogColours[index];
            RenderSettings.fogDensity = fogDensities[index];
            RenderSettings.fog = true;
        }

        if (directionalLight != null && index < lightColours.Length)
        {
            directionalLight.color = lightColours[index];
            directionalLight.intensity = lightIntensities[index];
        }

        // Make sure this line exists
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayMusicForEnvironment(index);
    }

    // -----------------------------------------------
    // Smooth transition between environments
    // -----------------------------------------------
    void StartTransition(int newEnvIndex)
    {
        startFogColour = RenderSettings.fogColor;
        startFogDensity = RenderSettings.fogDensity;
        startLightColour = directionalLight != null
            ? directionalLight.color : Color.white;
        startLightIntensity = directionalLight != null
            ? directionalLight.intensity : 1f;

        targetEnvironment = newEnvIndex;
        isTransitioning = true;
        transitionStartTime = Time.time;

        ApplyTileMaterial(newEnvIndex);
        ApplySkybox(newEnvIndex);

        // Make sure this line exists
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayMusicForEnvironment(newEnvIndex);
    }

    void HandleTransition()
    {
        float elapsed = Time.time - transitionStartTime;
        float progress = Mathf.Clamp01(elapsed / transitionDuration);

        // Smoothly lerp fog colour
        if (targetEnvironment < fogColours.Length)
        {
            RenderSettings.fogColor = Color.Lerp(
                startFogColour,
                fogColours[targetEnvironment],
                progress
            );

            RenderSettings.fogDensity = Mathf.Lerp(
                startFogDensity,
                fogDensities[targetEnvironment],
                progress
            );
        }

        // Smoothly lerp light colour and intensity
        if (directionalLight != null && targetEnvironment < lightColours.Length)
        {
            directionalLight.color = Color.Lerp(
                startLightColour,
                lightColours[targetEnvironment],
                progress
            );

            directionalLight.intensity = Mathf.Lerp(
                startLightIntensity,
                lightIntensities[targetEnvironment],
                progress
            );
        }

        // Transition complete
        if (progress >= 1f)
        {
            isTransitioning = false;
            currentEnvironment = targetEnvironment;
            Debug.Log("Transition complete: environment " + currentEnvironment);
        }
    }

    // -----------------------------------------------
    // Helpers
    // -----------------------------------------------
    void ApplyTileMaterial(int index)
    {
        if (trackManager == null || index >= tileMaterials.Length) return;

        foreach (Transform tile in trackManager.transform)
        {
            Renderer r = tile.GetComponent<Renderer>();
            if (r != null)
                r.material = tileMaterials[index];
        }
    }

    void ApplySkybox(int index)
    {
        if (index >= skyboxMaterials.Length || skyboxMaterials[index] == null) return;
        RenderSettings.skybox = skyboxMaterials[index];
        DynamicGI.UpdateEnvironment();
    }

    // -----------------------------------------------
    // Side Spawning
    // -----------------------------------------------
    void HandleSideSpawning()
    {
        while (playerTransform.position.z + spawnLookAhead > nextSideSpawnZ)
        {
            SpawnSideObjects(nextSideSpawnZ);
            nextSideSpawnZ += sideSpawnInterval;
        }
    }

    void SpawnSideObjects(float zPos)
    {
        if (leftSidePrefabs.Length == 0 || rightSidePrefabs.Length == 0) return;

        GameObject leftPrefab = GetWeightedPrefab(true);
        GameObject rightPrefab = GetWeightedPrefab(false);

        Vector3 leftPos = new Vector3(-sideObjectDistance, 0, zPos);
        GameObject left = Instantiate(leftPrefab, leftPos, Quaternion.identity);
        left.transform.parent = this.transform;
        RemoveColliders(left);

        Vector3 rightPos = new Vector3(sideObjectDistance, 0, zPos);
        GameObject right = Instantiate(rightPrefab, rightPos, Quaternion.identity);
        right.transform.parent = this.transform;
        RemoveColliders(right);

        CleanUpOldSideObjects();
    }

    GameObject GetWeightedPrefab(bool isLeft)
    {
        // Prefab array order: [0]=Tree, [1]=Building, [2]=House
        GameObject[] prefabs = isLeft ? leftSidePrefabs : rightSidePrefabs;

        // Weights per environment [tree, building, house]
        int[,] weights = new int[,]
        {
            { 10, 0, 0 },   // Level 1: forest only
            { 6,  2, 2 },   // Level 2: mostly trees
            { 3,  4, 3 },   // Level 3: mixed
            { 1,  2, 7 }    // Level 4: mostly houses
        };

        int envIndex = Mathf.Clamp(currentEnvironment, 0, 3);

        List<GameObject> weightedList = new List<GameObject>();
        for (int i = 0; i < Mathf.Min(prefabs.Length, 3); i++)
        {
            int w = weights[envIndex, i];
            for (int j = 0; j < w; j++)
                weightedList.Add(prefabs[i]);
        }

        if (weightedList.Count == 0) return prefabs[0];
        return weightedList[Random.Range(0, weightedList.Count)];
    }

    void RemoveColliders(GameObject obj)
    {
        foreach (Collider col in obj.GetComponents<Collider>())
            Destroy(col);
        foreach (Collider col in obj.GetComponentsInChildren<Collider>())
            Destroy(col);
    }

    void CleanUpOldSideObjects()
    {
        foreach (Transform child in transform)
        {
            if (child.position.z < playerTransform.position.z - 30f)
                Destroy(child.gameObject);
        }
    }
}