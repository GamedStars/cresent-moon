public partial class River : HexType
{

    private const int MAX_TEXTURES = 3;
    private static int numInstance = 0;
    private int instanceNum;

    public River() : base("river")
    {
        River.numInstance += 1;
        this.instanceNum = River.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % River.MAX_TEXTURES + 1}";
    }

}
