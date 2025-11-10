VR Shooting Game - Project Skeleton
==================================

What this zip contains (skeleton)
- Assets/Scripts/ (C# scripts you need)
- Packages/manifest.json (minimal)
- ProjectSettings/ProjectVersion.txt (Unity version set)
- .gitignore
- Instructions to finish the scene in Unity (minimal steps)

Goal
----
Use this skeleton to quickly create the Unity scene on a PC (lab machine or friend's laptop), commit to GitHub, and use Unity Cloud Build to produce the Android APK.

Important: This zip does NOT include binary Unity scene files. These must be created in Unity Editor (about 6 quick clicks). Follow the steps below ON A MACHINE WITH UNITY INSTALLED (use Unity Editor 2022.3.62f3 to match version).

Minimal steps to finish the project (do these on the lab PC)
1. Extract this zip to a folder. Open Unity Hub -> Add -> Select the folder. Open project using Unity 2022.3.62f3.
2. In Unity Editor, create folders (if not present): Assets/Scenes, Assets/Prefabs, Assets/Materials, Assets/Audio.
3. Save the current scene: File -> Save As... -> Assets/Scenes/Main.unity
4. Create Plane -> rename Floor (scale 10,1,10). Create directional light if missing.
5. Install packages: Window -> Package Manager -> Unity Registry.
   - Install: XR Plugin Management, OpenXR Plugin, XR Interaction Toolkit, Input System, TextMeshPro.
6. Add XR Origin: GameObject -> XR -> Room-Scale XR Origin (Action-based) or use XR Interaction Toolkit sample prefab.
7. Create Gun (3D Cube), add XRGrabInteractable and Rigidbody. Create child Muzzle (empty object at barrel tip). Make prefab (drag to Assets/Prefabs).
8. Create Bullet (Sphere), add Rigidbody and the Bullet.cs script. Make prefab.
9. Create Target (Cube), add Target.cs script and Rigidbody (isKinematic true). Make prefab.
10. Create Canvas (World Space) and TextMeshPro object. Position in front of player. Link it to ScoreManager in a new GameObject 'GameManager' with ScoreManager script.
11. Add TargetSpawner to an empty GameObject and set target prefab. Place one Gun prefab in scene for player to pick up.
12. File -> Build Settings -> Add Open Scenes (ensure Main.unity is checked). Save project.
13. Close Unity. Delete Library/ folder from project folder to reduce repo size.
14. Initialize Git repo and push to GitHub (commands below). Use branch 'main'.

Git commands (from project root):
    git init
    git add .
    git commit -m "Initial VR Shooting Game skeleton + scene"
    git branch -M main
    git remote add origin <your-repo-url>
    git push -u origin main

After push: In Unity Cloud Build, link your GitHub repo and set Unity version to 2022.3.62f3, target Android, architecture ARM64. Upload keystore for signing and trigger build.

If you want, I can generate the exact Unity Cloud Build settings page steps after you push the repo. If you get stuck on any step while at the lab PC, paste the error or a screenshot and I'll guide you live.

Good luck — extract this on the lab PC and follow the 13 steps above.
