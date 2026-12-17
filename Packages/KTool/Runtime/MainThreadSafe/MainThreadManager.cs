using UnityEngine;
using System;
using System.Threading;
using KLibStandard.Concurrent.Queue;

namespace KTool.MainThreadSafe
{
    public class MainThreadManager : MonoBehaviour
    {
        #region Properties
        private static readonly string GAME_OBJECT_NAME = "KTool_MainThreadManager";
        private static MainThreadManager instance;
        private static int mainThreadId;
        private static SynchronizationContext unityContext;
        private static TwiceQueue<IAction> queueActions;
        private static IQueueIn<IAction> defaultQueueIn;

        public static bool IsMain => Thread.CurrentThread.ManagedThreadId == mainThreadId;
        #endregion

        #region Methods Unity
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
            mainThreadId = 0;
            unityContext = null;
            queueActions = null;
            defaultQueueIn = null;
        }
        private void Awake()
        {
            if (instance != null && instance.GetEntityId() != GetEntityId())
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        private void OnDestroy()
        {
            if(instance != null && instance.GetEntityId() == this.GetEntityId())
            {
                instance = null;
            }
        }
        private void Update()
        {
            TwiceQueue<IAction> twiceQueue = queueActions;
            if(twiceQueue == null)
                return;
            if(twiceQueue.TryDequeueAll(out var actions))
            {
                foreach(var action in actions)
                {
                    try
                    {
                        action.Execute();
                    }
                    catch(Exception e)
                    {
                        Debug.LogException(e);
                    }
                }
            }
        }
        #endregion

        #region Methods
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Init()
        {
            if(instance != null)
                return;
            //
            mainThreadId = Thread.CurrentThread.ManagedThreadId;
            unityContext = SynchronizationContext.Current; // UnitySynchronizationContext
            queueActions = new();
            defaultQueueIn = queueActions.CreateQueueIn();
            //
            GameObject newGO = new(GAME_OBJECT_NAME);
            DontDestroyOnLoad(newGO);
            instance = newGO.AddComponent<MainThreadManager>();
        }
        public static IQueueIn<IAction> GetNewQueue()
        {
            TwiceQueue<IAction> twiceQueue = queueActions;
            if(twiceQueue == null)
                return null;
            return twiceQueue.CreateQueueIn();
        }
        #endregion

        #region UnityContext
        public static void Post(Action action)
        {
            if (action == null)
                return;
            if (IsMain)
            {
                try{
                    action();
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
                return;
            }
            
            if (unityContext == null)
            {
                Add(action);
                return;
            }
            unityContext.Post(_ => {
                try{
                    action();
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
            }, null);
        }
        public static void Post<T>(Action<T> action, T state)
        {
            if (action == null)
                return;
            if (IsMain)
            {
                try{
                    action(state);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
                return;
            }
            
            if (unityContext == null)
            {
                Add(action, state);
                return;
            }
            unityContext.Post(_ => {
                try{
                    action(state);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
            }, null);
        }
        public static void Post<T1, T2>(Action<T1, T2> action, T1 state1, T2 state2)
        {
            if (action == null)
                return;
            if (IsMain)
            {
                try{
                    action(state1, state2);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
                return;
            }
            
            if (unityContext == null)
            {
                Add(action, state1, state2);
                return;
            }
            unityContext.Post(_ => {
                try{
                    action(state1, state2);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
            }, null);
        }
        public static void Post<T1, T2, T3>(Action<T1, T2, T3> action, T1 state1, T2 state2, T3 state3)
        {
            if (action == null)
                return;
            if (IsMain)
            {
                try{
                    action(state1, state2, state3);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
                return;
            }
            
            if (unityContext == null)
            {
                Add(action, state1, state2, state3);
                return;
            }
            unityContext.Post(_ => {
                try{
                    action(state1, state2, state3);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
            }, null);
        }
        public static void Post<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action, T1 state1, T2 state2, T3 state3, T4 state4)
        {
            if (action == null)
                return;
            if (IsMain)
            {
                try{
                    action(state1, state2, state3, state4);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
                return;
            }
            
            if (unityContext == null)
            {
                Add(action, state1, state2, state3, state4);
                return;
            }
            unityContext.Post(_ => {
                try{
                    action(state1, state2, state3, state4);
                }
                catch(Exception e)
                {
                    Debug.LogException(e);
                }
            }, null);
        }
        #endregion

        #region Queue
        public static void Add(Action action)
        {
            IQueueIn<IAction> queue = defaultQueueIn;
            if(queue == null)
                Debug.LogError("Default queue is not initialized");
            else
                queue.Enqueue(new ActionT0(action));
        }
        public static void Add<T>(Action<T> action, T state)
        {
            IQueueIn<IAction> queue = defaultQueueIn;
            if(queue == null)
                Debug.LogError("Default queue is not initialized");
            else
                queue.Enqueue(new ActionT1<T>(action, state));
        }
        public static void Add<T1, T2>(Action<T1, T2> action, T1 state1, T2 state2)
        {
            IQueueIn<IAction> queue = defaultQueueIn;
            if(queue == null)
                Debug.LogError("Default queue is not initialized");
            else
                queue.Enqueue(new ActionT2<T1, T2>(action, state1, state2));
        } 
        public static void Add<T1, T2, T3>(Action<T1, T2, T3> action, T1 state1, T2 state2, T3 state3)
        {
            IQueueIn<IAction> queue = defaultQueueIn;
            if(queue == null)
                Debug.LogError("Default queue is not initialized");
            else
                queue.Enqueue(new ActionT3<T1, T2, T3>(action, state1, state2, state3));
        }
        public static void Add<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action, T1 state1, T2 state2, T3 state3, T4 state4)
        {
            IQueueIn<IAction> queue = defaultQueueIn;
            if(queue == null)
                Debug.LogError("Default queue is not initialized");
            else
                queue.Enqueue(new ActionT4<T1, T2, T3, T4>(action, state1, state2, state3, state4));
        }
        #endregion
    }
}
