using System.Collections;
using UnityEngine;

namespace KTool
{
    public class CoroutineManager : MonoBehaviour
    {
        #region Properties
        private const string GAME_OBJECT_NAME = "KTool_CoroutineManager";

        private static CoroutineManager instance;
        public static CoroutineManager Instance => instance;
        #endregion

        #region Unity Event
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null)
                return;
            GameObject go = new(GAME_OBJECT_NAME);
            DontDestroyOnLoad(go);
            instance = go.AddComponent<CoroutineManager>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
        }

        private void Awake()
        {
            if (instance != null && instance.GetEntityId() == GetEntityId())
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (instance != null && instance.GetEntityId() == GetEntityId())
                instance = null;
        }
        #endregion

        #region Coroutine
        public Coroutine Coroutine_Start(IEnumerator enumerator)
        {
            return StartCoroutine(enumerator);
        }
        public void Coroutine_Stop(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }
        public void Coroutine_StopAll()
        {
            StopAllCoroutines();
        }
        #endregion
    }
}
