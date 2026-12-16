using UnityEngine;
using System;
namespace KTool.Cron
{
    public class CallbackAction<T> : Callback
    {
        #region Properties
        public delegate void ActionDelegate(T state);
        private ActionDelegate onAction;
        private T state;
        #endregion

        #region Construction
        internal CallbackAction(ActionDelegate onAction, T state) : base()
        {
            this.onAction = onAction;
            this.state = state;
        }
        #endregion

        #region Methods
        protected override void OnComplete()
        {
            if (onAction != null)
            {
                try{
                    onAction(state);
                }
                catch(Exception ex)
                {
                    Debug.LogException(ex);
                }
                onAction = null;
            }
            state = default;
        }
        #endregion
    }
}
