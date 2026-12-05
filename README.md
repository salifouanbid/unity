# ASTRA Unity PC Prototype

This is a separate Unity work repository derived from the NASA submission repository. It is intended for local play and experimentation; it does **not** modify or replace `nasa-space-challenge-2026`.

## Status

The prototype uses Unity built-in primitives so it can be opened and played without downloading art assets. It includes:

- five selectable bodies: Moon, Mars, 101955 Bennu, Europa and Titan;
- a complete vertical-slice mission loop: briefing, exploration, three science scans, extraction and report;
- procedural surface landmarks, three yellow science beacons and a green extraction zone;
- WASD/gamepad surface movement, body-specific movement speeds and body-specific environmental rules;
- energy, oxygen, mission timer, scan progress and a science score;
- bilingual French/English HUD (`F1` switches language);
- gamepad support: left stick, A/action, LB/RB body selection and Start language toggle;
- local body selection and score persistence;
- NASA-derived JSON data copied into `Assets/StreamingAssets/Data`;
- a single bootstrap scene: `Assets/Scenes/AstraPrototype.unity`.

## Open and play

1. Install Unity Hub and a recent Unity LTS editor with the Windows or Linux desktop module.
2. In Unity Hub, choose **Add > Add project from disk** and select this folder.
3. Open `Assets/Scenes/AstraPrototype.unity`.
4. Press **Play**.
5. Use `WASD` or the left stick to move. Press `Space`/A to start, `E`/A near yellow beacons to scan, and return to the green zone after three scans.
6. Use Left/Right or LB/RB in the briefing to select an environment; use `F1`/Start to switch language.
7. To make a PC build, choose **File > Build Settings**, add the open scene, select the desktop target and click **Build**.

## Important limitation

This is a playable vertical slice, not the final 3D production. The real terrains, production character/vehicle assets, audio, animation, multiplayer and advanced save pipeline still need to be built in Unity. The scientific inputs and source links are documented in `NASA_DATA_SOURCES.md`.

## Repository separation

The NASA submission remains in its original local folder and repository. This Unity folder has its own Git history and remote named `origin` pointing to the separate `unity` repository.
