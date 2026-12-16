using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

    /// <summary>

    /// Игровой персонаж с плавным перемещением по игровому полю.

    /// </summary>

    public class Player

    {

        private int column;

        private int row;

        private float visualColumn;

        private float visualRow;

        private float startColumn;

        private float startRow;

        private float targetColumn;

        private float targetRow;

        private float animationTime;

        private float animationDuration;

        private bool isMoving;

        private const float MoveSpeed = 7.5f;

        public int Column

        {

            get { return column; }

        }

        public int Row

        {

            get { return row; }

        }

        public float VisualColumn

        {

            get { return visualColumn; }

        }

        public float VisualRow

        {

            get { return visualRow; }

        }

        public bool IsMoving

        {

            get { return isMoving; }

        }

        public Player(int startColumn, int startRow)

        {

            column = startColumn;

            row = startRow;

            visualColumn = startColumn;

            visualRow = startRow;

            startColumn = column;

            startRow = row;

            targetColumn = column;

            targetRow = row;

        }

        /// <summary>

        /// Запускает перемещение персонажа на соседнюю клетку.

        /// </summary>

        public void Move(

        int columnChange,

        int rowChange,

        int columns,

        int rows)

        {

            if (isMoving)

            {

                return;

            }

            int newColumn = column + columnChange;

            int newRow = row + rowChange;

            if (newColumn < 0 || newColumn >= columns ||

            newRow < 0 || newRow >= rows)

            {

                return;

            }

            if (columnChange == 0 && rowChange == 0)

            {

                return;

            }

            column = newColumn;

            row = newRow;

            startColumn = visualColumn;

            startRow = visualRow;

            targetColumn = newColumn;

            targetRow = newRow;

            animationTime = 0;

            animationDuration = 1f / MoveSpeed;

            isMoving = true;

        }

        /// <summary>

        /// Обновляет анимацию перемещения.

        /// </summary>

        public void Update(float deltaTime)

        {

            if (!isMoving)

            {

                return;

            }

            animationTime += deltaTime;

            float progress = animationTime / animationDuration;

            if (progress >= 1f)

            {

                progress = 1f;

                isMoving = false;

            }

            visualColumn = startColumn +

            (targetColumn - startColumn) * progress;

            visualRow = startRow +

            (targetRow - startRow) * progress;

        }

        /// <summary>

        /// Перемещает персонажа вместе с движущимся бревном.

        /// </summary>

        public void MoveWithLog(float deltaColumn, int columns)

        {

            if (isMoving)

            {

                return;

            }

            visualColumn += deltaColumn;

            if (visualColumn < 0)

            {

                visualColumn = 0;

            }

            if (visualColumn > columns - 1)

            {

                visualColumn = columns - 1;

            }

            column = (int)Math.Floor(visualColumn + 0.0001f);

        }

    }

}