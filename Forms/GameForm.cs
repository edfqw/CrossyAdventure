using CrossyAdventure2;
using CrossyAdventure2.CrossyAdventure2;
using CrossyAdventure2.Systems;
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

    private Camera2D camera;

    private AnimationSystem animationSystem;

    private PlayerAnimationController playerAnimation;
    private bool isGameOverAnimation;
    private bool wasPlayerMoving;

    private Player player;

    private WorldGenerator worldGenerator;

    private TrafficSystem trafficSystem;

    private RiverSystem riverSystem;

    private RailwaySystem railwaySystem;

    private TrainSmokeSystem trainSmokeSystem;

    private CollisionSystem collisionSystem;

    private ScoreSystem scoreSystem;

    private Timer gameTimer;

    private const float DeltaTime = 0.04f;

    private const int BoardWidth = 14;

    private const int VisibleRows = 9;

    private const int CellSize = 60;

    public GameForm(MainForm menu)

    {

        mainMenu = menu;

        InitializeGame();

        InitializeInterface();

        InitializeTimer();

        KeyPreview = true;

        KeyDown += GameForm_KeyDown;

        FormClosed += GameForm_FormClosed;

    }

    private void StartDeathAnimation()
    {
        if (isGameOverAnimation)
            return;
        isGameOverAnimation = true;
        playerAnimation.StartDeath();
    }

    private void StartFallingAnimation()
    {
        if (isGameOverAnimation) 
            return;
        isGameOverAnimation = true;
        playerAnimation.StartFalling();

    }
    private void InitializeGame()

    {

        gameRenderer = new GameRenderer();

        camera = new Camera2D();

        animationSystem = new AnimationSystem();
        
        gameRenderer.SetAnimationSystem(animationSystem);

        playerAnimation = new PlayerAnimationController();
        isGameOverAnimation = false;
        wasPlayerMoving = false;


        player = new Player(4, 6);

        worldGenerator = new WorldGenerator();

        trafficSystem = new TrafficSystem();

        railwaySystem = new RailwaySystem();
         
        trainSmokeSystem = new TrainSmokeSystem();
        gameRenderer.SetTrainSmokeSystem(trainSmokeSystem);

        riverSystem = new RiverSystem();

        collisionSystem = new CollisionSystem();

        scoreSystem = new ScoreSystem();

    }

    private void InitializeInterface()

    {

        Text = "Crossy Adventure";

        Size = new Size(1000, 800);

        StartPosition = FormStartPosition.CenterScreen;

        BackColor = Color.FromArgb(30, 35, 40);

        gameTitle = new Label();

        gameTitle.Text = "CROSSY ADVENTURE";

        gameTitle.Font = new Font("Arial", 22, FontStyle.Bold);

        gameTitle.ForeColor = Color.White;

        gameTitle.TextAlign = ContentAlignment.MiddleCenter;

        gameTitle.Location = new Point(250, 15);

        gameTitle.Size = new Size(500, 45);

        statusLabel = new Label();

        statusLabel.Text = "Очки: 0 Рекорд: 0";

        statusLabel.Font = new Font("Arial", 12, FontStyle.Bold);

        statusLabel.ForeColor = Color.White;

        statusLabel.TextAlign = ContentAlignment.MiddleCenter;

        statusLabel.Location = new Point(200, 65);

        statusLabel.Size = new Size(600, 25);

        gamePanel = new DoubleBufferedPanel();

        gamePanel.Location = new Point(80, 100);

        gamePanel.Size = new Size(

        BoardWidth * CellSize,

        VisibleRows * CellSize);

        gamePanel.BackColor = Color.FromArgb(35, 40, 45);

        gamePanel.Paint += GamePanel_Paint;

        returnButton = new Button();

        returnButton.Text = "Вернуться в меню";

        returnButton.Font = new Font("Arial", 12, FontStyle.Bold);

        returnButton.Size = new Size(220, 45);

        returnButton.Location = new Point(390, 670);

        returnButton.Click += ReturnButton_Click;

        Controls.Add(gameTitle);

        Controls.Add(statusLabel);

        Controls.Add(gamePanel);

        Controls.Add(returnButton);

    }

    private void InitializeTimer()

    {

        gameTimer = new Timer();

        gameTimer.Interval = 40;

        gameTimer.Tick += GameTimer_Tick;

        gameTimer.Start();

    }

    private void GameTimer_Tick(object sender, EventArgs e)

    {

        playerAnimation.Update(DeltaTime);
        trainSmokeSystem.Update(DeltaTime);
        if (isGameOverAnimation)
        {
            playerAnimation.Update(DeltaTime);

            if (playerAnimation.IsFinished)
            {
                isGameOverAnimation = false;
                ResetPlayer();
            }
            gamePanel.Invalidate();
            return;
        }
        if (player.IsMoving)
        {
            if (playerAnimation.CurrentState != PlayerAnimationState.Moving)
            {
                playerAnimation.StartMove();
            }
        }
        else if (wasPlayerMoving)
        {
            playerAnimation.StartLanding();
        }
        wasPlayerMoving = player.IsMoving;

        animationSystem.Update(DeltaTime);


        worldGenerator.Update(player.Row);

        trainSmokeSystem.Update(DeltaTime);

        trafficSystem.Update(

        DeltaTime,

        worldGenerator,

        player.Row);

        riverSystem.Update(

        DeltaTime,

        worldGenerator,

        player.Row);

        railwaySystem.Update(
            DeltaTime,
            worldGenerator,
            player.Row);
        UpdateTrainEffects();

        player.Update(DeltaTime);

        scoreSystem.Update(player.Row);

        UpdateScoreLabel();

        if (railwaySystem.CheckCollision(player))
        {
            StartDeathAnimation();
            gamePanel.Invalidate();
            return;
        }

        if (collisionSystem.CheckCollision(

        player,

        trafficSystem.Vehicles))

        {

            StartDeathAnimation();
            gamePanel.Invalidate();
            return;

        }

        else

        {

            UpdateRiverMovement();

        }

        camera.Update(

        player.VisualRow,

        CellSize,

        VisibleRows,

        DeltaTime);

        gamePanel.Invalidate();

    }

    private void UpdateScoreLabel()

    {

        statusLabel.Text =

        "Очки: " + scoreSystem.CurrentScore +

        " Рекорд: " + scoreSystem.BestScore;

    }

    private void UpdateTrainEffects()

    {

        foreach (Train train in railwaySystem.Trains)

        {

            float locomotiveX;

            float smokeX;

            if (train.DirectionRight)

            {

                locomotiveX = train.Position;

                smokeX = locomotiveX + 0.75f;

            }

            else

            {

                locomotiveX = train.Position - 2.2f;

                smokeX = locomotiveX + 1.45f;

            }

            // Координата строки уже на экране с учётом камеры.

            float screenY = camera.GetScreenY(

            train.Row,

            CellSize);

            trainSmokeSystem.EmitSmoke(

            smokeX * CellSize,

            screenY,

            train.DirectionRight,

            DeltaTime);

            trainSmokeSystem.EmitSteam(

            locomotiveX * CellSize,

            screenY + 10,

            DeltaTime);

        }

    }

    private void UpdateRiverMovement()

    {

        WorldLane lane = worldGenerator.GetLane(player.Row);

        if (lane == null || lane.Type != LaneType.River)

        {

            return;

        }

        Log supportingLog = FindLogUnderPlayer();

        if (supportingLog == null)

        {

            StartFallingAnimation();

            return;

        }

        player.MoveWithLog(

        supportingLog.Speed * DeltaTime,

        BoardWidth);

        if (FindLogUnderPlayer() == null)

        {

            StartFallingAnimation();
            return;

        }

    }

    private Log FindLogUnderPlayer()

    {

        foreach (Log log in riverSystem.GetLogs())

        {

            if (log.Row != player.Row)

            {

                continue;

            }

            float playerCenter = player.VisualColumn + 0.5f;

            if (playerCenter >= log.Position &&

            playerCenter <= log.Position + log.Width)

            {

                return log;

            }

        }

        return null;

    }

    private void ResetPlayer()

    {

        playerAnimation.Reset();
        wasPlayerMoving = false;

        player.ResetPosition(4, 6);

        trafficSystem.Reset();

        riverSystem.Reset();

        railwaySystem.Reset();

        trainSmokeSystem.Reset();

        camera.Reset();

        scoreSystem.ResetRun(6);

        UpdateScoreLabel();

    }

    private void GamePanel_Paint(object sender, PaintEventArgs e)

    {

        gameRenderer.SetRailwayWarnings(railwaySystem.WarningRows);

        // Земля, дороги, реки и железнодорожные пути

        gameRenderer.DrawBoard(

        e.Graphics,

        gamePanel.Size,

        camera,

        worldGenerator);

        // Задние части туннелей

        gameRenderer.DrawTunnelBack(

        e.Graphics,

        worldGenerator,

        camera);

        // Машины и поезда

        gameRenderer.DrawVehicles(

        e.Graphics,

        trafficSystem.Vehicles,

        camera);

        gameRenderer.DrawTrains(

        e.Graphics,

        railwaySystem.Trains,

        camera);

        // Декоративные объекты реки

        gameRenderer.DrawLogs(

        e.Graphics,

        riverSystem.GetLogs(),

        camera);

        // Передние части туннелей

        gameRenderer.DrawTunnelFront(

        e.Graphics,

        worldGenerator,

        camera);

        // Игрок

        gameRenderer.DrawPlayer(

        e.Graphics,

        player,

        camera,

        playerAnimation);

        trainSmokeSystem.Draw(e.Graphics);

    }
    private void GameForm_KeyDown(object sender, KeyEventArgs e)

    {

        bool moved = false;

        if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up)

        {

            moved = player.Move(0, 1, BoardWidth);

        }

        else if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down)

        {

            moved = player.Move(0, -1, BoardWidth);

        }

        else if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)

        {

            moved = player.Move(-1, 0, BoardWidth);

        }

        else if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)

        {

            moved = player.Move(1, 0, BoardWidth);

        }

        if (moved)

        {

            e.Handled = true;

            e.SuppressKeyPress = true;

        }

    }

    private void ReturnButton_Click(object sender, EventArgs e)

    {

        Close();

    }

    private void GameForm_FormClosed(object sender, FormClosedEventArgs e)

    {

        gameTimer.Stop();

        gameTimer.Dispose();

        if (mainMenu != null)

        {

            mainMenu.Show();

        }

    }

}