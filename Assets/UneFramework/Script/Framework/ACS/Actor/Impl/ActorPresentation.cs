using UnityEngine;

namespace UneFramework
{
    [System.Serializable]
    public class ActorPresentation
    {
        [SerializeField] private Animator mAnimator;
        [SerializeField] private AnimEventRelay mAnimEventRelay;

        public Animator Animator => mAnimator;
        public AnimEventRelay AnimEventRelay => mAnimEventRelay;

        public bool HasAnimator => mAnimator != null;

        public ActorPresentation(GameObject root)
            : this(root, null) { }

        public ActorPresentation(GameObject root, Animator existingAnimator)
        {
            mAnimator = existingAnimator != null ? existingAnimator : root.GetComponentInChildren<Animator>();
            mAnimEventRelay = mAnimator != null
                ? mAnimator.gameObject.GetOrAddComponent<AnimEventRelay>()
                : null;
        }
    }

    internal static class GameObjectExtensions
    {
        public static T GetOrAddComponent<T>(this GameObject go) where T : Component
        {
            var comp = go.GetComponent<T>();
            return comp != null ? comp : go.AddComponent<T>();
        }
    }
}
