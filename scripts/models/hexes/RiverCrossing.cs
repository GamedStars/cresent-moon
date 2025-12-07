public partial class RiverCrossing : HexType
{

    private const int MAX_TEXTURES = 1;
    private static int numInstance = 0;
    private int instanceNum;

    public RiverCrossing() : base("riverCrossing")
    {
        RiverCrossing.numInstance += 1;
        this.instanceNum = RiverCrossing.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % RiverCrossing.MAX_TEXTURES + 1}";
    }

}
