using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrossyAdventure2
{
public partial class MainForm : Form

        {

            private Button playButton;

            private Button settingsButton;

            private Button exitButton;

            private Label titleLabel;

            private Label subtitleLabel;

            /// <summary>

            /// Создаёт главное меню приложения.

            /// </summary>

            public MainForm()

            {

                InitializeComponent();

                InitializeMenu();

            }

            /// <summary>

            /// Настраивает внешний вид главного меню.

            /// </summary>

            private void InitializeMenu()

            {

                this.Controls.Clear();

                this.Text = "Crossy Adventure";

                this.Size = new Size(900, 600);

                this.StartPosition = FormStartPosition.CenterScreen;

                this.FormBorderStyle = FormBorderStyle.FixedSingle;

                this.MaximizeBox = false;

                this.BackColor = Color.FromArgb(35, 45, 55);

                titleLabel = new Label();

                titleLabel.Text = "CROSSY ADVENTURE";

                titleLabel.Font = new Font("Arial", 30, FontStyle.Bold);

                titleLabel.ForeColor = Color.White;

                titleLabel.TextAlign = ContentAlignment.MiddleCenter;

                titleLabel.Size = new Size(600, 70);

                titleLabel.Location = new Point(140, 90);

                subtitleLabel = new Label();

                subtitleLabel.Text = "Пересеките дорогу и доберитесь до цели!";

                subtitleLabel.Font = new Font("Arial", 13, FontStyle.Regular);

                subtitleLabel.ForeColor = Color.LightGray;

                subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;

                subtitleLabel.Size = new Size(600, 40);

                subtitleLabel.Location = new Point(140, 165);

                playButton = CreateMenuButton("Начать игру", 250);

                settingsButton = CreateMenuButton("Настройки", 325);

                exitButton = CreateMenuButton("Выход", 400);

                playButton.Click += PlayButton_Click;

                settingsButton.Click += SettingsButton_Click;

                exitButton.Click += ExitButton_Click;

                this.Controls.Add(titleLabel);

                this.Controls.Add(subtitleLabel);

                this.Controls.Add(playButton);

                this.Controls.Add(settingsButton);

                this.Controls.Add(exitButton);

            }

            /// <summary>

            /// Создаёт кнопку главного меню.

            /// </summary>

            /// <param name="text">Текст кнопки.</param>

            /// <param name="top">Вертикальная координата кнопки.</param>

            /// <returns>Созданная кнопка.</returns>

            private Button CreateMenuButton(string text, int top)

            {

                Button button = new Button();

                button.Text = text;

                button.Size = new Size(260, 55);

                button.Location = new Point(320, top);

                button.Font = new Font("Arial", 14, FontStyle.Bold);

                button.BackColor = Color.FromArgb(75, 145, 95);

                button.ForeColor = Color.White;

                button.FlatStyle = FlatStyle.Flat;

                button.FlatAppearance.BorderSize = 0;

                button.Cursor = Cursors.Hand;

                return button;

            }

            /// <summary>

            /// Открывает игровое окно.

            /// </summary>

            /// <param name="sender">Источник события.</param>

            /// <param name="e">Аргументы события.</param>

            private void PlayButton_Click(object sender, EventArgs e)

            {

                GameForm gameForm = new GameForm(this);

                this.Hide();

                gameForm.Show();

            }

            /// <summary>

            /// Показывает окно настроек.

            /// </summary>

            /// <param name="sender">Источник события.</param>

            /// <param name="e">Аргументы события.</param>

            private void SettingsButton_Click(object sender, EventArgs e)

            {

                MessageBox.Show(

                "Раздел настроек будет добавлен на следующем этапе.",

                "Настройки",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information);

            }

            /// <summary>

            /// Завершает работу приложения.

            /// </summary>

            /// <param name="sender">Источник события.</param>

            /// <param name="e">Аргументы события.</param>

            private void ExitButton_Click(object sender, EventArgs e)

            {

                Application.Exit();

            }

        }

    }