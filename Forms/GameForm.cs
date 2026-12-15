using CrossyAdventure2;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


/// <summary>

/// Игровая форма Crossy Adventure.

/// Управляет игровым процессом и отображением элементов.

/// </summary>

public class GameForm : Form

{

    private MainForm mainMenu;

    private Panel gamePanel;

    private Label gameTitle;

    private Label statusLabel;

    private Button returnButton;

    private GameRenderer gameRenderer;

    private Player player;

    private TrafficSystem trafficSystem;

    private CollisionSystem collisionSystem;

    private Timer gameTimer;

    /// <summary>

    /// Создаёт игровое окно.

    /// </summary>

    /// <param name="menu">Главное меню приложения.</param>

    public GameForm(MainForm menu)

    {

        mainMenu = menu;

        gameRenderer = new GameRenderer();

        player = new Player(4, 6);

        trafficSystem = new TrafficSystem();

        collisionSystem = new CollisionSystem();

        InitializeGameWindow();

        InitializeGameTimer();

        this.FormClosed += GameForm_FormClosed;

    }

    /// <summary>

    /// Настраивает игровое окно.

    /// </summary>

    private void InitializeGameWindow()

    {

        this.Text = "Crossy Adventure - Игра";

        this.Size = new Size(1000, 700);

        this.StartPosition = FormStartPosition.CenterScreen;

        this.BackColor = Color.FromArgb(35, 45, 55);

        this.FormBorderStyle = FormBorderStyle.FixedSingle;

        this.MaximizeBox = false;

        this.KeyPreview = true;

        this.KeyDown += GameForm_KeyDown;

        gameTitle = new Label();

        gameTitle.Text = "CROSSY ADVENTURE";

        gameTitle.Font = new Font("Arial", 22, FontStyle.Bold);

        gameTitle.ForeColor = Color.White;

        gameTitle.TextAlign = ContentAlignment.MiddleCenter;

        gameTitle.Location = new Point(250, 20);

        gameTitle.Size = new Size(500, 40);

        statusLabel = new Label();

        statusLabel.Text = "Избегай автомобилей!";

        statusLabel.Font = new Font("Arial", 11, FontStyle.Bold);

        statusLabel.ForeColor = Color.LightGray;

        statusLabel.TextAlign = ContentAlignment.MiddleCenter;

        statusLabel.Location = new Point(250, 60);

        statusLabel.Size = new Size(500, 25);

        gamePanel = new Panel();

        gamePanel.Location = new Point(200, 100);

        gamePanel.Size = new Size(600, 450);

        gamePanel.BackColor = Color.FromArgb(35, 45, 55);

        gamePanel.Paint += GamePanel_Paint;

        returnButton = new Button();

        returnButton.Text = "Вернуться в меню";

        returnButton.Location = new Point(375, 580);

        returnButton.Size = new Size(250, 50);

        returnButton.Font = new Font("Arial", 12, FontStyle.Bold);

        returnButton.BackColor = Color.FromArgb(75, 145, 95);

        returnButton.ForeColor = Color.White;

        returnButton.FlatStyle = FlatStyle.Flat;

        returnButton.FlatAppearance.BorderSize = 0;

        returnButton.Click += ReturnButton_Click;

        this.Controls.Add(gameTitle);

        this.Controls.Add(statusLabel);

        this.Controls.Add(gamePanel);

        this.Controls.Add(returnButton);

    }

    /// <summary>

    /// Создаёт таймер игрового процесса.

    /// </summary>

    private void InitializeGameTimer()

    {

        gameTimer = new Timer();

        gameTimer.Interval = 40;

        gameTimer.Tick += GameTimer_Tick;

        gameTimer.Start();

    }

    /// <summary>

    /// Обновляет состояние игрового процесса.

    /// </summary>

    /// <param name="sender">Источник события.</param>

    /// <param name="e">Аргументы события.</param>

    private void GameTimer_Tick(object sender, EventArgs e)

    {

        trafficSystem.Update(0.04f);

        if (collisionSystem.CheckCollision(

        player,

        trafficSystem.Vehicles))

        {

            player = new Player(4, 6);

            statusLabel.Text = "Столкновение! Попробуй ещё раз.";

            statusLabel.ForeColor = Color.OrangeRed;

        }

        gamePanel.Invalidate();

    }

    /// <summary>

    /// Отрисовывает игровое поле, транспорт и персонажа.

    /// </summary>

    /// <param name="sender">Источник события.</param>

    /// <param name="e">Аргументы отрисовки.</param>

    private void GamePanel_Paint(object sender, PaintEventArgs e)

    {

        gameRenderer.DrawBoard(

        e.Graphics,

        gamePanel.ClientSize);

        gameRenderer.DrawVehicles(

        e.Graphics,

        gamePanel.ClientSize,

        trafficSystem.Vehicles);

        gameRenderer.DrawPlayer(

        e.Graphics,

        gamePanel.ClientSize,

        player);

    }

    /// <summary>

    /// Обрабатывает нажатия клавиш управления.

    /// </summary>

    /// <param name="sender">Источник события.</param>

    /// <param name="e">Аргументы клавиатурного события.</param>

    private void GameForm_KeyDown(object sender, KeyEventArgs e)

    {

        switch (e.KeyCode)

        {

            case Keys.Up:

            case Keys.W:

                player.Move(0, -1, 10, 7);

                break;

            case Keys.Down:

            case Keys.S:

                player.Move(0, 1, 10, 7);

                break;

            case Keys.Left:

            case Keys.A:

                player.Move(-1, 0, 10, 7);

                break;

            case Keys.Right:

            case Keys.D:

                player.Move(1, 0, 10, 7);

                break;

            default:

                return;

        }

        statusLabel.Text = "Избегай автомобилей!";

        statusLabel.ForeColor = Color.LightGray;

        e.Handled = true;

        gamePanel.Invalidate();

    }

    /// <summary>

    /// Возвращает пользователя в главное меню.

    /// </summary>

    /// <param name="sender">Источник события.</param>

    /// <param name="e">Аргументы события.</param>

    private void ReturnButton_Click(object sender, EventArgs e)

    {

        this.Close();

    }

    /// <summary>

    /// Показывает главное меню после закрытия игрового окна.

    /// </summary>

    /// <param name="sender">Источник события.</param>

    /// <param name="e">Аргументы события.</param>

    private void GameForm_FormClosed(

    object sender,

    FormClosedEventArgs e)

    {

        gameTimer.Stop();

        gameTimer.Dispose();

        mainMenu.Show();

    }

}

