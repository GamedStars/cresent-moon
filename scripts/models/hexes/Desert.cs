public partial class Desert : HexType
{

    private const int MAX_TEXTURES = 1;
    private static int numInstance = 0;
    private int instanceNum;

    public Desert() : base("desert")
    {
        Desert.numInstance += 1;
        this.instanceNum = Desert.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % Desert.MAX_TEXTURES + 1}";
    }

}
