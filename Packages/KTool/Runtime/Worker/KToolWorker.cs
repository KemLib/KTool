using System;
using UnityEngine;

namespace KTool.Worker
{
    public static class KToolWorker
    {
        #region Methods
        private static bool TryGetManager(out WorkManager manager, bool logIfMissing)
        {
            manager = WorkManager.Instance;
            if (manager != null)
                return true;
            if (logIfMissing)
                Debug.LogError("WorkManager is not initialized");
            return false;
        }
        #endregion

        #region Register
        public static void Register(string key, Action<WorkHandler> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T>(string key, Action<WorkHandler, T> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2>(string key, Action<WorkHandler, T1, T2> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Register(key, action);
        }
        public static void Register<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Register(key, action);
        }
        #endregion

        #region Unregister
        public static void Unregister(string key, Action<WorkHandler> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T>(string key, Action<WorkHandler, T> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2>(string key, Action<WorkHandler, T1, T2> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        public static void Unregister<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return;
            manager.Unregister(key, action);
        }
        #endregion

        #region Check Register
        public static bool CheckRegister(string key, Action<WorkHandler> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T>(string key, Action<WorkHandler, T> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2>(string key, Action<WorkHandler, T1, T2> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        public static bool CheckRegister<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return false;
            return manager.CheckRegister(key, action);
        }
        #endregion

        #region Notify
        public static WorkState Notify(string key, Action<WorkState> callback, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return null;
            return manager.Notify(key, callback, timeout, frameLimit);
        }
        public static WorkState Notify<T>(string key, T state, Action<WorkState> callback, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return null;
            return manager.Notify(key, state, callback, timeout, frameLimit);
        }
        public static WorkState Notify<T1, T2>(string key, T1 state1, T2 state2, Action<WorkState> callback, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return null;
            return manager.Notify(key, state1, state2, callback, timeout, frameLimit);
        }
        public static WorkState Notify<T1, T2, T3>(string key, T1 state1, T2 state2, T3 state3, Action<WorkState> callback, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return null;
            return manager.Notify(key, state1, state2, state3, callback, timeout, frameLimit);
        }
        public static WorkState Notify<T1, T2, T3, T4>(string key, T1 state1, T2 state2, T3 state3, T4 state4, Action<WorkState> callback, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, true))
                return null;
            return manager.Notify(key, state1, state2, state3, state4, callback, timeout, frameLimit);
        }
        #endregion

        #region Try Register
        public static bool TryRegister(string key, Action<WorkHandler> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T>(string key, Action<WorkHandler, T> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2>(string key, Action<WorkHandler, T1, T2> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        public static bool TryRegister<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Register(key, action);
            return true;
        }
        #endregion

        #region Try Unregister
        public static bool TryUnregister(string key, Action<WorkHandler> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T>(string key, Action<WorkHandler, T> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2>(string key, Action<WorkHandler, T1, T2> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        public static bool TryUnregister<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action)
        {
            if (!TryGetManager(out WorkManager manager, false))
                return false;
            manager.Unregister(key, action);
            return true;
        }
        #endregion

        #region Try Check Register
        public static bool TryCheckRegister(string key, Action<WorkHandler> action, out bool isRegistered)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T>(string key, Action<WorkHandler, T> action, out bool isRegistered)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2>(string key, Action<WorkHandler, T1, T2> action, out bool isRegistered)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2, T3>(string key, Action<WorkHandler, T1, T2, T3> action, out bool isRegistered)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        public static bool TryCheckRegister<T1, T2, T3, T4>(string key, Action<WorkHandler, T1, T2, T3, T4> action, out bool isRegistered)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                isRegistered = false;
                return false;
            }
            isRegistered = manager.CheckRegister(key, action);
            return true;
        }
        #endregion

        #region Try Notify
        public static bool TryNotify(string key, Action<WorkState> callback, out WorkState workState, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                workState = null;
                return false;
            }
            workState = manager.Notify(key, callback, timeout, frameLimit);
            return true;
        }
        public static bool TryNotify<T>(string key, T state, Action<WorkState> callback, out WorkState workState, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                workState = null;
                return false;
            }
            workState = manager.Notify(key, state, callback, timeout, frameLimit);
            return true;
        }
        public static bool TryNotify<T1, T2>(string key, T1 state1, T2 state2, Action<WorkState> callback, out WorkState workState, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                workState = null;
                return false;
            }
            workState = manager.Notify(key, state1, state2, callback, timeout, frameLimit);
            return true;
        }
        public static bool TryNotify<T1, T2, T3>(string key, T1 state1, T2 state2, T3 state3, Action<WorkState> callback, out WorkState workState, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                workState = null;
                return false;
            }
            workState = manager.Notify(key, state1, state2, state3, callback, timeout, frameLimit);
            return true;
        }
        public static bool TryNotify<T1, T2, T3, T4>(string key, T1 state1, T2 state2, T3 state3, T4 state4, Action<WorkState> callback, out WorkState workState, float timeout = -1, int frameLimit = -1)
        {
            if (!TryGetManager(out WorkManager manager, false))
            {
                workState = null;
                return false;
            }
            workState = manager.Notify(key, state1, state2, state3, state4, callback, timeout, frameLimit);
            return true;
        }
        #endregion
    }
}
