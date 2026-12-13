namespace NEA_Prototype_Haunt
{
    partial class Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.fogLabel = new System.Windows.Forms.Label();
            this.mazeSizeBox = new System.Windows.Forms.ComboBox();
            this.fogRadiusBox = new System.Windows.Forms.NumericUpDown();
            this.mazeLabel = new System.Windows.Forms.Label();
            this.saveButton = new System.Windows.Forms.Button();
            this.backButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.fogRadiusBox)).BeginInit();
            this.SuspendLayout();
            // 
            // fogLabel
            // 
            this.fogLabel.AutoSize = true;
            this.fogLabel.Location = new System.Drawing.Point(40, 90);
            this.fogLabel.Name = "fogLabel";
            this.fogLabel.Size = new System.Drawing.Size(83, 16);
            this.fogLabel.TabIndex = 0;
            this.fogLabel.Text = "Fog Radius :";
            // 
            // mazeSizeBox
            // 
            this.mazeSizeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mazeSizeBox.FormattingEnabled = true;
            this.mazeSizeBox.Items.AddRange(new object[] {
            "Small",
            "Medium",
            "Large"});
            this.mazeSizeBox.Location = new System.Drawing.Point(127, 112);
            this.mazeSizeBox.Name = "mazeSizeBox";
            this.mazeSizeBox.Size = new System.Drawing.Size(160, 24);
            this.mazeSizeBox.TabIndex = 1;
            // 
            // fogRadiusBox
            // 
            this.fogRadiusBox.Location = new System.Drawing.Point(129, 88);
            this.fogRadiusBox.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.fogRadiusBox.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.fogRadiusBox.Name = "fogRadiusBox";
            this.fogRadiusBox.Size = new System.Drawing.Size(150, 22);
            this.fogRadiusBox.TabIndex = 2;
            this.fogRadiusBox.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // mazeLabel
            // 
            this.mazeLabel.AutoSize = true;
            this.mazeLabel.Location = new System.Drawing.Point(40, 112);
            this.mazeLabel.Name = "mazeLabel";
            this.mazeLabel.Size = new System.Drawing.Size(75, 16);
            this.mazeLabel.TabIndex = 3;
            this.mazeLabel.Text = "Maze Size :";
            // 
            // saveButton
            // 
            this.saveButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.saveButton.Location = new System.Drawing.Point(50, 160);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 23);
            this.saveButton.TabIndex = 4;
            this.saveButton.Text = "Save Settings";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.backButton.Location = new System.Drawing.Point(180, 160);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(75, 23);
            this.backButton.TabIndex = 5;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(382, 253);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.mazeLabel);
            this.Controls.Add(this.fogRadiusBox);
            this.Controls.Add(this.mazeSizeBox);
            this.Controls.Add(this.fogLabel);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Settings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fogRadiusBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label fogLabel;
        private System.Windows.Forms.ComboBox mazeSizeBox;
        private System.Windows.Forms.NumericUpDown fogRadiusBox;
        private System.Windows.Forms.Label mazeLabel;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button backButton;
    }
}