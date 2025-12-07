public partial class Plains : HexType
{
    
    private const int MAX_TEXTURES = 2;
    private static int numInstance = 0;
    private int instanceNum;

    public Plains() : base("plains")
    {
        Plains.numInstance += 1;
        this.instanceNum = Plains.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % Plains.MAX_TEXTURES + 1}";
    }

}
