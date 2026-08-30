using SharpNoise;
using SharpNoise.Builders;
using SharpNoise.Modules;

namespace Storm
{
    internal class ProceduralGeneration
    {
        public static Map<float> GeneratePerlinNoiseMap(int width, int height, double minVal, double maxVal, int seed)
        {
            var noiseSource = new Perlin
            {
                Seed = seed
            };

            var noiseMap = new NoiseMap();
            var noiseMapBuilder = new PlaneNoiseMapBuilder
            {
                DestNoiseMap = noiseMap,
                SourceModule = noiseSource
            };

            noiseMapBuilder.SetDestSize(width, height);
            noiseMapBuilder.SetBounds(minVal, maxVal, minVal, maxVal);
            noiseMapBuilder.Build();

            Map<float> map = noiseMapBuilder.DestNoiseMap;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    map[x, y] = (map[x, y] + 1) / 2f;
                }
            }

            return map;
        }
    }
}
