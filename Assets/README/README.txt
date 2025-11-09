Unity Tutorial Project (Generated)

Structure:
Assets/
  Scripts/         -> runtime scripts (PlayerMovement, CameraFollow, GameManager, UIManager, Checkpoint, Collectible, MovingPlatform, LevelGoal, TutorialHint)
  Editor/          -> GenerateTutorialScene.cs (Editor tool to create Level_01_Tutorial scene)
  Scenes/          -> (the generated scene will be saved here when you run the editor tool in Unity)
  Prefabs/
  Materials/

How to use:
1) Copy this folder into your machine and open with Unity (2019.4 / 2020 / 2021 recommended).
   Path in this package is 'Unity_Tutorial_Project' containing Assets/...
2) Open Unity and let it compile scripts.
3) In Unity menu: Tools -> Generate Tutorial Scene
   This will create 'Assets/Scenes/Level_01_Tutorial.unity' and populate the scene with player, camera, platforms, UI, checkpoint and hints.
4) Open the scene, select the Player object, ensure PlayerMovement.cameraTransform references Main Camera (if not set automatically).
5) Ensure tags exist: Player, Checkpoint, Collectible, LevelGoal. The editor tool attempts to add them automatically.
6) Play the scene and test movement, jump, double-jump, sprint, collectible, checkpoint and reaching goal.

Notes:
- If Unity reports missing script types on generated objects, ensure all scripts are present in Assets/Scripts and re-run Tools -> Generate Tutorial Scene.
- This is a prototype starter. Feel free to request extension (animations, particles, sound, mobile input, new levels).

-- Lukáš's AI helper
