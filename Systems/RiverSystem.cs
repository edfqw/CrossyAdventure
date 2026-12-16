using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

/// <summary>

/// Управляет движением брёвен по реке.

/// </summary>

public class RiverSystem

    {

        private List<Log> logs;

        private const float BoardWidth = 10f;

        /// <summary>

        /// Создаёт систему движения брёвен.

        /// </summary>

        public RiverSystem()

        {

            logs = new List<Log>();

            CreateLogs();

        }

        /// <summary>

        /// Создаёт начальный набор брёвен.

        /// </summary>

        public void CreateLogs()

        {

            logs.Clear();

            logs.Add(new Log(0f, 3, 2.5f, 0.8f,

            Color.SaddleBrown));

            logs.Add(new Log(4f, 3, 2.5f, 0.8f,

            Color.Peru));

            logs.Add(new Log(8f, 3, 2.5f, 0.8f,

            Color.SaddleBrown));

            logs.Add(new Log(1f, 4, 3f, -1.1f,

            Color.Peru));

            logs.Add(new Log(5f, 4, 3f, -1.1f,

            Color.SaddleBrown));

            logs.Add(new Log(9f, 4, 3f, -1.1f,

            Color.Peru));

        }

        /// <summary>

        /// Обновляет положение всех брёвен.

        /// </summary>

        /// <param name="deltaTime">Прошедшее время.</param>

        public void Update(float deltaTime)

        {

            foreach (Log log in logs)

            {

                log.Move(deltaTime);

                if (log.Speed > 0 && log.Position > BoardWidth)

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

        /// Возвращает список брёвен.

        /// </summary>

        /// <returns>Список брёвен.</returns>

        public List<Log> GetLogs()

        {

            return logs;

        }

    }

}