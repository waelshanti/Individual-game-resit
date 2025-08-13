# Depths of Fortune

An underwater adventure game built with Unity, featuring dynamic platforming, aquatic creatures, and immersive underwater mechanics.

## 🎮 Game Overview

Depths of Fortune is a 2D platformer set in the mysterious depths of the ocean. Players navigate through underwater environments, avoiding dangerous sea creatures while collecting treasures and managing oxygen levels.

## ✨ Features

### Core Gameplay
- **Underwater Movement**: Fluid swimming mechanics with realistic underwater physics
- **Oxygen Management**: Strategic oxygen consumption and bubble collection
- **Health System**: Player health management with damage from sea creatures
- **Checkpoint System**: Automatic save points throughout levels

### Aquatic Environment
- **Diverse Sea Life**: Multiple fish species with unique behaviors
- **Dynamic Platforms**: Bouncy platforms and moving obstacles
- **Underwater Atmosphere**: Realistic underwater fog and lighting effects
- **Coral Reefs**: Beautiful underwater scenery and decorative elements

### Game Mechanics
- **Coin Collection**: Collect coins for points and achievements
- **Level Progression**: Multiple levels with increasing difficulty
- **Enemy AI**: Intelligent sea creatures that pose threats to the player
- **Audio System**: Immersive underwater sound effects and background music

## 🎯 Gameplay Elements

### Player Abilities
- Swimming in all directions
- Oxygen bubble collection
- Health pickup collection
- Platform interaction

### Enemies & Obstacles
- Sharks with aggressive AI
- Dolphins with dynamic movement patterns
- Various fish species
- Damage triggers and traps

### Collectibles
- Coins for scoring
- Oxygen bubbles for survival
- Health pickups for recovery

## 🛠️ Technical Details

### Unity Version
- Unity 2022.3 LTS or later
- Universal Render Pipeline (URP) 17.2.0
- TextMesh Pro for UI elements
- Input System Package 1.14.1

### Key Scripts
- `PlayerController.cs` - Main player movement and controls
- `OxygenManager.cs` - Oxygen system management
- `HealthManager.cs` - Health and damage system
- `AudioManager.cs` - Sound effects and music
- `Level2Generator.cs` - Procedural level generation
- `UIManager.cs` - User interface management
- `Shark.cs` - Predator AI with chase, attack, and retreat behaviors
- `Dolphin.cs` - Friendly AI with swimming patterns
- `PlatformGenerator.cs` - Procedural platform generation

### Assets Included
- 3D aquatic models (fish, coral, rocks, shells)
- Audio files (background music, sound effects)
- TextMesh Pro fonts and materials
- Unity URP settings and profiles

## 🎨 External Assets & Credits

### Audio Assets

#### Mixkit Sound Effects
- **Source**: [Mixkit.co](https://mixkit.co/)
- **License**: Free for commercial use
- **Files Used**:
  - `mixkit-soap-bubble-sound-2925.wav` - Bubble effects
  - `mixkit-ow-exclamation-of-pain-2204.wav` - Player damage sounds
  - `mixkit-winning-a-coin-video-game-2069.wav` - Coin collection
  - `mixkit-jumping-into-water-1304.wav` - Water splash effects

#### Background Music
- **"Lost Tides.wav"** - Ambient underwater music (37MB)
- **"Ocean Drifting.wav"** - Background ocean sounds (30MB)
- **Note**: These large audio files may require Git LFS for version control

### Visual Assets

#### SkySeries Freebie - Polyhaven
- **Source**: [Polyhaven](https://polyhaven.com/)
- **License**: CC0 (Public Domain)
- **Files Used**:
  - `UnderTheSea4k.mat` - HDRI skybox material for underwater atmosphere
- **Usage**: Background skyboxes for underwater scenes

#### 3D Aquatic Models
- **Location**: `Assets/AquaticModels/`
- **Models Included**:
  - **Fish Species**: Carp, ClownFish, Dory, Eel, Hammerhead, Shark, StingRay, Tuna, Turtle, Whale
  - **Sea Creatures**: Crab, Dolphin, Lobster, Octopus, Penguin, Seal, Squid
  - **Environment**: Coral (6 variants), Rocks (11 variants), SeaWeed (3 variants)
  - **Decorations**: FanShell, SandDollar, SmallFanShell, SpiralShell
- **File Formats**: FBX with animations and prefabs
- **Note**: Models range from 15KB to 1.2MB in size

#### TextMesh Pro
- **Source**: Unity Technologies
- **License**: Unity Software License Agreement
- **Version**: Included with Unity
- **Usage**: Text rendering for UI elements and in-game text

### Unity Packages Used
- **Universal Render Pipeline (URP)** 17.2.0 - Modern rendering pipeline
- **Input System** 1.14.1 - New input system for controls
- **TextMesh Pro** - Advanced text rendering
- **Timeline** 1.8.7 - Animation and cinematic tools
- **Visual Scripting** 1.9.7 - Visual programming tools
- **AI Navigation** 2.0.8 - AI pathfinding and navigation

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or later
- Git (for version control)
- Git LFS (recommended for large audio files)

### Installation
1. Clone this repository:
   ```bash
   git clone https://github.com/waelshanti/Individual-game-resit.git
   ```

2. Open Unity Hub and add the project folder

3. Open the project in Unity

4. Navigate to `Assets/Scenes/MainMenu.unity` to start the game

### Building the Game
1. Open Unity and load the project
2. Go to `File > Build Settings`
3. Add the scenes in the following order:
   - MainMenu
   - Level1
   - Level2
4. Select your target platform
5. Click "Build"

## 🎮 Controls

### Keyboard Controls
- **WASD** or **Arrow Keys**: Move the player
- **Space**: Jump/Swim upward
- **Escape**: Pause menu

### Gamepad Support
- **Left Stick**: Movement
- **A Button**: Jump/Swim
- **Start Button**: Pause

## 📁 Project Structure

```
Assets/
├── AquaticModels/          # 3D models and prefabs
│   ├── Animator/           # Animation controllers
│   ├── Models/             # FBX model files
│   └── Prefabs/            # Game object prefabs
├── Audio/                  # Sound effects and music
├── Scenes/                 # Game levels and menus
├── Scripts/                # C# scripts
├── Settings/               # URP and project settings
├── SkySeries Freebie/      # Polyhaven skybox assets
└── TextMesh Pro/           # Text rendering assets
```

## 🔧 Development

### Adding New Features
1. Create new scripts in the `Assets/Scripts/` folder
2. Follow the existing naming conventions
3. Update this README with new features

### Audio Integration
- Place audio files in `Assets/Audio/`
- Use the `AudioManager` for sound effect playback
- Configure audio settings in the project settings

### Asset Management
- Large audio files (>100MB) should use Git LFS
- 3D models are optimized for Unity's FBX importer
- Textures and materials follow URP standards

## 📝 License

This project uses various assets with different licenses:

### Code
- **Project Code**: MIT License (see LICENSE file)
- **Unity Scripts**: Unity Software License Agreement

### Assets
- **Mixkit Audio**: Free for commercial use
- **Polyhaven Skybox**: CC0 (Public Domain)
- **TextMesh Pro**: Unity Software License Agreement
- **3D Models**: Check individual model licenses

### Music
- **Background Tracks**: Check individual track licenses

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📞 Support

If you encounter any issues or have questions:
1. Check the existing issues in the GitHub repository
2. Create a new issue with detailed information
3. Include Unity version and platform information

## 🎯 Roadmap

- [ ] Additional levels
- [ ] More sea creatures
- [ ] Power-ups and special abilities
- [ ] Multiplayer support
- [ ] Mobile platform support
- [ ] Enhanced visual effects

## ⚠️ Important Notes

### File Size Considerations
- Large audio files (Lost Tides.wav - 37MB, Ocean Drifting.wav - 30MB) may cause issues with Git
- Consider using Git LFS for large files
- Some 3D models are quite large (up to 1.2MB)

### Asset Attribution
All external assets are properly credited above. Please maintain these credits when using or modifying the project.

---

**Enjoy exploring the depths of fortune!** 🌊🐠
