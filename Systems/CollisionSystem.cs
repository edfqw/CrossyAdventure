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

        public bool CheckCollision(

        Player player,

        List<Vehicle> vehicles)

        {

            foreach (Vehicle vehicle in vehicles)

            {

                if (vehicle.Row != player.Row)

                {

                    continue;

                }

                float playerLeft = player.VisualColumn;

                float playerRight = playerLeft + 1f;

                float vehicleLeft = vehicle.Position;

                float vehicleRight = vehicle.Position + vehicle.Width;

                if (playerRight > vehicleLeft &&

                playerLeft < vehicleRight)

                {

                    return true;

                }

            }

            return false;

        }

    }

}