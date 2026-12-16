using UnityEngine;

namespace KTool.Cron
{
    public class ConditionAsyncOperation : Condition
    {
        #region Properties
        private const float TARGET_PROGRESS = 0.9f;

        private AsyncOperation asyncOperation;
        #endregion

        #region Construction
        internal ConditionAsyncOperation(AsyncOperation asyncOperation) : base()
        {
            this.asyncOperation = asyncOperation;
        }
        #endregion

        #region Methods
        protected override void OnCheck()
        {
            if (asyncOperation == null)
            {
                SetComplete();
                return;
            }
            //
            if (asyncOperation.allowSceneActivation)
            {
                if (asyncOperation.isDone)
                {
                    SetComplete();
                    asyncOperation = null;
                }
            }
            else
            {
                if (asyncOperation.isDone || asyncOperation.progress >= TARGET_PROGRESS)
                {
                    SetComplete();
                    asyncOperation = null;
                }
            }
        }
        #endregion

        #region Build
        public static Condition Create(AsyncOperation asyncOperation)
        {
            return new ConditionAsyncOperation(asyncOperation);
        }
        #endregion
    }
}
