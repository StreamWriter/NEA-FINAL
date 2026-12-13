using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NEA_Prototype_Haunt
{
    public partial class GameResult : Form
    {
        private Main_Menu mainMenu;
        private Game game;

        private PictureBox resultImage;
        private Label timeLabel;
        private Label bestLabel;
        private PictureBox menuButton;

        private bool won;
        private int elapsedSeconds;
        private string mazeSize;

        public GameResult(
            Main_Menu menu,
            Game gameForm,
            bool won,
            int elapsedSeconds,
            string mazeSize)
        {
            InitializeComponent();

            this.mainMenu = menu;
            this.game = gameForm;
            this.won = won;
            this.elapsedSeconds = elapsedSeconds;
            this.mazeSize = mazeSize;

            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Game Result";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.Black;

            // ------------------- RESULT IMAGE ------------------

            resultImage = new PictureBox();

            if (won)
            {
                resultImage.Image = Image.FromFile("YOU ESCAPED.png");
            }
            else
            {
                resultImage.Image = Image.FromFile("GAME OVER.png");
            }

            resultImage.SizeMode = PictureBoxSizeMode.Zoom;
            resultImage.BackColor = Color.Transparent;
            resultImage.Size = new Size(400, 120);

            resultImage.Location = new Point(
                (ClientSize.Width - resultImage.Width) / 2,
                40
            );

            this.Controls.Add(resultImage);

            // ---------------- WIN INFORMATION ---------------------

            if (won)
            {
                int minutes = elapsedSeconds / 60;
                int seconds = elapsedSeconds % 60;

                string timeText =
                    $"Time: {minutes:D2}:{seconds:D2}";

                timeLabel = new Label();

                timeLabel.Text = timeText;
                timeLabel.ForeColor = Color.White;
                timeLabel.BackColor = Color.Transparent;
                timeLabel.Font = new Font(
                    this.Font.FontFamily,
                    16,
                    FontStyle.Bold
                );
                timeLabel.AutoSize = true;

                timeLabel.Location = new Point(
                    (ClientSize.Width - timeLabel.PreferredWidth) / 2,
                    190
                );

                this.Controls.Add(timeLabel);

                bool newBest = CheckBestTime();

                bestLabel = new Label();

                if (newBest)
                {
                    bestLabel.Text = $"NEW {mazeSize.ToUpper()} BEST!";
                }
                else
                {
                    bestLabel.Text = $"NOT A NEW {mazeSize.ToUpper()} BEST";
                }

                bestLabel.ForeColor = Color.White;
                bestLabel.BackColor = Color.Transparent;
                bestLabel.Font = new Font(
                    this.Font.FontFamily,
                    14,
                    FontStyle.Bold
                );
                bestLabel.AutoSize = true;

                bestLabel.Location = new Point(
                    (ClientSize.Width - bestLabel.PreferredWidth) / 2,
                    230
                );

                this.Controls.Add(bestLabel);
            }

            // ------------------- MENU BUTTON ----------------------

            menuButton = new PictureBox();

            menuButton.Image = Image.FromFile("menu.png");
            menuButton.SizeMode = PictureBoxSizeMode.Zoom;
            menuButton.BackColor = Color.Transparent;
            menuButton.Size = new Size(180, 60);

            menuButton.Location = new Point(
                (ClientSize.Width - menuButton.Width) / 2,
                290
            );

            menuButton.Cursor = Cursors.Hand;

            menuButton.Click += MenuButton_Click;

            this.Controls.Add(menuButton);
        }

        private bool CheckBestTime()
        {
            string fileName = "besttime.txt";

            int smallBestTime = -1;
            int mediumBestTime = -1;
            int largeBestTime = -1;

            // ------------------ READ EXISTING SCORES ---------------------

            if (File.Exists(fileName))
            {
                string[] lines = File.ReadAllLines(fileName);

                foreach (string line in lines)
                {
                    string[] parts = line.Split(':');

                    if (parts.Length == 2 &&
                        int.TryParse(parts[1], out int savedTime))
                    {
                        if (parts[0] == "Small")
                            smallBestTime = savedTime;

                        else if (parts[0] == "Medium")
                            mediumBestTime = savedTime;

                        else if (parts[0] == "Large")
                            largeBestTime = savedTime;
                    }
                }
            }

            // --------------------- UPDATE CORRECT SCORE ------------------------

            bool newBest = false;

            if (mazeSize == "Small")
            {
                if (smallBestTime == -1 || elapsedSeconds < smallBestTime)
                {
                    smallBestTime = elapsedSeconds;
                    newBest = true;
                }
            }
            else if (mazeSize == "Medium")
            {
                if (mediumBestTime == -1 || elapsedSeconds < mediumBestTime)
                {
                    mediumBestTime = elapsedSeconds;
                    newBest = true;
                }
            }
            else if (mazeSize == "Large")
            {
                if (largeBestTime == -1 || elapsedSeconds < largeBestTime)
                {
                    largeBestTime = elapsedSeconds;
                    newBest = true;
                }
            }

            // --------------------- SAVE ALL SCORES -----------------------

            File.WriteAllLines(
                fileName,
                new string[]
                {
                    "Small:" + smallBestTime,
                    "Medium:" + mediumBestTime,
                    "Large:" + largeBestTime
                }
            );

            return newBest;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            game.Close();
            mainMenu.Show();
            this.Close();
        }

        private void GameResult_Load(object sender, EventArgs e)
        {
        }
    }
}