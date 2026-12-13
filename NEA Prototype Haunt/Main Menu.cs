using NEA_Prototype_Haunt.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_Prototype_Haunt
{
    public partial class Main_Menu : Form
    {


        PictureBox playButton;
        PictureBox continueButton;
        PictureBox settingsButton;
        PictureBox scoreButton;
        PictureBox exitButton;

        public int MazeWidth { get; set; } = 37;
        public int MazeHeight { get; set; } = 37;

        public int FogRadius { get; set; } = 5;




        public Main_Menu()
        {

            InitializeComponent();

          
        }

        private void Main_Menu_Load(object sender, EventArgs e)
        {

            PictureBox title = new PictureBox();
            title.Image = Image.FromFile("Title.png");
            title.SizeMode = PictureBoxSizeMode.Zoom;
            title.BackColor = Color.Transparent;
            title.Size = new Size(600, 150);
            title.Location = new Point(
                (this.ClientSize.Width - title.Width) / 2,
                100
            );
            this.Controls.Add(title);

            playButton = new PictureBox();
            playButton.Image = Image.FromFile("Play.png");
            playButton.SizeMode = PictureBoxSizeMode.Zoom;

            playButton.Size = new Size(80, 32);
            playButton.Location = new Point(
                (this.ClientSize.Width - playButton.Width) / 2,
                250
            );

            playButton.Cursor = Cursors.Hand;

            continueButton = new PictureBox();
            continueButton.Image = Image.FromFile("continue.png");
            continueButton.SizeMode = PictureBoxSizeMode.Zoom;

            continueButton.Size = new Size(135, 54);
            continueButton.Location = new Point(
                (this.ClientSize.Width - continueButton.Width) / 2,
                286
            );
            continueButton.Cursor = Cursors.Hand;

            settingsButton = new PictureBox();

            settingsButton.Image = Image.FromFile("settings.png");
            settingsButton.SizeMode = PictureBoxSizeMode.Zoom;

            settingsButton.Size = new Size(135, 54);
            settingsButton.Location = new Point(
                (this.ClientSize.Width - settingsButton.Width) / 2,
                340
            );
            settingsButton.Cursor = Cursors.Hand;

            scoreButton = new PictureBox();

            scoreButton.Image = Image.FromFile("score.png");
            scoreButton.SizeMode = PictureBoxSizeMode.Zoom;

            scoreButton.Size = new Size(140, 60);
            scoreButton.Location = new Point(
                (this.ClientSize.Width - settingsButton.Width) / 2,
                384
            );
            scoreButton.Cursor = Cursors.Hand;

            exitButton = new PictureBox();

            exitButton.Image = Image.FromFile("exit.png");
            exitButton.SizeMode = PictureBoxSizeMode.Zoom;

            exitButton.Size = new Size(75, 30);
            exitButton.Location = new Point(
                (this.ClientSize.Width - exitButton.Width) / 2,
                444
            );
            exitButton.Cursor = Cursors.Hand;




            playButton.Click += PlayButton_Click;
            continueButton.Click += ContinueButton_Click;
            settingsButton.Click += SettingsButton_Click;
            scoreButton.Click += ScoreButton_Click;
            exitButton.Click += ExitButton_Click;


            this.Controls.Add(playButton);
            this.Controls.Add(continueButton);
            this.Controls.Add(settingsButton);
            this.Controls.Add(scoreButton);
            this.Controls.Add(exitButton);
        }

        private void ContinueButton_Click(object sender, EventArgs e)
        {
          
            if (!File.Exists("save.txt"))
            {
                MessageBox.Show("No saved game found!");
                return;
            }
            try
            {
                Game game = new Game(this, true);

                game.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The save file could not be loaded.\n\n" +
                    "The save file may be missing or corrupted.\n\n" +
                    ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


        }
        private void SettingsButton_Click(object sender, EventArgs e)
        {
           

            Settings settings = new Settings(this);
            settings.ShowDialog();
        }
        private void ScoreButton_Click(object sender, EventArgs e)
        {
         

            Score score = new Score(this);
            score.ShowDialog();
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            
            Game game = new Game(this, false, MazeWidth, MazeHeight, FogRadius);



            game.Show();
            this.Hide();

        }
    }
}