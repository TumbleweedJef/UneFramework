using UneFramework;
using UnityEngine;

public interface IPanel
{
    void Show();
    void Hide();
    void SetVisibility(EUIVisibility visibility);
    EUIVisibility Visibility { get; }
    GameObject gameObject { get; }
}
