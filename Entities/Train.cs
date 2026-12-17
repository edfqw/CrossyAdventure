using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    /// <summary>

    /// Представляет движущийся железнодорожный состав.

    /// </summary>

    public class Train

    {

        public float Position { get; set; }

        public int Row { get; set; }

        public float Speed { get; set; }

        public float Length { get; set; }

        public bool DirectionRight { get; set; }

        public int CarriageCount { get; set; }

        public Train(

        float position,

        int row,

        float speed,

        bool directionRight,

        int carriageCount)

        {

            Position = position;

            Row = row;

            Speed = speed;

            DirectionRight = directionRight;

            CarriageCount = carriageCount;

            Length = 2.2f + carriageCount * 1.8f;

        }

        /// <summary>

        /// Перемещает состав по железнодорожной полосе.

        /// </summary>

        public void Move(float deltaTime)

        {

            float direction = DirectionRight ? 1f : -1f;

            Position += Speed * direction * deltaTime;

        }

    }

}