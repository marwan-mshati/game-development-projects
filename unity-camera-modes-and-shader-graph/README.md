# Unity: camera modes, physics interaction and Shader Graph

Individual graphics assignment (Unity 6, URP): a 3D environment explored with a single player controller that supports three camera modes, physics interaction and script-driven Shader Graph materials.

| File | What it does |
|---|---|
| `Assets/Scripts/PlayerController.cs` | Movement with sprint and jump. Three camera modes switched with keys 1/2/3 (first person, third person, top-down), with separate mouse-look for each. Top-down zoom presets (8/9/0) and a light toggle (F). Pushes rigidbodies tagged `PushAble` with an impulse from `OnControllerColliderHit` |
| `Assets/Scripts/Particles.cs` | A trigger zone that plays a particle system and shows a timed on-screen message |
| `Assets/Scripts/ChangingColor.cs` | Changes an exposed Shader Graph colour property on a material instance at runtime (key X) |
| `Assets/Materials and shaders/*.shadergraph` | Two Shader Graph materials I authored (an animated colour-change shader and a static one) |

The scene, models, animations and baked lighting depend on licensed Asset Store packs and are not included.
