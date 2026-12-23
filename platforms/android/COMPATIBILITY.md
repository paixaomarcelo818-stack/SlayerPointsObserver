# Android compatibility assessment

Status: **blocked for game integration; standalone UI only**.

This report separates verified device facts from unverified game/loader compatibility. A successful APK build is not evidence that the app can attach to or modify Idle Slayer.

## Device baseline supplied by the user

The Termux diagnostic dated 2026-12-23 reports:

- Android 15 / API 35
- Linux kernel on `aarch64`
- Primary and supported ABI: `arm64-v8a`
- Available at diagnostic time: `pkg`, `git`, `curl`
- Not available at diagnostic time: .NET, Mono, Java, Clang, CMake, Make, Python

These facts describe the phone environment only. They do not reveal the game's Unity backend, package internals, or supported mod-loader path.

## Evidence and compatibility matrix

| Area | Evidence | Status |
|---|---|---|
| Device architecture | User diagnostic reports `arm64-v8a` | Confirmed |
| Android version | User diagnostic reports Android 15 / API 35 | Confirmed |
| Android standalone UI | Native Android project builds a local WebView shell in CI | Build verified; device runtime still untested |
| Official MelonLoader Android ARM64 support | Upstream platform information labels Android ARM64 as WIP, not supported | Blocked |
| Idle Slayer 7.4.4 Android backend | Not established by the supplied diagnostic | Unknown |
| Loader support for this exact game/build | No verified evidence in this repository | Unknown |
| Android gameplay adapter | No implementation exists | Not implemented |
| In-game functionality | No device test or verified hook exists | Not tested |

## Current engineering boundary

The NEXUS Android APK is a standalone demonstration interface. It does not attach to Idle Slayer, inspect game memory, read or write saves, change game files, or apply the displayed multiplier values.

The desktop Hub depends on MelonLoader and Unity IMGUI. Re-targeting a desktop DLL or compiling an APK does not create an Android game integration.

Do not label Android support as Verified and do not enable game modification unless the exact loader, game build, backend, adapter, and runtime behavior have all been independently verified.

## Required gates before gameplay integration

1. Identify the installed game's Android package/build and Unity backend from public or non-sensitive device information.
2. Establish a documented, maintained Android ARM64 loader path and its license.
3. Confirm that the loader supports the exact Idle Slayer build, not merely Android in general.
4. Implement an Android-specific adapter behind an explicit capability interface.
5. Add automated tests for version gating and the unavailable/incompatible states.
6. Test only in a separate, backed-up test environment and record actual device results.
7. Update release notes only after the integration has passed those checks.

## References

- MelonLoader upstream: https://github.com/LavaGang/MelonLoader
- Idle Slayer modding documentation: https://idleslayermoddinghub.co.uk/creating-mods

Last reviewed: 2026-12-23.
