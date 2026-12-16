using System;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine;

namespace KTool.Cron
{
    public class ConditionFunc : Condition
    {
        #region Properties
        private Func<bool> method;
        private readonly bool targetResult;
        #endregion

        #region Construction
        internal ConditionFunc(Func<bool> method, bool targetResult = true) : base()
        {
            this.method = method;
            this.targetResult = targetResult;
        }
        #endregion

        #region Methods
        protected override void OnCheck()
        {
            if(method == null)
            {
                SetComplete();
                return;
            }
            //
            bool result;
            try{
                result = method();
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
            }
        }
        #endregion

        #region Build
        public static Condition Create(Func<bool> checkMethod)
        {
            return new ConditionFunc(checkMethod);
        }
        #endregion
    }
}
