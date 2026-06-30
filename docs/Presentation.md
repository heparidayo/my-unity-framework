# Presentation

This layer is for keeping mixed-source assets visually coherent in a low-poly 3D work sim.

## What it covers

- Fog and ambient light defaults
- Skybox and reflection settings
- Camera background and FOV defaults
- Shared third-person camera parameters

## Framework guidance

The framework should not own custom art assets. It should only provide the knobs that let a game project unify them.

Recommended workflow:

1. Create a `PresentationConfig` asset under `Resources/Config`.
2. Call `PresentationManager.Instance.ApplyDefaultFromResources()` during bootstrap.
3. Override values in game code only when a level or scene needs a different mood.

## What stays in game code

- Actual shaders and shader graphs
- Material authoring for imported props and characters
- Scene-specific post-processing looks
- Special VFX tied to one level or quest
