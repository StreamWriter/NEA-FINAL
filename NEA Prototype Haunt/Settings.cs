using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_Prototype_Haunt
{
    public partial class Settings : Form
    {
        private Main_Menu mainMenu;

        public Settings(Main_Menu menu)
        {
            InitializeComponent();

            mainMenu = menu;

            CreateSettings();
        }
        private void CreateSettings()
        {

            fogRadiusBox.Value = mainMenu.FogRadius;


            if (mainMenu.MazeWidth == 15)
            {
                mazeSizeBox.SelectedItem = "Small";
            }
            else if (mainMenu.MazeWidth == 31)
            {
                mazeSizeBox.SelectedItem = "Large";
            }
            else
            {
                mazeSizeBox.SelectedItem = "Medium";
            }







            this.Controls.Add(mazeLabel);
            this.Controls.Add(mazeSizeBox);
            this.Controls.Add(fogLabel);
            this.Controls.Add(fogRadiusBox);
            this.Controls.Add(saveButton);
            this.Controls.Add(backButton);
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (mazeSizeBox.SelectedItem.ToString() == "Small")
            {
                mainMenu.MazeWidth = 31;
                mainMenu.MazeHeight = 31;
            }
            else if (mazeSizeBox.SelectedItem.ToString() == "Medium")
            {
                mainMenu.MazeWidth = 37;
                mainMenu.MazeHeight = 37;
            }
            else if (mazeSizeBox.SelectedItem.ToString() == "Large")
            {
                mainMenu.MazeWidth = 41;
                mainMenu.MazeHeight = 41;
            }

            mainMenu.FogRadius = (int)fogRadiusBox.Value;

            MessageBox.Show("Settings saved!");

            this.Close();
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Settings_Load(object sender, EventArgs e)
        {

        }
    }
}