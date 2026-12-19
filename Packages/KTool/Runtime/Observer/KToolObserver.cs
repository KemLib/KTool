using System;
using UnityEngine;

namespace KTool.Observer
{
    public static class KToolObserver
    {
        #region Methods
        private static bool TryGetManager(out ObserverManager manager, bool logIfMissing)
        {
            manager = ObserverManager.Instance;
            if (manager != null)
                return true;
            if (logIfMissing)
                Debug.LogError("ObserverManager is not initialized");
            return false;
        }
        #endregion

        #region Register
        public static void Register(string key, Action action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T>(string key, Action<T> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2>(string key, Action<T1, T2> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2, T3>(string key, Action<T1, T2, T3> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Register(key, action);
        }
        #endregion

        #region Unregister
        public static void Unregister(string key, Action action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T>(string key, Action<T> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2>(string key, Action<T1, T2> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2, T3>(string key, Action<T1, T2, T3> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        #endregion

        #region Check Register
        public static bool CheckRegister(string key, Action action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T>(string key, Action<T> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2>(string key, Action<T1, T2> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2, T3>(string key, Action<T1, T2, T3> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        #endregion

        #region Notify
        public static void Notify(string key)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Notify(key);
        }
        public static void Notify<T>(string key, T state)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Notify(key, state);
        }
        public static void Notify<T1, T2>(string key, T1 state1, T2 state2)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Notify(key, state1, state2);
        }
        public static void Notify<T1, T2, T3>(string key, T1 state1, T2 state2, T3 state3)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Notify(key, state1, state2, state3);
        }
        public static void Notify<T1, T2, T3, T4>(string key, T1 state1, T2 state2, T3 state3, T4 state4)
        {
            if (!TryGetManager(out ObserverManager manager, true))
                return;
            manager.Notify(key, state1, state2, state3, state4);
        }
        #endregion

        #region Try Register
        public static bool TryRegister(string key, Action action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T>(string key, Action<T> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2>(string key, Action<T1, T2> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2, T3>(string key, Action<T1, T2, T3> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        #endregion

        #region Try Unregister
        public static bool TryUnregister(string key, Action action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T>(string key, Action<T> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2>(string key, Action<T1, T2> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2, T3>(string key, Action<T1, T2, T3> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        #endregion

        #region Try Check Register
        public static bool TryCheckRegister(string key, Action action, out bool isRegistered)
        {
            if (!TryGetManager(out ObserverManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T>(string key, Action<T> action, out bool isRegistered)
        {
            if (!TryGetManager(out ObserverManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2>(string key, Action<T1, T2> action, out bool isRegistered)
        {
            if (!TryGetManager(out ObserverManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2, T3>(string key, Action<T1, T2, T3> action, out bool isRegistered)
        {
            if (!TryGetManager(out ObserverManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2, T3, T4>(string key, Action<T1, T2, T3, T4> action, out bool isRegistered)
        {
            if (!TryGetManager(out ObserverManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        #endregion

        #region Try Notify
        public static bool TryNotify(string key)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Notify(key);
            return true;
        }
        public static bool TryNotify<T>(string key, T state)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Notify(key, state);
            return true;
        }
        public static bool TryNotify<T1, T2>(string key, T1 state1, T2 state2)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Notify(key, state1, state2);
            return true;
        }
        public static bool TryNotify<T1, T2, T3>(string key, T1 state1, T2 state2, T3 state3)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Notify(key, state1, state2, state3);
            return true;
        }
        public static bool TryNotify<T1, T2, T3, T4>(string key, T1 state1, T2 state2, T3 state3, T4 state4)
        {
            if (!TryGetManager(out ObserverManager manager, false))
                return false;
            manager.Notify(key, state1, state2, state3, state4);
            return true;
        }
        #endregion
    }
}
