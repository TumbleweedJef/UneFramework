namespace UneFramework
{
    public abstract class BasePanel : UneUI, IPanel
    {
        protected IUIMgr uiMgr;

        protected override void OnConstruct()
        {
            base.OnConstruct();
            uiMgr = GameMode.GetMgrSafe<IUIMgr>();
        }

        public override void Show()
        {
            base.Show();
            OnShow();
        }

        public override void Hide()
        {
            base.Hide();
            OnHide();
        }

        protected virtual void OnShow() { }
        protected virtual void OnHide() { }
    }
}
