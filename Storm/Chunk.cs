
using OpenTK.Mathematics;
using System;
using System.Security.Cryptography.X509Certificates;

namespace Storm
{     
    public struct Chunk
    {
        public int xPos, yPos;
        public int xPosInMassive, yPosInMassive;
        public blockInd[,] blocks;
        public int[,] light;
        
        public Chunk(int XPositionInWorld, int YPositionInWorld, blockInd[,] nBlocks, int XPosition, int YPosition)
        {
            xPos = XPositionInWorld;
            yPos = YPositionInWorld;
            xPosInMassive = XPosition;
            yPosInMassive = YPosition;
            blocks = nBlocks;
            light = new int[World.chunkLineBlocks, World.chunkLineBlocks];
        }

        public void ChunkUpdate(int startLight)
        {
            for (int x = 0; x < World.chunkLineBlocks; x++)
            {
                int thatLight = startLight;

                if (yPosInMassive + 1 < World.chunksInH) thatLight = World.chunks[xPosInMassive, yPosInMassive + 1].light[x, 0];

                for (int y = World.chunkLineBlocks - 1; y >= 0; y--)
                {
                    light[x, y] = thatLight;
                    if (blocks[x, y] != blockInd.air)
                    {                        
                        thatLight -= World.Game.blockTypes[(int)blocks[x, y]]._lightBreak;
                    }
                }
            }

            if (yPosInMassive - 1 >= 0) World.chunks[xPosInMassive, yPosInMassive - 1].ChunkUpdate(startLight);
        }

        public void ChunkUpdateNew()
        {
            light = new int[World.chunkLineBlocks, World.chunkLineBlocks];

            for (int x = 0; x < World.chunkLineBlocks; x++)
            {
                for (int y = 0; y < World.chunkLineBlocks; y++)
                {
                    int lightGeneratesByBlock = World.Game.blockTypes[(int)blocks[x, y]]._generateLight;
                    if (blocks[x, y] == blockInd.air) lightGeneratesByBlock = World.light;
                    if (lightGeneratesByBlock != 0) AddLight(new Vector2i(x, y), lightGeneratesByBlock);
                }
            }
        }

        public void LightRaycast(Vector2i center, Vector2i end, int lightStrength)
        {
            Console.WriteLine("I`m alive2!");

            Vector2i shift = end - center;

            int shiftLen = Math.Abs(shift.X) + Math.Abs(shift.Y);

            Vector2 shiftByIteration = new Vector2(shift.X / (float)shiftLen, shift.Y / (float)shiftLen);

            int lightStrengthStill = (int)lightStrength;

            for (int i = 0; i < shiftLen; i++)
            {
                Vector2 add = shiftByIteration * i;
                Vector2i inBlock = (Vector2i)(center + add);
                Vector2i posOfChunkWithBlockByLocalChunk = new Vector2i(0, 0);

                if (inBlock.X < 0)
                {
                    posOfChunkWithBlockByLocalChunk.X -= 1;
                    inBlock.X += World.chunkLineBlocks;
                }
                else if (inBlock.X >= World.chunkLineBlocks)
                {
                    posOfChunkWithBlockByLocalChunk.X += 1;
                    inBlock.X -= World.chunkLineBlocks;
                }

                if (inBlock.Y < 0)
                {
                    posOfChunkWithBlockByLocalChunk.Y -= 1;
                    inBlock.Y += World.chunkLineBlocks;
                }
                else if (inBlock.Y >= World.chunkLineBlocks)
                {
                    posOfChunkWithBlockByLocalChunk.Y += 1;
                    inBlock.Y -= World.chunkLineBlocks;
                }

                if (posOfChunkWithBlockByLocalChunk.X == 0 && posOfChunkWithBlockByLocalChunk.Y == 0)
                {
                    int lBreak = World.Game.blockTypes[(int)blocks[inBlock.X, inBlock.Y]]._lightBreak;
                    lightStrengthStill -= lBreak;
                    light[inBlock.X, inBlock.Y] += Math.Max(0, lightStrengthStill);
                }
                else
                {
                    Vector2i chunkPos = new Vector2i(xPosInMassive + posOfChunkWithBlockByLocalChunk.X, yPosInMassive + posOfChunkWithBlockByLocalChunk.Y);

                    if (chunkPos.X < 0 || chunkPos.X >= World.chunksInW || chunkPos.Y < 0 || chunkPos.Y >= World.chunksInH) continue;

                    int lBreak = World.Game.blockTypes[(int)World.chunks[chunkPos.X, chunkPos.Y].blocks[inBlock.X, inBlock.Y]]._lightBreak;
                    lightStrengthStill -= lBreak;
                    World.chunks[chunkPos.X, chunkPos.Y].light[inBlock.X, inBlock.Y] += Math.Max(0, lightStrengthStill);
                }

                if (lightStrengthStill <= 0) break;
            }
        }

        public void AddLight(Vector2i center, int lightStrength)
        {
            int halfLightStrength = lightStrength / 2;

            for (int x = -halfLightStrength; x < halfLightStrength; x++)
            {
                for (int y = -halfLightStrength; y < halfLightStrength; y++)
                {
                    int distance = Math.Abs(x) + Math.Abs(y);
                    int lightStrengthHere = int.Max(0, lightStrength - distance);

                    Vector2i facticalPosByChunk = center + new Vector2i(x, y);
                    Vector2i posOfChunkWithBlockByLocalChunk = new Vector2i(0, 0);

                    if (facticalPosByChunk.X < 0)
                    {
                        posOfChunkWithBlockByLocalChunk.X -= 1;
                        facticalPosByChunk.X += World.chunkLineBlocks;
                    }
                    else if (facticalPosByChunk.X >= World.chunkLineBlocks)
                    {
                        posOfChunkWithBlockByLocalChunk.X += 1;
                        facticalPosByChunk.X -= World.chunkLineBlocks;
                    }

                    if (facticalPosByChunk.Y < 0)
                    {
                        posOfChunkWithBlockByLocalChunk.Y -= 1;
                        facticalPosByChunk.Y += World.chunkLineBlocks;
                    }
                    else if (facticalPosByChunk.Y >= World.chunkLineBlocks)
                    {
                        posOfChunkWithBlockByLocalChunk.Y += 1;
                        facticalPosByChunk.Y -= World.chunkLineBlocks;
                    }

                    if (posOfChunkWithBlockByLocalChunk.X == 0 && posOfChunkWithBlockByLocalChunk.Y == 0) light[facticalPosByChunk.X, facticalPosByChunk.Y] += Math.Max(0, lightStrengthHere - distance);
                    else
                    {
                        Vector2i chunkPos = new Vector2i(xPosInMassive + posOfChunkWithBlockByLocalChunk.X, yPosInMassive + posOfChunkWithBlockByLocalChunk.Y);

                        if (chunkPos.X < 0 || chunkPos.X >= World.chunksInW || chunkPos.Y < 0 || chunkPos.Y >= World.chunksInH) continue;

                        World.chunks[chunkPos.X, chunkPos.Y].light[facticalPosByChunk.X, facticalPosByChunk.Y] += Math.Max(0, lightStrengthHere - distance);
                    }
                }
            }
        }

        public void AddLightNew(Vector2i center, int lightStrength)
        {
            int halfLightStrength = lightStrength / 2;
            Vector2i addLightFrom = center - new Vector2i(halfLightStrength, halfLightStrength);

            for (int x = -halfLightStrength; x <= halfLightStrength; x++)
            {
                for (int y = -halfLightStrength; y <= halfLightStrength; y++)
                {
                    int distance = Math.Max(Math.Abs(x), Math.Abs(y));

                    LightRaycast(center, center + new Vector2i(x, y), lightStrength);
                }
            }
        }
    }
}