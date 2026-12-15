using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2.Entities
{

/// <summary>

/// Представляет автомобиль на игровом поле.

/// Хранит положение, скорость и внешний вид автомобиля.

/// </summary>

public class Vehicle

    {

        /// <summary>

        /// Возвращает или задаёт горизонтальное положение автомобиля.

        /// </summary>

        public float Position { get; set; }

        /// <summary>

        /// Возвращает или задаёт номер дорожной полосы.

        /// </summary>

        public int Row { get; set; }

        /// <summary>

        /// Возвращает или задаёт ширину автомобиля в клетках.

        /// </summary>

        public float Width { get; set; }

        /// <summary>

        /// Возвращает или задаёт скорость автомобиля.

        /// </summary>

        public float Speed { get; set; }

        /// <summary>

        /// Возвращает или задаёт цвет автомобиля.

        /// </summary>

        public Color Color { get; set; }

        /// <summary>

        /// Создаёт автомобиль с заданными параметрами.

        /// </summary>

        /// <param name="position">Начальная позиция.</param>

        /// <param name="row">Номер дорожной полосы.</param>

        /// <param name="width">Ширина автомобиля.</param>

        /// <param name="speed">Скорость движения.</param>

        /// <param name="color">Цвет автомобиля.</param>

        public Vehicle(

        float position,

        int row,

        float width,

        float speed,

        Color color)

        {

            Position = position;

            Row = row;

            Width = width;

            Speed = speed;

            Color = color;

        }

        /// <summary>

        /// Перемещает автомобиль по горизонтали.

        /// </summary>

        /// <param name="deltaTime">Время обновления в секундах.</param>

        public void Move(float deltaTime)

        {

            Position += Speed * deltaTime;

        }

    }

}