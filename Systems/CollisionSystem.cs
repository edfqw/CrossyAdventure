using CrossyAdventure2;
using CrossyAdventure2.Entities;
using System.Collections.Generic;

namespace CrossyAdventure2

{

    /// <summary>

    /// Проверяет столкновения игрока с транспортом.

    /// </summary>

    public class CollisionSystem

    {

        /// <summary>

        /// Проверяет наличие столкновения игрока с автомобилями.

        /// </summary>

        /// <param name="player">Игрок.</param>

        /// <param name="vehicles">Список автомобилей.</param>

        /// <returns>True, если произошло столкновение.</returns>

        public bool CheckCollision(

        Player player,

        List<Vehicle> vehicles)

        {

            foreach (Vehicle vehicle in vehicles)

            {

                if (player.Row != vehicle.Row)

                {

                    continue;

                }

                float playerLeft = player.Column;

                float playerRight = player.Column + 1;

                float vehicleLeft = vehicle.Position;

                float vehicleRight = vehicle.Position + vehicle.Width;

                if (playerLeft < vehicleRight &&

                playerRight > vehicleLeft)

                {

                    return true;

                }

            }

            return false;

        }

    }

}