using Godot;
using System;

public abstract partial class HexGridMap : Node3D
{

    protected const float circumcircleRadius = 1.00f;
    protected float heightBetweenHexes = (float) Math.Sqrt(3) * circumcircleRadius;
    protected float widthBetweenHexes = (float) (circumcircleRadius * 1.5);

    public abstract void generateGrid();

    protected Hex buildHex(HexType hexType, Vector2I metaPosition)
    {
        return new Hex(hexType, metaToReal(metaPosition), metaPosition);
    }

    protected Vector2 metaToReal(Vector2I metaPosition)
    {
        Vector2 tileCoords = Vector2.Zero;
        tileCoords.X = metaPosition.X * widthBetweenHexes * -1;
        tileCoords.Y = metaPosition.Y * heightBetweenHexes;
        tileCoords.Y += metaPosition.X * (heightBetweenHexes / 2);
        return tileCoords;
    }

}
