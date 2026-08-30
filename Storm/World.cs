using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using SharpNoise;
using SharpNoise.Builders;
using SharpNoise.Modules;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Policy;
using System.Windows;

namespace Storm
{
    class World
    {
        public const int chunksInW = 1024;
        public const int chunksInH = 32;

        public const int chunkLineBlocks = 16;

        public const float dayCycleInSeconds = 600;
        public static float thatTime;
        public static int light = 0;

        public static int Seed;

        public const int lightQuality = 8;

        public static Chunk[,] chunks = new Chunk[chunksInW, chunksInH];
        public static Vector2i[,] idOfUsingChunks;

        struct Camera
        {
            public Vector2 position;
            public float size;
        }
        
        public class Game : GameWindow
        {
            BodyPhysics2D player;
            Camera mainCamera;
            static Vector2i lastPlayerPos;

            //FPS
            float frameTime = 0f;
            public int fps;

            //TEXTURES
            float[] textureCord = { 0,1, 1,1, 1,0, 0,0 };
            float[] bCord = { 0f, 0f, 0f, 1f, 0f, 0f, 1f, 1f, 0f, 0f, 1f, 0f };
            Texture2D blocksTextures;
            Texture2D sunAndMoon;

            //OTHER
            public static Block[] blockTypes = new Block[256];

            private static blockInd setBlock = (blockInd)1;
            public static Vector2i MousePos;
            float koef;
            float CS;
            private static Vector2i ScreenSize;

            static float degOfTime;

            private float GetMaxValueOfMassive(Type massive)
            {
                Array arrayofmassive = (Enum.GetValues(massive));
                float max = Convert.ToSingle(arrayofmassive.GetValue(0));
                foreach (var value in arrayofmassive)
                {
                    if (Convert.ToSingle(value) > max) max = Convert.ToSingle(value);
                }
                return max;
            }

            private Vector2 GetMinusPlusPos(Vector2 Number, float MaxInX, float MaxInY, float MultiplierX, float MultiplierY)
            {
                float ToPlusX = MaxInX / 2;
                float ToPlusY = MaxInY / 2;

                Vector2 newPosition = new Vector2((-MultiplierX) * ((ToPlusX) - Number.X), (-MultiplierY) * ((ToPlusY) - Number.Y));

                return newPosition;
            }

            private void Texture_Init()
            {
                blocksTextures = new Texture2D(textureCord, "textures/blocks.png");
                sunAndMoon = new Texture2D(textureCord, "textures/SunAndMoon.png");
            }

            private void Blocks_Init()
            {
                int[] blocksLightRemove = new int[(int)GetMaxValueOfMassive(typeof(blockInd)) + 1];
                Console.WriteLine(blocksLightRemove.Length);

                blocksLightRemove[(int)blockInd.air] = 0;
                blocksLightRemove[(int)blockInd.cobblestone] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.dirt] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.foliage] = (int)Math.Ceiling((double)lightQuality / 16);
                blocksLightRemove[(int)blockInd.grass] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.oak] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.oak_planks] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.oak_plant] = (int)Math.Ceiling((double)lightQuality / 32);
                blocksLightRemove[(int)blockInd.glowstone] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.sand] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.stonebricks] = (int)Math.Ceiling((double)lightQuality / 8);
                blocksLightRemove[(int)blockInd.torch] = 0;
                blocksLightRemove[(int)blockInd.tallgrass] = (int)Math.Ceiling((double)lightQuality / 32);
                blocksLightRemove[(int)blockInd.lava] = (int)Math.Ceiling((double)lightQuality / 16);
                blocksLightRemove[(int)blockInd.water] = (int)Math.Ceiling((double)lightQuality / 16);

                int[] blocksLightGenerate = new int[(int)GetMaxValueOfMassive(typeof(blockInd)) + 1];
                Console.WriteLine(blocksLightRemove.Length);

                blocksLightGenerate[(int)blockInd.lava] = lightQuality;
                blocksLightGenerate[(int)blockInd.glowstone] = lightQuality;
                blocksLightGenerate[(int)blockInd.torch] = lightQuality / 2;

                foreach (var item in Enum.GetValues(typeof(blockInd)))
                {
                    int nvalue = Convert.ToInt32(item);

                    //16 = count of blocks in side of square of texture | 16 = количество блоков в одной стороне квадрата текстуры
                    int y = nvalue / 16;
                    int x = nvalue - (16 * y);
                    float blockSideInTexture = 1f / 16f;

                    blockTypes[nvalue] = new Block("Storm_Blocks_" + Enum.GetName(typeof(blockInd), nvalue), new float[8] { blockSideInTexture * x, blockSideInTexture * (y + 1), blockSideInTexture * (x + 1), blockSideInTexture * (y + 1), blockSideInTexture * (x + 1), blockSideInTexture * y, blockSideInTexture * x, blockSideInTexture * y }, lightBreaking:blocksLightRemove[nvalue], generatesLight: blocksLightGenerate[nvalue]);                    
                    Console.WriteLine("Block [Storm_Blocks_" + Enum.GetName(typeof(blockInd), nvalue) + "] (" + nvalue + ") now is loaded");
                }
            }

            public blockInd[,] GenerateChunk(Vector2i chunkPos, int[] heights, bool[] tallGrass)
            {
                blockInd[,] blocks = new blockInd[chunkLineBlocks, chunkLineBlocks];

                int dirtBlocks = 4;
                int minHeight = 0;

                for (int x = 0; x < chunkLineBlocks; x++)
                {
                    int ThatHeight = heights[x] + minHeight;

                    for (int y = 0; y < chunkLineBlocks; y++)
                    {
                        blocks[x, y] = blockInd.air;

                        Vector2i blockGlobalPos = new Vector2i(chunkPos.X + x, chunkPos.Y + y);

                        if (tallGrass[x] && blockGlobalPos.Y == ThatHeight + 1) blocks[x, y] = blockInd.tallgrass;
                        if (blockGlobalPos.Y == ThatHeight) blocks[x, y] = blockInd.grass;
                        else
                        {                            
                            if (blockGlobalPos.Y >= ThatHeight - dirtBlocks && blockGlobalPos.Y < ThatHeight) blocks[x, y] = blockInd.dirt;
                            if (blockGlobalPos.Y < ThatHeight - dirtBlocks) blocks[x, y] = blockInd.stone;
                        }

                        if ((blocks[x, y] == blockInd.air || blocks[x, y] == blockInd.tallgrass) && blockGlobalPos.Y < minHeight + 50) blocks[x, y] = blockInd.water;
                    }
                }

                return blocks;
            }

            private void Game_Init()
            {
                Map<float> heightMap = ProceduralGeneration.GeneratePerlinNoiseMap(chunksInW * chunkLineBlocks, 1, 0, 0.01f * chunksInW, Seed);
                Map<float> tallGrassMap = ProceduralGeneration.GeneratePerlinNoiseMap(chunksInW * chunkLineBlocks, 1, 0, 5 * chunksInW, Seed + 1);

                for (int x = 0; x < chunksInW; x++)
                {
                    int[] heights = new int[chunkLineBlocks];
                    bool[] isHaveTallGrass = new bool[chunkLineBlocks];

                    for (int i = 0; i < chunkLineBlocks; i++)
                    {
                        heights[i] = (int)(heightMap[x * chunkLineBlocks + i, 0] * (float)(chunksInH / 4 * chunkLineBlocks));
                        isHaveTallGrass[i] = tallGrassMap[x * chunkLineBlocks + i, 0] > 0.5f;
                    }

                    for (int y = 0; y < chunksInH; y++)
                    {
                        Vector2i chunkPos = (Vector2i)GetMinusPlusPos(new Vector2i(x, y), chunksInW, chunksInH, chunkLineBlocks, chunkLineBlocks);

                        chunks[x, y] = new Chunk(chunkPos.X, chunkPos.Y, GenerateChunk(chunkPos, heights, isHaveTallGrass), x, y);
                        chunks[x, y].ChunkUpdateNew();
                    }
                }

                SetUsingChunks((int)mainCamera.position.X / chunkLineBlocks + chunksInW / 2, (int)mainCamera.position.Y / chunkLineBlocks + chunksInH / 2);

                Texture_Init();
                Blocks_Init();

                koef = ScreenSize.X / (float)ScreenSize.Y;
                Console.WriteLine("Screen X Koef = " + koef);
                GL.Scale(1 / koef, 1, 1);

                GL.Enable(EnableCap.CullFace);
                GL.CullFace(CullFaceMode.Back);
                //GL.PolygonMode(MaterialFace.Front, PolygonMode.Line);

                player = new BodyPhysics2D(new Vector2(0, 0), new Vector2(0, 0), 1);
                player.SetFrictionKoef(0.5f);

                mainCamera = new Camera();
                mainCamera.position = player._Position;
                mainCamera.size = 16;                
            }            

            private void DrawBlock(float xPos, float yPos, float[] textureCoordinates, Texture2D texture, float scale)
            {
                GL.PushMatrix();
                
                GL.Scale(scale, scale, 1);
                GL.Translate(xPos, yPos, 0);

                GL.Enable(EnableCap.Texture2D);
                texture.Bind();

                GL.EnableClientState(ArrayCap.VertexArray);
                GL.EnableClientState(ArrayCap.TextureCoordArray);

                GL.TexCoordPointer(2, TexCoordPointerType.Float, 0, textureCoordinates);
                GL.VertexPointer(3, VertexPointerType.Float, 0, bCord);
                GL.DrawArrays(PrimitiveType.Quads, 0, 4);

                GL.Disable(EnableCap.VertexArray);
                GL.DisableClientState(ArrayCap.TextureCoordArray);

                GL.Disable(EnableCap.Texture2D);
                texture.UnBind();

                GL.PopMatrix();
            }

            private void DrawChunk(Chunk getChunk)
            {               
                for (int x = 0; x < chunkLineBlocks * chunkLineBlocks; x++)
                {
                    int y = x / chunkLineBlocks;
                    int getX = x - (y * chunkLineBlocks);

                    if (getChunk.blocks[getX, y] != blockInd.air)
                    {
                        float color = (1 / (float)lightQuality) * getChunk.light[getX, y];
                        GL.Color3(color, color, color);
                        DrawBlock((float)(-mainCamera.position.X + (getChunk.xPos + getX)), (float)(-mainCamera.position.Y + (getChunk.yPos + y)), blockTypes[(int)getChunk.blocks[getX, y]]._textureCoordinates, blocksTextures, CS);
                    }
                }
            }

            private void DrawGame()
            {
                CS = mainCamera.size / (mainCamera.size * mainCamera.size);

                float color = (1 / (float)lightQuality) * light;
                float scale = 0.3f;
                float X = (float)-Math.Cos(degOfTime) * (1 / scale) * koef;
                float Y = (float)Math.Sin(degOfTime) * (1 / scale) * 1.5f;
                GL.Color3(color, color, color);

                DrawBlock(X, Y - 1 / scale, new float[] { 0, 1, 0.5f, 1, 0.5f, 0, 0, 0 }, sunAndMoon, 0.3f);
                DrawBlock(-X, -Y - 1 / scale, new float[] { 0.5f, 1, 1, 1, 1, 0, 0.5f, 0 }, sunAndMoon, 0.3f);

                foreach (Vector2i V in idOfUsingChunks)
                {
                    if (V.X != -1) DrawChunk(chunks[V.X, V.Y]);
                }

                GL.Color3(1f, 1f, 1f);
                DrawBlock((float)(-mainCamera.position.X + MousePos.X), (float)(-mainCamera.position.Y + MousePos.Y), blockTypes[(int)setBlock]._textureCoordinates, blocksTextures, CS);
            }

            private void UsingChunksUpdate()
            {
                for (int x = 0; x < idOfUsingChunks.GetLength(0); x++)
                {                                      
                    for (int y = 0; y < idOfUsingChunks.GetLength(1); y++)
                    {
                        Vector2i ID = idOfUsingChunks[x, y];

                        if (ID.X == -1) continue;

                        chunks[ID.X, ID.Y].ChunkUpdateNew();
                    }
                }
            }

            private void SetUsingChunks(int CenterXChunk, int CenterYChunk)
            { 
                int horizontalUsingChunkCount = (int)(mainCamera.size * koef / 8f) + 4;
                int verticalUsingChunkCount = (int)(mainCamera.size / 8f) + 4;

                idOfUsingChunks = new Vector2i[horizontalUsingChunkCount, verticalUsingChunkCount];

                for (int x = 0; x < horizontalUsingChunkCount; x++)
                {
                    int glX = CenterXChunk - (horizontalUsingChunkCount / 2) + x;

                    bool chunkOnWorldHorizontal = glX >= 0 && glX < chunksInW;

                    for (int y = 0; y < verticalUsingChunkCount; y++)
                    {                        
                        int glY = CenterYChunk - (verticalUsingChunkCount / 2) + y;

                        if (chunkOnWorldHorizontal && glY >= 0 && glY < chunksInH)
                        {
                            idOfUsingChunks[x, y] = new Vector2i(glX, glY);
                        }
                        else
                        {
                            idOfUsingChunks[x, y] = new Vector2i(-1, 0);
                        }
                    }
                }

                UsingChunksUpdate();
            }

            private Vector2 Mouse()
            {
                Vector2 MPos = MousePosition;               

                MPos = GetMinusPlusPos(MPos, ScreenSize.X, ScreenSize.Y, 2, 2);

                float xs = ScreenSize.X / (mainCamera.size * koef);
                float ys = ScreenSize.Y / mainCamera.size;

                float H = mainCamera.size;

                MPos.X = MPos.X / xs;
                MPos.Y = (H - MPos.Y / ys) - mainCamera.size;

                Vector2 globalPosition = new Vector2(MPos.X, MPos.Y) + mainCamera.position;
                return globalPosition;                
            }


            private void Buttons(float deltaTime)
            {
                float value = 10f * deltaTime;
                if (KeyboardState.IsKeyDown(Keys.Z) && mainCamera.size > 1) mainCamera.size -= value;
                else if (KeyboardState.IsKeyDown(Keys.X)) mainCamera.size += value;

                Vector2 addForceToPlayerDir = new Vector2(0, 0);

                if (KeyboardState.IsKeyDown(Keys.A)) addForceToPlayerDir.X -= 1;
                if (KeyboardState.IsKeyDown(Keys.D)) addForceToPlayerDir.X += 1;
                if (KeyboardState.IsKeyDown(Keys.W)) addForceToPlayerDir.Y += 1;
                if (KeyboardState.IsKeyDown(Keys.S)) addForceToPlayerDir.Y -= 1;

                player.AddForce(addForceToPlayerDir, value * 8);

                if (MouseState.IsAnyButtonDown)
                {
                    int xOfChunk = (int)Math.Floor(MousePos.X / 16f) + chunksInW / 2;
                    int yOfChunk = (int)Math.Floor(MousePos.Y / 16f) + chunksInH / 2;
                    
                    Vector2i chunkGlobalPos = new Vector2i(chunks[xOfChunk, yOfChunk].xPos, chunks[xOfChunk, yOfChunk].yPos);
                    UsingChunksUpdate();
                    if (MouseState.IsButtonDown(MouseButton.Left)) chunks[xOfChunk, yOfChunk].blocks[MousePos.X - chunkGlobalPos.X, MousePos.Y - chunkGlobalPos.Y] = blockInd.air;
                    if (MouseState.IsButtonDown(MouseButton.Right)) chunks[xOfChunk, yOfChunk].blocks[MousePos.X - chunkGlobalPos.X, MousePos.Y - chunkGlobalPos.Y] = setBlock;
                }
                
            }

            public Game(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
            {
                Console.WriteLine("- - - - - - OpenGL information - - - - - -");
                Console.WriteLine("OpenGL version is: [" + GL.GetString(StringName.Version) + "]");
                Console.WriteLine("OpenGL by: [" + GL.GetString(StringName.Vendor) + "]");
                Console.WriteLine("Videocard is: [" + GL.GetString(StringName.Renderer) + "]");
                Console.WriteLine("Shading version is: [" + GL.GetString(StringName.ShadingLanguageVersion) + "]");
                Console.WriteLine("- - - - - - Other - - - - - -");

                VSync = VSyncMode.On;
            }

            protected override void OnLoad()
            {
                base.OnLoad();

                GL.Enable(EnableCap.AlphaTest);
                GL.AlphaFunc(AlphaFunction.Greater, 0);

                Game_Init();
            }

            protected override void OnResize(ResizeEventArgs e)
            {
                base.OnResize(e);
            }

            protected override void OnMouseWheel(MouseWheelEventArgs e)
            {
                base.OnMouseWheel(e);

                setBlock = (blockInd)((int)setBlock + e.OffsetY);                
                if ((int)setBlock < 1 || (int)setBlock > GetMaxValueOfMassive(typeof(blockInd))) setBlock = (blockInd)1;
            }

            protected override void OnUpdateFrame(FrameEventArgs args)
            {
                MousePos.X = (int)Math.Floor(Mouse().X);
                MousePos.Y = (int)Math.Floor(Mouse().Y);                

                fps++;
                frameTime += (float)args.Time;
                thatTime += (float)args.Time;

                degOfTime = 2 * (float)Math.PI / dayCycleInSeconds * thatTime;

                int nLight = (int)((Math.Sin(degOfTime) + 2) * (lightQuality / 4));

                if (light != nLight)
                {
                    light = nLight;                    
                    UsingChunksUpdate();
                }                       

                if (thatTime > dayCycleInSeconds)
                {
                    thatTime = 0;
                }

                if (frameTime >= 1f)
                {
                    Title = ("Storm FPS = [" + fps + "]");
                    fps = 0;
                    frameTime = 0f;
                }

                float camSizeLast = (float)mainCamera.size;

                Buttons((float)args.Time);

                player.Update((float)args.Time);
                mainCamera.position = player._Position;

                double distance = Math.Sqrt(Math.Pow(lastPlayerPos.X - mainCamera.position.X, 2) + Math.Pow(lastPlayerPos.Y - mainCamera.position.Y, 2));

                if (distance >= chunkLineBlocks || camSizeLast != mainCamera.size)
                {
                    SetUsingChunks((int)mainCamera.position.X / chunkLineBlocks + chunksInW / 2, (int)mainCamera.position.Y / chunkLineBlocks + chunksInH / 2);
                    lastPlayerPos = (Vector2i)mainCamera.position;
                }

                base.OnUpdateFrame(args);
            }

            protected override void OnRenderFrame(FrameEventArgs args)
            {
                Color4 scaling = new Color4(Color4.LightSkyBlue.R / (float)lightQuality, Color4.LightSkyBlue.G / (float)lightQuality, Color4.LightSkyBlue.B / (float)lightQuality, 1f);
                Color4 color = new Color4(scaling.R * light, scaling.G * light, scaling.B * light, 1f);

                GL.ClearColor(color);
                GL.Clear(ClearBufferMask.ColorBufferBit);

                DrawGame();                

                SwapBuffers();
                base.OnRenderFrame(args);
            }

            protected override void OnUnload()
            {
                base.OnUnload();
            }

            static void Main(string[] args)
            {
                ScreenSize.X = 2550;
                ScreenSize.Y = 1440; 

                Console.WriteLine("Set seed of world, please:");
                Seed = Convert.ToInt32(Console.ReadLine());
                var nativeWinSettings = new NativeWindowSettings()
                {
                    ClientSize = ScreenSize,
                    Location = new Vector2i(500, 200),
                    WindowBorder = WindowBorder.Fixed,
                    WindowState = WindowState.Fullscreen,
                    Title = "Storm",
                    APIVersion = new Version(3, 3),
                    Flags = ContextFlags.Default,
                    Profile = ContextProfile.Compatability,
                    API = ContextAPI.OpenGL,
                    

                    NumberOfSamples = 0
                };

                using (Game game = new Game(GameWindowSettings.Default, nativeWinSettings))
                {
                    game.Run();
                }
            }
        }
    }
}
