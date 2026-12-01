using System;
using UnityEngine;

[Serializable]
public class InventoryItem
{
    public InventoryItemMetaData metaData;
    public string Id;

    [SerializeReference]
    public IItemComponent[] components;

    public bool TryGetComponent<T>(out T component)
    {
        foreach (var itemComponent in components)
        {
            if (itemComponent is T targetComponent)
            {
                component = targetComponent;
                return true;
            }
        }

        component = default;
        return false;
    }

    public InventoryItem Clone()

    {
        var copiedComponents = Array.Empty<IItemComponent>();

        if(components != null)
        {
            copiedComponents = new IItemComponent[components.Length];
            for(int i  = 0; i < components.Length; i++)
            {
                IItemComponent component = components[i].Clone();
                copiedComponents[i] = component;
            }
        }
        return new InventoryItem()
        {
            Id = Id,
            metaData = new InventoryItemMetaData()
            {
                name = metaData.name,
                icon = metaData.icon,
                description = metaData.description,
            },
            components = copiedComponents
        };
    }
    public interface IItemComponent
    {
        IItemComponent Clone();
    }
}
