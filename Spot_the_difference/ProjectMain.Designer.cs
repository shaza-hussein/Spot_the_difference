//ProjectMain.Designer.cs

using System.Windows.Forms;

namespace SpotTheDifferenceApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.PictureBox pbModified;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ComboBox cmbLevelSelector;
        private System.Windows.Forms.Label lblLevelSelector;
        private System.Windows.Forms.Button btnNextLevel;
        //////
       


        // New fullscreen button:
        private System.Windows.Forms.Button btnFullScreen;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pbOriginal = new System.Windows.Forms.PictureBox();
            this.pbModified = new System.Windows.Forms.PictureBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.cmbLevelSelector = new System.Windows.Forms.ComboBox();
            this.lblLevelSelector = new System.Windows.Forms.Label();
            this.btnNextLevel = new System.Windows.Forms.Button();
            this.btnFullScreen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbModified)).BeginInit();
            this.SuspendLayout();
            // 
            // pbOriginal
            // 
            this.pbOriginal.Location = new System.Drawing.Point(30, 80);
            this.pbOriginal.Name = "pbOriginal";
            this.pbOriginal.Size = new System.Drawing.Size(600, 600);
            this.pbOriginal.TabIndex = 0;
            this.pbOriginal.TabStop = false;
            // 
            // pbModified
            // 
            this.pbModified.Location = new System.Drawing.Point(636, 80);
            this.pbModified.Name = "pbModified";
            this.pbModified.Size = new System.Drawing.Size(600, 600);
            this.pbModified.TabIndex = 1;
            this.pbModified.TabStop = false;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblScore.Location = new System.Drawing.Point(30, 20);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(118, 19);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "Differences Left: 0";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTime.Location = new System.Drawing.Point(170, 20);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(78, 19);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "Time Left: -";
            // 
            // lblAttempts
            // 
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAttempts.Location = new System.Drawing.Point(310, 20);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(106, 19);
            this.lblAttempts.TabIndex = 4;
            this.lblAttempts.Text = "Attempts Left: -";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Items.AddRange(new object[] {
            "Easy",
            "Medium",
            "Hard"});
            this.cmbDifficulty.Location = new System.Drawing.Point(920, 20);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(100, 21);
            this.cmbDifficulty.TabIndex = 5;
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Items.AddRange(new object[] {
            "Time",
            "Attempt"});
            this.cmbMode.Location = new System.Drawing.Point(1030, 20);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(100, 21);
            this.cmbMode.TabIndex = 6;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(1140, 20);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 23);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "Start Game";
            this.btnStart.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(1140, 50);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 23);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // cmbLevelSelector
            // 
            this.cmbLevelSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevelSelector.FormattingEnabled = true;
            this.cmbLevelSelector.Location = new System.Drawing.Point(770, 20);
            this.cmbLevelSelector.Name = "cmbLevelSelector";
            this.cmbLevelSelector.Size = new System.Drawing.Size(100, 21);
            this.cmbLevelSelector.TabIndex = 10;
            // 
            // lblLevelSelector
            // 
            this.lblLevelSelector.AutoSize = true;
            this.lblLevelSelector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLevelSelector.Location = new System.Drawing.Point(720, 20);
            this.lblLevelSelector.Name = "lblLevelSelector";
            this.lblLevelSelector.Size = new System.Drawing.Size(43, 19);
            this.lblLevelSelector.TabIndex = 9;
            this.lblLevelSelector.Text = "Level:";
            // 
            // btnNextLevel
            // 
            this.btnNextLevel.Location = new System.Drawing.Point(1140, 80);
            this.btnNextLevel.Name = "btnNextLevel";
            this.btnNextLevel.Size = new System.Drawing.Size(100, 23);
            this.btnNextLevel.TabIndex = 11;
            this.btnNextLevel.Text = "Next Level";
            this.btnNextLevel.UseVisualStyleBackColor = true;
            this.btnNextLevel.Visible = false;
            // 
            // btnFullScreen
            // 
            this.btnFullScreen.Location = new System.Drawing.Point(1140, 686);
            this.btnFullScreen.Name = "btnFullScreen";
            this.btnFullScreen.Size = new System.Drawing.Size(100, 23);
            this.btnFullScreen.TabIndex = 12;
            this.btnFullScreen.Text = "Fullscreen (F11)";
            this.btnFullScreen.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1284, 711);
            this.Controls.Add(this.btnFullScreen);
            this.Controls.Add(this.btnNextLevel);
            this.Controls.Add(this.cmbLevelSelector);
            this.Controls.Add(this.lblLevelSelector);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(this.cmbDifficulty);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.pbModified);
            this.Controls.Add(this.pbOriginal);
            this.Name = "MainForm";
            this.Text = "Spot the Difference";
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbModified)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();



            


        }
    }
}




