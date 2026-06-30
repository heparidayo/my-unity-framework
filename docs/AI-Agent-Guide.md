# AI Agent Guide

This repository is a Unity framework for a **low-poly 3D work simulation**.
Use the framework for reusable systems and keep gameplay-specific content in the game layer.

## Framework responsibilities

- Scene bootstrap and scene switching
- Resources, data, save, sound, localization, event flow
- Object spawning and pooling
- Shared UI scaffolding
- Third-person camera and presentation defaults

## Game responsibilities

- Quest and work-loop design
- Player actions, tools, jobs, and interactions
- NPC behavior
- Level content
- Imported props, character models, and final art tuning

## Visual direction

The game will use mixed-source low-poly assets.
The framework should help unify them through consistent camera, fog, lighting, and presentation defaults.
Custom shaders belong in the game layer unless the framework needs a reusable hook for them.

## Agent workflow

1. Read `docs/README.md` first.
2. Use the manager pattern already present in `Assets/@Scripts/Managers`.
3. Prefer adding reusable hooks before adding one-off game logic.
4. Keep public API names stable unless a rename is clearly necessary.
5. When adding a scene system or camera feature, document the expected bootstrap path.

## Useful entry points

- `Assets/@Scripts/Managers/CameraManager.cs`
- `Assets/@Scripts/Managers/PresentationManager.cs`
- `Assets/@Scripts/Camera/ThirdPersonCameraController.cs`
- `docs/Camera.md`
- `docs/Presentation.md`

## Suggested bootstrap order

1. Load data
2. Apply presentation defaults
3. Bind the third-person camera target
4. Load the gameplay scene
