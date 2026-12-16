using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

    /// <summary>

    /// Игровой персонаж с плавным перемещением

    /// и анимацией прыжка в бесконечном мире.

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

        private float jumpOffset;

        private bool isMoving;

        private const float MoveSpeed = 7.5f;

        private const float JumpHeight = 14f;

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

        public float JumpOffset

        {

            get { return jumpOffset; }

        }

        public bool IsMoving

        {

            get { return isMoving; }

        }

        public Player(int startColumn, int startRow)

        {

            ResetPosition(startColumn, startRow);

        }

        /// <summary>

        /// Перемещает персонажа на соседнюю клетку.

        /// Возвращает true, если перемещение началось.

        /// </summary>

        public bool Move(

        int columnChange,

        int rowChange,

        int columns)

        {

            if (isMoving)

            {

                return false;

            }

            int newColumn = column + columnChange;

            int newRow = row + rowChange;

            if (newColumn < 0 || newColumn >= columns)

            {

                return false;

            }

            if (newRow < 0)

            {

                return false;

            }

            if (columnChange == 0 && rowChange == 0)

            {

                return false;

            }

            column = newColumn;

            row = newRow;

            startColumn = visualColumn;

            startRow = visualRow;

            targetColumn = newColumn;

            targetRow = newRow;

            animationTime = 0;

            animationDuration = 1f / MoveSpeed;

            jumpOffset = 0;

            isMoving = true;

            return true;

        }

        /// <summary>

        /// Обновляет анимацию перемещения и прыжка.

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

            jumpOffset = (float)Math.Sin(progress * Math.PI) *

            JumpHeight;

            if (!isMoving)

            {

                jumpOffset = 0;

            }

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

        /// <summary>

        /// Возвращает персонажа на заданную стартовую позицию.

        /// </summary>

        public void ResetPosition(int newColumn, int newRow)

        {

            column = newColumn;

            row = newRow;

            visualColumn = newColumn;

            visualRow = newRow;

            startColumn = newColumn;

            startRow = newRow;

            targetColumn = newColumn;

            targetRow = newRow;

            animationTime = 0;

            animationDuration = 0;

            jumpOffset = 0;

            isMoving = false;

        }

    }

}