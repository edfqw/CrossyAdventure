using CrossyAdventure2;
using CrossyAdventure2.CrossyAdventure2;
using CrossyAdventure2.Entities;
using CrossyAdventure2.Systems;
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
    private TrainSmokeSystem trainSmokeSystem;

    public void SetTrainSmokeSystem(TrainSmokeSystem system)
    {
        trainSmokeSystem = system;
    }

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

            int y = (int)camera.GetScreenY(row, CellSize);

            DrawLane(graphics, lane, row, y);
        }

        DrawGrid(graphics, camera);
    }

    private void DrawLane(

 Graphics graphics,

 WorldLane lane,

 int row,

 int y)

    {

        Rectangle area = new Rectangle(

        0,

        y,

        Columns * CellSize,

        CellSize);

        LaneType type = lane == null

        ? LaneType.Grass

        : lane.Type;

        if (type == LaneType.Grass)

        {

            DrawGrass(graphics, area, lane);

        }

        else if (type == LaneType.Road)

        {

            DrawRoad(graphics, area);

        }

        else if (type == LaneType.River)

        {

            DrawRiver(graphics, area, row);

        }

        else if (type == LaneType.Railway)

        {

            DrawRailway(graphics, row, y);

        }

    }

    private List<int> warningRows = new List<int>();

    public void SetRailwayWarnings(IEnumerable<int> rows)
    {
        warningRows = new List<int>(rows);
    }

    /// <summary>

    /// Отображает железнодорожное полотно со шпалами и рельсами.

    /// </summary>
    /// 


    private void DrawRailway(Graphics graphics, int row, int y)

    {

        int railwayWidth = Columns * CellSize;

        Rectangle laneRect = new Rectangle(

        0,

        y,

        railwayWidth,

        CellSize);

        GraphicsState state = graphics.Save();

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // ==========================================

        // 1. ЩЕБЕНОЧНЫЙ БАЛЛАСТ

        // ==========================================

        using (LinearGradientBrush ballast =

        new LinearGradientBrush(

        laneRect,

        Color.FromArgb(78, 76, 73),

        Color.FromArgb(43, 42, 40),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(ballast, laneRect);

        }

        // Неоднородная текстура щебня.

        // Координаты детерминированы, поэтому текстура не мерцает.

        for (int stoneX = 0; stoneX < railwayWidth; stoneX += 11)

        {

            for (int stoneY = 0; stoneY < CellSize; stoneY += 7)

            {

                double seed =

                Math.Sin((stoneX + row * 17) * 12.9898 +

                (stoneY + row * 31) * 78.233) * 43758.5453;

                seed = seed - Math.Floor(seed);

                int offsetX = (int)(seed * 5.0);

                int offsetY = (int)((1.0 - seed) * 3.0);

                int brightness = 35 + (int)(seed * 45.0);

                Color gravelColor = Color.FromArgb(

                brightness + 25,

                brightness + 22,

                brightness + 18);

                using (SolidBrush gravelBrush =

                new SolidBrush(gravelColor))

                {

                    graphics.FillEllipse(

                    gravelBrush,

                    stoneX + offsetX,

                    y + stoneY + offsetY,

                    4 + (int)(seed * 3.0),

                    3 + (int)(seed * 2.0));

                }

            }

        }

        // ==========================================

        // 2. ДЕРЕВЯННЫЕ ШПАЛЫ

        // ==========================================

        int sleeperStep = 30;

        int sleeperWidth = 9;

        for (int x = -5; x < railwayWidth; x += sleeperStep)

        {

            Rectangle sleeperRect = new Rectangle(

            x,

            y + 8,

            sleeperWidth,

            CellSize - 16);

            using (LinearGradientBrush sleeperBrush =

            new LinearGradientBrush(

            sleeperRect,

            Color.FromArgb(115, 77, 48),

            Color.FromArgb(62, 42, 29),

            LinearGradientMode.Horizontal))

            {

                graphics.FillRectangle(

                sleeperBrush,

                sleeperRect);

            }

            // Текстура древесины

            using (Pen woodGrain =

            new Pen(Color.FromArgb(65, 35, 25), 1f))

            {

                graphics.DrawLine(

                woodGrain,

                x + 2,

                y + 13,

                x + 2,

                y + CellSize - 13);

                graphics.DrawLine(

                woodGrain,

                x + 6,

                y + 17,

                x + 6,

                y + CellSize - 17);

            }

            // Контур шпалы

            using (Pen sleeperOutline =

            new Pen(Color.FromArgb(35, 25, 20), 1f))

            {

                graphics.DrawRectangle(

                sleeperOutline,

                sleeperRect);

            }

        }

        // ==========================================

        // 3. РЕЛЬСОВЫЕ ТЕНИ

        // ==========================================

        int railY1 = y + 17;

        int railY2 = y + CellSize - 17;

        using (Pen railShadow =

        new Pen(Color.FromArgb(20, 18, 17), 10f))

        {

            graphics.DrawLine(

            railShadow,

            0,

            railY1,

            railwayWidth,

            railY1);

            graphics.DrawLine(

            railShadow,

            0,

            railY2,

            railwayWidth,

            railY2);

        }

        // ==========================================

        // 4. СТАЛЬНЫЕ РЕЛЬСЫ

        // ==========================================

        // Нижняя подошва рельса

        using (Pen railFoot =

        new Pen(Color.FromArgb(100, 103, 108), 7f))

        {

            graphics.DrawLine(

            railFoot,

            0,

            railY1 + 1,

            railwayWidth,

            railY1 + 1);

            graphics.DrawLine(

            railFoot,

            0,

            railY2 + 1,

            railwayWidth,

            railY2 + 1);

        }

        // Основная металлическая часть

        using (Pen railBody =

        new Pen(Color.FromArgb(145, 150, 158), 4f))

        {

            graphics.DrawLine(

            railBody,

            0,

            railY1,

            railwayWidth,

            railY1);

            graphics.DrawLine(

            railBody,

            0,

            railY2,

            railwayWidth,

            railY2);

        }

        // Верхняя поверхность рельса

        using (Pen railHead =

        new Pen(Color.FromArgb(205, 210, 218), 5f))

        {

            graphics.DrawLine(

            railHead,

            0,

            railY1 - 1,

            railwayWidth,

            railY1 - 1);

            graphics.DrawLine(

            railHead,

            0,

            railY2 - 1,

            railwayWidth,

            railY2 - 1);

        }

        // Тонкие металлические блики

        using (Pen railHighlight =

        new Pen(Color.FromArgb(235, 238, 242), 1f))

        {

            graphics.DrawLine(

            railHighlight,

            0,

            railY1 - 3,

            railwayWidth,

            railY1 - 3);

            graphics.DrawLine(

            railHighlight,

            0,

            railY2 - 3,

            railwayWidth,

            railY2 - 3);

        }

        // ==========================================

        // 5. КРЕПЛЕНИЯ РЕЛЬС К ШПАЛАМ

        // ==========================================

        for (int x = -5; x < railwayWidth; x += sleeperStep)

        {

            // Крепления первого рельса

            using (SolidBrush fastening =

            new SolidBrush(Color.FromArgb(45, 45, 48)))

            {

                graphics.FillRectangle(

                fastening,

                x - 1,

                railY1 - 5,

                11,

                4);

                graphics.FillRectangle(

                fastening,

                x - 1,

                railY2 - 5,

                11,

                4);

            }

            // Болты

            using (SolidBrush boltBrush =

            new SolidBrush(Color.FromArgb(165, 165, 170)))

            {

                graphics.FillEllipse(

                boltBrush,

                x + 1,

                railY1 - 5,

                2,

                2);

                graphics.FillEllipse(

                boltBrush,

                x + 6,

                railY1 - 5,

                2,

                2);

                graphics.FillEllipse(

                boltBrush,

                x + 1,

                railY2 - 5,

                2,

                2);

                graphics.FillEllipse(

                boltBrush,

                x + 6,

                railY2 - 5,

                2,

                2);

            }

        }

        DrawRailwayDetails(
            graphics,
            row,
            y);

        // ==========================================

        // 6. ЖЕЛЕЗНОДОРОЖНЫЕ СИГНАЛЫ

        // ==========================================

        bool warningActive = warningRows.Contains(row);

        if (warningActive)

        {

            float pulse = animationSystem == null

            ? 0.5f

            : (float)((Math.Sin(animationSystem.ShinePhase * 5f) + 1f) / 2f);

            int glowAlpha = 65 + (int)(pulse * 100f);

            for (int side = 0; side < 2; side++)

            {

                float signalX = side == 0

                ? 5f

                : railwayWidth - 23f;

                float signalY = y + 2f;

                // Свечение

                using (SolidBrush glowBrush =

                new SolidBrush(

                Color.FromArgb(

                glowAlpha,

                255,

                20,

                20)))

                {

                    graphics.FillEllipse(

                    glowBrush,

                    signalX - 5f,

                    signalY - 5f,

                    28f,

                    28f);

                }

                // Корпус

                RectangleF signalRect = new RectangleF(

                signalX,

                signalY,

                18f,

                24f);

                using (LinearGradientBrush signalBodyBrush =

                new LinearGradientBrush(

                signalRect,

                Color.FromArgb(65, 65, 70),

                Color.FromArgb(20, 20, 25),

                LinearGradientMode.Vertical))

                {

                    graphics.FillRectangle(

                    signalBodyBrush,

                    signalRect);

                }

                using (Pen signalOutline =

                new Pen(Color.FromArgb(10, 10, 15), 2f))

                {

                    graphics.DrawRectangle(

                    signalOutline,

                    signalRect.X,

                    signalRect.Y,

                    signalRect.Width,

                    signalRect.Height);

                }

                // Красная линза

                using (SolidBrush lensBrush =

                new SolidBrush(

                Color.FromArgb(

                255,

                255,

                35 + (int)(pulse * 25f),

                25)))

                {

                    graphics.FillEllipse(

                    lensBrush,

                    signalX + 3f,

                    signalY + 3f,

                    12f,

                    12f);

                }

                // Блик линзы

                using (Pen lensHighlight =

                new Pen(Color.FromArgb(230, 255, 150, 150), 1.5f))

                {

                    graphics.DrawArc(

                    lensHighlight,

                    signalX + 4f,

                    signalY + 4f,

                    10f,

                    10f,

                    200f,

                    120f);

                }

            }

        }

        graphics.Restore(state);

    }

    private void DrawRailwayDetails(

Graphics graphics,

int row,

int y)

    {

        int railwayWidth = Columns * CellSize;

        int railY1 = y + 17;

        int railY2 = y + CellSize - 17;

        // ==========================================

        // 1. СТЫКИ РЕЛЬС

        // ==========================================

        int jointStep = 240;

        for (int x = jointStep; x < railwayWidth; x += jointStep)

        {

            int jointX = x + (row % 2 == 0 ? 0 : 35);

            // Тонкая линия стыка на рельсах

            using (Pen jointLine =

            new Pen(Color.FromArgb(65, 35, 35, 38), 2f))

            {

                graphics.DrawLine(

                jointLine,

                jointX,

                railY1 - 4,

                jointX,

                railY1 + 4);

                graphics.DrawLine(

                jointLine,

                jointX,

                railY2 - 4,

                jointX,

                railY2 + 4);

            }

            // ==========================================

            // 2. СТЫКОВЫЕ НАКЛАДКИ

            // ==========================================

            for (int railIndex = 0; railIndex < 2; railIndex++)

            {

                int railY = railIndex == 0

                ? railY1

                : railY2;

                Rectangle plateRect = new Rectangle(

                jointX - 9,

                railY + 2,

                18,

                5);

                using (LinearGradientBrush plateBrush =

                new LinearGradientBrush(

                plateRect,

                Color.FromArgb(125, 130, 138),

                Color.FromArgb(65, 68, 73),

                LinearGradientMode.Vertical))

                {

                    graphics.FillRectangle(

                    plateBrush,

                    plateRect);

                }

                using (Pen plateOutline =

                new Pen(Color.FromArgb(40, 40, 43), 1f))

                {

                    graphics.DrawRectangle(

                    plateOutline,

                    plateRect);

                }

                // Болты накладки

                using (SolidBrush boltBrush =

                new SolidBrush(Color.FromArgb(175, 175, 180)))

                {

                    graphics.FillEllipse(

                    boltBrush,

                    jointX - 7,

                    railY + 3,

                    3,

                    3);

                    graphics.FillEllipse(

                    boltBrush,

                    jointX + 4,

                    railY + 3,

                    3,

                    3);

                }

            }

        }

        // ==========================================

        // 3. КАБЕЛЬНЫЙ ЛОТОК ВДОЛЬ ПУТИ

        // ==========================================

        int cableY = y + CellSize / 2;

        using (SolidBrush cableShadow =

        new SolidBrush(Color.FromArgb(35, 32, 29)))

        {

            graphics.FillRectangle(

            cableShadow,

            0,

            cableY - 2,

            railwayWidth,

            5);

        }

        using (Pen cableHighlight =

        new Pen(Color.FromArgb(85, 82, 77), 1f))

        {

            graphics.DrawLine(

            cableHighlight,

            0,

            cableY - 2,

            railwayWidth,

            cableY - 2);

        }

        // ==========================================

        // 4. НЕБОЛЬШИЕ ТЕХНИЧЕСКИЕ МАРКЕРЫ

        // ==========================================

        for (int x = 120; x < railwayWidth; x += 360)

        {

            int markerX = x + (row % 2 == 0 ? 0 : 60);

            Rectangle markerRect = new Rectangle(

            markerX,

            y + 4,

            8,

            5);

            using (SolidBrush markerBrush =

            new SolidBrush(Color.FromArgb(125, 115, 90)))

            {

                graphics.FillRectangle(

                markerBrush,

                markerRect);

            }

            using (Pen markerOutline =

            new Pen(Color.FromArgb(55, 45, 35), 1f))

            {

                graphics.DrawRectangle(

                markerOutline,

                markerRect);

            }

        }

    }
    
    /// <summary>

    /// Отображает анимированные клубы дыма из трубы локомотива.

    /// </summary>



    private void DrawTrainSmoke(

    Graphics graphics,

    float locomotiveX,

    float y,

    bool directionRight)

    {

        float time = animationSystem == null

        ? 0f

        : animationSystem.ElapsedTime;

        float chimneyX = directionRight

        ? locomotiveX + 35f

        : locomotiveX + 95f;

        float chimneyY = y + 3f;

        for (int i = 0; i < 4; i++)

        {

            float phase = (time * 1.8f + i * 0.65f) % 2f;

            float size = 8f + phase * 9f;

            float smokeX = chimneyX +

            (float)Math.Sin(time * 2f + i) * 7f;

            float smokeY = chimneyY - phase * 24f - i * 5f;

            int alpha = 115 - (int)(phase * 45f);

            if (alpha < 15)

                alpha = 15;

            using (SolidBrush smokeBrush = new SolidBrush(

            Color.FromArgb(

            alpha,

            185,

            190,

            200)))

            {

                graphics.FillEllipse(

                smokeBrush,

                smokeX - size / 2f,

                smokeY - size / 2f,

                size,

                size);

            }

            using (SolidBrush smokeHighlight = new SolidBrush(

            Color.FromArgb(

            alpha / 2,

            225,

            230,

            235)))

            {

                graphics.FillEllipse(

                smokeHighlight,

                smokeX - size / 3f,

                smokeY - size / 3f,

                size / 2f,

                size / 2f);

            }

        }

    }

    private void DrawGrass(

Graphics graphics,

Rectangle area,

WorldLane lane)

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

        // Базовая текстура травы.

        int row = lane == null ? 0 : lane.Row;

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

        // Дополнительные декорации, созданные WorldGenerator.

        if (lane != null && lane.Decorations != null)

        {

            foreach (GrassDecoration decoration in lane.Decorations)

            {

                int x = decoration.Column * CellSize

                + CellSize / 2

                + decoration.OffsetX;

                int y = area.Y

                + CellSize / 2

                + decoration.OffsetY;

                DrawGrassDecoration(

                graphics,

                decoration,

                x,

                y);

            }

        }

        // Нижняя граница полосы.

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

    private void DrawGrassDecoration(

Graphics graphics,

GrassDecoration decoration,

int x,

int y)

    {

        if (decoration.Type == GrassDecorationType.Flowers)

        {

            using (SolidBrush stemBrush =

            new SolidBrush(Color.FromArgb(65, 105, 45)))

            {

                graphics.FillRectangle(

                stemBrush,

                x - 1,

                y,

                2,

                10);

            }

            Color flowerColor = Color.FromArgb(

            235,

            215,

            110,

            220);

            using (SolidBrush flowerBrush =

            new SolidBrush(flowerColor))

            {

                graphics.FillEllipse(flowerBrush, x - 5, y - 5, 5, 5);

                graphics.FillEllipse(flowerBrush, x + 1, y - 5, 5, 5);

                graphics.FillEllipse(flowerBrush, x - 5, y + 1, 5, 5);

                graphics.FillEllipse(flowerBrush, x + 1, y + 1, 5, 5);

            }

            using (SolidBrush centerBrush =

            new SolidBrush(Color.FromArgb(255, 245, 190, 65)))

            {

                graphics.FillEllipse(

                centerBrush,

                x - 2,

                y - 2,

                4,

                4);

            }

        }

        else if (decoration.Type == GrassDecorationType.Rocks)

        {

            using (SolidBrush rockBrush =

            new SolidBrush(Color.FromArgb(145, 145, 140)))

            {

                graphics.FillEllipse(

                rockBrush,

                x - 7,

                y - 4,

                14,

                9);

            }

            using (Pen rockHighlight =

            new Pen(Color.FromArgb(185, 185, 180), 1))

            {

                graphics.DrawLine(

                rockHighlight,

                x - 4,

                y - 3,

                x + 1,

                y - 2);

            }

        }

        else if (decoration.Type == GrassDecorationType.Bushes)

        {

            using (SolidBrush bushBrush =

            new SolidBrush(Color.FromArgb(45, 115, 48)))

            {

                graphics.FillEllipse(bushBrush, x - 10, y - 5, 12, 12);

                graphics.FillEllipse(bushBrush, x - 2, y - 8, 14, 14);

                graphics.FillEllipse(bushBrush, x + 3, y - 3, 10, 10);

            }

            using (SolidBrush highlightBrush =

            new SolidBrush(Color.FromArgb(75, 145, 65)))

            {

                graphics.FillEllipse(

                highlightBrush,

                x - 3,

                y - 6,

                5,

                5);

            }

        }

        else if (decoration.Type == GrassDecorationType.Trees)

        {

            // Ствол.

            using (SolidBrush trunkBrush =

            new SolidBrush(Color.FromArgb(105, 70, 40)))

            {

                graphics.FillRectangle(

                trunkBrush,

                x - 3,

                y + 2,

                6,

                12);

            }

            // Крона.

            using (SolidBrush treeBrush =

            new SolidBrush(Color.FromArgb(35, 100, 40)))

            {

                graphics.FillEllipse(

                treeBrush,

                x - 12,

                y - 13,

                24,

                23);

            }

            using (SolidBrush treeHighlight =

            new SolidBrush(Color.FromArgb(65, 130, 50)))

            {

                graphics.FillEllipse(

                treeHighlight,

                x - 7,

                y - 10,

                12,

                12);

            }

        }

        else if (decoration.Type == GrassDecorationType.TallGrass)

        {

            using (Pen tallGrassPen =

            new Pen(Color.FromArgb(125, 205, 95), 2))

            {

                graphics.DrawLine(

                tallGrassPen,

                x,

                y + 7,

                x - 4,

                y - 5);

                graphics.DrawLine(

                tallGrassPen,

                x + 2,

                y + 7,

                x + 5,

                y - 8);

                graphics.DrawLine(

                tallGrassPen,

                x + 4,

                y + 7,

                x + 9,

                y - 2);

            }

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

    /// <summary>

    /// Отображает брызги и круги при падении игрока в воду.

    /// </summary>

    private void DrawWaterSplash(

    Graphics graphics,

    float centerX,

    float centerY,

    float progress)

    {

        if (progress < 0.25f)

            return;

        float effectProgress = (progress - 0.25f) / 0.75f;

        if (effectProgress > 1f)

            effectProgress = 1f;

        int alpha = 180 - (int)(effectProgress * 150f);

        if (alpha < 0)

            alpha = 0;

        // Расширяющиеся круги на поверхности воды.

        for (int i = 0; i < 3; i++)

        {

            float ringProgress =

            (effectProgress + i * 0.22f) % 1f;

            float radius = 8f + ringProgress * 32f;

            int ringAlpha = alpha - i * 25;

            if (ringAlpha < 0)

                ringAlpha = 0;

            using (Pen ringPen = new Pen(

            Color.FromArgb(ringAlpha, 190, 235, 255),

            2f))

            {

                graphics.DrawEllipse(

                ringPen,

                centerX - radius,

                centerY - radius * 0.45f,

                radius * 2f,

                radius * 0.9f);

            }

        }

        // Капли воды.

        if (progress < 0.75f)

        {

            float particleProgress = progress / 0.75f;

            for (int i = 0; i < 8; i++)

            {

                float angle = i * 45f * (float)Math.PI / 180f;

                float distance = 10f + particleProgress * 30f;

                float x = centerX +

                (float)Math.Cos(angle) * distance;

                float y = centerY +

                (float)Math.Sin(angle) * distance * 0.55f;

                int particleAlpha =

                220 - (int)(particleProgress * 180f);

                if (particleAlpha < 0)

                    particleAlpha = 0;

                using (SolidBrush particleBrush = new SolidBrush(

                Color.FromArgb(

                particleAlpha,

                160,

                225,

                255)))

                {

                    graphics.FillEllipse(

                    particleBrush,

                    x - 3f,

                    y - 5f,

                    6f,

                    10f);

                }

            }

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

    /// <summary>

    /// Отрисовывает реалистичный паровоз и пассажирские вагоны.

    /// </summary>

    public void DrawTrains(

    Graphics graphics,

    IEnumerable<Train> trains,

    Camera2D camera)

    {

        float time = animationSystem == null

        ? 0f

        : animationSystem.WheelPhase;

        float lightPhase = animationSystem == null

        ? 0.5f

        : (float)((Math.Sin(animationSystem.ShinePhase * 2f) + 1f) / 2f);

        foreach (Train train in trains)

        {

            float y = camera.GetScreenY(train.Row, CellSize) - 12f;

            float locomotiveWidth = 2.2f * CellSize;

            float carriageWidth = 1.8f * CellSize;

            float locomotivePosition = train.DirectionRight

            ? train.Position

            : train.Position - 2.2f;

            float locomotiveX = locomotivePosition * CellSize;

            // Вагоны

            for (int i = 0; i < train.CarriageCount; i++)

            {

                float carriagePosition;

                if (train.DirectionRight)

                {

                    carriagePosition =

                    train.Position - (i + 1) * 1.8f;

                }

                else

                {

                    carriagePosition =

                    train.Position + i * 1.8f;

                }

                float x = carriagePosition * CellSize;

                DrawRealisticCarriage(

                graphics,

                x,

                y,

                carriageWidth,

                time,

                i);

            }

            // Локомотив

            GraphicsState state = graphics.Save();

            if (!train.DirectionRight)

            {

                graphics.TranslateTransform(

                locomotiveX + locomotiveWidth,

                0f);

                graphics.ScaleTransform(-1f, 1f);

            }

            else

            {

                graphics.TranslateTransform(

                locomotiveX,

                0f);

            }

            DrawRealisticLocomotive(

            graphics,

            y,

            time,

            lightPhase);

            graphics.Restore(state);

        }

    }
    private void DrawRealisticLocomotive(

Graphics graphics,

float y,

float time,

float lightPhase)

    {

        float wheelSize = 29f;

        float wheelY = y + 31f;

        float wheel1X = 20f;

        float wheel2X = 55f;

        float wheel3X = 90f;

        float centerY = wheelY + wheelSize / 2f;

        float center1 = wheel1X + wheelSize / 2f;

        float center2 = wheel2X + wheelSize / 2f;

        float center3 = wheel3X + wheelSize / 2f;

        // Тень

        using (SolidBrush shadow = new SolidBrush(

        Color.FromArgb(75, 10, 10, 15)))

        {

            graphics.FillEllipse(

            shadow,

            5f,

            y + 48f,

            125f,

            13f);

        }

        // Нижняя рама

        using (LinearGradientBrush frameBrush =

        new LinearGradientBrush(

        new RectangleF(8f, y + 28f, 119f, 19f),

        Color.FromArgb(65, 65, 70),

        Color.FromArgb(20, 20, 25),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(

            frameBrush,

            8f,

            y + 28f,

            119f,

            19f);

        }

        // ==================================

        // КОЛЁСА

        // ==================================

        float[] wheelPositions =

        {

wheel1X,

wheel2X,

wheel3X

};

        using (SolidBrush outerWheel = new SolidBrush(

        Color.FromArgb(25, 25, 30)))

        {

            foreach (float wheelX in wheelPositions)

            {

                graphics.FillEllipse(

                outerWheel,

                wheelX,

                wheelY,

                wheelSize,

                wheelSize);

            }

        }

        using (Pen rimPen = new Pen(

        Color.FromArgb(185, 155, 80),

        2.5f))

        {

            foreach (float wheelX in wheelPositions)

            {

                graphics.DrawEllipse(

                rimPen,

                wheelX + 2f,

                wheelY + 2f,

                wheelSize - 4f,

                wheelSize - 4f);

            }

        }

        using (SolidBrush innerWheel = new SolidBrush(

        Color.FromArgb(75, 80, 85)))

        {

            foreach (float wheelX in wheelPositions)

            {

                graphics.FillEllipse(

                innerWheel,

                wheelX + 7f,

                wheelY + 7f,

                wheelSize - 14f,

                wheelSize - 14f);

            }

        }

        // Вращающиеся спицы

        float rotation = time * 4f;

        using (Pen spokePen = new Pen(

        Color.FromArgb(200, 190, 160),

        2f))

        {

            float[] centers =

            {

center1,

center2,

center3

};

            foreach (float centerX in centers)

            {

                for (int spoke = 0; spoke < 6; spoke++)

                {

                    float angle =

                    rotation + spoke * (float)Math.PI / 3f;

                    float endX =

                    centerX + (float)Math.Cos(angle) * 10f;

                    float endY =

                    centerY + (float)Math.Sin(angle) * 10f;

                    graphics.DrawLine(

                    spokePen,

                    centerX,

                    centerY,

                    endX,

                    endY);

                }

            }

        }

        // ==================================

        // ШАТУНЫ

        // ==================================

        float rod1Y =

        centerY + (float)Math.Sin(rotation) * 10f;

        float rod2Y =

        centerY + (float)Math.Sin(rotation + 1f) * 10f;

        float rod3Y =

        centerY + (float)Math.Sin(rotation + 2f) * 10f;

        using (Pen rodShadow = new Pen(

        Color.FromArgb(25, 25, 30),

        5f))

        {

            graphics.DrawLine(

            rodShadow,

            center1,

            rod1Y,

            center2,

            rod2Y);

            graphics.DrawLine(

            rodShadow,

            center2,

            rod2Y,

            center3,

            rod3Y);

        }

        using (Pen rodPen = new Pen(

        Color.FromArgb(190, 195, 200),

        2.5f))

        {

            graphics.DrawLine(

            rodPen,

            center1,

            rod1Y,

            center2,

            rod2Y);

            graphics.DrawLine(

            rodPen,

            center2,

            rod2Y,

            center3,

            rod3Y);

        }

        // ==================================

        // КОТЁЛ

        // ==================================

        RectangleF boilerRect = new RectangleF(

        20f,

        y + 10f,

        87f,

        28f);

        using (LinearGradientBrush boilerBrush =

        new LinearGradientBrush(

        boilerRect,

        Color.FromArgb(80, 85, 90),

        Color.FromArgb(20, 25, 30),

        LinearGradientMode.Vertical))

        {

            graphics.FillEllipse(

            boilerBrush,

            boilerRect);

        }

        using (Pen boilerOutline = new Pen(

        Color.FromArgb(15, 15, 20),

        2f))

        {

            graphics.DrawEllipse(

            boilerOutline,

            boilerRect);

        }

        // Золотая обвязка котла

        using (Pen goldBand = new Pen(

        Color.FromArgb(185, 145, 55),

        3f))

        {

            graphics.DrawLine(

            goldBand,

            30f,

            y + 35f,

            98f,

            y + 35f);

        }

        // Передняя дымовая коробка

        RectangleF frontRect = new RectangleF(

        96f,

        y + 14f,

        25f,

        25f);

        using (LinearGradientBrush frontBrush =

        new LinearGradientBrush(

        frontRect,

        Color.FromArgb(115, 120, 125),

        Color.FromArgb(25, 25, 30),

        LinearGradientMode.Horizontal))

        {

            graphics.FillEllipse(

            frontBrush,

            frontRect);

        }

        using (Pen frontOutline = new Pen(

        Color.FromArgb(15, 15, 20),

        2f))

        {

            graphics.DrawEllipse(

            frontOutline,

            frontRect);

        }

        // ==================================

        // КАБИНА

        // ==================================

        RectangleF cabinRect = new RectangleF(

        76f,

        y + 2f,

        44f,

        30f);

        using (LinearGradientBrush cabinBrush =

        new LinearGradientBrush(

        cabinRect,

        Color.FromArgb(145, 40, 45),

        Color.FromArgb(55, 15, 20),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(

            cabinBrush,

            cabinRect);

        }

        // Крыша

        using (SolidBrush roofBrush = new SolidBrush(

        Color.FromArgb(25, 25, 30)))

        {

            graphics.FillRectangle(

            roofBrush,

            72f,

            y,

            50f,

            6f);

        }

        // Окно

        RectangleF cabinWindow = new RectangleF(

        84f,

        y + 8f,

        24f,

        14f);

        using (SolidBrush glassBrush = new SolidBrush(

        Color.FromArgb(110, 185, 225, 245)))

        {

            graphics.FillRectangle(

            glassBrush,

            cabinWindow);

        }

        using (Pen windowOutline = new Pen(

        Color.FromArgb(20, 20, 25),

        2f))

        {

            graphics.DrawRectangle(

            windowOutline,

            cabinWindow.X,

            cabinWindow.Y,

            cabinWindow.Width,

            cabinWindow.Height);

        }

        // ==================================

        // ДЫМОХОД

        // ==================================

        using (SolidBrush chimneyBrush = new SolidBrush(

        Color.FromArgb(25, 25, 30)))

        {

            graphics.FillRectangle(

            chimneyBrush,

            44f,

            y - 5f,

            14f,

            18f);

            graphics.FillRectangle(

            chimneyBrush,

            40f,

            y - 8f,

            22f,

            5f);

        }

        using (Pen chimneyHighlight = new Pen(

        Color.FromArgb(110, 115, 120),

        1.5f))

        {

            graphics.DrawLine(

            chimneyHighlight,

            47f,

            y - 4f,

            47f,

            y + 8f);

        }

        // ==================================

        // ФАРА

        // ==================================

        float headlightX = 116f;

        float headlightY = y + 23f;

        int glowAlpha =

        45 + (int)(lightPhase * 70f);

        using (SolidBrush glowBrush = new SolidBrush(

        Color.FromArgb(

        glowAlpha,

        255,

        230,

        120)))

        {

            graphics.FillEllipse(

            glowBrush,

            headlightX - 10f,

            headlightY - 10f,

            28f,

            28f);

        }

        using (SolidBrush headlightBrush = new SolidBrush(

        Color.FromArgb(255, 255, 245, 190)))

        {

            graphics.FillEllipse(

            headlightBrush,

            headlightX,

            headlightY,

            9f,

            9f);

        }

        // Передний буфер

        using (SolidBrush bufferBrush = new SolidBrush(

        Color.FromArgb(105, 110, 115)))

        {

            graphics.FillRectangle(

            bufferBrush,

            120f,

            y + 39f,

            9f,

            10f);

        }

    }

    private void DrawRealisticCarriage(

Graphics graphics,

float x,

float y,

float width,

float time,

int carriageIndex)

    {

        RectangleF bodyRect = new RectangleF(

        x,

        y + 10f,

        width,

        36f);

        // Тень

        using (SolidBrush shadowBrush = new SolidBrush(

        Color.FromArgb(65, 10, 10, 15)))

        {

            graphics.FillEllipse(

            shadowBrush,

            x + 5f,

            y + 46f,

            width,

            12f);

        }

        // Корпус вагона

        using (LinearGradientBrush bodyBrush =

        new LinearGradientBrush(

        bodyRect,

        Color.FromArgb(155, 45, 50),

        Color.FromArgb(65, 15, 20),

        LinearGradientMode.Vertical))

        {

            graphics.FillRectangle(

            bodyBrush,

            bodyRect);

        }

        // Нижняя рама

        using (SolidBrush frameBrush = new SolidBrush(

        Color.FromArgb(30, 30, 35)))

        {

            graphics.FillRectangle(

            frameBrush,

            x + 3f,

            y + 39f,

            width - 6f,

            8f);

        }

        // Верхний металлический кант

        using (Pen goldPen = new Pen(

        Color.FromArgb(180, 145, 65),

        2f))

        {

            graphics.DrawLine(

            goldPen,

            x + 3f,

            y + 12f,

            x + width - 3f,

            y + 12f);

        }

        // Окна

        for (int window = 0; window < 3; window++)

        {

            float windowX = x + 10f + window * 28f;

            RectangleF windowRect = new RectangleF(

            windowX,

            y + 17f,

            20f,

            15f);

            using (SolidBrush glassBrush = new SolidBrush(

            Color.FromArgb(115, 170, 215, 235)))

            {

                graphics.FillRectangle(

                glassBrush,

                windowRect);

            }

            using (Pen windowFrame = new Pen(

            Color.FromArgb(25, 25, 30),

            2f))

            {

                graphics.DrawRectangle(

                windowFrame,

                windowRect.X,

                windowRect.Y,

                windowRect.Width,

                windowRect.Height);

            }

        }

        // Двери вагона

        using (Pen doorPen = new Pen(

        Color.FromArgb(45, 15, 20),

        2f))

        {

            graphics.DrawLine(

            doorPen,

            x + width - 7f,

            y + 14f,

            x + width - 7f,

            y + 38f);

        }

        // Тележки вагона

        DrawAnimatedWheel(

        graphics,

        x + 10f,

        y + 39f,

        time);

        DrawAnimatedWheel(

        graphics,

        x + width - 22f,

        y + 39f,

        time);

        // Контур корпуса

        using (Pen outlinePen = new Pen(

        Color.FromArgb(35, 15, 20),

        2f))

        {

            graphics.DrawRectangle(

            outlinePen,

            bodyRect.X,

            bodyRect.Y,

            bodyRect.Width,

            bodyRect.Height);

        }

        // Сцепка

        using (Pen couplingPen = new Pen(

        Color.FromArgb(100, 105, 110),

        3f))

        {

            graphics.DrawLine(

            couplingPen,

            x - 5f,

            y + 43f,

            x,

            y + 43f);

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

                    angle = 75f * progress;

                    shiftY = 35f * progress;
                    
                    scaleX = 1f - 0.25f * progress;

                    scaleY = Math.Max(0.05f, 1f - progress);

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
        if (animation != null &&
            animation.CurrentState == PlayerAnimationState.Falling)
        {
            DrawWaterSplash(
                graphics, 
                centerX,
                centerY + 10f,
                animation.Progress);

        }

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
