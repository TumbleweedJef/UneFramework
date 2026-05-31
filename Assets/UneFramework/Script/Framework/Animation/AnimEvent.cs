using UnityEngine;

namespace UneFramework
{
    public class AnimEvent : GameEvent
    {
        public GameObject Source { get; }
        public string EventName { get; }
        public int IntParam { get; }
        public float FloatParam { get; }
        public string StringParam { get; }

        public AnimEvent(GameObject source, string eventName,
            int intParam = 0, float floatParam = 0f, string stringParam = null)
        {
            Source = source;
            EventName = eventName;
            IntParam = intParam;
            FloatParam = floatParam;
            StringParam = stringParam;
        }

        public bool Is(string name) => EventName == name;

        public bool IsFrom(GameObject go) => Source == go;
    }
}
