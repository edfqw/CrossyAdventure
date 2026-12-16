using CrossyAdventure2.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    /// <summary>

    /// Управляет движением и генерацией автомобилей.

    /// </summary>

    public class TrafficSystem

    {

        private const int BoardWidth = 14;

        private List<Vehicle> vehicles;

        private HashSet<int> generatedRows;

        private Random random;

        public List<Vehicle> Vehicles

        {

            get { return vehicles; }

        }

        public TrafficSystem()

        {

            vehicles = new List<Vehicle>();

            generatedRows = new HashSet<int>();

            random = new Random();

        }

        /// <summary>

        /// Обновляет машины и создаёт транспорт

        /// на новых дорожных полосах.

        /// </summary>

        public void Update(

        float deltaTime,

        WorldGenerator worldGenerator,

        int playerRow)

        {

            GenerateVehicles(worldGenerator);

            MoveVehicles(deltaTime);

            // Удаляем транспорт, оставшийся далеко позади игрока.

            vehicles.RemoveAll(vehicle =>

            vehicle.Row < playerRow - 12);

        }

        /// <summary>

        /// Совместимость со старым вызовом обновления.

        /// </summary>

        public void Update(float deltaTime)

        {

            MoveVehicles(deltaTime);

        }

        /// <summary>

        /// Создаёт автомобили на новых дорожных полосах.

        /// </summary>

        public void Reset()
        {
            vehicles.Clear();
            generatedRows.Clear();
        }
        private void GenerateVehicles(WorldGenerator worldGenerator)

        {

            foreach (WorldLane lane in worldGenerator.Lanes.Values)

            {

                if (lane.Type != LaneType.Road)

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

                Color[] colors =

                {

Color.Crimson,

Color.DodgerBlue,

Color.Orange,

Color.MediumPurple,

Color.Gold,

Color.DarkRed

};

                float firstPosition = random.Next(0, 3);

                float secondPosition = firstPosition + 4.5f;

                float thirdPosition = firstPosition + 9f;

                CreateVehicle(

                firstPosition,

                lane.Row,

                1.3f,

                directionSpeed,

                colors[random.Next(colors.Length)]);

                CreateVehicle(

                secondPosition,

                lane.Row,

                1.5f,

                directionSpeed,

                colors[random.Next(colors.Length)]);

                CreateVehicle(

                thirdPosition,

                lane.Row,

                1.2f,

                directionSpeed,

                colors[random.Next(colors.Length)]);

            }

        }

        /// <summary>

        /// Добавляет автомобиль в игровой мир.

        /// </summary>

        private void CreateVehicle(

        float position,

        int row,

        float width,

        float speed,

        Color color)

        {

            vehicles.Add(

            new Vehicle(position, row, width, speed, color));

        }

        /// <summary>

        /// Перемещает автомобили и переносит их

        /// на противоположную сторону дороги.

        /// </summary>

        private void MoveVehicles(float deltaTime)

        {

            foreach (Vehicle vehicle in vehicles)

            {

                vehicle.Move(deltaTime);

                if (vehicle.Speed > 0 &&

                vehicle.Position > BoardWidth)

                {

                    vehicle.Position = -vehicle.Width;

                }

                else if (vehicle.Speed < 0 &&

                vehicle.Position + vehicle.Width < 0)

                {

                    vehicle.Position = BoardWidth;

                }

            }

        }

    }

}