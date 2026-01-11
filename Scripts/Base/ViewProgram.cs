using UnityEngine;

namespace Project.Base
{
    public class ViewProgram<T> : BaseProgram
        where T : BaseView
    {
        [SerializeField] T view;
        public virtual T View => this.view;
        public override bool Available => this.view;

        protected override void OnDestroy()
        {
            base.OnDestroy();
            this.view = default;
        }
    }
}