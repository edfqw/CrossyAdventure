using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{
    /// <summary>

    /// Управляет общим временем и фазами игровых анимаций.

    /// </summary>

    public class AnimationSystem

    {

        private float elapsedTime;

        public float ElapsedTime

        {

            get { return elapsedTime; }

        }

        public float WaterPhase

        {

            get { return elapsedTime * 1.5f; }

        }

        public float ShinePhase

        {

            get { return elapsedTime * 2.5f; }

        }

        public float WheelPhase

        {

            get { return elapsedTime * 8f; }

        }

        public float LogPhase

        {

            get { return elapsedTime * 2f; }

        }

        public float EnvironmentPhase

        {

            get { return elapsedTime * 0.8f; }

        }

        public AnimationSystem()

        {

            elapsedTime = 0f;

        }

        /// <summary>

        /// Обновляет время игровых анимаций.

        /// </summary>

        public void Update(float deltaTime)

        {

            if (deltaTime <= 0f)

            {

                return;

            }

            elapsedTime += deltaTime;

            if (elapsedTime >= 10000f)

            {

                elapsedTime = 0f;

            }

        }

        /// <summary>

        /// Возвращает значение плавного колебания от -1 до 1.

        /// </summary>

        public float GetWave(float phase)

        {

            return (float)Math.Sin(phase);

        }

        /// <summary>

        /// Возвращает значение пульсации от 0 до 1.

        /// </summary>

        public float GetPulse(float phase)

        {

            return (float)((Math.Sin(phase) + 1f) / 2f);

        }

        /// <summary>

        /// Сбрасывает время анимаций.

        /// </summary>

        public void Reset()

        {

            elapsedTime = 0f;

        }

    }

}