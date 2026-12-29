# Android compatibility assessment

Status: **blocked / research only**. This document records platform evidence; it does not claim that an Android mod or APK exists.

## Device baseline observed

The Termux diagnostic supplied for the development device reports:

- Android 15, API 35
- Linux kernel on `aarch64`
- Primary and supported ABI: `arm64-v8a`
- Termux currently has `pkg`, `git`, and `curl`
- .NET, Mono, Java, Clang, CMake, Make, and Python were not present at the time of the report

These values describe the device environment only. They do not identify the game's Unity backend, package layout, or native loading capability.

## Game version target

- Target release: **Idle Slayer 7.4.5**
- Reported Android versionCode: **896** (independent app-version tracker; confirm against the installed package before relying on it)
- Release date reported by the tracker: **2026-12-26**
- Google Play release notes list a Skylight Spirits quest adjustment, updated translations, and a Slayer Points/Jewels of Soul counting fix.
- The repository marks 7.4.5 as **KnownTargetUnverified**. This identifies the version being investigated; it is not a compatibility approval.

References:
- Google Play listing: https://play.google.com/store/apps/details?id=com.pabloleban.IdleSlayer
- Version history tracker: https://appdashboard.app/app/com.pabloleban.IdleSlayer

## Loader/platform evidence

The official LavaGang MelonLoader repository currently labels Android ARM64 as **Work in Progress (WIP)** in its platform compatibility table. It does not list Android ARM64 as a supported/compatible target.

An Android-oriented MelonLoader fork exists in the wider ecosystem, but its existence alone does not establish compatibility with Idle Slayer, the installed game build, or this project's mod. No fork binaries, installers, private game files, or third-party patches are included here.

The desktop Hub depends on MelonLoader and Unity IMGUI. A desktop DLL cannot be treated as an Android plugin by changing its target framework or rebuilding it for ARM64.

## Compatibility matrix

| Area | Current evidence | Status |
|---|---|---|
| Device CPU ABI | `arm64-v8a` confirmed by user diagnostic | Confirmed |
| Android API | API 35 / Android 15 confirmed | Confirmed |
| Official MelonLoader Android ARM64 | Upstream labels Android ARM64 WIP | Blocked |
| Idle Slayer 7.4.5 Android package versionCode | 896 reported by an independent tracker; local package not rechecked in this update | Provisional |
| Idle Slayer 7.4.5 Android backend | Not established by this diagnostic | Unknown |
| Supported Android game-loader path | No verified path for this exact game/build | Unknown |
| Native Android UI shell | Can be developed independently of game integration | Feasible as a separate app |
| Runtime game integration | No Android adapter or verified hook exists in this repository | Not implemented |
| APK / gameplay test | No APK and no device gameplay test | Not available |

## Engineering decision

Do not create or publish an APK that claims to modify Idle Slayer yet. Do not mark Android compatibility as Verified. Keep `CanModifyGame` disabled unless both the integration mechanism and exact game-version compatibility are independently verified.

The next safe engineering milestone is a standalone Android shell/prototype that:
1. displays device and project status;
2. stores user interface preferences locally, without reading or changing game data;
3. clearly reports that game integration is unavailable;
4. keeps game-integration code behind an interface that has no implementation until a supported Android path is verified.

## Verification gates before any game integration

- Confirm the installed package versionName and versionCode from the device; do not rely solely on a third-party tracker.
- Establish the installed game's backend and exact build using information the user can safely provide, without collecting account credentials or save files.
- Confirm a loader's documented Android ARM64 support and licensing.
- Confirm compatibility with the exact Idle Slayer build and Unity backend.
- Add an Android-specific adapter and automated tests.
- Test on a separate, backed-up test environment before considering any release.
- Keep all claims in README and release notes aligned with actual test evidence.

## References

- MelonLoader upstream: https://github.com/LavaGang/MelonLoader
- MelonLoader platform compatibility page: https://thunderstore.io/c/vellum/p/LavaGang/MelonLoader/
- Idle Slayer modding documentation (desktop-oriented): https://idleslayermoddinghub.co.uk/creating-mods

Last assessed: 2026-12-29.
