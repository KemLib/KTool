using System.Collections.Generic;
using UnityEngine;

namespace KTool.Cron
{
    internal class CronManager : MonoBehaviour
    {
        #region Properties
        private const string GAME_OBJECT_NAME = "KTool_CronManager";

        private static CronManager instance;
        internal static CronManager Instance => instance;

        private List<CronObject> crons = new();
        #endregion

        #region Unity Event
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null)
                return;
            GameObject go = new(GAME_OBJECT_NAME);
            DontDestroyOnLoad(go);
            instance = go.AddComponent<CronManager>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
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
        private void Update()
        {
            Cron_Update();
        }
        private void OnDestroy()
        {
            if (instance != null && instance.GetEntityId() == GetEntityId())
                instance = null;
        }
        #endregion

        #region Methods

        #endregion Method

        #region Cron
        private void Cron_Update()
        {
            int index = 0;
            while (index < crons.Count)
            {
                CronObject cron = crons[index];
                cron.Update();
                if (cron.IsComplete)
                    crons.RemoveAt(index);
                else
                    index++;
            }
        }
        internal bool Cron_Add(CronObject cron)
        {
            if (cron == null || cron.IsComplete)
                return false;
            if(crons.Contains(cron))
                return false;
            cron.Update();
            if (cron.IsComplete)
                return true;
            crons.Add(cron);
            return true;
        }
        #endregion
    }
}
