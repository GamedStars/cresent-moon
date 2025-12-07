using Godot;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;

public partial class DynamicHexMap : HexGridMap
{
    protected Dictionary<Vector2I, HexType> mapData;

    public DynamicHexMap(Dictionary<Vector2I, HexType> mapData)
    {
        this.mapData = mapData;
    }

    public override void generateGrid()
    {
        foreach (var entry in  this.mapData)
        {
            Hex hex = new Hex(entry.Value, metaToReal(entry.Key), entry.Key);
            
            this.AddChild(hex);
            hex.Owner = this;

            hex.toggleLabel();
        }
    }
}
