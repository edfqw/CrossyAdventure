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

/// Управляет транспортом на игровом поле.

/// Создаёт автомобили и обновляет их положение.

/// </summary>

public class TrafficSystem

    {

        private const int BoardWidth = 10;

        private List<Vehicle> vehicles;

        /// <summary>

        /// Возвращает список всех автомобилей.

        /// </summary>

        public List<Vehicle> Vehicles

        {

            get { return vehicles; }

        }

        /// <summary>

        /// Создаёт систему движения транспорта.

        /// </summary>

        public TrafficSystem()

        {

            vehicles = new List<Vehicle>();

            CreateVehicles();

        }

        /// <summary>

        /// Создаёт начальный набор автомобилей.

        /// </summary>

        private void CreateVehicles()

        {

            vehicles.Add(new Vehicle(

            0.5f, 1, 1.3f, 1.5f, Color.Red));

            vehicles.Add(new Vehicle(

            4.5f, 1, 1.3f, 1.5f, Color.Orange));

            vehicles.Add(new Vehicle(

            8.0f, 1, 1.3f, 1.5f, Color.DarkRed));

            vehicles.Add(new Vehicle(

            1.0f, 5, 1.5f, -2.0f, Color.Blue));

            vehicles.Add(new Vehicle(

            5.0f, 5, 1.5f, -2.0f, Color.Purple));

            vehicles.Add(new Vehicle(

            9.0f, 5, 1.5f, -2.0f, Color.DarkBlue));

        }

        /// <summary>

        /// Обновляет положение всех автомобилей.

        /// </summary>

        /// <param name="deltaTime">Время между обновлениями.</param>

        public void Update(float deltaTime)

        {

            foreach (Vehicle vehicle in vehicles)

            {

                vehicle.Move(deltaTime);

                if (vehicle.Speed > 0 &&

                vehicle.Position > BoardWidth)

                {

                    vehicle.Position = -vehicle.Width;

                }

                if (vehicle.Speed < 0 &&

                vehicle.Position < -vehicle.Width)

                {

                    vehicle.Position = BoardWidth;

                }

            }

        }

    }

}