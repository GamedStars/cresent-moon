using Godot;
using System;
using System.Collections.Generic;

public partial class HexMapController : Node
{

    public override void _Ready()
    {
        HexGridMap map;
        map = this.load("fertileValley");
        map.generateGrid();

        this.AddChild(map);
        map.Owner = this;

    }

    private HexGridMap load(string mapName)
    {
        Dictionary<Vector2I, HexType> map = new Dictionary<Vector2I, HexType>{};
        switch (mapName)
        {
            case "fertileValley":
                map = new Dictionary<Vector2I, HexType>
                {
                    {new Vector2I(-3,2), new Plains()},
                    {new Vector2I(-3,1), new Quarry()},
                    {new Vector2I(-2,2), new Wilderness()},
                    {new Vector2I(-2,1), new River()},
                    {new Vector2I(-2,0), new Mountain()},
                    {new Vector2I(-1,1), new Desert()},
                    {new Vector2I(-1,0), new River()},
                    {new Vector2I(-1,-1), new HolySite()},
                    {new Vector2I(0,1), new Wilderness()},
                    {new Vector2I(0,0), new RiverCrossing()},
                    {new Vector2I(0,-1), new Wilderness()},
                    {new Vector2I(1,1), new Wilderness()},
                    {new Vector2I(1,0), new Quarry()},
                    {new Vector2I(1,-1), new River()},
                    {new Vector2I(2,0), new Mountain()},
                    {new Vector2I(2,-1), new Plains()}
                };
                break;
        }
        return new DynamicHexMap(map);
    }

}
