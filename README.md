# Depths of Fortune

An underwater adventure game built in Unity where players explore the depths, collect treasures, and survive against aquatic predators.

![Depths of Fortune](Assets/UnderwaterBG.png)

## 🎮 Game Overview

**Depths of Fortune** is a 3D underwater exploration game featuring:
- **Underwater exploration** with realistic water physics
- **Treasure hunting** - collect coins and valuable items
- **Survival mechanics** - manage oxygen levels and health
- **Dynamic AI** - encounter sharks, dolphins, and other sea creatures
- **Multiple levels** - explore different underwater environments
- **Procedural platform generation** - unique gameplay experiences

## 🚀 Quick Start

### Prerequisites
- **Unity 2022.3 LTS or later** (tested with Unity 2022.3.20f1)
- **Universal Render Pipeline (URP)** - included in project
- **Input System Package** - required for controls
- **Minimum 8GB RAM** recommended
- **Graphics card** supporting DirectX 11 or OpenGL 4.1

### Installation

1. **Clone or download** this repository
2. **Open Unity Hub** and click "Add"
3. **Select the project folder** "Depths of Fortune NEW"
4. **Open the project** in Unity
5. **Wait for Unity to import** all assets and packages
6. **Open the MainMenu scene** from `Assets/Scenes/MainMenu.unity`
7. **Press Play** to start the game

### Controls

| Action | PC Controls | Gamepad |
|--------|-------------|---------|
| **Move** | WASD | Left Stick |
| **Jump** | Space | A Button |
| **Sprint** | Left Shift | Left Trigger |
| **Crouch** | Left Ctrl | Right Trigger |
| **Pause** | Escape | Start Button |

## 🏗️ Project Structure

```
Assets/
├── Scenes/                 # Game scenes
│   ├── MainMenu.unity     # Main menu
│   ├── Level1.unity       # First level
│   └── Level2.unity       # Second level
├── Scripts/               # Core game scripts
├── Audio/                 # Sound effects and music
├── Materials/             # Materials and shaders
├── AquaticModels/         # 3D models and prefabs
├── SkySeries Freebie/     # Skybox assets
└── TextMesh Pro/          # UI text system
```

## 🎯 Core Gameplay Systems

### Player Systems
- **PlayerController.cs** - Movement, jumping, swimming mechanics
- **HealthManager.cs** - Health system with damage and healing
- **OxygenManager.cs** - Oxygen management underwater
- **CoinManager.cs** - Treasure collection system

### AI Systems
- **Shark.cs** - Predator AI with chase, attack, and retreat behaviors
- **Dolphin.cs** - Friendly AI with swimming patterns
- **FishTrap.cs** - Hazard system

### Level Systems
- **PlatformGenerator.cs** - Procedural platform generation
- **Level2Generator.cs** - Advanced level generation
- **CheckpointManager.cs** - Save point system

### UI Systems
- **UIManager.cs** - Main UI management
- **Level2UIManager.cs** - Level-specific UI
- **AudioManager.cs** - Sound system management

## 🎨 External Assets Used

### Skybox Assets
- **SkySeries Freebie** by Polyhaven
  - Location: `Assets/SkySeries Freebie/`
  - Contains: HDRI skyboxes for underwater atmosphere
  - License: CC0 (Public Domain)
  - Usage: Background skyboxes for underwater scenes

### Audio Assets
- **Mixkit Sound Effects** (mixkit.co)
  - `mixkit-soap-bubble-sound-2925.wav` - Bubble effects
  - `mixkit-ow-exclamation-of-pain-2204.wav` - Player damage sounds
  - `mixkit-winning-a-coin-video-game-2069.wav` - Coin collection
  - `mixkit-jumping-into-water-1304.wav` - Water splash effects
  - License: Free for commercial use

### Music Tracks
- **"Lost Tides.wav"** - Ambient underwater music
- **"Ocean Drifting.wav"** - Background ocean sounds
- License: Check individual track licenses

### 3D Models
- **Aquatic Models** - Fish, sea creatures, and underwater props
- Location: `Assets/AquaticModels/`
- License: Check individual model licenses

## 🔧 Configuration

### Shark AI Settings
The shark behavior can be customized in the Shark component:

```csharp
[Header("Shark Settings")]
public float damageAmount = 75f;
public float detectionRange = 8f;
public float attackRange = 2f;
public float chaseSpeed = 6f;
public float patrolSpeed = 2f;

[Header("Retreat Settings")]
public float retreatSpeed = 8f;
public float retreatDistance = 4f;
public float retreatDuration = 2f;
```

### Water Physics
Water effects are handled by:
- **WaterVolume.cs** - Water collision and buoyancy
- **UnderwaterFog.cs** - Underwater visual effects

### Platform Generation
Platform generation settings in `PlatformGenerator.cs`:
- Platform count and spacing
- Platform types (normal, bouncy, moving)
- Hazard placement
- Collectible distribution

## 🐛 Troubleshooting

### Common Issues

**Unity Version Compatibility**
- Ensure you're using Unity 2022.3 LTS or later
- The project uses URP 17.2.0 and Input System 1.14.1

**Missing Packages**
- If packages are missing, go to `Window > Package Manager`
- Install any missing packages listed in `Packages/manifest.json`

**Audio Issues**
- Check that audio files are properly imported
- Verify AudioManager is present in the scene

**Performance Issues**
- Reduce water particle effects in UnderwaterFog component
- Lower platform generation count for better performance
- Disable unnecessary post-processing effects

### Build Issues

**Platform-Specific Settings**
- For mobile: Switch skybox shaders to Mobile/Skybox
- For WebGL: Reduce texture quality and particle effects
- For console: Optimize lighting and shadow settings

## 🎮 Game Features

### Level 1: Shallow Waters
- Introduction to basic mechanics
- Simple platforming challenges
- First encounter with sharks
- Oxygen management tutorial

### Level 2: Deep Ocean
- Advanced platforming
- Multiple shark encounters
- Complex oxygen management
- Hidden treasures and secrets

### Collectibles
- **Coins** - Basic currency
- **Health Pickups** - Restore health
- **Oxygen Bubbles** - Extend underwater time
- **Special Treasures** - High-value items

### Hazards
- **Sharks** - Aggressive predators with retreat behavior
- **Fish Traps** - Stationary hazards
- **Oxygen Depletion** - Time pressure underwater
- **Falling** - Platform gaps and edges

## 🔄 Recent Updates

### Shark Retreat Behavior
- Sharks now retreat briefly after attacking players
- Configurable retreat distance, speed, and duration
- More realistic predator behavior
- Gives players time to react after being attacked

## 📝 Development Notes

### Script Architecture
- **Singleton Pattern** used for managers (HealthManager, AudioManager)
- **State Machine** for AI behaviors (Shark states: Patrolling, Chasing, Attacking, Retreating, Returning)
- **Event System** for UI updates and game events
- **Coroutines** for timed behaviors and effects

### Performance Considerations
- Object pooling for frequently spawned objects
- LOD system for distant objects
- Efficient water rendering with URP
- Optimized particle systems

## 📄 License

This project uses various assets with different licenses:
- **Code**: Check individual script headers
- **Assets**: See external assets section above
- **Music**: Check individual track licenses

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📞 Support

For issues, questions, or contributions:
- Check the troubleshooting section above
- Review Unity documentation for URP and Input System
- Contact the development team

---

**Enjoy exploring the depths!** 🌊
