# Copilot instructions for My Unity Framework

- Target Unity 6000.3.2f1 and .NET Standard 2.1.
- Preserve the existing manager-driven architecture under `Assets/@Scripts/Managers`, `Controllers`, `Data`, `UI`, `Scenes`, and `Utils`.
- Treat `CameraManager`, `PresentationManager`, and `ThirdPersonCameraController` as reusable framework systems for the low-poly 3D work sim.
- Reuse `Singleton<T>`, `Utils.GetOrAddComponent`, and extension helpers before adding new abstractions.
- Keep public API names stable unless a change is explicitly requested; the existing `BaseSecne` class name is intentional for compatibility.
- Keep the documentation in `docs/` aligned with framework changes.
- Keep `docs/AI-Agent-Guide.md` and the related camera/presentation docs in sync with any workflow changes.
- Treat asset files and `.meta` files as paired resources; preserve both when moving or editing Unity content.
- Prefer small, behavior-preserving edits over broad refactors.
