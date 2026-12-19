# Observer

`KTool.Observer.ObserverManager` is a DontDestroyOnLoad singleton event bus keyed by `string`.

Supports `Action` with 0–4 typed parameters. Signature must match between `Register` / `Unregister` / `Notify` / `CheckRegister`.

```csharp
using System;
using KTool.Observer;

// Keep a reference — Unregister must use the same delegate instance
Action<int> handler = (int coin) =>
{
    Debug.Log($"Coin: {coin}");
};

ObserverManager.Instance.Register("OnCoinChanged", handler);

// Notify all listeners of that key + signature
ObserverManager.Instance.Notify("OnCoinChanged", 100);

ObserverManager.Instance.Unregister("OnCoinChanged", handler);
```

## Static facade

`KTool.Observer.KToolObserver` is a static wrapper around `ObserverManager.Instance`. Overloads match the instance API (0–4 typed parameters).

```csharp
using System;
using KTool.Observer;

Action<int> handler = (int coin) =>
{
    Debug.Log($"Coin: {coin}");
};

KToolObserver.Register("OnCoinChanged", handler);
KToolObserver.Notify("OnCoinChanged", 100);
KToolObserver.Unregister("OnCoinChanged", handler);

if (KToolObserver.TryRegister("OnCoinChanged", handler))
{
    KToolObserver.TryNotify("OnCoinChanged", 100);
    if (KToolObserver.TryCheckRegister("OnCoinChanged", handler, out bool isRegistered) && isRegistered)
        KToolObserver.TryUnregister("OnCoinChanged", handler);
}
```

When `ObserverManager.Instance` is null:

- `Register` / `Unregister` / `Notify` / `CheckRegister` call `Debug.LogError("ObserverManager is not initialized")`. `CheckRegister` returns `false`; the other methods return without forwarding.
- `TryRegister` / `TryUnregister` / `TryNotify` / `TryCheckRegister` stay silent and return `false`. `TryCheckRegister` also sets `isRegistered` to `false`.

When the manager exists, `Try*` methods forward to the instance API and return `true`. Duplicate register is still ignored by the registry; `TryRegister` still returns `true` if the manager is present.

Notes:

- Duplicate registration of the same delegate is ignored.
- `Register` / `Unregister` / `Notify` / `CheckRegister` signatures must match exactly (e.g. `Action<int>` is not notified by parameterless `Notify`).
- Inline lambdas cannot be unregistered later unless you stored them in a field/variable first.
- `Notify` snapshots the listener list first, so `Register` / `Unregister` inside a callback is safe (new listeners miss this notify; just-removed ones may still run once).
- Listener exceptions are logged and do not stop other listeners.
- Prefer unregister in `OnDisable` / `OnDestroy` to avoid dangling callbacks.
- Singleton: use `ObserverManager.Instance`, or place one in a scene. Extra instances are destroyed in `Awake`.
