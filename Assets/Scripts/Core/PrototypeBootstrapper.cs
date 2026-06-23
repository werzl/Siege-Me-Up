using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class PrototypeBootstrapper : MonoBehaviour
{
    private readonly Vector3[] enemyPath =
    {
        new(-9f, 0.25f, -3f),
        new(-5f, 0.25f, -3f),
        new(-3f, 0.25f, 1.5f),
        new(1.5f, 0.25f, 1.5f),
        new(4f, 0.25f, -2f),
        new(9f, 0.25f, -2f)
    };

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = CreateGameManager();
        CreateCamera();
        CreateLighting();
        CreateGround();
        CreatePathMarkers();
        CreateKeep();
        CreateBuildSpots();
        CreateSpawner();
    }

    private GameManager CreateGameManager()
    {
        GameObject managerObject = new("Game Manager");
        GameManager manager = managerObject.AddComponent<GameManager>();
        manager.StartingGold = 150;
        manager.StartingKeepHealth = 20;
        manager.TowerCost = 50;
        manager.MaxWaves = 3;
        return manager;
    }

    private void CreateCamera()
    {
        GameObject cameraObject = new("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0f, 13f, -12f);
        camera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
        camera.orthographic = true;
        camera.orthographicSize = 8f;
        camera.clearFlags = CameraClearFlags.Skybox;
    }

    private void CreateLighting()
    {
        GameObject lightObject = new("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Prototype Ground";
        ground.transform.position = new Vector3(0f, -0.1f, 0f);
        ground.transform.localScale = new Vector3(22f, 0.2f, 12f);
        SetColor(ground, new Color(0.23f, 0.42f, 0.25f));
    }

    private void CreatePathMarkers()
    {
        for (int i = 0; i < enemyPath.Length - 1; i++)
        {
            Vector3 start = enemyPath[i];
            Vector3 end = enemyPath[i + 1];
            Vector3 midpoint = (start + end) * 0.5f;
            float length = Vector3.Distance(start, end);

            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segment.name = $"Enemy Path {i + 1}";
            segment.transform.position = new Vector3(midpoint.x, 0.02f, midpoint.z);
            segment.transform.localScale = new Vector3(1.4f, 0.08f, length);
            segment.transform.rotation = Quaternion.LookRotation(end - start);
            SetColor(segment, new Color(0.48f, 0.38f, 0.27f));
        }
    }

    private void CreateKeep()
    {
        GameObject keep = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        keep.name = "Keep";
        keep.transform.position = enemyPath[^1] + new Vector3(1.2f, 0.75f, 0f);
        keep.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        SetColor(keep, new Color(0.62f, 0.62f, 0.68f));
    }

    private void CreateBuildSpots()
    {
        Vector3[] spots =
        {
            new(-6.5f, 0.18f, -1f),
            new(-2f, 0.18f, -2f),
            new(0f, 0.18f, 3.2f),
            new(3.4f, 0.18f, 0.3f),
            new(6.2f, 0.18f, -4f)
        };

        foreach (Vector3 spotPosition in spots)
        {
            GameObject spot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spot.name = "Build Spot";
            spot.transform.position = spotPosition;
            spot.transform.localScale = new Vector3(1.2f, 0.16f, 1.2f);
            SetColor(spot, new Color(0.2f, 0.45f, 0.55f));

            BuildSpot buildSpot = spot.AddComponent<BuildSpot>();
            buildSpot.GameManager = gameManager;
        }
    }

    private void CreateSpawner()
    {
        GameObject spawnerObject = new("Enemy Spawner");
        EnemySpawner spawner = spawnerObject.AddComponent<EnemySpawner>();
        spawner.GameManager = gameManager;
        spawner.Path = enemyPath;
        spawner.EnemiesPerWave = new[] { 5, 8, 12 };
        spawner.SpawnInterval = 0.8f;
        gameManager.RegisterSpawner(spawner);
    }

    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = color;
    }
}

