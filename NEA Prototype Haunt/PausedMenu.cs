using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_Prototype_Haunt
{

    public partial class PausedMenu : Form
    {
        private Game game;
        PictureBox resumeButton;
        PictureBox saveButton;
        PictureBox menuButton;

        public PausedMenu(Game game)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.game = game;
        }

        private void PausedMenu_Load(object sender, EventArgs e)
        {
            resumeButton = new PictureBox();
            resumeButton.Image = Image.FromFile("resume.png");
            resumeButton.SizeMode = PictureBoxSizeMode.Zoom;

            resumeButton.Size = new Size(80, 32);
            resumeButton.Location = new Point(
                (this.ClientSize.Width - resumeButton.Width) / 2,
                250
            );

            resumeButton.Cursor = Cursors.Hand;

            saveButton = new PictureBox();
            saveButton.Image = Image.FromFile("save.png");
            saveButton.SizeMode = PictureBoxSizeMode.Zoom;

            saveButton.Size = new Size(80, 32);
            saveButton.Location = new Point(
                (this.ClientSize.Width - saveButton.Width) / 2,
                282
            );

            saveButton.Cursor = Cursors.Hand;

            menuButton = new PictureBox();
            menuButton.Image = Image.FromFile("menu.png");
            menuButton.SizeMode = PictureBoxSizeMode.Zoom;

            menuButton.Size = new Size(80, 32);
            menuButton.Location = new Point(
                (this.ClientSize.Width - menuButton.Width) / 2,
                314
            );

            menuButton.Cursor = Cursors.Hand;

            resumeButton.Click += ResumeButton_Click;
            saveButton.Click += SaveButton_Click;
            menuButton.Click += MenuButton_Click;

            this.Controls.Add(resumeButton);
            this.Controls.Add(saveButton);
            this.Controls.Add(menuButton);
        }
        private void ResumeButton_Click(object sender, EventArgs e)
        {
           
            game.gameManager.Paused = false;
            game.gameManager.gameTimer.Start();
            game.gameManager.elapsedTime.Start();
           
            game.Focus();
            Close();
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
           
            game.SaveGame();

        }
        private void MenuButton_Click(object sender, EventArgs e)
        {

            Main_Menu menu = new Main_Menu();

            menu.Show();

            game.Close();

            Close();
        }
    }
}