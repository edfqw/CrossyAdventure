using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

    /// <summary>

    /// Управляет генерацией и движением брёвен.

    /// </summary>

    public class RiverSystem

    {

        private const int BoardWidth = 14;

        private List<Log> logs;

        private HashSet<int> generatedRows;

        private Random random;

        public RiverSystem()

        {

            logs = new List<Log>();

            generatedRows = new HashSet<int>();

            random = new Random();

        }

        /// <summary>

        /// Обновляет брёвна и создаёт их

        /// на новых речных полосах.

        /// </summary>

        public void Update(

        float deltaTime,

        WorldGenerator worldGenerator,

        int playerRow)

        {

            GenerateLogs(worldGenerator);

            MoveLogs(deltaTime);

            // Удаляем брёвна, оставшиеся далеко позади.

            logs.RemoveAll(log => log.Row < playerRow - 12);

        }

        /// <summary>

        /// Совместимость со старым вызовом обновления.

        /// </summary>

        public void Update(float deltaTime)

        {

            MoveLogs(deltaTime);

        }

        /// <summary>

        /// Создаёт брёвна на новых речных полосах.

        /// </summary>

        public void Reset()
        {
            logs.Clear();
            generatedRows.Clear();
        }
        private void GenerateLogs(WorldGenerator worldGenerator)

        {

            foreach (WorldLane lane in worldGenerator.Lanes.Values)

            {

                if (lane.Type != LaneType.River)

                {

                    continue;

                }

                if (generatedRows.Contains(lane.Row))

                {

                    continue;

                }

                generatedRows.Add(lane.Row);

                float directionSpeed = lane.Speed;

                if (!lane.DirectionRight)

                {

                    directionSpeed = -directionSpeed;

                }

                float firstPosition = random.Next(0, 3);

                CreateLog(

                firstPosition,

                lane.Row,

                3.0f,

                directionSpeed);

                CreateLog(

                firstPosition + 5.0f,

                lane.Row,

                3.0f,

                directionSpeed);

                CreateLog(

                firstPosition + 10.0f,

                lane.Row,

                3.0f,

                directionSpeed);

            }

        }

        /// <summary>

        /// Добавляет бревно в игровой мир.

        /// </summary>

        private void CreateLog(

        float position,

        int row,

        float width,

        float speed)

        {

            logs.Add(

            new Log(

            position,

            row,

            width,

            speed,

            System.Drawing.Color.SaddleBrown));

        }

        /// <summary>

        /// Перемещает брёвна и переносит их

        /// на противоположную сторону реки.

        /// </summary>

        private void MoveLogs(float deltaTime)

        {

            foreach (Log log in logs)

            {

                log.Move(deltaTime);

                if (log.Speed > 0 &&

                log.Position > BoardWidth)

                {

                    log.Position = -log.Width;

                }

                else if (log.Speed < 0 &&

                log.Position + log.Width < 0)

                {

                    log.Position = BoardWidth;

                }

            }

        }

        /// <summary>

        /// Возвращает список всех активных брёвен.

        /// </summary>

        public List<Log> GetLogs()

        {

            return logs;

        }

    }

}