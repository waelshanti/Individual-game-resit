# Main Menu Setup Instructions

## Overview
The MainMenu script has been created to handle the Start Game and Quit button functionality for the main menu.

## Setup Steps

1. **Open the MainMenu scene** in Unity Editor
2. **Add the MainMenu script** to the Canvas GameObject:
   - Select the Canvas GameObject in the hierarchy
   - In the Inspector, click "Add Component"
   - Search for "MainMenu" and add the script

3. **Assign the buttons** in the Inspector:
   - **Start Game Button**: Drag the "Start Game" GameObject from the hierarchy to this field
   - **Quit Button**: Drag the "Quit" GameObject from the hierarchy to this field  
   - **Settings Button**: Drag the "Settings" GameObject from the hierarchy to this field
   - **Audio Manager**: Optional - can leave empty. The script will automatically use the AudioManager singleton if available.

## Functionality

- **Start Game Button**: Loads Level1 scene when clicked
- **Quit Button**: Quits the game (stops play mode in editor, closes application in build)
- **Settings Button**: Currently just logs a message (can be expanded later)

## Notes

- The script automatically sets up button listeners in the Start() method
- The Start Game button is automatically selected for keyboard/gamepad navigation
- If an AudioManager is assigned or available as singleton, it will play main menu music
- The script uses SceneManager.LoadScene("Level1") to load the first level

## Testing

1. Press Play in the Unity Editor
2. Click the "Start Game" button - should load Level1
3. Click the "Quit" button - should stop play mode in editor
4. Test keyboard/gamepad navigation between buttons
