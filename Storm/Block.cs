namespace Storm
{
    public enum blockInd : byte
    {
        air = 0,
        stone = 1,
        cobblestone = 2,
        dirt = 3,
        grass = 4,
        oak_planks = 5,
        oak_plant = 6,
        oak = 7,
        foliage = 8,
        glowstone = 9,
        sand = 10,
        stonebricks = 11,
        torch = 12,
        tallgrass = 13,
        lava = 14,
        water = 15
    }

    struct Block
    {
        public string _blockID { get; private set; }
        public float[] _textureCoordinates { get; private set; }
        public int _lightBreak { get; private set; }
        public int _generateLight { get; private set; }

        public Block(string stringID, float[] textureCoord, int lightBreaking, int generatesLight)
        {
            _blockID = stringID;
            _textureCoordinates = textureCoord;
            _lightBreak = lightBreaking;
            _generateLight = generatesLight;
        }
    }
}
