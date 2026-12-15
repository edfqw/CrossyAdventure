using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

/// <summary>

/// Представляет игрового персонажа.

/// Хранит его положение и управляет перемещением.

/// </summary>

public class Player

    {

        private int column;

        private int row;

        /// <summary>

        /// Возвращает текущий столбец игрока.

        /// </summary>

        public int Column

        {

            get { return column; }

        }

        /// <summary>

        /// Возвращает текущую строку игрока.

        /// </summary>

        public int Row

        {

            get { return row; }

        }

        /// <summary>

        /// Создаёт игрока в начальной позиции.

        /// </summary>

        /// <param name="startColumn">Начальный столбец.</param>

        /// <param name="startRow">Начальная строка.</param>

        public Player(int startColumn, int startRow)

        {

            column = startColumn;

            row = startRow;

        }

        /// <summary>

        /// Перемещает игрока по игровому полю.

        /// </summary>

        /// <param name="columnChange">Изменение столбца.</param>

        /// <param name="rowChange">Изменение строки.</param>

        /// <param name="columns">Количество столбцов.</param>

        /// <param name="rows">Количество строк.</param>

        public void Move(

        int columnChange,

        int rowChange,

        int columns,

        int rows)

        {

            int newColumn = column + columnChange;

            int newRow = row + rowChange;

            if (newColumn < 0 || newColumn >= columns)

            {

                return;

            }

            if (newRow < 0 || newRow >= rows)

            {

                return;

            }

            column = newColumn;

            row = newRow;

        }

    }

}