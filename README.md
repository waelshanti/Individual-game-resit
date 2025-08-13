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
- Universal Render Pipeline (URP)
- TextMesh Pro for UI elements

### Key Scripts
- `PlayerController.cs` - Main player movement and controls
- `OxygenManager.cs` - Oxygen system management
- `HealthManager.cs` - Health and damage system
- `AudioManager.cs` - Sound effects and music
- `Level2Generator.cs` - Procedural level generation
- `UIManager.cs` - User interface management

### Assets Included
- 3D aquatic models (fish, coral, rocks, shells)
- Audio files (background music, sound effects)
- TextMesh Pro fonts and materials
- Unity URP settings and profiles

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or later
- Git (for version control)

### Installation
1. Clone this repository:
   ```bash
   git clone https://github.com/yourusername/depths-of-fortune.git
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
└── TextMesh Pro/           # Text rendering assets
```

## 🎨 Art Assets

The game features a variety of underwater-themed assets:
- **Marine Life**: Fish, sharks, dolphins, turtles, and more
- **Environment**: Coral reefs, rocks, seaweed, shells
- **Effects**: Underwater fog, bubble effects, lighting

## 🔧 Development

### Adding New Features
1. Create new scripts in the `Assets/Scripts/` folder
2. Follow the existing naming conventions
3. Update this README with new features

### Audio Integration
- Place audio files in `Assets/Audio/`
- Use the `AudioManager` for sound effect playback
- Configure audio settings in the project settings

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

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

---

**Enjoy exploring the depths of fortune!** 🌊🐠
