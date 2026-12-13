
using System;
using System.IO;
using System.Windows.Forms;

namespace NEA_Prototype_Haunt
{
    public partial class Score : Form
    {
        private Main_Menu mainMenu;

        public Score(Main_Menu menu)
        {
            InitializeComponent();
            mainMenu = menu;
            CreateScore();
        }

        private void CreateScore()
        {
            this.Controls.Add(smallLabel);
            this.Controls.Add(mediumLabel);
            this.Controls.Add(largeLabel);
            this.Controls.Add(mazeSizeBox);

            LoadScores();
        }

        private void LoadScores()
        {
            string fileName = "besttime.txt";

            int smallBestTime = -1;
            int mediumBestTime = -1;
            int largeBestTime = -1;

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
                        {
                            smallBestTime = savedTime;
                        }
                        else if (parts[0] == "Medium")
                        {
                            mediumBestTime = savedTime;
                        }
                        else if (parts[0] == "Large")
                        {
                            largeBestTime = savedTime;
                        }
                    }
                }
            }

            smallLabel.Text =
                "Small Maze: " + FormatTime(smallBestTime);

            mediumLabel.Text =
                "Medium Maze: " + FormatTime(mediumBestTime);

            largeLabel.Text =
                "Large Maze: " + FormatTime(largeBestTime);
        }

        private string FormatTime(int seconds)
        {
            if (seconds == -1)
            {
                return "No Score";
            }

            int minutes = seconds / 60;
            int remainingSeconds = seconds % 60;

            return $"{minutes:D2}:{remainingSeconds:D2}";
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Score_Load(object sender, EventArgs e)
        {
        }

        private void smallLabel_Click(object sender, EventArgs e)
        {

        }

        private void mediumLabel_Click(object sender, EventArgs e)
        {

        }
    }
}