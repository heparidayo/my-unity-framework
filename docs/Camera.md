# Camera

This framework ships a reusable third-person camera layer for 3D games.

## What it covers

- Follow a target transform
- Orbit with mouse input
- Clamp pitch
- Smooth position and rotation
- Prevent camera clipping with physics checks

## Framework usage

1. Add `ThirdPersonCameraController` to the scene camera.
2. Assign the player transform at runtime with `CameraManager.Instance.BindTarget(player.transform)`.
3. Optionally call `CameraManager.Instance.ApplyPresentation(config)` to copy style defaults.

## Intended game use

Use this for the common 3rd-person work-sim camera.
Keep game-specific behavior such as cutscenes, lock-on, sprint camera shake, or context-sensitive camera modes in game code, not in the framework.
