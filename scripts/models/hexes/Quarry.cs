public partial class Quarry : HexType
{

    private const int MAX_TEXTURES = 2;
    private static int numInstance = 0;
    private int instanceNum;

    public Quarry() : base("quarry")
    {
        Quarry.numInstance += 1;
        this.instanceNum = Quarry.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % Quarry.MAX_TEXTURES + 1}";
    }

}
