public partial class Mountain : HexType
{

    private const int MAX_TEXTURES = 2;
    private static int numInstance = 0;
    private int instanceNum;

    public Mountain() : base("mountain")
    {
        Mountain.numInstance += 1;
        this.instanceNum = Mountain.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % Mountain.MAX_TEXTURES + 1}";
    }

}
