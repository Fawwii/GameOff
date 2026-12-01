using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class InteractionTracker : ITickable
    {
        public event Action<InteractableObject> TargetChanged;

        private readonly List<InteractableObject> _inRange = new List<InteractableObject>();
        private Transform _player;

        public InteractableObject Target { get; private set; }

        public void Enter(InteractableObject obj, Transform player)
        {
            if (_inRange.Contains(obj))
            {
                return;
            }

            _player = player;
            _inRange.Add(obj);
            Refresh();
        }

        public void Exit(InteractableObject obj)
        {
            if (_inRange.Remove(obj))
            {
                Refresh();
            }
        }

        public void Tick()
        {
            if (_inRange.Count > 1)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            InteractableObject nearest = FindNearest();

            if (ReferenceEquals(nearest, Target))
            {
                return;
            }

            Target = nearest;
            TargetChanged?.Invoke(nearest);
        }

        private InteractableObject FindNearest()
        {
            InteractableObject nearest = null;
            float nearestDistance = float.MaxValue;

            foreach (InteractableObject obj in _inRange)
            {
                float distance = Mathf.Abs(obj.transform.position.x - _player.position.x);
                if (distance < nearestDistance)
                {
                    nearest = obj;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }
    }
}
