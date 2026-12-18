using System;

using System.Collections.Generic;

namespace CrossyAdventure2

{

    public enum LaneType

    {

        Grass,

        Road,

        River,

        Railway

    }

    public enum GrassDecorationType

    {

        None,

        Flowers,

        Rocks,

        Bushes,

        Trees,

        TallGrass

    }

    public class GrassDecoration

    {

        public GrassDecorationType Type { get; set; }

        public int Column { get; set; }

        public int OffsetX { get; set; }

        public int OffsetY { get; set; }

        public GrassDecoration(

        GrassDecorationType type,

        int column,

        int offsetX,

        int offsetY)

        {

            Type = type;

            Column = column;

            OffsetX = offsetX;

            OffsetY = offsetY;

        }

    }

    public class WorldLane

    {

        public int Row { get; set; }

        public LaneType Type { get; set; }

        public float Speed { get; set; }

        public bool DirectionRight { get; set; }

        public List<GrassDecoration> Decorations { get; set; }

        public WorldLane(int row, LaneType type)

        {

            Row = row;

            Type = type;

            Speed = 0;

            DirectionRight = true;

            Decorations = new List<GrassDecoration>();

        }

    }

    public class WorldGenerator

    {

        private Random random;

        private Dictionary<int, WorldLane> lanes;

        private int generatedUntil;

        private const int InitialRows = 30;

        private const int GenerateAhead = 18;

        private const int BoardWidth = 14;

        public Dictionary<int, WorldLane> Lanes

        {

            get { return lanes; }

        }

        public WorldGenerator()

        {

            random = new Random();

            lanes = new Dictionary<int, WorldLane>();

            generatedUntil = -1;

            GenerateInitialWorld();

        }

        private void GenerateInitialWorld()

        {

            for (int row = 0; row < InitialRows; row++)

            {

                generatedUntil = row;

                GenerateLane(row);

            }

        }

        public void Update(int playerRow)

        {

            int targetRow = playerRow + GenerateAhead;

            while (generatedUntil < targetRow)

            {

                generatedUntil++;

                GenerateLane(generatedUntil);

            }

        }

        private void GenerateLane(int row)

        {

            LaneType type;

            if (row <= 2 || row == 6)

            {

                type = LaneType.Grass;

            }

            else

            {

                type = ChooseLaneType(row);

            }

            WorldLane lane = new WorldLane(row, type);

            if (type == LaneType.Road)

            {

                lane.Speed = 1.5f +

                (float)random.NextDouble() * 1.5f;

                lane.DirectionRight =

                random.Next(0, 2) == 0;

            }

            if (type == LaneType.River)

            {

                lane.Speed = 0.6f +

                (float)random.NextDouble() * 0.8f;

                lane.DirectionRight =

                random.Next(0, 2) == 0;

            }

            else if (type == LaneType.Railway)

            {

                lane.Speed = random.Next(45, 65) / 10f;

            }

            if (type == LaneType.Grass)

            {

                GenerateGrassDecorations(lane);

            }

            lanes[row] = lane;

        }

        private void GenerateGrassDecorations(WorldLane lane)

        {

            // Начальные безопасные строки оставляем чистыми.

            if (lane.Row <= 2 || lane.Row == 6)

            {

                return;

            }

            int decorationCount = random.Next(2, 6);

            for (int i = 0; i < decorationCount; i++)

            {

                GrassDecorationType decorationType =

                ChooseDecorationType();

                int column = random.Next(0, BoardWidth);

                int offsetX = random.Next(-10, 11);

                int offsetY = random.Next(-10, 11);

                GrassDecoration decoration =

                new GrassDecoration(

                decorationType,

                column,

                offsetX,

                offsetY);

                lane.Decorations.Add(decoration);

            }

        }

        private GrassDecorationType ChooseDecorationType()

        {

            int chance = random.Next(100);

            if (chance < 30)

            {

                return GrassDecorationType.Flowers;

            }

            if (chance < 50)

            {

                return GrassDecorationType.Rocks;

            }

            if (chance < 70)

            {

                return GrassDecorationType.Bushes;

            }

            if (chance < 85)

            {

                return GrassDecorationType.Trees;

            }

            return GrassDecorationType.TallGrass;

        }

        private LaneType ChooseLaneType(int row)

        {

            WorldLane previous = GetLane(row - 1);

            WorldLane beforePrevious = GetLane(row - 2);

            if (previous != null &&

            beforePrevious != null)

            {

                if (previous.Type != LaneType.Grass &&

                beforePrevious.Type != LaneType.Grass)

                {

                    return LaneType.Grass;

                }

            }

            int chance = random.Next(100);

            if (chance < 45)

            {

                return LaneType.Grass;

            }

            if (chance < 75)

            {

                return LaneType.Road;

            }

            if (chance < 94)

            {

                return LaneType.River;

            }

            return LaneType.Railway;

        }

        public WorldLane GetLane(int row)

        {

            WorldLane lane;

            if (lanes.TryGetValue(row, out lane))

            {

                return lane;

            }

            return null;

        }

    }

}