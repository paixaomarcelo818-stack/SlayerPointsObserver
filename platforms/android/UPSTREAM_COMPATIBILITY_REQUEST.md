# Upstream compatibility request — Idle Slayer 7.4.4

**Status:** Draft only. Not submitted to upstream maintainers.

## Target

- Framework: NextBep / BepInEx Android Launcher
- Upstream repository: https://github.com/NextBep/BepInEx.Android.Launcher
- Suggested title: Compatibility question: Idle Slayer 7.4.4 on Android 15 ARM64

## Message ready to submit

Hello! I'm checking whether NextBep could support **Idle Slayer 7.4.4** on Android ARM64.

Environment and non-invasive observations:
- Device: Motorola Moto G05
- Android: 15 / API 35
- ABI: `arm64-v8a`
- Game package: `com.pabloleban.IdleSlayer`
- Game version: `7.4.4` (versionCode `895`)
- Backend: Unity IL2CPP confirmed from the installed package (`libil2cpp.so` and `global-metadata.dat`)
- Exact Unity version: currently unknown
- No game modification, injection, or runtime hook has been attempted.

Could you clarify:
1. Is this game/version known to be compatible with NextBep / the Android launcher?
2. Are there known blockers for this title or its Unity/IL2CPP build?
3. What non-invasive information would maintainers need to assess compatibility?

I understand that general Android ARM64 + IL2CPP support does not guarantee support for every game. I'm only asking for a compatibility assessment; I will not mark the integration as working unless it is specifically confirmed and tested.

Thank you!

## Submission status

An attempt to create this issue through the connected GitHub integration was rejected with HTTP 403 (`Resource not accessible by integration`). No issue was created upstream. Submit the message above manually through the upstream repository's Issues page if its maintainers accept compatibility questions.

## Evidence needed before implementation

- Maintainer confirmation for this exact game/version, or a documented successful compatibility report.
- Exact Unity version from a reliable package/build source.
- Confirmation of any game-specific launch restrictions that affect loader compatibility.

Until those items are available, keep the NEXUS game adapter disabled and do not claim game connectivity or functional multipliers.
