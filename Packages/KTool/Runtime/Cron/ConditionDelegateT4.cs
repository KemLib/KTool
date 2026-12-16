using UnityEngine;
using System;

namespace KTool.Cron
{
    public class ConditionDelegate<T1, T2, T3, T4> : Condition
    {
        #region Properties
        public delegate bool CheckConditionDelegate(T1 state1, T2 state2, T3 state3, T4 state4);
        private CheckConditionDelegate method;
        private readonly bool targetResult;
        private T1 state1;
        private T2 state2;
        private T3 state3;
        private T4 state4;
        #endregion

        #region Construction
        internal ConditionDelegate(CheckConditionDelegate method, T1 state1, T2 state2, T3 state3, T4 state4, bool targetResult = true) : base()
        {
            this.method = method;
            this.state1 = state1;
            this.state2 = state2;
            this.state3 = state3;
            this.state4 = state4;
            this.targetResult = targetResult;
        }
        #endregion

        #region Methods
        protected override void OnCheck()
        {
            if (method == null)
            {
                SetComplete();
                state1 = default;
                state2 = default;
                state3 = default;
                state4 = default;
                return;
            }
            //
            bool result;
            try{
                result = method(state1, state2, state3, state4);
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
                state1 = default;
                state2 = default;
                state3 = default;
                state4 = default;
            }
        }
        #endregion
    }
}
