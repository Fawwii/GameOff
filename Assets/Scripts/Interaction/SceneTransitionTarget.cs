using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class SceneTransitionTarget : MonoBehaviour, IItemTarget
    {
        [ValueDropdown(nameof(GetItemIds))]
        [SerializeField] private string _requiredItemId;

        [SerializeField] private string _sceneName;

        [SerializeField] private SceneTransition _transition;

        private bool _triggered;

        public bool TryUseItem(InventoryItem item)
        {
            if (_triggered || item.Id != _requiredItemId)
            {
                return false;
            }

            _triggered = true;
            _transition.ChangeScene(_sceneName);
            return true;
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_requiredItemId) || string.IsNullOrEmpty(_sceneName))
            {
                Debug.LogWarning("SceneTransitionTarget: set the required item and the scene name.", this);
            }
        }

        private static IEnumerable<string> GetItemIds()
        {
            return new string[]
            {
                ItemIds.Key,
            };
        }
    }
}
