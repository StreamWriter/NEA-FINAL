namespace NEA_Prototype_Haunt
{
    partial class Score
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
            this.smallLabel = new System.Windows.Forms.Label();
            this.mediumLabel = new System.Windows.Forms.Label();
            this.largeLabel = new System.Windows.Forms.Label();
            this.mazeSizeBox = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // smallLabel
            // 
            this.smallLabel.AutoSize = true;
            this.smallLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.smallLabel.Location = new System.Drawing.Point(122, 93);
            this.smallLabel.Name = "smallLabel";
            this.smallLabel.Size = new System.Drawing.Size(0, 16);
            this.smallLabel.TabIndex = 0;
            this.smallLabel.Click += new System.EventHandler(this.smallLabel_Click);
            // 
            // mediumLabel
            // 
            this.mediumLabel.AutoSize = true;
            this.mediumLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.mediumLabel.Location = new System.Drawing.Point(122, 126);
            this.mediumLabel.Name = "mediumLabel";
            this.mediumLabel.Size = new System.Drawing.Size(0, 16);
            this.mediumLabel.TabIndex = 1;
            this.mediumLabel.Click += new System.EventHandler(this.mediumLabel_Click);
            // 
            // largeLabel
            // 
            this.largeLabel.AutoSize = true;
            this.largeLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.largeLabel.Location = new System.Drawing.Point(123, 159);
            this.largeLabel.Name = "largeLabel";
            this.largeLabel.Size = new System.Drawing.Size(0, 16);
            this.largeLabel.TabIndex = 2;
            // 
            // mazeSizeBox
            // 
            this.mazeSizeBox.Location = new System.Drawing.Point(150, 206);
            this.mazeSizeBox.Name = "mazeSizeBox";
            this.mazeSizeBox.Size = new System.Drawing.Size(100, 35);
            this.mazeSizeBox.TabIndex = 3;
            this.mazeSizeBox.Text = "Back";
            this.mazeSizeBox.UseVisualStyleBackColor = true;
            this.mazeSizeBox.Click += new System.EventHandler(this.backButton_Click);
            // 
            // Score
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(382, 253);
            this.Controls.Add(this.mazeSizeBox);
            this.Controls.Add(this.largeLabel);
            this.Controls.Add(this.mediumLabel);
            this.Controls.Add(this.smallLabel);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Score";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Score";
            this.Load += new System.EventHandler(this.Score_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label smallLabel;
        private System.Windows.Forms.Label mediumLabel;
        private System.Windows.Forms.Label largeLabel;
        private System.Windows.Forms.Button mazeSizeBox;
    }
}