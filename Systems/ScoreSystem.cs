using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    internal class ScoreSystem
    {/// <summary>

     /// Управляет очками и лучшим результатом игрока.

     /// </summary>

            private int currentScore;

            private int bestScore;

            private int startRow;

            private int highestRow;

            public int CurrentScore

            {

                get { return currentScore; }

            }

            public int BestScore

            {

                get { return bestScore; }

            }

            public ScoreSystem()

            {

                currentScore = 0;

                bestScore = 0;

                startRow = 6;

                highestRow = startRow;

            }

            /// <summary>

            /// Обновляет результат при продвижении игрока.

            /// </summary>

            public void Update(int playerRow)

            {

                if (playerRow > highestRow)

                {

                    highestRow = playerRow;

                    currentScore = highestRow - startRow;

                    if (currentScore > bestScore)

                    {

                        bestScore = currentScore;

                    }

                }

            }

            /// <summary>

            /// Начинает новый раунд, сохраняя рекорд.

            /// </summary>

            public void ResetRun(int playerRow)

            {

                currentScore = 0;

                startRow = playerRow;

                highestRow = playerRow;

            }

        }

    }

