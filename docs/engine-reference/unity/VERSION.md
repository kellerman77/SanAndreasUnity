# Unity Engine: Version Reference

| Field | Value |
|-------|-------|
| **Engine Version** | Unity 2020.3.26f1 (LTS) |
| **Installed at pin time** | NOT DETERMINED: read from `ProjectSettings/ProjectVersion.txt`, no editor was probed |
| **Project Pinned** | 2026-12-27 |

The Unity 6.3 reference that ships with Claude Code Game Studios was left out on
purpose: its APIs and advice do not match this project. For an API, use the 2020.3
manual: https://docs.unity3d.com/2020.3/Documentation/ScriptReference/index.html

## State of this project

- **Rendering:** Built-in Render Pipeline. No URP or HDRP package.
- **Input:** legacy `UnityEngine.Input`. No Input System package.
- **UI:** uGUI and IMGUI (`OnGUI`).
- **Assets:** loaded at runtime by the project's own importers. No Addressables.
- **Networking:** Mirror, in `Assets/MirrorLite`.
- **Tests:** `com.unity.test-framework` 1.1.29 is in the manifest.

Moving any of these to a newer system is a decision for the person, not a cleanup.

## Not available in 2020.3

- C# 9 and later. The compiler is C# 8.
- `UnityEngine.Pool.ObjectPool<T>` (2021.1).
- .NET Standard 2.1 APIs, `Span<T>` among them (2021.2).
- `Object.FindFirstObjectByType` and `FindObjectsByType` (2021.3.18).
- `Awaitable` (2023.1).
- `Rigidbody.linearVelocity` (Unity 6). Use `Rigidbody.velocity`.
