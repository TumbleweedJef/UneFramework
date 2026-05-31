using System;
using System.Collections.Generic;
using UnityEngine;

namespace UneFramework
{
    public class SubActor : MonoBehaviour
    {
        [SerializeField] private Actor ownerActor;
        [SerializeField] private List<BaseComponent> componentList = new List<BaseComponent>();

        public Actor OwnerActor => ownerActor;
        public bool IsActive { get; private set; }

        public T GetComp<T>() where T : class, IComponent
        {
            foreach (var comp in componentList)
            {
                if (comp is T typedComp)
                    return typedComp;
            }

            return OwnerActor?.GetComp<T>();
        }

        public void BindOwner(Actor actor)
        {
            ownerActor = actor;
        }

        public void Construct(Actor actor)
        {
            ownerActor = actor;
            IsActive = true;

            var comps = GetComponents<BaseComponent>();
            foreach (var comp in comps)
            {
                if (!componentList.Contains(comp))
                    componentList.Add(comp);
            }

            foreach (var comp in componentList)
                comp.Construct(actor);
        }

        public void BeginPlay()
        {
            foreach (var comp in componentList)
                comp.BeginPlay(ownerActor);
        }

        public void Tick(float deltaTime)
        {
            foreach (var comp in componentList)
                comp.Tick(deltaTime);
        }

        public void Destruction()
        {
            if (!IsActive) return;
            IsActive = false;

            foreach (var comp in componentList)
                comp.Destruction(ownerActor);
        }
    }
}
