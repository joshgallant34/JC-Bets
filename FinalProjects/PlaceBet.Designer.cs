namespace FinalProjects
{
    partial class PlaceBet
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
            label1 = new Label();
            txtGame = new TextBox();
            txtDate = new TextBox();
            txtSport = new TextBox();
            lblDate = new Label();
            lblOdds = new Label();
            lblGame = new Label();
            lblSport = new Label();
            btnPlaceBet = new Button();
            btn = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 302);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 32;
            label1.Text = "label1";
            // 
            // txtGame
            // 
            txtGame.Location = new Point(71, 211);
            txtGame.Name = "txtGame";
            txtGame.Size = new Size(323, 27);
            txtGame.TabIndex = 29;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(71, 170);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(154, 27);
            txtDate.TabIndex = 28;
            // 
            // txtSport
            // 
            txtSport.Location = new Point(71, 128);
            txtSport.Name = "txtSport";
            txtSport.Size = new Size(323, 27);
            txtSport.TabIndex = 27;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(10, 177);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(44, 20);
            lblDate.TabIndex = 26;
            lblDate.Text = "Date:";
            // 
            // lblOdds
            // 
            lblOdds.AutoSize = true;
            lblOdds.Location = new Point(7, 252);
            lblOdds.Name = "lblOdds";
            lblOdds.Size = new Size(47, 20);
            lblOdds.TabIndex = 25;
            lblOdds.Text = "Odds:";
            // 
            // lblGame
            // 
            lblGame.AutoSize = true;
            lblGame.Location = new Point(3, 218);
            lblGame.Name = "lblGame";
            lblGame.Size = new Size(51, 20);
            lblGame.TabIndex = 24;
            lblGame.Text = "Game:";
            // 
            // lblSport
            // 
            lblSport.AutoSize = true;
            lblSport.Location = new Point(6, 132);
            lblSport.Name = "lblSport";
            lblSport.Size = new Size(48, 20);
            lblSport.TabIndex = 23;
            lblSport.Text = "Sport:";
            // 
            // btnPlaceBet
            // 
            btnPlaceBet.ForeColor = Color.Black;
            btnPlaceBet.Location = new Point(15, 385);
            btnPlaceBet.Name = "btnPlaceBet";
            btnPlaceBet.Size = new Size(379, 53);
            btnPlaceBet.TabIndex = 33;
            btnPlaceBet.Text = "Place Bet";
            btnPlaceBet.UseVisualStyleBackColor = true;
            // 
            // btn
            // 
            btn.ForeColor = Color.Black;
            btn.Location = new Point(71, 248);
            btn.Name = "btn";
            btn.Size = new Size(124, 29);
            btn.TabIndex = 34;
            btn.Text = "button1";
            btn.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.ForeColor = Color.Black;
            button2.Location = new Point(226, 248);
            button2.Name = "button2";
            button2.Size = new Size(124, 29);
            button2.TabIndex = 35;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // PlaceBet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 50);
            ClientSize = new Size(413, 450);
            Controls.Add(button2);
            Controls.Add(btn);
            Controls.Add(btnPlaceBet);
            Controls.Add(label1);
            Controls.Add(txtGame);
            Controls.Add(txtDate);
            Controls.Add(txtSport);
            Controls.Add(lblDate);
            Controls.Add(lblOdds);
            Controls.Add(lblGame);
            Controls.Add(lblSport);
            ForeColor = Color.White;
            Name = "PlaceBet";
            Text = "Bet Slip";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtGame;
        private TextBox txtDate;
        private TextBox txtSport;
        private Label lblDate;
        private Label lblOdds;
        private Label lblGame;
        private Label lblSport;
        private Button btnPlaceBet;
        private Button btn;
        private Button button2;
    }
}