using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    /// <summary>

    /// Управляет генерацией, предупреждениями и движением поездов.

    /// </summary>

    public class RailwaySystem

    {

        private const int BoardWidth = 14;

        private const float WarningDuration = 1.5f;

        private const float MinInitialDelay = 2f;

        private const float MaxInitialDelay = 4f;

        private const float MinTrainInterval = 4f;

        private const float MaxTrainInterval = 6f;

        private const int TrainSpawnChance = 40;

        private const float MinSpawnDelay = 1f;
        private const float MaxSpawnDelay = 5f;

        private const float MinTrainSpeed = 4.5f;
        private const float MaxTrainSpeed = 9.5f;

        private List<Train> trains;


        private Dictionary<int, float> rowTimers;

        private HashSet<int> warningRows;

        private Random random;


        private Dictionary<int, float> pendingTrains;
        public List<Train> Trains

        {

            get { return trains; }

        }

        /// <summary>

        /// Строки, на которых сейчас активны предупреждения.

        /// </summary>

        public List<int> WarningRows

        {

            get

            {

                return new List<int>(warningRows);

            }

        }

        public RailwaySystem()

        {

            trains = new List<Train>();

            rowTimers = new Dictionary<int, float>();

            warningRows = new HashSet<int>();

            random = new Random();

            pendingTrains = new Dictionary<int, float>();

        }

        /// <summary>

        /// Обновляет железнодорожную систему.

        /// </summary>

        public void Update(

        float deltaTime,

        WorldGenerator worldGenerator,

        int playerRow)


        {

            UpdateTrainTimers(

            deltaTime,

            worldGenerator,

            playerRow);

            UpdatePendingTrains(
                deltaTime,
                worldGenerator);

            MoveTrains(deltaTime);

            trains.RemoveAll(

            train => train.Row < playerRow - 12);

            RemoveOldRows(

            worldGenerator,

            playerRow);

        }

        /// <summary>

        /// Обновляет задержки запланированных поездов.

        /// </summary>

        private void UpdatePendingTrains(

        float deltaTime,

        WorldGenerator worldGenerator)

        {

            List<int> rowsToSpawn =

            new List<int>(pendingTrains.Keys);

            List<int> completedRows = new List<int>();

            foreach (int row in rowsToSpawn)

            {

                pendingTrains[row] -= deltaTime;

                if (pendingTrains[row] <= 0f)

                {

                    completedRows.Add(row);

                }

            }

            foreach (int row in completedRows)

            {

                WorldLane lane;

                if (worldGenerator.Lanes.TryGetValue(row, out lane))

                {

                    if (lane.Type == LaneType.Railway)

                    {

                        bool directionRight = random.Next(0,2) == 0;

                        float position = directionRight

                        ? -3.5f

                        : BoardWidth + 3.5f;

                        float speed = MinTrainSpeed

                        + (float)random.NextDouble()

                        * (MaxTrainSpeed - MinTrainSpeed);

                        int carriageCount = random.Next(1, 7);

                        Train train = new Train(

                        position,

                        lane.Row,

                        speed,

                        directionRight,

                        carriageCount);

                        trains.Add(train);

                    }

                }

                pendingTrains.Remove(row);

            }

        }
        private void UpdateTrainTimers(

        float deltaTime,

        WorldGenerator worldGenerator,

        int playerRow)

        {

            foreach (WorldLane lane in worldGenerator.Lanes.Values)

            {

                if (lane.Type != LaneType.Railway)

                    continue;

                if (Math.Abs(lane.Row - playerRow) > 12)

                    continue;

                if (!rowTimers.ContainsKey(lane.Row))

                {

                    rowTimers[lane.Row] = random.Next(

                    (int)MinInitialDelay,

                    (int)MaxInitialDelay + 1);

                }

                rowTimers[lane.Row] -= deltaTime;

                if (rowTimers[lane.Row] <= WarningDuration)

                {

                    warningRows.Add(lane.Row);

                }

                else

                {

                    warningRows.Remove(lane.Row);

                }

                if (rowTimers[lane.Row] <= 0f)

                {

                    SpawnTrain(lane);

                    warningRows.Remove(lane.Row);

                    rowTimers[lane.Row] = MinTrainInterval

                    + (float)random.NextDouble()

                    * (MaxTrainInterval - MinTrainInterval);

                }

            }

        }

        /// <summary>

        /// Создает поезд на железнодорожной полосе.

        /// </summary>

        private void SpawnTrain(WorldLane lane)

        {
            int chance = random.Next(0, 100);

            if (chance >= TrainSpawnChance)
                return;
            float delay = MinSpawnDelay
                + (float)random.NextDouble()
                * (MaxSpawnDelay - MinSpawnDelay);
            pendingTrains[lane.Row] = delay;

            bool directionRight = lane.DirectionRight;

        }

        /// <summary>

        /// Перемещает все поезда.

        /// </summary>

        private void MoveTrains(float deltaTime)

        {

            foreach (Train train in trains)

            {

                train.Move(deltaTime);

            }

            trains.RemoveAll(train =>

            train.DirectionRight

            ? train.Position > BoardWidth + train.Length + 5f

            : train.Position < -train.Length - 5f);

        }

        /// <summary>

        /// Проверяет столкновение игрока с поездом.

        /// </summary>

        public bool CheckCollision(Player player)

        {

            foreach (Train train in trains)

            {

                if (train.Row != player.Row)

                    continue;

                float playerLeft = player.VisualColumn;

                float playerRight = player.VisualColumn + 1f;

                float trainLeft;

                float trainRight;

                if (train.DirectionRight)

                {

                    trainLeft =

                    train.Position - train.CarriageCount * 1.8f;

                    trainRight =

                    train.Position + 2.2f;

                }

                else

                {

                    trainLeft = train.Position;

                    trainRight =

                    train.Position + train.Length;

                }

                if (playerRight > trainLeft

                && playerLeft < trainRight)

                {

                    return true;

                }

            }

            return false;

        }

        /// <summary>

        /// Удаляет таймеры строк, которые больше не существуют

        /// или находятся далеко позади игрока.

        /// </summary>

        private void RemoveOldRows(

        WorldGenerator worldGenerator,

        int playerRow)

        {

            List<int> rowsToRemove = new List<int>();

            foreach (int row in rowTimers.Keys)

            {

                if (row < playerRow - 12)

                {

                    rowsToRemove.Add(row);

                }

            }

            foreach (int row in rowsToRemove)

            {

                rowTimers.Remove(row);

                warningRows.Remove(row);

            }

        }

        /// <summary>

        /// Очищает железнодорожную систему при перезапуске.

        /// </summary>

        public void Reset()

        {

            trains.Clear();

            rowTimers.Clear();

            warningRows.Clear();

            pendingTrains.Clear();

        }

    }

}