# MainThreadSafe

`KTool.MainThreadSafe.MainThreadManager` marshals work onto the Unity main thread. Bootstraps itself with `[RuntimeInitializeOnLoadMethod]` as a DontDestroyOnLoad singleton (`KTool_MainThreadManager`).

Two paths:

- **`Add`** — enqueue into a `TwiceQueue`, drained in `Update` (next frame / next drain).
- **`Post`** — via `SynchronizationContext` (Unity player loop). On the main thread, runs immediately. If the context is missing, falls back to `Add`.

Supports `Action` with 0–4 typed parameters.

```csharp
using System;
using KTool.MainThreadSafe;

// Queue — runs on the next main-thread Update
MainThreadManager.Add(() => Debug.Log("On main thread"));
MainThreadManager.Add((int coin) => Debug.Log($"Coin: {coin}"), 100);

// Post — sooner when UnitySynchronizationContext is available
MainThreadManager.Post(() => Debug.Log("Posted to main"));
MainThreadManager.Post((int coin) => Debug.Log($"Coin: {coin}"), 100);

// Check current thread
if (MainThreadManager.IsMain)
    Debug.Log("Already on main thread");
```

Advanced — extra producer into the shared drain (enqueue `IAction` yourself; `ActionT0`–`ActionT4` are internal):

```csharp
using KLibStandard.Concurrent.Queue;
using KTool.MainThreadSafe;

IQueueIn<IAction> queue = MainThreadManager.GetNewQueue();
queue?.Enqueue(new MyAction()); // your IAction implementation
```

Notes:

- Manager is created automatically at runtime load; you do not need to place it in a scene.
- `Add` logs an error and skips if the default queue is not initialized yet.
- `GetNewQueue()` returns `null` if called before init.
- `Post` on the main thread invokes immediately (exceptions logged). Off-main uses `SynchronizationContext.Post`; if the context is missing, falls back to `Add` (runs on the next `Update` drain).
- Queued / posted action exceptions are logged and do not stop other work in the same drain / callback.
- Extra manager components are destroyed in `Awake` when an instance already exists.
- Prefer `Add` / `Post` rather than constructing `ActionT0`–`ActionT4` yourself.

| API | Role |
|--|--|
| `MainThreadManager.IsMain` | whether the caller is on the Unity main thread |
| `MainThreadManager.Add(...)` | enqueue (0–4 state args) for the next `Update` drain |
| `MainThreadManager.Post(...)` | run via `SynchronizationContext` (immediate if already on main; falls back to `Add` if context missing) |
| `MainThreadManager.GetNewQueue()` | extra `IQueueIn<IAction>` producer into the shared drain (`null` if not ready) |
| `MainThreadManager.Init` | `[RuntimeInitializeOnLoadMethod]` bootstrap (usually automatic) |
