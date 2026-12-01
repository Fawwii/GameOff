using System;
using UnityEngine;

[Serializable]
public class InventoryItemMetaData
{
    public string name;
    public Sprite icon;

    [TextArea]
    public string description;
}
