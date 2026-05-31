
public enum UILayer
{
    Background, // ±≥æ∞≤„
    Normal, // ∆’Õ®≤„
    PopUp, // µØ¥∞≤„
    Tips, // Ã· æ≤„
    Top // ∂•≤„
}

public interface IUIMgr : IMgr
{
    T ShowPanel<T>(string panelName, UILayer layer = UILayer.Normal) where T : IPanel;

    T ShowPanel<T>(UILayer layer = UILayer.Normal) where T : IPanel;

    void HidePanel(string panelName);

    void HidePanel(IPanel panel);

    void DestroyPanel(string panelName);

    void ShowTips(string text);
}
