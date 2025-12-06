using Godot;
using System;

public abstract partial class HexType
{
    protected string type;

    protected HexType(string type)
    {
        this.type = type;
    }

    protected abstract string getTextureNumber();

    public string getTextureName()
    {
        return $"{this.getType()}{this.getTextureNumber()}";
    }

    private string getType()
    {
        return this.type;
    } 
}
