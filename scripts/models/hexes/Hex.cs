using Godot;
using System;

public partial class Hex : MeshInstance3D
{
    protected HexType hexType;
    protected Vector2I metaPosition;
    protected Label3D label;

    public Hex(HexType hexType, Vector2 position, Vector2I metaPosition)
    {
        this.hexType = hexType;
        this.Position = new Vector3(position.X, 0, position.Y);
        this.metaPosition = metaPosition;
        this.Mesh = GD.Load<Mesh>("res://3dModels/hexes/" + this.hexType.getTextureName() + ".obj");

        this.label = new Label3D();
        this.label.Text = this.getMetaName();
        this.label.Translate(new Vector3(0,0.5f,0));
        this.label.Rotate(new Vector3(1,0,0), UtilityHelpers.degToRad(-45));
        this.label.Rotate(new Vector3(0, 1, 0), UtilityHelpers.degToRad(180));
        this.AddChild(this.label);
        this.label.Visible = false;

    }

    public void toggleLabel()
    {
        this.label.Visible = !this.label.Visible;
    }

    public string getMetaName()
    {
        return $"{this.metaPosition.X}, {this.metaPosition.Y}";
    }

}
