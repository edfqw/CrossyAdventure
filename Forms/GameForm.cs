using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrossyAdventure2
{
    public class GameForm : Form

        {

            private MainForm mainMenu;

            private Panel gamePanel;

            private Label gameTitle;

            private Button returnButton;

            /// <summary>

            /// Создаёт игровое окно.

            /// </summary>

            /// <param name="menu">Главное меню приложения.</param>

            public GameForm(MainForm menu)

            {

                mainMenu = menu;

                InitializeGameWindow();

                this.FormClosed += GameForm_FormClosed;

            }

            /// <summary>

            /// Настраивает внешний вид игрового окна.

            /// </summary>

            private void InitializeGameWindow()

            {

                this.Text = "Crossy Adventure - Игра";

                this.Size = new Size(1000, 700);

                this.StartPosition = FormStartPosition.CenterScreen;

                this.BackColor = Color.FromArgb(35, 45, 55);

                this.FormBorderStyle = FormBorderStyle.FixedSingle;

                this.MaximizeBox = false;

                gameTitle = new Label();

                gameTitle.Text = "ИГРОВОЕ ПОЛЕ";

                gameTitle.Font = new Font("Arial", 22, FontStyle.Bold);

                gameTitle.ForeColor = Color.White;

                gameTitle.TextAlign = ContentAlignment.MiddleCenter;

                gameTitle.Location = new Point(250, 20);

                gameTitle.Size = new Size(500, 50);

                gamePanel = new Panel();

                gamePanel.Location = new Point(200, 100);

                gamePanel.Size = new Size(600, 450);

                gamePanel.BackColor = Color.FromArgb(80, 110, 80);

                gamePanel.BorderStyle = BorderStyle.FixedSingle;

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

                this.Controls.Add(gamePanel);

                this.Controls.Add(returnButton);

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

            private void GameForm_FormClosed(object sender, FormClosedEventArgs e)

            {

                mainMenu.Show();

            }

        }

    }