using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    using System;

    namespace CrossyAdventure2

    {

        /// <summary>

        /// Управляет плавным перемещением камеры за игроком.

        /// </summary>

        public class Camera2D

        {

            private float offsetY;

            private float smoothSpeed;

            private int visibleRows;

            public float OffsetY

            {

                get { return offsetY; }

            }

            public Camera2D()

            {

                offsetY = 0;

                smoothSpeed = 8f;

                visibleRows = 9;

            }

            public void Update(

            float playerVisualRow,

            int cellSize,

            int visibleRows,

            float deltaTime)

            {

                this.visibleRows = visibleRows;

                float targetY = playerVisualRow * cellSize;

                float difference = targetY - offsetY;

                offsetY += difference * smoothSpeed * deltaTime;

            }

            /// <summary>

            /// Возвращает экранную координату строки игрового мира.

            /// Чем выше строка мира, тем выше она отображается.

            /// </summary>

            public float GetScreenY(int worldRow, int cellSize)

            {

                float anchorY = visibleRows * 0.65f * cellSize;

                return anchorY - worldRow * cellSize + offsetY;

            }

            public float GetScreenY(float worldRow, int cellSize)

            {

                float anchorY = visibleRows * 0.65f * cellSize;

                return anchorY - worldRow * cellSize + offsetY;

            }

            public void Reset()

            {

                offsetY = 0;

            }

        }

    }
}