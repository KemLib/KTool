using UnityEngine;
using System;

namespace KTool.Cron
{
    public class ConditionDelegate<T> : Condition
    {
        #region Properties
        public delegate bool CheckConditionDelegate(T state);
        private CheckConditionDelegate method;
        private readonly bool targetResult;
        private T state;
        #endregion

        #region Construction
        internal ConditionDelegate(CheckConditionDelegate method, T state, bool targetResult = true) : base()
        {
            this.method = method;
            this.state = state;
            this.targetResult = targetResult;
        }
        #endregion

        #region Methods
        protected override void OnCheck()
        {
            if (method == null)
            {
                SetComplete();
                state = default;
                return;
            }
            //
            bool result;
            try{
                result = method(state);
            }
            catch(Exception ex)
            {
                Debug.LogException(ex);
                return;
            }
            //
            if (result == targetResult)
            {
                SetComplete();
                method = null;
                state = default;
            }
        }
        #endregion
    }
}
