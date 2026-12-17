using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2.Systems
{
    /// <summary>
    /// Система анимированного дыма и пара паровоза.
    /// </summary>
    public class TrainSmokeSystem
    {
        private class Particle
        {
            public float X;
            public float Y;
            public float VelocityX;
            public float VelocityY;
            public float Life;
            public float MaxLife;
            public float Size;
            public bool IsSteam;
        }

        private List<Particle> particles;
        private Random random;
        private float smokeTimer;
        private float steamTimer;

        public TrainSmokeSystem()
        {
            particles = new List<Particle>();
            random = new Random();

            smokeTimer = 0f;
            steamTimer = 0f;
        }

        /// <summary>
        /// Создаёт частицы дыма из трубы.
        /// </summary>
        public void EmitSmoke(
            float x,
            float y,
            bool directionRight,
            float deltaTime)
        {
            smokeTimer += deltaTime;

            if (smokeTimer < 0.12f)
                return;

            smokeTimer = 0f;

            Particle particle = new Particle();

            particle.X = x;
            particle.Y = y;

            particle.VelocityX = directionRight
                ? -12f + random.Next(-8, 8)
                : 12f + random.Next(-8, 8);

            particle.VelocityY = -28f - random.Next(0, 15);

            particle.Life = 1.8f;
            particle.MaxLife = particle.Life;

            particle.Size = 9f + random.Next(0, 7);
            particle.IsSteam = false;

            particles.Add(particle);
        }

        /// <summary>
        /// Создаёт периодические выбросы пара возле колёс.
        /// </summary>
        public void EmitSteam(
            float x,
            float y,
            float deltaTime)
        {
            steamTimer += deltaTime;

            if (steamTimer < 0.65f)
                return;

            steamTimer = 0f;

            for (int i = 0; i < 2; i++)
            {
                Particle particle = new Particle();

                particle.X = x + random.Next(-5, 6);
                particle.Y = y + random.Next(-3, 4);

                particle.VelocityX = random.Next(-15, 16);
                particle.VelocityY = -20f - random.Next(0, 15);

                particle.Life = 0.7f;
                particle.MaxLife = particle.Life;

                particle.Size = 5f + random.Next(0, 4);
                particle.IsSteam = true;

                particles.Add(particle);
            }
        }

        /// <summary>
        /// Обновляет движение и прозрачность частиц.
        /// </summary>
        public void Update(float deltaTime)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle particle = particles[i];

                particle.X += particle.VelocityX * deltaTime;
                particle.Y += particle.VelocityY * deltaTime;

                particle.VelocityY -= 3f * deltaTime;

                particle.VelocityX *= 0.98f;

                particle.Life -= deltaTime;

                particle.Size +=
                    (particle.IsSteam ? 12f : 8f) * deltaTime;

                if (particle.Life <= 0f)
                {
                    particles.RemoveAt(i);
                }
            }

            // Ограничиваем количество частиц.
            if (particles.Count > 250)
            {
                particles.RemoveRange(
                    0,
                    particles.Count - 250);
            }
        }

        /// <summary>
        /// Отрисовывает все частицы.
        /// </summary>
        public void Draw(Graphics graphics)
        {
            graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (Particle p in particles)
            {
                float lifeRatio = p.Life / p.MaxLife;

                if (lifeRatio <= 0)
                    continue;

                int alpha = (int)(lifeRatio * 150f);

                if (alpha > 150)
                    alpha = 150;

                if (p.IsSteam)
                {
                    // Светлое облако пара.
                    Color steamColor = Color.FromArgb(
                        alpha,
                        220,
                        230,
                        240);

                    DrawCloudPart(
                        graphics,
                        steamColor,
                        p.X,
                        p.Y,
                        p.Size * 0.75f);

                    DrawCloudPart(
                        graphics,
                        Color.FromArgb(
                            alpha / 2,
                            245,
                            245,
                            250),
                        p.X + p.Size * 0.35f,
                        p.Y - p.Size * 0.25f,
                        p.Size * 0.6f);
                }
                else
                {
                    // Объёмное серое облако дыма.
                    Color darkSmoke = Color.FromArgb(
                        alpha,
                        55,
                        58,
                        63);

                    Color middleSmoke = Color.FromArgb(
                        alpha * 3 / 4,
                        75,
                        78,
                        83);

                    Color lightSmoke = Color.FromArgb(
                        alpha / 2,
                        100,
                        103,
                        108);

                    DrawCloudPart(
                        graphics,
                        darkSmoke,
                        p.X,
                        p.Y,
                        p.Size);

                    DrawCloudPart(
                        graphics,
                        middleSmoke,
                        p.X - p.Size * 0.35f,
                        p.Y - p.Size * 0.25f,
                        p.Size * 0.75f);

                    DrawCloudPart(
                        graphics,
                        middleSmoke,
                        p.X + p.Size * 0.35f,
                        p.Y - p.Size * 0.2f,
                        p.Size * 0.8f);

                    DrawCloudPart(
                        graphics,
                        lightSmoke,
                        p.X,
                        p.Y - p.Size * 0.45f,
                        p.Size * 0.65f);
                }
            }
        }

        private void DrawCloudPart(
            Graphics graphics,
            Color color,
            float x,
            float y,
            float size)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillEllipse(
                    brush,
                    x - size / 2f,
                    y - size / 2f,
                    size,
                    size);
            }
        }
        public void Reset()
        {
            particles.Clear();
        }
    }
}