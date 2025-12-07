public partial class Wilderness : HexType
{

    private const int MAX_TEXTURES = 4;
    private static int numInstance = 0;
    private int instanceNum;

    public Wilderness() : base("wilderness")
    {
        Wilderness.numInstance += 1;
        this.instanceNum = Wilderness.numInstance;
    }

    protected override string getTextureNumber()
    {
        return $"{this.instanceNum % Wilderness.MAX_TEXTURES + 1}";
    }

}
