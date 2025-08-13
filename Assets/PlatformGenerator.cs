using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class PlatformGenerator : MonoBehaviour
{
    [Header("Platform Settings")]
    public GameObject platformPrefab;
    public int numberOfPlatforms = 15;
    public float platformWidth = 3f;
    public float platformHeight = 0.8f;
    public float platformDepth = 2f;
    
    [Header("Spacing Settings")]
    public float horizontalSpacing = 4f;
    public float verticalSpacing = 3f;
    public float horizontalVariation = 2f;
    public float minJumpDistance = 2.5f;
    public float maxJumpDistance = 5f;
    
    [Header("Spacing Randomization")]
    public bool useRandomSpacing = true;
    public float spacingRandomization = 0.5f; // Multiplier for random spacing variation
    public float minSpacingMultiplier = 0.7f; // Minimum spacing multiplier
    public float maxSpacingMultiplier = 1.3f; // Maximum spacing multiplier
    
    [Header("Spiral Settings")]
    public bool useSpiralPattern = true;
    public float spiralRadius = 8f;
    public float spiralTightness = 0.3f;
    public float spiralHeight = 2f;
    
    [Header("Horizontal Platform Sequence")]
    public bool addHorizontalSequence = true;
    public int horizontalPlatforms = 8;
    public float horizontalSequenceSpacing = 4f;
    public float horizontalHeight = 0f; // Height offset from final spiral platform
    public float horizontalSequenceVariation = 1f;
    
    [Header("Generation Settings")]
    public Vector3 startPosition = Vector3.zero;
    public bool generateOnStart = false;
    
    [Header("Platform Properties")]
    public Material platformMaterial;
    public Color platformColor = Color.gray;
    
    [Header("Platform Types")]
    public bool useVariedPlatforms = true;
    public float smallPlatformChance = 0.3f;
    public float movingPlatformChance = 0.2f;
    public float breakablePlatformChance = 0.3f; // Increased from 0.1 to 0.3 for more breakable platforms
    
    [Header("Door Settings")]
    public bool addDoor = true;
    public GameObject doorPrefab;
    public float doorHeight = 2f;
    public float doorWidth = 2f;
    
    [Header("Coin Settings")]
    public bool spawnCoins = true;
    public int totalCoins = 10;
    public GameObject coinPrefab;
    public float coinHeight = 1f; // Height above platform
    public float coinDistributionRandomness = 0.3f; // How random the coin placement is (0 = perfectly even, 1 = completely random)
    
    [Header("Fish Trap Settings")]
    public bool spawnFishTraps = true;
    public int numberOfFishTraps = 2;
    public GameObject fishTrapPrefab;
    public float fishTrapHeight = 1f; // Height between platforms
    public float fishTrapSpacing = 0.5f; // Spacing between multiple fish in same gap
    
    [Header("Shark Settings")]
    public bool spawnShark = true;
    public GameObject sharkPrefab;
    public float sharkHeight = 2f; // Height above platforms
    public Vector3 sharkPatrolCenter = Vector3.zero; // Center of shark patrol area
    public float sharkPatrolRadius = 10f; // Radius of shark patrol area
    
    [Header("Checkpoint Settings")]
    public bool addCheckpoint = true;
    public GameObject checkpointPrefab;
    public float checkpointHeight = 0.5f; // Height above platform
    
    private GameObject[] generatedPlatforms;
    private int coinsSpawned = 0;
    private List<int> coinPlatformIndices = new List<int>();
    private List<GameObject> spawnedFishTraps = new List<GameObject>();
    private GameObject spawnedShark;
    private GameObject spawnedCheckpoint;
    
    void Start()
    {
        if (generateOnStart)
        {
            GeneratePlatforms();
        }
    }
    
    [ContextMenu("Generate Platforms")]
    public void GeneratePlatforms()
    {
        Debug.Log($"Starting platform generation - useVariedPlatforms: {useVariedPlatforms}, breakablePlatformChance: {breakablePlatformChance}");
        ClearExistingPlatforms();
        coinsSpawned = 0; // Reset coin counter
        coinPlatformIndices.Clear(); // Clear coin platform list
        
        int totalPlatforms = numberOfPlatforms;
        if (addHorizontalSequence)
        {
            totalPlatforms += horizontalPlatforms;
        }
        
        generatedPlatforms = new GameObject[totalPlatforms];
        
        // Calculate which platforms should have coins (distributed evenly)
        CalculateCoinDistribution(totalPlatforms);
        
        // Generate spiral platforms
        float currentSpiralAngle = 0f;
        float currentSpiralRadius = spiralRadius;
        float currentSpiralY = startPosition.y;
        
        for (int i = 0; i < numberOfPlatforms; i++)
        {
            Vector3 platformPosition;
            
            if (useSpiralPattern)
            {
                // Calculate spiral position with randomized spacing
                float angleIncrement = spiralTightness;
                if (useRandomSpacing && i > 0)
                {
                    float randomMultiplier = Random.Range(minSpacingMultiplier, maxSpacingMultiplier);
                    angleIncrement *= randomMultiplier;
                }
                
                currentSpiralAngle += angleIncrement;
                currentSpiralRadius = spiralRadius + (i * 0.5f);
                
                float xPos = startPosition.x + Mathf.Cos(currentSpiralAngle) * currentSpiralRadius;
                float yPos = currentSpiralY;
                float zPos = startPosition.z + Mathf.Sin(currentSpiralAngle) * currentSpiralRadius;
                
                platformPosition = new Vector3(xPos, yPos, zPos);
                
                // Update Y position for next platform
                float verticalIncrement = spiralHeight;
                if (useRandomSpacing)
                {
                    float randomMultiplier = Random.Range(minSpacingMultiplier, maxSpacingMultiplier);
                    verticalIncrement *= randomMultiplier;
                }
                currentSpiralY += verticalIncrement;
            }
            else
            {
                // Original linear pattern with randomized spacing
                float horizontalIncrement = horizontalSpacing;
                float verticalIncrement = verticalSpacing;
                
                if (useRandomSpacing && i > 0)
                {
                    float randomMultiplier = Random.Range(minSpacingMultiplier, maxSpacingMultiplier);
                    horizontalIncrement *= randomMultiplier;
                    verticalIncrement *= randomMultiplier;
                }
                
                float baseXPos = startPosition.x;
                if (i > 0)
                {
                    baseXPos = generatedPlatforms[i - 1].transform.position.x + horizontalIncrement;
                }
                
                float xVariation = Random.Range(-horizontalVariation, horizontalVariation);
                
                // Ensure the variation doesn't make platforms too close or too far
                if (i > 0)
                {
                    float previousX = generatedPlatforms[i - 1].transform.position.x;
                    float distance = Mathf.Abs(baseXPos + xVariation - previousX);
                    
                    // Adjust variation to keep within jumpable range
                    if (distance < minJumpDistance)
                    {
                        float direction = (baseXPos + xVariation > previousX) ? 1 : -1;
                        xVariation += direction * (minJumpDistance - distance);
                    }
                    else if (distance > maxJumpDistance)
                    {
                        float direction = (baseXPos + xVariation > previousX) ? -1 : 1;
                        xVariation += direction * (distance - maxJumpDistance);
                    }
                }
                
                float xPos = baseXPos + xVariation;
                float yPos = startPosition.y;
                if (i > 0)
                {
                    yPos = generatedPlatforms[i - 1].transform.position.y + verticalIncrement;
                }
                float zPos = startPosition.z;
                
                platformPosition = new Vector3(xPos, yPos, zPos);
            }
            
            // Create platform
            GameObject platform = CreatePlatform(platformPosition, i);
            generatedPlatforms[i] = platform;
            
            // Spawn coin on this platform if it's in the distribution list
            if (spawnCoins && coinPlatformIndices.Contains(i))
            {
                SpawnCoinOnPlatform(platform, i);
            }
        }
        
        // Spawn fish traps between platforms
        if (spawnFishTraps)
        {
            SpawnFishTrapsBetweenPlatforms();
        }
        
        // Spawn shark
        if (spawnShark)
        {
            SpawnShark();
        }
        
        // Spawn checkpoint
        if (addCheckpoint)
        {
            SpawnCheckpoint();
        }
        
        // Generate horizontal platform sequence
        if (addHorizontalSequence)
        {
            Vector3 lastSpiralPosition = generatedPlatforms[numberOfPlatforms - 1].transform.position;
            float horizontalStartY = lastSpiralPosition.y + horizontalHeight;
            float currentX = lastSpiralPosition.x;
            
            for (int i = 0; i < horizontalPlatforms; i++)
            {
                float horizontalIncrement = horizontalSequenceSpacing;
                if (useRandomSpacing)
                {
                    float randomMultiplier = Random.Range(minSpacingMultiplier, maxSpacingMultiplier);
                    horizontalIncrement *= randomMultiplier;
                }
                
                currentX += horizontalIncrement;
                float yPos = horizontalStartY;
                float zPos = lastSpiralPosition.z + Random.Range(-horizontalSequenceVariation, horizontalSequenceVariation);
                
                Vector3 platformPosition = new Vector3(currentX, yPos, zPos);
                
                // Create platform
                GameObject platform = CreatePlatform(platformPosition, numberOfPlatforms + i);
                generatedPlatforms[numberOfPlatforms + i] = platform;
                
                // Spawn coin on this platform if it's in the distribution list
                if (spawnCoins && coinPlatformIndices.Contains(numberOfPlatforms + i))
                {
                    SpawnCoinOnPlatform(platform, numberOfPlatforms + i);
                }
            }
            
            // Add door at the end
            if (addDoor)
            {
                CreateDoor();
            }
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
        
        Debug.Log($"Platform {index} - Size Roll: {sizeRoll:F3}, Type Roll: {typeRoll:F3}, Breakable Chance: {breakablePlatformChance:F3}, Moving Chance: {movingPlatformChance:F3}");
        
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
            platform.transform.localScale = new Vector3(currentWidth, currentHeight, currentDepth);
        }
        else
        {
            // Create a default cube platform
            platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.transform.SetParent(transform);
            platform.transform.position = position;
            platform.transform.localScale = new Vector3(currentWidth, currentHeight, currentDepth);
            
            // Apply material
            Renderer renderer = platform.GetComponent<Renderer>();
            if (platformMaterial != null)
            {
                renderer.material = platformMaterial;
            }
            else
            {
                renderer.material.color = platformColor;
            }
        }
        
        // Name the platform
        platform.name = $"Platform_{index + 1}";
        
        // Add platform component for gameplay
        Platform platformComponent = platform.GetComponent<Platform>();
        if (platformComponent == null)
        {
            platformComponent = platform.AddComponent<Platform>();
        }
        
        // Configure platform properties based on type
        if (useVariedPlatforms)
        {
            if (typeRoll < breakablePlatformChance)
            {
                platformComponent.isBreakable = true;
                platformComponent.isMoving = false;
                // Make breakable platforms visually distinct
                Renderer renderer = platform.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.red;
                }
                Debug.Log($"Created breakable platform: {platform.name} (Roll: {typeRoll:F2}, Chance: {breakablePlatformChance:F2})");
            }
            else if (typeRoll < breakablePlatformChance + movingPlatformChance)
            {
                platformComponent.isMoving = true;
                platformComponent.isBreakable = false;
                // Make moving platforms visually distinct
                Renderer renderer = platform.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.blue;
                }
                Debug.Log($"Created moving platform: {platform.name}");
            }
            else
            {
                Debug.Log($"Created normal platform: {platform.name} (Roll: {typeRoll:F2})");
            }
        }
        
        return platform;
    }
    
    private void SpawnCoinOnPlatform(GameObject platform, int platformIndex)
    {
        // This method is now called only for platforms that should have coins
        // No need for additional checks since the distribution is pre-calculated
        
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
        
        // Increment coin counter
        coinsSpawned++;
        Debug.Log($"Spawned coin {coinsSpawned}/{totalCoins} on {platform.name}");
    }
    
    private void SpawnFishTrapsBetweenPlatforms()
    {
        if (generatedPlatforms == null || generatedPlatforms.Length < 2)
        {
            Debug.LogWarning("PlatformGenerator: Not enough platforms to spawn fish traps");
            return;
        }
        
        // Clear existing fish traps
        foreach (GameObject fishTrap in spawnedFishTraps)
        {
            if (fishTrap != null)
            {
                DestroyImmediate(fishTrap);
            }
        }
        spawnedFishTraps.Clear();
        
        // Calculate which gaps to place fish traps in
        int totalGaps = generatedPlatforms.Length - 1;
        int fishTrapsToSpawn = Mathf.Min(numberOfFishTraps, totalGaps);
        
        // Distribute fish traps evenly across gaps
        List<int> gapIndices = new List<int>();
        for (int i = 0; i < totalGaps; i++)
        {
            gapIndices.Add(i);
        }
        
        // Shuffle the gap indices for random placement
        for (int i = 0; i < gapIndices.Count; i++)
        {
            int randomIndex = Random.Range(i, gapIndices.Count);
            int temp = gapIndices[i];
            gapIndices[i] = gapIndices[randomIndex];
            gapIndices[randomIndex] = temp;
        }
        
        // Take the first fishTrapsToSpawn gaps
        gapIndices = gapIndices.GetRange(0, fishTrapsToSpawn);
        
        // Spawn fish traps in the selected gaps
        foreach (int gapIndex in gapIndices)
        {
            SpawnFishTrapInGap(gapIndex);
        }
        
        Debug.Log($"PlatformGenerator: Spawned {spawnedFishTraps.Count} fish traps");
    }
    
    private void SpawnFishTrapInGap(int gapIndex)
    {
        if (gapIndex < 0 || gapIndex >= generatedPlatforms.Length - 1)
        {
            Debug.LogWarning($"PlatformGenerator: Invalid gap index {gapIndex}");
            return;
        }
        
        GameObject platform1 = generatedPlatforms[gapIndex];
        GameObject platform2 = generatedPlatforms[gapIndex + 1];
        
        if (platform1 == null || platform2 == null)
        {
            Debug.LogWarning($"PlatformGenerator: Platform is null at gap {gapIndex}");
            return;
        }
        
        // Calculate position between the two platforms
        Vector3 platform1Pos = platform1.transform.position;
        Vector3 platform2Pos = platform2.transform.position;
        Vector3 midPoint = (platform1Pos + platform2Pos) * 0.5f;
        
        // Adjust height to be between platforms
        float heightBetweenPlatforms = (platform1Pos.y + platform2Pos.y) * 0.5f + fishTrapHeight;
        Vector3 fishTrapPosition = new Vector3(midPoint.x, heightBetweenPlatforms, midPoint.z);
        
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
                fishRenderer.material.color = new Color(0.8f, 0.2f, 0.2f); // Dark red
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
        
        fishTrap.name = $"FishTrap_{gapIndex}";
        spawnedFishTraps.Add(fishTrap);
        
        Debug.Log($"PlatformGenerator: Spawned fish trap in gap {gapIndex} at position {fishTrapPosition}");
    }
    
    private void SpawnShark()
    {
        // Clear existing shark
        if (spawnedShark != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedShark);
            }
            else
            {
                DestroyImmediate(spawnedShark);
            }
        }
        
        // Calculate shark position (center of the level with some height)
        Vector3 sharkPosition = sharkPatrolCenter;
        if (generatedPlatforms != null && generatedPlatforms.Length > 0)
        {
            // Use the middle platform as reference
            int middlePlatformIndex = generatedPlatforms.Length / 2;
            Vector3 middlePlatformPos = generatedPlatforms[middlePlatformIndex].transform.position;
            sharkPosition = new Vector3(middlePlatformPos.x, middlePlatformPos.y + sharkHeight, middlePlatformPos.z);
        }
        
        GameObject shark;
        
        if (sharkPrefab != null)
        {
            shark = Instantiate(sharkPrefab, sharkPosition, Quaternion.identity, transform);
        }
        else
        {
            // Create a default shark
            shark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shark.transform.SetParent(transform);
            shark.transform.position = sharkPosition;
            shark.transform.localScale = new Vector3(2f, 1f, 4f);
            
            // Make it look like a shark
            Renderer sharkRenderer = shark.GetComponent<Renderer>();
            if (sharkRenderer != null)
            {
                sharkRenderer.material.color = new Color(0.3f, 0.3f, 0.4f); // Dark blue-gray
            }
            
            // Add trigger collider
            DestroyImmediate(shark.GetComponent<Collider>());
            BoxCollider triggerCollider = shark.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = new Vector3(2f, 1f, 3f);
        }
        
        // Add shark component
        Shark sharkComponent = shark.GetComponent<Shark>();
        if (sharkComponent == null)
        {
            sharkComponent = shark.AddComponent<Shark>();
        }
        
        // Configure shark settings
        sharkComponent.patrolRadius = sharkPatrolRadius;
        
        shark.name = "Shark";
        spawnedShark = shark;
        
        Debug.Log($"PlatformGenerator: Spawned shark at position {sharkPosition}");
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
        
        // Find the last spiral platform (before horizontal section)
        if (generatedPlatforms == null || generatedPlatforms.Length == 0)
        {
            Debug.LogWarning("PlatformGenerator: No platforms available for checkpoint");
            return;
        }
        
        // Use the last spiral platform as checkpoint location
        int checkpointPlatformIndex = numberOfPlatforms - 1;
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
                checkpointRenderer.material.color = Color.gray; // Will be set by Checkpoint component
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
        checkpointComponent.checkpointName = "Spiral Checkpoint";
        checkpointComponent.activationMessage = "Checkpoint Activated!";
        
        // Set the respawn position to be on the platform, not the checkpoint
        Vector3 respawnPosition = new Vector3(platformPosition.x, platformPosition.y + 1f, platformPosition.z);
        checkpointComponent.SetRespawnPosition(respawnPosition);
        
        checkpoint.name = "Checkpoint";
        spawnedCheckpoint = checkpoint;
        
        Debug.Log($"PlatformGenerator: Spawned checkpoint at position {checkpointPosition}");
    }
    
    private void CreateDoor()
    {
        if (!addHorizontalSequence || generatedPlatforms.Length == 0) return;
        
        // Get the position of the last horizontal platform
        Vector3 lastPlatformPosition = generatedPlatforms[generatedPlatforms.Length - 1].transform.position;
        float doorOffset = horizontalSequenceSpacing;
        if (useRandomSpacing)
        {
            doorOffset *= Random.Range(minSpacingMultiplier, maxSpacingMultiplier);
        }
        
        // Create a platform for the door
        Vector3 doorPlatformPosition = lastPlatformPosition + Vector3.right * doorOffset;
        GameObject doorPlatform = CreatePlatform(doorPlatformPosition, generatedPlatforms.Length);
        
        // Add the door platform to the generated platforms array
        System.Array.Resize(ref generatedPlatforms, generatedPlatforms.Length + 1);
        generatedPlatforms[generatedPlatforms.Length - 1] = doorPlatform;
        
        // Position the door on top of the platform
        Vector3 doorPosition = doorPlatformPosition + Vector3.up * (platformHeight + doorHeight * 0.5f);
        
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
                doorRenderer.material.color = new Color(0.8f, 0.6f, 0.2f); // Golden color
            }
        }
        
        door.name = "Level_Door";
        
        // Add door component for interaction
        LevelDoor doorComponent = door.GetComponent<LevelDoor>();
        if (doorComponent == null)
        {
            doorComponent = door.AddComponent<LevelDoor>();
        }
        
        Debug.Log($"Created door platform at {doorPlatformPosition} and door at {doorPosition}");
    }
    
    [ContextMenu("Create Test Breakable Platform")]
    public void CreateTestBreakablePlatform()
    {
        Debug.Log("Creating a test breakable platform");
        Vector3 testPosition = new Vector3(0, 5, 0);
        GameObject testPlatform = CreatePlatform(testPosition, 999);
        
        // Force it to be breakable
        Platform platformComponent = testPlatform.GetComponent<Platform>();
        if (platformComponent != null)
        {
            platformComponent.isBreakable = true;
            platformComponent.isMoving = false;
            
            // Make it visually distinct
            Renderer renderer = testPlatform.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.red;
            }
            
            Debug.Log($"Created test breakable platform: {testPlatform.name} at position {testPosition}");
        }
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
    
    [ContextMenu("Clear Platforms")]
    public void ClearExistingPlatforms()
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
        
        // Clear shark
        if (spawnedShark != null)
        {
            if (Application.isPlaying)
            {
                Destroy(spawnedShark);
            }
            else
            {
                DestroyImmediate(spawnedShark);
            }
            spawnedShark = null;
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
        
        // Also clear any child platforms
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
        // Draw the path of platforms
        Gizmos.color = Color.yellow;
        for (int i = 0; i < numberOfPlatforms; i++)
        {
            Vector3 pos;
            
            if (useSpiralPattern)
            {
                // Calculate spiral position for preview
                float angle = i * spiralTightness;
                float radius = spiralRadius + (i * 0.5f);
                
                float xPos = startPosition.x + Mathf.Cos(angle) * radius;
                float yPos = startPosition.y + (i * spiralHeight);
                float zPos = startPosition.z + Mathf.Sin(angle) * radius;
                
                pos = new Vector3(xPos, yPos, zPos);
            }
            else
            {
                // Original linear pattern
                float xPos = startPosition.x + (i * horizontalSpacing);
                float yPos = startPosition.y + (i * verticalSpacing);
                pos = new Vector3(xPos, yPos, startPosition.z);
            }
            
            Gizmos.DrawWireCube(pos, new Vector3(platformWidth, platformHeight, platformDepth));
            
            // Draw line to next platform
            if (i < numberOfPlatforms - 1)
            {
                Vector3 nextPos;
                
                if (useSpiralPattern)
                {
                    float nextAngle = (i + 1) * spiralTightness;
                    float nextRadius = spiralRadius + ((i + 1) * 0.5f);
                    
                    float nextXPos = startPosition.x + Mathf.Cos(nextAngle) * nextRadius;
                    float nextYPos = startPosition.y + ((i + 1) * spiralHeight);
                    float nextZPos = startPosition.z + Mathf.Sin(nextAngle) * nextRadius;
                    
                    nextPos = new Vector3(nextXPos, nextYPos, nextZPos);
                }
                else
                {
                    float nextXPos = startPosition.x + ((i + 1) * horizontalSpacing);
                    float nextYPos = startPosition.y + ((i + 1) * verticalSpacing);
                    nextPos = new Vector3(nextXPos, nextYPos, startPosition.z);
                }
                
                Gizmos.DrawLine(pos, nextPos);
            }
        }
        
        // Draw spiral path indicator
        if (useSpiralPattern)
        {
            Gizmos.color = Color.cyan;
            int segments = 100;
            for (int i = 0; i < segments; i++)
            {
                float angle1 = (i / (float)segments) * numberOfPlatforms * spiralTightness;
                float angle2 = ((i + 1) / (float)segments) * numberOfPlatforms * spiralTightness;
                
                float radius1 = spiralRadius + ((i / (float)segments) * numberOfPlatforms * 0.5f);
                float radius2 = spiralRadius + (((i + 1) / (float)segments) * numberOfPlatforms * 0.5f);
                
                float x1 = startPosition.x + Mathf.Cos(angle1) * radius1;
                float y1 = startPosition.y + ((i / (float)segments) * numberOfPlatforms * spiralHeight);
                float z1 = startPosition.z + Mathf.Sin(angle1) * radius1;
                
                float x2 = startPosition.x + Mathf.Cos(angle2) * radius2;
                float y2 = startPosition.y + (((i + 1) / (float)segments) * numberOfPlatforms * spiralHeight);
                float z2 = startPosition.z + Mathf.Sin(angle2) * radius2;
                
                Gizmos.DrawLine(new Vector3(x1, y1, z1), new Vector3(x2, y2, z2));
            }
        }
        
        // Note: The actual randomized spacing will be different each time you generate platforms
        // This preview shows the base spiral path without randomization
        
        // Draw horizontal platform sequence preview
        if (addHorizontalSequence)
        {
            Gizmos.color = Color.magenta;
            
            // Calculate the position of the last spiral platform
            float lastSpiralAngle = (numberOfPlatforms - 1) * spiralTightness;
            float lastSpiralRadius = spiralRadius + ((numberOfPlatforms - 1) * 0.5f);
            float lastSpiralX = startPosition.x + Mathf.Cos(lastSpiralAngle) * lastSpiralRadius;
            float lastSpiralY = startPosition.y + ((numberOfPlatforms - 1) * spiralHeight) + horizontalHeight;
            float lastSpiralZ = startPosition.z + Mathf.Sin(lastSpiralAngle) * lastSpiralRadius;
            
            Vector3 lastSpiralPos = new Vector3(lastSpiralX, lastSpiralY, lastSpiralZ);
            
            // Draw horizontal platforms
            for (int i = 0; i < horizontalPlatforms; i++)
            {
                float xPos = lastSpiralX + ((i + 1) * horizontalSequenceSpacing);
                float yPos = lastSpiralY;
                float zPos = lastSpiralZ;
                
                Vector3 platformPos = new Vector3(xPos, yPos, zPos);
                Gizmos.DrawWireCube(platformPos, new Vector3(platformWidth, platformHeight, platformDepth));
                
                // Draw line to next platform
                if (i < horizontalPlatforms - 1)
                {
                    float nextXPos = lastSpiralX + ((i + 2) * horizontalSequenceSpacing);
                    Vector3 nextPos = new Vector3(nextXPos, yPos, zPos);
                    Gizmos.DrawLine(platformPos, nextPos);
                }
            }
            
            // Draw door position
            float doorX = lastSpiralX + ((horizontalPlatforms + 1) * horizontalSequenceSpacing);
            Vector3 doorPos = new Vector3(doorX, lastSpiralY, lastSpiralZ);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(doorPos, new Vector3(doorWidth, doorHeight, 0.2f));
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(PlatformGenerator))]
public class PlatformGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        PlatformGenerator generator = (PlatformGenerator)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Platform Generation", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Generate Platforms"))
        {
            generator.GeneratePlatforms();
        }
        
        if (GUILayout.Button("Clear Platforms"))
        {
            generator.ClearExistingPlatforms();
        }
        
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Use the Generate Platforms button to create the ascending platform series. Adjust the settings above to customize the platform layout.", MessageType.Info);
    }
}
#endif
