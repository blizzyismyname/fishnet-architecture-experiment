# FishNet Architecture Experiment

**An architecture experiment on Unity 6 with FishNet networking.**

> **Status:** Experiment — a snapshot of architecture work around a small multiplayer prototype. It is not a game.

## Purpose

This repository explores how a small multiplayer prototype can be assembled around an explicit architecture:

- assembly definitions that split the code by layer;
- a plain C# composition root with bootstrap entry points and a service locator;
- a networking layer built on FishNet with Multipass (Tugboat for LAN, FishyFacepunch for Steam);
- predicted player movement with a state machine and server reconciliation;
- server-authoritative interaction and health;
- a scope-based UI framework with an MVP main menu.

The gameplay layer stays intentionally small so the experiment can focus on composition, networking, prediction and state handling.

## What the prototype explores

- **Assembly layering** — eight assembly definitions: `FishNetArchitecture.Core`, `.Shared`, `.Utils`, `.Infrastructure`, `.Gameplay`, `.Presenter`, `.View` and `.Root`.
- **Composition root** — `ProjectEntrypoint` runs the project bootstraps (`ServiceLocatorBootstrap`, `FactoriesBootstrap`, `InputBootstrap`, `NetworkingBootstrap`, `UiBootstrap`); scene entry points (`MainMenuSceneEntrypoint`, `PlayerMovementEntrypoint`, `PlayerInteractionEntrypoint`) resolve services and wire scene objects.
- **Networking** — `INetworkService` contracts (`ILANNetworkService`, `ISteamNetworkService`) with a FishNet implementation built on Multipass: `FishNetConnectionService` (connection startup with timeout and host rollback), `SteamLobbyService` (Steam lobbies), `NetworkObjectPool`, `NetworkManagerHandler` and `SceneChanger`.
- **Player controller** — tick-based `Player : NetworkBehaviour` with predicted locomotion driven by a state machine (idle, walk, sprint, crouch, jump, fall), coyote time, jump buffer, configurable movement and camera, and `ReplicateData` / `ReconcileData` for server reconciliation.
- **Interaction** — server-authoritative interaction with instant and delayed interactables, a separate interaction state machine, target resolution and processor contracts.
- **Health** — server-authoritative `HealthController` built on `IDamageable` / `IHealable`.
- **UI** — scope-based window framework (`IUiRootScope`, `IUiScope`, `IUiScopeHierarchy`) and an MVP main menu with host/join flow, settings and escape windows.
- **Async and reactive** — UniTask for async flows and R3 for reactive connection state.

## Project layout

```
Assets/_Project/Scripts/
├── Core/            Context and project context
├── Shared/          Service locator, state machine, factories, UI contracts
├── Utils/           Result type and vector helpers
├── Infrastructure/  Input, networking (FishNet, Steam), pooling, scene management, UI root scope
├── Gameplay/        Player (prediction, FSM, camera, interaction), health, interactables
├── UI/
│   ├── Presenter/   Main menu presenter
│   └── View/        Main menu view and window base
└── Root/            Project and scene entry points, bootstraps, factories, asset registry
```

## Scenes

- `Assets/_Project/Scene/Test/MainMenu_Test.unity` — main menu and host/join flow.
- `Assets/_Project/Scene/Test/PlayerMovement_Test.unity` — player movement, prediction and replication.
- `Assets/_Project/Scene/Test/PlayerInteractor_Test.unity` — player interaction test.

## Tech stack

| | |
| :--- | :--- |
| Engine | Unity **6000.3.26f1** |
| Render pipeline | Universal Render Pipeline 17.3.0 |
| Multiplayer | FishNet (Multipass, Tugboat, FishyFacepunch) and Facepunch.Steamworks, vendored under `Assets/ThirdParty` |
| Input | Input System 1.20.0 |
| UI | uGUI 2.0, TextMesh Pro |
| Libraries | UniTask, R3, NuGetForUnity, SaintsField |

## Running

Open the project with Unity 6000.3.26f1. The test scenes live under `Assets/_Project/Scene/Test/`: `PlayerMovement_Test` and `PlayerInteractor_Test` are enabled in Build Settings, and `MainMenu_Test` contains the main menu and session-start flow. Steam sessions require a running Steam client; LAN sessions use the Tugboat transport.

## Contributions

- Main menu UI — REDIKAN
- Health controller — hoptoad-off
- Other code and scene work in this repository — Blizzy

Third-party libraries, plugins and assets remain the property of their respective authors.
