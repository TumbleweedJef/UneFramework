using UnityEngine;

namespace UneFramework
{
    public class StartPoint : MonoBehaviour,IStartPoint
    {
        private void Awake()
        {
            GameplayStatics.RegisterStartPoint(this.transform);
        }
    }
}