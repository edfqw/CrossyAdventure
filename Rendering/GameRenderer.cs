using CrossyAdventure2;
using CrossyAdventure2.CrossyAdventure2;
using CrossyAdventure2.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/// <summary>

/// Отвечает за визуальное отображение игрового мира.

/// </summary>

public class GameRenderer

{

    private const int CellSize = 60;

    private const int Columns = 14;

    private const int VisibleRows = 9;

    private readonly Font roadFont =

    new Font("Arial", 8, FontStyle.Bold);

    private readonly Random random = new Random();

    private AnimationSystem animationSystem;

    public void SetAnimationSystem(AnimationSystem system)
    {
        animationSystem = system;
    }

    public void DrawBoard(

    Graphics graphics,

    Size panelSize,

    Camera2D camera,

    WorldGenerator worldGenerator)

    {

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        graphics.Clear(Color.FromArgb(35, 38, 42));

        int cameraRow = Math.Max(

        0,

        (int)(camera.OffsetY / CellSize));

        int firstRow = Math.Max(0, cameraRow - 5);

        int lastRow = cameraRow + VisibleRows + 5;

        for (int row = firstRow; row <= lastRow; row++)

        {

            WorldLane lane = worldGenerator.GetLane(row);

            LaneType type = lane == null

            ? LaneType.Grass

            : lane.Type;

            int y = (int)camera.GetScreenY(row, CellSize);

            DrawLane(graphics, type, row, y);

        }

        DrawGrid(graphics, camera);

    }

    private void DrawLane(

    Graphics graphics,

    LaneType type,

    int row,

    int y)

    {

        Rectangle area = new Rectangle(

        0,

        y,

        Columns * CellSize,

        CellSize);

        if (type == LaneType.Grass)

        {

            DrawGrass(graphics, area, row);

        }

        else if (type == LaneType.Road)

        {

            DrawRoad(graphics, area);

        }

        else if (type == LaneType.River)

        {

            DrawRiver(graphics, area, row);

        }

    }

    private void DrawGrass(

    Graphics graphics,

    Rectangle area,

    int row)

    {

        using (LinearGradientBrush brush =

        new LinearGradientBrush(

        area,

        Color.FromArgb(112, 190, 83),

        Color.FromArgb(75, 151, 66),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(brush, area);

        }

        // Небольшие декоративные участки травы.

        for (int column = 0; column < Columns; column++)

        {

            int seed = row * 100 + column * 17;

            int x = column * CellSize + 10 + Math.Abs(seed % 35);

            int y = area.Y + 10 + Math.Abs(seed % 30);

            using (SolidBrush detailBrush =

            new SolidBrush(Color.FromArgb(65, 45, 115, 49)))

            {

                graphics.FillEllipse(

                detailBrush,

                x,

                y,

                5,

                5);

            }

            using (Pen grassPen =

            new Pen(Color.FromArgb(100, 220, 245, 135), 2))

            {

                graphics.DrawLine(

                grassPen,

                x + 8,

                y + 5,

                x + 11,

                y - 2);

            }

        }

        using (Pen borderPen =

        new Pen(Color.FromArgb(35, 70, 120, 55), 2))

        {

            graphics.DrawLine(

            borderPen,

            area.Left,

            area.Bottom - 1,

            area.Right,

            area.Bottom - 1);

        }

    }

    private void DrawRoad(

    Graphics graphics,

    Rectangle area)

    {

        using (LinearGradientBrush brush =

        new LinearGradientBrush(

        area,

        Color.FromArgb(76, 80, 86),

        Color.FromArgb(43, 46, 52),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(brush, area);

        }

        // Края дороги.

        using (Pen edgePen =

        new Pen(Color.FromArgb(190, 205, 205, 195), 3))

        {

            graphics.DrawLine(

            edgePen,

            area.Left,

            area.Top + 2,

            area.Right,

            area.Top + 2);

            graphics.DrawLine(

            edgePen,

            area.Left,

            area.Bottom - 2,

            area.Right,

            area.Bottom - 2);

        }

        // Пунктирная разметка.

        using (Pen markingPen =

        new Pen(Color.FromArgb(220, 235, 220, 125), 3))

        {

            markingPen.DashPattern = new float[] { 5, 5 };

            int centerY = area.Y + CellSize / 2;

            graphics.DrawLine(

            markingPen,

            area.Left,

            centerY,

            area.Right,

            centerY);

        }

    }

    private void DrawRiver(

Graphics graphics,

Rectangle area,

int row)

    {

        float time = animationSystem == null

        ? 0f

        : animationSystem.WaterPhase;

        float shineTime = animationSystem == null

        ? 0f

        : animationSystem.ShinePhase;

        using (LinearGradientBrush brush =

        new LinearGradientBrush(

        area,

        Color.FromArgb(55, 175, 220),

        Color.FromArgb(15, 85, 155),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(brush, area);

        }

        // Движущиеся полосы течения.

        for (int i = 0; i < 5; i++)

        {

            float offset = (time * 22f + i * 95f) % (Columns * CellSize + 100);

            float x = offset - 50;

            float y = area.Y + 8 + i * 11;

            using (Pen currentPen =

            new Pen(Color.FromArgb(35, 185, 235, 255), 3))

            {

                graphics.DrawArc(

                currentPen,

                x,

                y,

                65,

                13,

                10,

                155);

            }

        }

        // Светлые волны.

        for (int column = 0; column < Columns; column++)

        {

            float phase = time + column * 0.8f + row * 0.35f;

            float x = column * CellSize +

            10 +

            (float)Math.Sin(phase) * 12f;

            float y = area.Y + 12 +

            (float)Math.Sin(phase * 0.7f) * 8f;

            using (Pen wavePen =

            new Pen(Color.FromArgb(105, 205, 240, 255), 2))

            {

                graphics.DrawArc(

                wavePen,

                x,

                y,

                25,

                9,

                0,

                180);

            }

        }

        // Перемещающиеся блики.

        for (int i = 0; i < 12; i++)

        {

            float phase = shineTime + i * 1.7f + row;

            float x = (i * 83 + time * 35f) %

            (Columns * CellSize - 12);

            float y = area.Y + 8 +

            (float)((Math.Sin(phase) + 1f) * 19f);

            float pulse = (float)((Math.Sin(phase * 2f) + 1f) / 2f);

            int alpha = 45 + (int)(pulse * 115);

            using (SolidBrush shineBrush =

            new SolidBrush(Color.FromArgb(

            alpha,

            225,

            250,

            255)))

            {

                graphics.FillEllipse(

                shineBrush,

                x,

                y,

                9 + pulse * 5,

                3 + pulse * 2);

            }

        }

        // Мелкая рябь.

        for (int i = 0; i < 8; i++)

        {

            float phase = time * 1.3f + i * 2.1f;

            float x = (i * 107 + time * 18f) %

            (Columns * CellSize - 15);

            float y = area.Y + 5 +

            (float)((Math.Sin(phase) + 1f) * 23f);

            using (Pen ripplePen =

            new Pen(Color.FromArgb(65, 220, 245, 255), 1))

            {

                graphics.DrawEllipse(

                ripplePen,

                x,

                y,

                12,

                5);

            }

        }

        // Границы воды.

        using (Pen borderPen =

        new Pen(Color.FromArgb(100, 180, 230, 255), 2))

        {

            graphics.DrawLine(

            borderPen,

            area.Left,

            area.Top,

            area.Right,

            area.Top);

            graphics.DrawLine(

            borderPen,

            area.Left,

            area.Bottom - 1,

            area.Right,

            area.Bottom - 1);

        }

    }

    private void DrawGrid(

    Graphics graphics,

    Camera2D camera)

    {

        using (Pen gridPen =

        new Pen(Color.FromArgb(35, 0, 0, 0), 1))

        {

            for (int column = 0; column <= Columns; column++)

            {

                int x = column * CellSize;

                graphics.DrawLine(

                gridPen,

                x,

                0,

                x,

                VisibleRows * CellSize);

            }

            int cameraRow = Math.Max(

            0,

            (int)(camera.OffsetY / CellSize));

            for (int row = cameraRow - 5;

            row <= cameraRow + VisibleRows + 5;

            row++)

            {

                int y = (int)camera.GetScreenY(row, CellSize);

                graphics.DrawLine(

                gridPen,

                0,

                y,

                Columns * CellSize,

                y);

            }

        }

    }

    public void DrawVehicles(

    Graphics graphics,

    IEnumerable<Vehicle> vehicles,

    Camera2D camera)

    {

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (Vehicle vehicle in vehicles)

        {

            float x = vehicle.Position * CellSize;

            float y = camera.GetScreenY(

            vehicle.Row,

            CellSize);

            float width = vehicle.Width * CellSize;

            RectangleF shadow = new RectangleF(

            x + 3,

            y + 13,

            width,

            36);

            using (SolidBrush shadowBrush =

            new SolidBrush(Color.FromArgb(65, 0, 0, 0)))

            {

                graphics.FillEllipse(shadowBrush, shadow);

            }

            RectangleF body = new RectangleF(

            x,

            y + 10,

            width,

            35);

            // Основной кузов.

            using (SolidBrush bodyBrush =

            new SolidBrush(vehicle.Color))

            {

                FillRoundedRectangle(

                graphics,

                bodyBrush,

                body,

                9);

            }

            // Нижняя тёмная часть кузова.

            using (SolidBrush darkBrush =

            new SolidBrush(Color.FromArgb(100, 0, 0, 0)))

            {

                graphics.FillRectangle(

                darkBrush,

                x + 5,

                y + 36,

                width - 10,

                7);

            }

            // Кабина.

            RectangleF cabin = new RectangleF(

            x + width * 0.25f,

            y + 3,

            width * 0.5f,

            28);

            using (SolidBrush cabinBrush =

            new SolidBrush(Color.FromArgb(225, 235, 240, 245)))

            {

                FillRoundedRectangle(

                graphics,

                cabinBrush,

                cabin,

                6);

            }

            // Стекло.

            RectangleF window = new RectangleF(

            cabin.X + 3,

            cabin.Y + 3,

            cabin.Width - 6,

            cabin.Height - 8);

            using (SolidBrush glassBrush =

            new SolidBrush(Color.FromArgb(75, 145, 180)))

            {

                FillRoundedRectangle(

                graphics,

                glassBrush,

                window,

                4);

            }

            // Колёса с анимацией вращения.

            float wheelPhase = animationSystem == null

            ? 0f

            : animationSystem.WheelPhase;

            DrawAnimatedWheel(graphics, x + 7, y + 7, wheelPhase);

            DrawAnimatedWheel(graphics, x + width - 19, y + 7, wheelPhase);

            DrawAnimatedWheel(graphics, x + 7, y + 36, wheelPhase);

            DrawAnimatedWheel(graphics, x + width - 19, y + 36, wheelPhase);

            // Свет фар.

            float lightPulse = animationSystem == null

            ? 0.5f

            : (float)((Math.Sin(animationSystem.ShinePhase * 2f) + 1f) / 2f);

            int lightAlpha = 170 + (int)(lightPulse * 85);

            using (SolidBrush glowBrush =

            new SolidBrush(Color.FromArgb(

            45 + (int)(lightPulse * 35),

            255,

            220,

            100)))

            {

                graphics.FillEllipse(glowBrush, x - 2, y + 10, 15, 17);

                graphics.FillEllipse(glowBrush, x + width - 13, y + 10, 15, 17);

            }

            using (SolidBrush lightBrush =

            new SolidBrush(Color.FromArgb(

            lightAlpha,

            255,

            240,

            150)))

            {

                graphics.FillEllipse(lightBrush, x + 3, y + 15, 5, 7);

                graphics.FillEllipse(lightBrush, x + width - 8, y + 15, 5, 7);

            }

            // Фары.

            using (SolidBrush lightBrush =

            new SolidBrush(Color.FromArgb(255, 255, 220, 110)))

            {

                graphics.FillEllipse(

                lightBrush,

                x + 3,

                y + 15,

                5,

                7);

                graphics.FillEllipse(

                lightBrush,

                x + width - 8,

                y + 15,

                5,

                7);

            }

            // Контур кузова.

            using (Pen outlinePen =

            new Pen(Color.FromArgb(90, 0, 0, 0), 1.5f))

            {

                DrawRoundedRectangle(

                graphics,

                outlinePen,

                body,

                9);

            }

        }

    }

    private void DrawAnimatedWheel(

Graphics graphics,

float x,

float y,

float phase)

    {

        RectangleF wheel = new RectangleF(

        x,

        y,

        12,

        15);

        using (SolidBrush wheelBrush =

        new SolidBrush(Color.FromArgb(25, 27, 30)))

        {

            graphics.FillEllipse(wheelBrush, wheel);

        }

        float centerX = x + 6;

        float centerY = y + 7.5f;

        using (SolidBrush hubBrush =

        new SolidBrush(Color.FromArgb(145, 150, 155)))

        {

            graphics.FillEllipse(

            hubBrush,

            centerX - 2,

            centerY - 2,

            4,

            4);

        }

        GraphicsState state = graphics.Save();

        graphics.TranslateTransform(centerX, centerY);

        graphics.RotateTransform(phase * 180f / (float)Math.PI);

        using (Pen spokePen =

        new Pen(Color.FromArgb(160, 185, 190, 195), 1))

        {

            graphics.DrawLine(spokePen, -3, 0, 3, 0);

            graphics.DrawLine(spokePen, 0, -5, 0, 5);

        }

        graphics.Restore(state);

    }
    public void DrawLogs(

    Graphics graphics,

    IEnumerable<Log> logs,

    Camera2D camera)

    {

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (Log log in logs)

        {

            float x = log.Position * CellSize;

            float y = camera.GetScreenY(

            log.Row,

            CellSize);

            float logPhase = animationSystem == null
                ? 0f
                : animationSystem.LogPhase;

            y += (float)Math.Sin(
                logPhase + log.Position * 0.5f) * 2f;

            float width = log.Width * CellSize;

            RectangleF shadow = new RectangleF(

            x + 3,

            y + 35,

            width,

            17);

            using (SolidBrush shadowBrush =

            new SolidBrush(Color.FromArgb(65, 0, 0, 0)))

            {

                graphics.FillEllipse(shadowBrush, shadow);

            }

            RectangleF body = new RectangleF(

            x,

            y + 13,

            width,

            32);

            // Основная древесина.

            using (LinearGradientBrush woodBrush =

            new LinearGradientBrush(

            body,

            Color.FromArgb(181, 117, 61),

            Color.FromArgb(105, 61, 33),

            LinearGradientMode.Vertical))

            {

                FillRoundedRectangle(

                graphics,

                woodBrush,

                body,

                13);

            }

            // Текстура коры.

            using (Pen texturePen =

            new Pen(Color.FromArgb(120, 85, 45, 25), 2))

            {

                for (int i = 1; i < 7; i++)

                {

                    float lineX = x + width * i / 8;

                    graphics.DrawLine(

                    texturePen,

                    lineX,

                    y + 18,

                    lineX + 4,

                    y + 39);

                }

            }

            // Торцы брёвен.

            using (SolidBrush endBrush =

            new SolidBrush(Color.FromArgb(225, 190, 137, 82)))

            {

                graphics.FillEllipse(

                endBrush,

                x,

                y + 13,

                22,

                32);

                graphics.FillEllipse(

                endBrush,

                x + width - 22,

                y + 13,

                22,

                32);

            }

            using (Pen endPen =

            new Pen(Color.FromArgb(130, 93, 52, 29), 2))

            {

                graphics.DrawEllipse(

                endPen,

                x + 4,

                y + 19,

                13,

                20);

                graphics.DrawEllipse(

                endPen,

                x + width - 18,

                y + 19,

                13,

                20);

            }

            using (Pen outlinePen =

            new Pen(Color.FromArgb(110, 55, 35, 20), 2))

            {

                DrawRoundedRectangle(

                graphics,

                outlinePen,

                body,

                13);

            }

        }

    }
    /// <summary>

    /// Отображает игрока с учетом текущей анимации.

    /// </summary>

    public void DrawPlayer(

    Graphics graphics,

    Player player,

    Camera2D camera,

    PlayerAnimationController animation)

    {

        float centerX = (player.VisualColumn + 0.5f) * CellSize;

        float centerY = camera.GetScreenY(player.VisualRow, CellSize)

        + CellSize / 2f - player.JumpOffset;

        float scaleX = 1f;

        float scaleY = 1f;

        float angle = 0f;

        float shiftY = 0f;

        if (animation != null)

        {

            float progress = animation.Progress;

            switch (animation.CurrentState)

            {

                case PlayerAnimationState.Moving:

                    float jump = (float)Math.Sin(progress * Math.PI);

                    shiftY = -jump * 5f;

                    scaleX = 1f + jump * 0.05f;

                    scaleY = 1f - jump * 0.08f;

                    break;

                case PlayerAnimationState.Landing:

                    float land = (float)Math.Sin(progress * Math.PI);

                    scaleX = 1f + land * 0.12f;

                    scaleY = 1f - land * 0.18f;

                    break;

                case PlayerAnimationState.Falling:

                    angle = 20f * progress;

                    shiftY = 25f * progress;

                    scaleY = 1f - 0.45f * progress;

                    break;

                case PlayerAnimationState.Dying:

                    angle = 90f * progress;

                    shiftY = 8f * progress;

                    scaleX = 1f - 0.2f * progress;

                    scaleY = 1f - 0.25f * progress;

                    break;

            }

        }

        float radians = angle * (float)Math.PI / 180f;

        float cos = (float)Math.Cos(radians);

        float sin = (float)Math.Sin(radians);

        float m11 = scaleX * cos;

        float m12 = scaleX * sin;

        float m21 = -scaleY * sin;

        float m22 = scaleY * cos;

        float dx = centerX - centerX * m11 - centerY * m21;

        float dy = centerY + shiftY - centerX * m12 - centerY * m22;

        System.Drawing.Drawing2D.GraphicsState state =

        graphics.Save();

        using (System.Drawing.Drawing2D.Matrix matrix =

        new System.Drawing.Drawing2D.Matrix(

        m11, m12, m21, m22, dx, dy))

        {

            graphics.Transform = matrix;

            DrawPlayerBody(graphics, player, camera);

        }

        graphics.Restore(state);

    }
    public void DrawPlayerBody(

    Graphics graphics,

    Player player,

    Camera2D camera)

    {

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float x = player.VisualColumn * CellSize;

        float y = camera.GetScreenY(

        player.VisualRow,

        CellSize);

        y -= player.JumpOffset;

        // Тень персонажа.

        using (SolidBrush shadowBrush =

        new SolidBrush(Color.FromArgb(65, 0, 0, 0)))

        {

            graphics.FillEllipse(

            shadowBrush,

            x + 10,

            y + 43 + player.JumpOffset,

            40,

            12);

        }

        // Ноги.

        using (SolidBrush legBrush =

        new SolidBrush(Color.FromArgb(225, 115, 65, 35)))

        {

            graphics.FillEllipse(

            legBrush,

            x + 16,

            y + 39,

            10,

            13);

            graphics.FillEllipse(

            legBrush,

            x + 34,

            y + 39,

            10,

            13);

        }

        // Тело.

        RectangleF body = new RectangleF(

        x + 10,

        y + 12,

        40,

        35);

        using (SolidBrush bodyBrush =

        new SolidBrush(Color.FromArgb(250, 245, 238)))

        {

            FillRoundedRectangle(

            graphics,

            bodyBrush,

            body,

            15);

        }

        // Голова.

        using (SolidBrush headBrush =

        new SolidBrush(Color.FromArgb(255, 255, 250, 235)))

        {

            graphics.FillEllipse(

            headBrush,

            x + 12,

            y + 1,

            36,

            35);

        }

        // Гребешок.

        using (SolidBrush crestBrush =

        new SolidBrush(Color.FromArgb(225, 205, 55, 48)))

        {

            graphics.FillEllipse(

            crestBrush,

            x + 20,

            y - 3,

            10,

            12);

            graphics.FillEllipse(

            crestBrush,

            x + 29,

            y - 5,

            10,

            13);

        }

        // Клюв.

        PointF[] beak =

        {

new PointF(x + 43, y + 19),

new PointF(x + 56, y + 24),

new PointF(x + 43, y + 29)

};

        using (SolidBrush beakBrush =

        new SolidBrush(Color.FromArgb(255, 190, 130, 35)))

        {

            graphics.FillPolygon(beakBrush, beak);

        }

        // Глаза.

        using (SolidBrush eyeBrush =

        new SolidBrush(Color.FromArgb(35, 35, 35)))

        {

            graphics.FillEllipse(

            eyeBrush,

            x + 34,

            y + 13,

            5,

            7);

        }

        // Контур головы.

        using (Pen outlinePen =

        new Pen(Color.FromArgb(90, 80, 65, 45), 1.5f))

        {

            graphics.DrawEllipse(

            outlinePen,

            x + 12,

            y + 1,

            36,

            35);

        }

    }

    private void FillRoundedRectangle(

    Graphics graphics,

    Brush brush,

    RectangleF rectangle,

    float radius)

    {

        using (GraphicsPath path =

        CreateRoundedPath(rectangle, radius))

        {

            graphics.FillPath(brush, path);

        }

    }

    private void DrawRoundedRectangle(

    Graphics graphics,

    Pen pen,

    RectangleF rectangle,

    float radius)

    {

        using (GraphicsPath path =

        CreateRoundedPath(rectangle, radius))

        {

            graphics.DrawPath(pen, path);

        }

    }

    private GraphicsPath CreateRoundedPath(

    RectangleF rectangle,

    float radius)

    {

        GraphicsPath path = new GraphicsPath();

        float diameter = radius * 2;

        path.AddArc(

        rectangle.X,

        rectangle.Y,

        diameter,

        diameter,

        180,

        90);

        path.AddArc(

        rectangle.Right - diameter,

        rectangle.Y,

        diameter,

        diameter,

        270,

        90);

        path.AddArc(

        rectangle.Right - diameter,

        rectangle.Bottom - diameter,

        diameter,

        diameter,

        0,

        90);

        path.AddArc(

        rectangle.X,

        rectangle.Bottom - diameter,

        diameter,

        diameter,

        90,

        90);

        path.CloseFigure();

        return path;

    }

}
