using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
/// <summary>

/// Представляет бревно, движущееся по реке.

/// </summary>

public class Log

    {

        /// <summary>

        /// Получает или задаёт горизонтальную позицию бревна.

        /// </summary>

        public float Position { get; set; }

        /// <summary>

        /// Получает или задаёт номер ряда.

        /// </summary>

        public int Row { get; set; }

        /// <summary>

        /// Получает или задаёт длину бревна.

        /// </summary>

        public float Width { get; set; }

        /// <summary>

        /// Получает или задаёт скорость движения.

        /// </summary>

        public float Speed { get; set; }

        /// <summary>

        /// Получает или задаёт цвет бревна.

        /// </summary>

        public Color Color { get; set; }

        /// <summary>

        /// Создаёт новое бревно.

        /// </summary>

        /// <param name="position">Начальная позиция.</param>

        /// <param name="row">Номер ряда.</param>

        /// <param name="width">Длина бревна.</param>

        /// <param name="speed">Скорость движения.</param>

        /// <param name="color">Цвет бревна.</param>

        public Log(float position, int row, float width,

        float speed, Color color)

        {

            Position = position;

            Row = row;

            Width = width;

            Speed = speed;

            Color = color;

        }

        /// <summary>

        /// Обновляет положение бревна.

        /// </summary>

        /// <param name="deltaTime">Прошедшее время.</param>

        public void Move(float deltaTime)

        {

            Position += Speed * deltaTime;

        }

    }

}

