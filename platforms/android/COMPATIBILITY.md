# Android compatibility assessment

Status: **blocked for game integration; standalone UI only**.

This report separates facts confirmed from the installed game package from unverified loader compatibility. A successful APK build is not evidence that the app can attach to or modify Idle Slayer.

## Device and game baseline observed on 2026-12-23

The user supplied read-only diagnostics from the device and Brevent:

- Device: Android 15 / API 35, Linux kernel on `aarch64`.
- Supported game ABI: `arm64-v8a`.
- Game package: `com.pabloleban.IdleSlayer`.
- Game version: `7.4.4`, versionCode `895`.
- Package reports minSdk 32 and targetSdk 36.
- Game backend: **Unity IL2CPP**, confirmed by `libil2cpp.so` and `global-metadata.dat`.
- Native libraries are in `split_config.arm64_v8a.apk`: `libunity.so` (23,591,696 bytes) and `libil2cpp.so` (84,716,496 bytes).
- Base APK contains `assets/bin/Data/Managed/Metadata/global-metadata.dat` (12,655,972 bytes), `data.unity3d`, `boot.config`, and `ScriptingAssemblies.json`.
- IL2CPP metadata header begins `AF 1B B1 FA`; its metadata format version field is `0x27` (39 decimal). **This is not the Unity Editor/runtime version.**
- `ScriptingAssemblies.json` lists `Assembly-CSharp.dll` and Unity modules, but the APK ZIP listing did not show a standalone `Assembly-CSharp.dll` file. This is consistent with IL2CPP packaging; it does not provide the managed assembly needed for a normal desktop MelonLoader build.
- Attempts to identify the exact Unity version from `boot.config`, `data.unity3d`, and simple strings scans did not establish it. The exact Unity version remains **unknown**.

These facts describe the installed package. They do not establish a supported Android mod-loader path.

## On-device standalone UI smoke test (2026-12-23)

The user installed and opened the generated NEXUS Slayer Control Center v2.5.0 debug APK on the reported Moto G05 (Android 15 / API 35 / ARM64). A user-provided screenshot shows the NEXUS interface rendered, including its explicit **PROTÓTIPO / Modo demonstração** label and the status **Jogo: não conectado** / **Integração: não implementada**.

Result:
- Standalone APK installation and launch: **observed successful**.
- Local WebView interface rendering: **observed successful**.
- Crash-free operation beyond the captured screen/session: **not established**.
- Idle Slayer process connection, game data access, gameplay adapter, and multiplier effects: **not implemented and not tested**.

This is an on-device UI smoke test only. It does not change the game-integration status above.

## Evidence and compatibility matrix

| Area | Evidence | Status |
|---|---|---|
| Device architecture | `arm64-v8a` reported by device diagnostic and game split | Confirmed |
| Android version | Android 15 / API 35 | Confirmed |
| Game package/build | `com.pabloleban.IdleSlayer`, 7.4.4 / 895 | Confirmed |
| Game backend | IL2CPP native library and metadata present | Confirmed |
| Exact Unity version | Not found in inspected metadata/config/string scans | Unknown |
| Managed `Assembly-CSharp.dll` file | Listed in scripting assembly manifest; no standalone DLL found in APK listing | Not available as a normal managed file |
| Official MelonLoader Android ARM64 support | Upstream platform information labels Android ARM64 WIP | Blocked / unsupported |
| Loader support for this exact game/build | No verified evidence | Unknown |
| Android platform contract adapter | `AndroidPlatformAdapter` reports ARM64 capabilities, delegates settings persistence/version detection, and is hard-coded to `DetectionOnly` | Implemented; not a gameplay adapter |
| Android gameplay adapter | No game-specific runtime adapter exists | Not implemented |
| In-game functionality | No device integration test or verified adapter | Not tested |

## Current engineering boundary

The NEXUS Android APK is a standalone demonstration interface. It does not attach to Idle Slayer, inspect or alter game memory, read or write saves, change game files, or apply displayed multiplier values.

The existing desktop Hub depends on MelonLoader and Unity IMGUI. Re-targeting a desktop DLL or compiling an APK does not create an Android IL2CPP integration. The presence of IL2CPP libraries alone does not make a loader compatible.

Do not label Android support as Verified and do not enable game modification unless a documented loader path for this exact game/build, a legitimate adapter, and runtime behavior have all been independently verified.

## Required gates before any integration claim

1. Establish a documented, maintained Android ARM64 loader path and its license.
2. Confirm that the loader supports Idle Slayer 7.4.4 and this IL2CPP build, not merely Android in general.
3. Implement an Android platform contract adapter behind the explicit capability interface; keep it in `DetectionOnly` until a separate game-specific runtime adapter is proven.
4. Add automated tests for version gating and unavailable/incompatible states.
5. Test in an appropriate separate test environment and record actual device results.
6. Keep README and release notes aligned with evidence; do not claim gameplay effects based on UI controls or CI builds.

## Candidate loader research (not yet validated for this game)

Research refreshed on 2026-12-23 against the projects' published documentation:

- **NextBep / BepInEx Android Launcher** documents Android 9+ (API 28+) and `arm64-v8a` requirements, and targets Unity IL2CPP games. The reported Moto G05 platform and the inspected Idle Slayer package meet those broad platform/backend prerequisites. NextBep explicitly warns that it does not work with every Android game; its FAQ excludes games with anti-cheat protection. No published evidence located in this review confirms Idle Slayer 7.4.4 as a supported game. Therefore this remains a **candidate only**, not a recommendation to install or an integration path verified for this title.
- **FusionCore** describes itself as an Android Unity IL2CPP framework based on a custom BepInEx Fusion fork; it does not provide LemonLoader/MelonLoader support. Its project documentation requests game name/version, Android package, and Unity version for support consideration, while making no guarantee of support. No game-specific confirmation for Idle Slayer 7.4.4 was located.
- The exact Unity version and game-specific loader compatibility remain unknown. The game's IL2CPP metadata format version `0x27` is not a Unity version and cannot be used as a substitute.

### Compatibility decision

| Requirement | Current evidence | Decision |
|---|---|---|
| Android 9+ / API 28+ | Device is Android 15 / API 35 | Meets general prerequisite |
| ARM64 | Device/game split are arm64-v8a | Meets general prerequisite |
| Unity IL2CPP | `libil2cpp.so` and metadata confirmed | Meets general prerequisite |
| Game-specific support | No verified Idle Slayer 7.4.4 support statement or successful test | **Unverified** |
| Anti-cheat / other launch restrictions | Not established from current evidence | **Unknown** |
| Exact Unity version | Not established | **Unknown** |

**Engineering decision:** do not add a loader, runtime bridge, or game adapter based solely on broad platform support. Keep the NEXUS game capability disabled and the Android adapter in `DetectionOnly`. The next legitimate evidence needed is a game-specific compatibility confirmation from the framework maintainers and a documented, non-destructive test result for this exact game build. Until then, the standalone NEXUS UI remains the only verified Android functionality.

Research references:
- NextBep getting started: https://nextbep.github.io/guide/getting-started
- NextBep FAQ: https://nextbep.github.io/guide/faq
- NextBep Android launcher: https://github.com/NextBep/BepInEx.Android.Launcher
- FusionCore compatibility/configuration: https://github.com/All-Of-Us-Mods/FusionCore


## References

- MelonLoader upstream: https://github.com/LavaGang/MelonLoader
- Idle Slayer modding documentation: https://idleslayermoddinghub.co.uk/creating-mods

Last reviewed: 2026-12-23.
