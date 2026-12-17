using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

    public enum LaneType

    {

        Grass,

        Road,

        River,

        Railway

    }

    public class WorldLane

    {

        public int Row { get; set; }

        public LaneType Type { get; set; }

        public float Speed { get; set; }

        public bool DirectionRight { get; set; }

        public WorldLane(int row, LaneType type)

        {

            Row = row;

            Type = type;

            Speed = 0;

            DirectionRight = true;

        }

    }

    public class WorldGenerator

    {

        private Random random;

        private Dictionary<int, WorldLane> lanes;

        private int generatedUntil;

        private const int InitialRows = 30;

        private const int GenerateAhead = 18;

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

            // Начальные безопасные строки.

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

            lanes[row] = lane;

        }

        private LaneType ChooseLaneType(int row)

        {

            // После двух опасных полос обязательно трава.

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

                return LaneType.Grass;

            if (chance < 75)

                return LaneType.Road;

            if (chance < 94)

                return LaneType.River;
            else
            {
                return LaneType.Railway;
            }

        }

        public WorldLane GetLane(int row)

        {

            WorldLane lane;

            if (lanes.TryGetValue(row, out lane))

                return lane;

            return null;

        }

    }

}