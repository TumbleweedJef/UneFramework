namespace UneFramework
{
    public abstract class BaseWidget : UneUI
    {
        public UneUI OwnerUI { get; private set; }

        public void Initialize(UneUI owner)
        {
            OwnerUI = owner;
            Construct();
        }

        internal void OnOwnerDestruct()
        {
            OnDestruct();
        }
    }
}
