using CrossyAdventure2;
using CrossyAdventure2.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/// <summary>

/// Отвечает за отрисовку игрового поля и персонажей.

/// </summary>

public class GameRenderer

{

    private const int CellSize = 60;

    private const int Columns = 10;

    private const int Rows = 7;

    private readonly Color grassColor =

    Color.FromArgb(95, 160, 85);

    private readonly Color roadColor =

    Color.FromArgb(65, 65, 65);

    private readonly Color waterColor =

    Color.FromArgb(45, 125, 190);

    /// <summary>

    /// Отрисовывает игровое поле.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="areaSize">Размер области рисования.</param>

    public void DrawBoard(Graphics graphics, Size areaSize)

    {

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        graphics.Clear(Color.FromArgb(35, 45, 55));

        int boardWidth = Columns * CellSize;

        int boardHeight = Rows * CellSize;

        int startX = (areaSize.Width - boardWidth) / 2;

        int startY = (areaSize.Height - boardHeight) / 2;

        for (int row = 0; row < Rows; row++)

        {

            Rectangle laneRectangle = new Rectangle(

            startX,

            startY + row * CellSize,

            boardWidth,

            CellSize);

            DrawLane(graphics, laneRectangle, row);

        }

        DrawGrid(graphics, startX, startY);

    }

    /// <summary>

    /// Отрисовывает отдельную полосу игрового поля.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="rectangle">Область полосы.</param>

    /// <param name="row">Номер строки.</param>

    private void DrawLane(

    Graphics graphics,

    Rectangle rectangle,

    int row)

    {

        if (row == 1 || row == 5)

        {

            DrawRoad(graphics, rectangle);

        }

        else if (row == 3 || row == 4)

        {

            DrawRiver(graphics, rectangle);

        }

        else

        {

            DrawGrass(graphics, rectangle);

        }

    }

    /// <summary>

    /// Отрисовывает травяную полосу.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="rectangle">Область травы.</param>

    private void DrawGrass(Graphics graphics, Rectangle rectangle)

    {

        using (SolidBrush brush = new SolidBrush(grassColor))

        {

            graphics.FillRectangle(brush, rectangle);

        }

        using (SolidBrush decorationBrush =

        new SolidBrush(Color.FromArgb(75, 120, 65)))

        {

            for (int i = 0; i < Columns; i++)

            {

                int x = rectangle.X + i * CellSize + 12;

                int y = rectangle.Y + 15;

                graphics.FillEllipse(

                decorationBrush,

                x,

                y,

                5,

                5);

            }

        }

    }

    /// <summary>

    /// Отрисовывает дорожную полосу.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="rectangle">Область дороги.</param>

    private void DrawRoad(Graphics graphics, Rectangle rectangle)

    {

        using (SolidBrush brush = new SolidBrush(roadColor))

        {

            graphics.FillRectangle(brush, rectangle);

        }

        using (Pen linePen = new Pen(Color.White, 3))

        {

            linePen.DashPattern = new float[] { 10, 10 };

            graphics.DrawLine(

            linePen,

            rectangle.X,

            rectangle.Y + CellSize / 2,

            rectangle.Right,

            rectangle.Y + CellSize / 2);

        }

    }

    /// <summary>

    /// Отрисовывает речную полосу.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="rectangle">Область реки.</param>

    private void DrawRiver(Graphics graphics, Rectangle rectangle)

    {

        using (SolidBrush brush = new SolidBrush(waterColor))

        {

            graphics.FillRectangle(brush, rectangle);

        }

        using (Pen wavePen = new Pen(

        Color.FromArgb(120, 190, 225), 2))

        {

            for (int i = 0; i < Columns; i++)

            {

                int x = rectangle.X + i * CellSize + 10;

                int y = rectangle.Y + 20;

                graphics.DrawArc(

                wavePen,

                x,

                y,

                25,

                10,

                0,

                180);

                graphics.DrawArc(

                wavePen,

                x + 20,

                y + 20,

                25,

                10,

                0,

                180);

            }

        }

    }

    /// <summary>

    /// Отрисовывает границы клеток.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="startX">Начальная координата X.</param>

    /// <param name="startY">Начальная координата Y.</param>

    private void DrawGrid(Graphics graphics, int startX, int startY)

    {

        using (Pen gridPen = new Pen(

        Color.FromArgb(50, Color.Black), 1))

        {

            for (int column = 0; column <= Columns; column++)

            {

                int x = startX + column * CellSize;

                graphics.DrawLine(

                gridPen,

                x,

                startY,

                x,

                startY + Rows * CellSize);

            }

            for (int row = 0; row <= Rows; row++)

            {

                int y = startY + row * CellSize;

                graphics.DrawLine(

                gridPen,

                startX,

                y,

                startX + Columns * CellSize,

                y);

            }

        }

    }

    /// <summary>

    /// Отрисовывает игрового персонажа.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="areaSize">Размер области рисования.</param>

    /// <param name="player">Игровой персонаж.</param>

    public void DrawPlayer(

    Graphics graphics,

    Size areaSize,

    Player player)

    {

        int boardWidth = Columns * CellSize;

        int boardHeight = Rows * CellSize;

        int startX = (areaSize.Width - boardWidth) / 2;

        int startY = (areaSize.Height - boardHeight) / 2;

        int x = startX + (int)(player.VisualColumn * CellSize);

        int y = startY + (int)(player.VisualRow * CellSize);

        using (SolidBrush bodyBrush =

        new SolidBrush(Color.Gold))

        {

            graphics.FillEllipse(

            bodyBrush,

            x + 10,

            y + 8,

            40,

            44);

        }

        using (SolidBrush eyeBrush =

        new SolidBrush(Color.Black))

        {

            graphics.FillEllipse(

            eyeBrush,

            x + 20,

            y + 20,

            5,

            5);

            graphics.FillEllipse(

            eyeBrush,

            x + 35,

            y + 20,

            5,

            5);

        }

        using (SolidBrush beakBrush =

        new SolidBrush(Color.OrangeRed))

        {

            Point[] beakPoints =

            {

new Point(x + 25, y + 30),

new Point(x + 35, y + 30),

new Point(x + 30, y + 38)

};

            graphics.FillPolygon(beakBrush, beakPoints);

        }

    }
    /// <summary>

    /// Отрисовывает все автомобили на игровом поле.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="areaSize">Размер области рисования.</param>

    /// <param name="vehicles">Список автомобилей.</param>

    public void DrawVehicles(

    Graphics graphics,

    Size areaSize,

    List<Vehicle> vehicles)

    {

        const int cellSize = 60;

        int startX = (areaSize.Width - 10 * cellSize) / 2;

        int startY = (areaSize.Height - 7 * cellSize) / 2;

        foreach (Vehicle vehicle in vehicles)

        {

            int x = startX + (int)(vehicle.Position * cellSize);

            int y = startY + vehicle.Row * cellSize;

            int width = (int)(vehicle.Width * cellSize);

            Rectangle carRectangle = new Rectangle(

            x + 3,

            y + 10,

            width - 6,

            40);

            using (SolidBrush carBrush =

            new SolidBrush(vehicle.Color))

            {

                graphics.FillRectangle(

                carBrush,

                carRectangle);

            }

            using (SolidBrush windowBrush =

            new SolidBrush(Color.LightBlue))

            {

                graphics.FillRectangle(

                windowBrush,

                x + 12,

                y + 15,

                width - 24,

                12);

            }

            using (SolidBrush wheelBrush =

            new SolidBrush(Color.Black))

            {

                graphics.FillEllipse(

                wheelBrush,

                x + 10,

                y + 43,

                12,

                12);

                graphics.FillEllipse(

                wheelBrush,

                x + width - 22,

                y + 43,

                12,

                12);

            }

        }
    }
    /// <summary>

    /// Отображает все брёвна на игровом поле.

    /// </summary>

    /// <param name="graphics">Объект для рисования.</param>

    /// <param name="size">Размер игровой области.</param>

    /// <param name="logs">Список брёвен.</param>

    public void DrawLogs(Graphics graphics, Size size, List<Log> logs)

    {

        int cellSize = 60;

        foreach (Log log in logs)

        {

            float x = log.Position * cellSize;

            float y = log.Row * cellSize;

            float width = log.Width * cellSize;

            RectangleF logRectangle = new RectangleF(

            x,

            y + 13,

            width,

            34

            );

            using (SolidBrush brush = new SolidBrush(log.Color))

            {

                graphics.FillRectangle(brush, logRectangle);

            }

            using (Pen outline = new Pen(Color.FromArgb(80, 35, 10), 3))

            {

                graphics.DrawRectangle(

                outline,

                x,

                y + 13,

                width,

                34

                );

            }

            using (Pen detail = new Pen(Color.BurlyWood, 2))

            {

                graphics.DrawLine(

                detail,

                x + 8,

                y + 23,

                x + width - 8,

                y + 23

                );

                graphics.DrawLine(

                detail,

                x + 8,

                y + 37,

                x + width - 8,

                y + 37

                );

            }

        }
    }
}








