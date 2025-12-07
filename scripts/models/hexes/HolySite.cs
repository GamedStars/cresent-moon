public partial class HolySite : HexType
{

    private const int MAX_TEXTURES = 1;
    private static int numInstance = 0;
    private int instanceNum;

    public HolySite() : base("holySite")
    {
        HolySite.numInstance += 1;
        this.instanceNum = HolySite.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % HolySite.MAX_TEXTURES + 1}";
    }

}
