# Compile Speed Optimizations (2026-03-23)

This project was optimized for faster C# iteration in Unity 6.

## Applied changes

1. Added assembly definitions:
- `Assets/Scripts/CardGame/CardGame.Runtime.asmdef`
- `Assets/Plugins/Demigiant/DOTween/Modules/DOTween.Modules.asmdef`

2. Reduced package load/compile surface by removing unused dependencies from `Packages/manifest.json`:
- `com.unity.cinemachine`
- `com.unity.collab-proxy`
- `com.unity.multiplayer.center`
- `com.unity.test-framework`
- `com.unity.timeline`
- `com.unity.visualscripting`

3. Backup created before package trimming:
- `Packages/manifest.json.bak_compile_speed`

## Verify in Unity

1. Open project and let Unity re-resolve packages.
2. Confirm no compile errors in Console.
3. Change any file under `Assets/Scripts/CardGame/` and compare script recompile time vs before.

## Rollback options

1. Restore full package set:
- Replace `Packages/manifest.json` with `Packages/manifest.json.bak_compile_speed`

2. Remove asmdef split:
- Delete `Assets/Scripts/CardGame/CardGame.Runtime.asmdef`
- Delete `Assets/Plugins/Demigiant/DOTween/Modules/DOTween.Modules.asmdef`

Unity will reimport and return to previous assembly behavior.
