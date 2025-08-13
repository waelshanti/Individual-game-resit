using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class Level2Generator : MonoBehaviour
{
    [Header("Level Settings")]
    public bool generateOnStart = false;
    public Vector3 startPosition = Vector3.zero;
    public float levelWidth = 50f;
    public float levelHeight = 15f;
    
    [Header("Platform Settings")]
    public GameObject platformPrefab;
    public int numberOfPlatforms = 25;
    public float platformWidth = 3f;
    public float platformHeight = 0.8f;
    public float platformDepth = 2f;
    
    [Header("Platform Distribution")]
    public int horizontalLanes = 3; // Number of platforms side by side
    public float laneSpacing = 4f; // Distance between lanes
    public float minPlatformSpacing = 3f; // Minimum distance between platforms in same lane
    public float maxPlatformSpacing = 8f; // Maximum distance between platforms in same lane
    public float heightVariation = 3f; // How much platforms can vary in height
    
    [Header("Platform Properties")]
    public Material platformMaterial;
    public Color platformColor = Color.gray;
    
    [Header("Platform Types")]
    public bool useVariedPlatforms = true;
    public float smallPlatformChance = 0.3f;
    public float movingPlatformChance = 0.2f;
    public float breakablePlatformChance = 0.3f;
    public float bouncyPlatformChance = 0.25f;
    
    [Header("Coin Settings")]
    public bool spawnCoins = true;
    public int totalCoins = 15;
    public GameObject coinPrefab;
    public float coinHeight = 1f;
    public float coinDistributionRandomness = 0.3f;
    
    [Header("Oxygen Bubble Settings")]
    public bool spawnOxygenBubbles = true;
    public int totalOxygenBubbles = 10;
    public GameObject oxygenBubblePrefab;
    public float oxygenBubbleHeight = 1f;
    public float oxygenBubbleDistributionRandomness = 0.4f;
    
    [Header("Fish Trap Settings")]
    public bool spawnFishTraps = true;
    public int numberOfFishTraps = 3;
    public GameObject fishTrapPrefab;
    public float fishTrapHeight = 1f;
    
    [Header("Dolphin Settings")]
    public bool spawnDolphin = true;
    public GameObject dolphinPrefab;
    public float dolphinHeight = 2f;
    public float dolphinPatrolRadius = 15f;
    
    [Header("Checkpoint Settings")]
    public bool addCheckpoint = true;
    public GameObject checkpointPrefab;
    public float checkpointHeight = 0.5f;
    
    [Header("Door Settings")]
    public bool addDoor = true;
    public GameObject doorPrefab;
    public float doorHeight = 2f;
    public float doorWidth = 2f;
    
    private GameObject[] generatedPlatforms;
    private int coinsSpawned = 0;
    private List<int> coinPlatformIndices = new List<int>();
    private int oxygenBubblesSpawned = 0;
    private List<int> oxygenBubblePlatformIndices = new List<int>();
    private List<GameObject> spawnedFishTraps = new List<GameObject>();
    private GameObject spawnedDolphin;
    private GameObject spawnedCheckpoint;
    private GameObject spawnedDoor;
    
    void Start()
    {
        if (generateOnStart)
        {
            GenerateLevel2();
        }
    }
    
    [ContextMenu("Generate Level 2")]
    public void GenerateLevel2()
    {
        Debug.Log("Starting Level 2 generation");
        ClearExistingLevel();
        coinsSpawned = 0;
        coinPlatformIndices.Clear();
        
        generatedPlatforms = new GameObject[numberOfPlatforms];
        
        // Calculate which platforms should have coins
        CalculateCoinDistribution(numberOfPlatforms);
        
        // Calculate which platforms should have oxygen bubbles
        CalculateOxygenBubbleDistribution(numberOfPlatforms);
        
        // Generate platforms in a 2D grid pattern
        GeneratePlatformGrid();
        
        // Spawn additional elements
        if (spawnCoins)
        {
            SpawnCoinsOnPlatforms();
        }
        
        if (spawnOxygenBubbles)
        {
            SpawnOxygenBubblesOnPlatforms();
        }
        
        if (spawnFishTraps)
        {
            SpawnFishTrapsInLevel();
        }
        
        if (spawnDolphin)
        {
            SpawnDolphin();
        }
        
        if (addCheckpoint)
        {
            SpawnCheckpoint();
        }
        
        if (addDoor)
        {
            CreateDoor();
        }
        
        Debug.Log("Level 2 generation complete");
    }
    
    void GeneratePlatformGrid()
    {
        float currentX = startPosition.x;
        int platformIndex = 0;
        
        while (platformIndex < numberOfPlatforms && currentX < startPosition.x + levelWidth)
        {
            // Determine how many platforms to place at this X position
            int platformsAtThisX = Random.Range(1, horizontalLanes + 1);
            
            for (int lane = 0; lane < platformsAtThisX && platformIndex < numberOfPlatforms; lane++)
            {
                // Calculate lane position
                float laneOffset = (lane - (platformsAtThisX - 1) * 0.5f) * laneSpacing;
                float xPos = currentX;
                float zPos = startPosition.z + laneOffset;
                
                // Calculate height with variation
                float baseHeight = startPosition.y;
                float heightVariation = Random.Range(-this.heightVariation, this.heightVariation);
                float yPos = baseHeight + heightVariation;
                
                Vector3 platformPosition = new Vector3(xPos, yPos, zPos);
                
                // Create platform
                GameObject platform = CreatePlatform(platformPosition, platformIndex);
                generatedPlatforms[platformIndex] = platform;
                
                // Spawn coin on this platform if it's in the distribution list
                if (spawnCoins && coinPlatformIndices.Contains(platformIndex))
                {
                    SpawnCoinOnPlatform(platform, platformIndex);
                }
                
                platformIndex++;
            }
            
            // Move to next X position
            float spacing = Random.Range(minPlatformSpacing, maxPlatformSpacing);
            currentX += spacing;
        }
        
        // Resize array if we didn't use all platforms
        if (platformIndex < numberOfPlatforms)
        {
            System.Array.Resize(ref generatedPlatforms, platformIndex);
        }
    }
    
    private GameObject CreatePlatform(Vector3 position, int index)
    {
        GameObject platform;
        
        // Determine platform type and size
        float sizeRoll = Random.Range(0f, 1f);
        float typeRoll = Random.Range(0f, 1f);
        float currentWidth = platformWidth;
        float currentHeight = platformHeight;
        float currentDepth = platformDepth;
        
        Debug.Log($"Platform {index} - Size Roll: {sizeRoll:F3}, Type Roll: {typeRoll:F3}");
        
        // Apply platform variations
        if (useVariedPlatforms)
        {
            if (sizeRoll < smallPlatformChance)
            {
                currentWidth *= 0.6f;
                currentDepth *= 0.8f;
                Debug.Log($"Platform {index} - Making small platform");
            }
        }
        
        if (platformPrefab != null)
        {
            platform = Instantiate(platformPrefab, position, Quaternion.identity, transform);
        }
        else
        {
            // Create default platform
            platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.transform.SetParent(transform);
            platform.transform.position = position;
            platform.transform.localScale = new Vector3(currentWidth, currentHeight, currentDepth);
            
            // Set platform color
            Renderer renderer = platform.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = platformColor;
            }
        }
        
        // Add platform component
        Platform platformComponent = platform.GetComponent<Platform>();
        if (platformComponent == null)
        {
            platformComponent = platform.AddComponent<Platform>();
        }
        
        // Determine platform type
        if (useVariedPlatforms)
        {
            if (typeRoll < breakablePlatformChance)
            {
                platformComponent.isBreakable = true;
                platformComponent.isMoving = false;
                Debug.Log($"Platform {index} - Making breakable platform");
            }
            else if (typeRoll < breakablePlatformChance + movingPlatformChance)
            {
                platformComponent.isBreakable = false;
                platformComponent.isMoving = true;
                Debug.Log($"Platform {index} - Making moving platform");
            }
            else if (typeRoll < breakablePlatformChance + movingPlatformChance + bouncyPlatformChance)
            {
                platformComponent.isBreakable = false;
                platformComponent.isMoving = false;
                // Add bouncy platform component
                BouncyPlatform bouncyComponent = platform.GetComponent<BouncyPlatform>();
                if (bouncyComponent == null)
                {
                    bouncyComponent = platform.AddComponent<BouncyPlatform>();
                }
                Debug.Log($"Platform {index} - Making bouncy platform");
            }
            else
            {
                platformComponent.isBreakable = false;
                platformComponent.isMoving = false;
                Debug.Log($"Platform {index} - Making normal platform");
            }
        }
        
        platform.name = $"Platform_{index}";
        return platform;
    }
    
    private void SpawnCoinsOnPlatforms()
    {
        // This method is now called only for platforms that should have coins
        foreach (int platformIndex in coinPlatformIndices)
        {
            if (platformIndex < generatedPlatforms.Length && generatedPlatforms[platformIndex] != null)
            {
                SpawnCoinOnPlatform(generatedPlatforms[platformIndex], platformIndex);
            }
        }
    }
    
    private void SpawnCoinOnPlatform(GameObject platform, int platformIndex)
    {
        Vector3 coinPosition = platform.transform.position + Vector3.up * coinHeight;
        GameObject coin;
        
        if (coinPrefab != null)
        {
            coin = Instantiate(coinPrefab, coinPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default coin
            coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.transform.SetParent(transform);
            coin.transform.position = coinPosition;
            coin.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
            
            // Make it look like a coin
            Renderer coinRenderer = coin.GetComponent<Renderer>();
            if (coinRenderer != null)
            {
                coinRenderer.material.color = Color.yellow;
            }
            
            // Add trigger collider for collection
            DestroyImmediate(coin.GetComponent<Collider>());
            SphereCollider triggerCollider = coin.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 0.5f;
        }
        
        // Add coin component
        Coin coinComponent = coin.GetComponent<Coin>();
        if (coinComponent == null)
        {
            coinComponent = coin.AddComponent<Coin>();
        }
        
        coin.name = $"Coin_{platformIndex}";
        coinsSpawned++;
        Debug.Log($"Spawned coin {coinsSpawned}/{totalCoins} on {platform.name}");
    }
    
    private void SpawnOxygenBubblesOnPlatforms()
    {
        // This method is called only for platforms that should have oxygen bubbles
        foreach (int platformIndex in oxygenBubblePlatformIndices)
        {
            if (platformIndex < generatedPlatforms.Length && generatedPlatforms[platformIndex] != null)
            {
                SpawnOxygenBubbleOnPlatform(generatedPlatforms[platformIndex], platformIndex);
            }
        }
    }
    
    private void SpawnOxygenBubbleOnPlatform(GameObject platform, int platformIndex)
    {
        Vector3 bubblePosition = platform.transform.position + Vector3.up * oxygenBubbleHeight;
        GameObject oxygenBubble;
        
        if (oxygenBubblePrefab != null)
        {
            oxygenBubble = Instantiate(oxygenBubblePrefab, bubblePosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default oxygen bubble
            oxygenBubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            oxygenBubble.transform.SetParent(transform);
            oxygenBubble.transform.position = bubblePosition;
            oxygenBubble.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            
            // Make it look like an oxygen bubble
            Renderer bubbleRenderer = oxygenBubble.GetComponent<Renderer>();
            if (bubbleRenderer != null)
            {
                bubbleRenderer.material.color = new Color(0.2f, 0.6f, 1f, 0.8f); // Blue with transparency
            }
            
            // Add trigger collider for collection
            DestroyImmediate(oxygenBubble.GetComponent<Collider>());
            SphereCollider triggerCollider = oxygenBubble.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 0.5f;
        }
        
        // Add oxygen bubble component
        OxygenBubble bubbleComponent = oxygenBubble.GetComponent<OxygenBubble>();
        if (bubbleComponent == null)
        {
            bubbleComponent = oxygenBubble.AddComponent<OxygenBubble>();
        }
        
        oxygenBubble.name = $"OxygenBubble_{platformIndex}";
        oxygenBubblesSpawned++;
        Debug.Log($"Spawned oxygen bubble {oxygenBubblesSpawned}/{totalOxygenBubbles} on {platform.name}");
    }
    
    private void SpawnFishTrapsInLevel()
    {
        // Clear existing fish traps
        foreach (GameObject fishTrap in spawnedFishTraps)
        {
            if (fishTrap != null)
            {
                DestroyImmediate(fishTrap);
            }
        }
        spawnedFishTraps.Clear();
        
        // Spawn fish traps at random positions in the level
        for (int i = 0; i < numberOfFishTraps; i++)
        {
            SpawnFishTrapAtRandomPosition();
        }
        
        Debug.Log($"Level2Generator: Spawned {spawnedFishTraps.Count} fish traps");
    }
    
    private void SpawnFishTrapAtRandomPosition()
    {
        // Find a random position within the level bounds
        float xPos = Random.Range(startPosition.x + 5f, startPosition.x + levelWidth - 5f);
        float yPos = Random.Range(startPosition.y - heightVariation, startPosition.y + heightVariation);
        float zPos = Random.Range(startPosition.z - (horizontalLanes * laneSpacing * 0.5f), 
                                 startPosition.z + (horizontalLanes * laneSpacing * 0.5f));
        
        Vector3 fishTrapPosition = new Vector3(xPos, yPos + fishTrapHeight, zPos);
        
        GameObject fishTrap;
        
        if (fishTrapPrefab != null)
        {
            fishTrap = Instantiate(fishTrapPrefab, fishTrapPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default fish trap
            fishTrap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fishTrap.transform.SetParent(transform);
            fishTrap.transform.position = fishTrapPosition;
            fishTrap.transform.localScale = new Vector3(1f, 0.5f, 2f);
            
            // Make it look like a spiky fish
            Renderer fishRenderer = fishTrap.GetComponent<Renderer>();
            if (fishRenderer != null)
            {
                fishRenderer.material.color = new Color(0.8f, 0.2f, 0.2f);
            }
            
            // Add trigger collider
            DestroyImmediate(fishTrap.GetComponent<Collider>());
            BoxCollider triggerCollider = fishTrap.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = new Vector3(1f, 1f, 1f);
        }
        
        // Add fish trap component
        FishTrap fishTrapComponent = fishTrap.GetComponent<FishTrap>();
        if (fishTrapComponent == null)
        {
            fishTrapComponent = fishTrap.AddComponent<FishTrap>();
        }
        
        fishTrap.name = $"FishTrap_{spawnedFishTraps.Count}";
        spawnedFishTraps.Add(fishTrap);
        
        Debug.Log($"Level2Generator: Spawned fish trap at position {fishTrapPosition}");
    }
    
    private void SpawnDolphin()
    {
        // Clear existing dolphin
        if (spawnedDolphin != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedDolphin);
            }
            else
            {
                DestroyImmediate(spawnedDolphin);
            }
        }
        
        // Calculate dolphin position (center of the level)
        Vector3 dolphinPosition = new Vector3(
            startPosition.x + levelWidth * 0.5f,
            startPosition.y + dolphinHeight,
            startPosition.z
        );
        
        GameObject dolphin;
        
        if (dolphinPrefab != null)
        {
            dolphin = Instantiate(dolphinPrefab, dolphinPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default dolphin
            dolphin = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dolphin.transform.SetParent(transform);
            dolphin.transform.position = dolphinPosition;
            dolphin.transform.localScale = new Vector3(1.5f, 0.8f, 3f);
            
            // Make it look like a dolphin
            Renderer dolphinRenderer = dolphin.GetComponent<Renderer>();
            if (dolphinRenderer != null)
            {
                dolphinRenderer.material.color = new Color(0.7f, 0.8f, 0.9f); // Light blue-grey
            }
        }
        
        // Add dolphin component (peaceful, no attacks)
        Dolphin dolphinComponent = dolphin.GetComponent<Dolphin>();
        if (dolphinComponent == null)
        {
            dolphinComponent = dolphin.AddComponent<Dolphin>();
        }
        
        // Configure dolphin settings
        dolphinComponent.patrolRadius = dolphinPatrolRadius;
        
        dolphin.name = "Dolphin";
        spawnedDolphin = dolphin;
        
        Debug.Log($"Level2Generator: Spawned dolphin at position {dolphinPosition}");
    }
    
    private void SpawnCheckpoint()
    {
        // Clear existing checkpoint
        if (spawnedCheckpoint != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedCheckpoint);
            }
            else
            {
                DestroyImmediate(spawnedCheckpoint);
            }
        }
        
        // Find a platform near the middle of the level for checkpoint
        if (generatedPlatforms == null || generatedPlatforms.Length == 0)
        {
            Debug.LogWarning("Level2Generator: No platforms available for checkpoint");
            return;
        }
        
        // Use a platform near the middle of the level
        int checkpointPlatformIndex = generatedPlatforms.Length / 2;
        Vector3 platformPosition = generatedPlatforms[checkpointPlatformIndex].transform.position;
        Vector3 checkpointPosition = new Vector3(platformPosition.x, platformPosition.y + checkpointHeight, platformPosition.z);
        
        GameObject checkpoint;
        
        if (checkpointPrefab != null)
        {
            checkpoint = Instantiate(checkpointPrefab, checkpointPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default checkpoint
            checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cube);
            checkpoint.transform.SetParent(transform);
            checkpoint.transform.position = checkpointPosition;
            checkpoint.transform.localScale = new Vector3(2f, 0.2f, 2f);
            
            // Make it look like a checkpoint
            Renderer checkpointRenderer = checkpoint.GetComponent<Renderer>();
            if (checkpointRenderer != null)
            {
                checkpointRenderer.material.color = Color.gray;
            }
            
            // Add trigger collider
            DestroyImmediate(checkpoint.GetComponent<Collider>());
            BoxCollider triggerCollider = checkpoint.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = new Vector3(2f, 0.5f, 2f);
        }
        
        // Add checkpoint component
        Checkpoint checkpointComponent = checkpoint.GetComponent<Checkpoint>();
        if (checkpointComponent == null)
        {
            checkpointComponent = checkpoint.AddComponent<Checkpoint>();
        }
        
        // Configure checkpoint settings
        checkpointComponent.checkpointName = "Level 2 Checkpoint";
        checkpointComponent.activationMessage = "Checkpoint Activated!";
        
        // Set the respawn position to be on the platform
        Vector3 respawnPosition = new Vector3(platformPosition.x, platformPosition.y + 1f, platformPosition.z);
        checkpointComponent.SetRespawnPosition(respawnPosition);
        
        checkpoint.name = "Checkpoint";
        spawnedCheckpoint = checkpoint;
        
        Debug.Log($"Level2Generator: Spawned checkpoint at position {checkpointPosition}");
    }
    
    private void CreateDoor()
    {
        if (generatedPlatforms == null || generatedPlatforms.Length == 0) return;
        
        // Position the door at the end of the level
        Vector3 doorPosition = new Vector3(startPosition.x + levelWidth + 2f, startPosition.y + doorHeight * 0.5f, startPosition.z);
        
        // Create platform underneath the door
        Vector3 platformPosition = new Vector3(doorPosition.x, startPosition.y, doorPosition.z);
        GameObject doorPlatform = CreatePlatform(platformPosition, -1); // Use -1 to indicate it's a door platform
        doorPlatform.name = "DoorPlatform";
        
        // Make the platform slightly larger and more stable
        doorPlatform.transform.localScale = new Vector3(4f, platformHeight, 4f);
        
        // Set platform color to be distinct
        Renderer platformRenderer = doorPlatform.GetComponent<Renderer>();
        if (platformRenderer != null)
        {
            platformRenderer.material.color = new Color(0.4f, 0.4f, 0.4f, 1f); // Darker gray
        }
        
        // Ensure it's not breakable or moving
        Platform platformComponent = doorPlatform.GetComponent<Platform>();
        if (platformComponent != null)
        {
            platformComponent.isBreakable = false;
            platformComponent.isMoving = false;
            platformComponent.isBouncy = false;
        }
        
        GameObject door;
        
        if (doorPrefab != null)
        {
            door = Instantiate(doorPrefab, doorPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default door
            door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.transform.SetParent(transform);
            door.transform.position = doorPosition;
            door.transform.localScale = new Vector3(doorWidth, doorHeight, 0.2f);
            
            // Make door visually distinct
            Renderer doorRenderer = door.GetComponent<Renderer>();
            if (doorRenderer != null)
            {
                doorRenderer.material.color = new Color(0.8f, 0.6f, 0.2f);
            }
        }
        
        // Add door component
        LevelDoor doorComponent = door.GetComponent<LevelDoor>();
        if (doorComponent == null)
        {
            doorComponent = door.AddComponent<LevelDoor>();
        }
        
        door.name = "Level2Door";
        spawnedDoor = door;
        
        Debug.Log($"Level2Generator: Created door at position {doorPosition} with platform underneath");
    }
    
    private void CalculateCoinDistribution(int totalPlatforms)
    {
        coinPlatformIndices.Clear();
        
        if (!spawnCoins || totalCoins <= 0 || totalPlatforms <= 0)
        {
            return;
        }
        
        // Calculate ideal spacing between coins
        float idealSpacing = (float)totalPlatforms / totalCoins;
        
        Debug.Log($"Calculating coin distribution: {totalCoins} coins on {totalPlatforms} platforms, ideal spacing: {idealSpacing:F2}");
        
        for (int i = 0; i < totalCoins; i++)
        {
            // Calculate ideal position for this coin
            float idealPosition = i * idealSpacing;
            
            // Add randomness to the placement
            float randomOffset = (Random.Range(-1f, 1f) * coinDistributionRandomness * idealSpacing);
            float finalPosition = idealPosition + randomOffset;
            
            // Clamp to valid platform range
            int platformIndex = Mathf.Clamp(Mathf.RoundToInt(finalPosition), 0, totalPlatforms - 1);
            
            // Ensure we don't have duplicate platform indices
            while (coinPlatformIndices.Contains(platformIndex))
            {
                platformIndex = (platformIndex + 1) % totalPlatforms;
            }
            
            coinPlatformIndices.Add(platformIndex);
            Debug.Log($"Coin {i + 1} will spawn on platform {platformIndex} (ideal: {idealPosition:F1}, final: {finalPosition:F1})");
        }
        
        Debug.Log($"Coin distribution calculated: {coinPlatformIndices.Count} coins on platforms: [{string.Join(", ", coinPlatformIndices)}]");
    }
    
    private void CalculateOxygenBubbleDistribution(int totalPlatforms)
    {
        oxygenBubblePlatformIndices.Clear();
        
        if (!spawnOxygenBubbles || totalOxygenBubbles <= 0 || totalPlatforms <= 0)
        {
            return;
        }
        
        // Calculate ideal spacing between oxygen bubbles
        float idealSpacing = (float)totalPlatforms / totalOxygenBubbles;
        
        Debug.Log($"Calculating oxygen bubble distribution: {totalOxygenBubbles} bubbles on {totalPlatforms} platforms, ideal spacing: {idealSpacing:F2}");
        
        for (int i = 0; i < totalOxygenBubbles; i++)
        {
            // Calculate ideal position for this bubble
            float idealPosition = i * idealSpacing;
            
            // Add randomness to the placement
            float randomOffset = (Random.Range(-1f, 1f) * oxygenBubbleDistributionRandomness * idealSpacing);
            float finalPosition = idealPosition + randomOffset;
            
            // Clamp to valid platform range
            int platformIndex = Mathf.Clamp(Mathf.RoundToInt(finalPosition), 0, totalPlatforms - 1);
            
            // Ensure we don't have duplicate platform indices and avoid platforms with coins
            while (oxygenBubblePlatformIndices.Contains(platformIndex) || coinPlatformIndices.Contains(platformIndex))
            {
                platformIndex = (platformIndex + 1) % totalPlatforms;
            }
            
            oxygenBubblePlatformIndices.Add(platformIndex);
            Debug.Log($"OxygenBubble {i + 1} will spawn on platform {platformIndex} (ideal: {idealPosition:F1}, final: {finalPosition:F1})");
        }
        
        Debug.Log($"Oxygen bubble distribution calculated: {oxygenBubblePlatformIndices.Count} bubbles on platforms: [{string.Join(", ", oxygenBubblePlatformIndices)}]");
    }
    
    [ContextMenu("Clear Level")]
    public void ClearExistingLevel()
    {
        if (generatedPlatforms != null)
        {
            foreach (GameObject platform in generatedPlatforms)
            {
                if (platform != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(platform);
                    }
                    else
                    {
                        DestroyImmediate(platform);
                    }
                }
            }
        }
        
        // Clear fish traps
        foreach (GameObject fishTrap in spawnedFishTraps)
        {
            if (fishTrap != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(fishTrap);
                }
                else
                {
                    DestroyImmediate(fishTrap);
                }
            }
        }
        spawnedFishTraps.Clear();
        
        // Clear dolphin
        if (spawnedDolphin != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedDolphin);
            }
            else
            {
                DestroyImmediate(spawnedDolphin);
            }
            spawnedDolphin = null;
        }
        
        // Clear checkpoint
        if (spawnedCheckpoint != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedCheckpoint);
            }
            else
            {
                DestroyImmediate(spawnedCheckpoint);
            }
            spawnedCheckpoint = null;
        }
        
        // Clear door
        if (spawnedDoor != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedDoor);
            }
            else
            {
                DestroyImmediate(spawnedDoor);
            }
            spawnedDoor = null;
        }
        
        // Also clear any child objects
        while (transform.childCount > 0)
        {
            if (Application.isPlaying)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            else
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw level bounds
        Gizmos.color = Color.yellow;
        Vector3 levelCenter = startPosition + new Vector3(levelWidth * 0.5f, levelHeight * 0.5f, 0);
        Vector3 levelSize = new Vector3(levelWidth, levelHeight, horizontalLanes * laneSpacing);
        Gizmos.DrawWireCube(levelCenter, levelSize);
        
        // Draw lane separators
        Gizmos.color = Color.blue;
        for (int i = 0; i <= horizontalLanes; i++)
        {
            float zPos = startPosition.z + (i - horizontalLanes * 0.5f) * laneSpacing;
            Vector3 lineStart = new Vector3(startPosition.x, startPosition.y, zPos);
            Vector3 lineEnd = new Vector3(startPosition.x + levelWidth, startPosition.y, zPos);
            Gizmos.DrawLine(lineStart, lineEnd);
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(Level2Generator))]
public class Level2GeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        Level2Generator generator = (Level2Generator)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Generation Controls", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Generate Level 2", GUILayout.Height(30)))
        {
            generator.GenerateLevel2();
        }
        
        if (GUILayout.Button("Clear Level", GUILayout.Height(30)))
        {
            generator.ClearExistingLevel();
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Click 'Generate Level 2' to create the level with platforms, coins, fish traps, shark, and checkpoint.", MessageType.Info);
    }
}
#endif
