namespace FinalProjects
{
    partial class Administration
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
            lstGames = new ListBox();
            btnSubmit = new Button();
            btnEdit = new Button();
            grpDays = new GroupBox();
            radSunday = new RadioButton();
            radSaturday = new RadioButton();
            radFriday = new RadioButton();
            radThursday = new RadioButton();
            radWednesday = new RadioButton();
            radTuesday = new RadioButton();
            radMonday = new RadioButton();
            textBox1 = new TextBox();
            cboSport = new ComboBox();
            btnAdd = new Button();
            lblSport = new Label();
            lblGame = new Label();
            lblOdds = new Label();
            lblDate = new Label();
            txtSport = new TextBox();
            txtDate = new TextBox();
            txtGame = new TextBox();
            txtOddsA = new TextBox();
            txtOddsH = new TextBox();
            label1 = new Label();
            grpDays.SuspendLayout();
            SuspendLayout();
            // 
            // lstGames
            // 
            lstGames.FormattingEnabled = true;
            lstGames.Location = new Point(620, 9);
            lstGames.Name = "lstGames";
            lstGames.Size = new Size(508, 444);
            lstGames.TabIndex = 11;
            // 
            // btnSubmit
            // 
            btnSubmit.ForeColor = Color.Black;
            btnSubmit.Location = new Point(29, 379);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(128, 70);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(459, 379);
            btnEdit.Margin = new Padding(2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(128, 70);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit Prop";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // grpDays
            // 
            grpDays.Controls.Add(radSunday);
            grpDays.Controls.Add(radSaturday);
            grpDays.Controls.Add(radFriday);
            grpDays.Controls.Add(radThursday);
            grpDays.Controls.Add(radWednesday);
            grpDays.Controls.Add(radTuesday);
            grpDays.Controls.Add(radMonday);
            grpDays.Location = new Point(472, 92);
            grpDays.Margin = new Padding(2);
            grpDays.Name = "grpDays";
            grpDays.Padding = new Padding(2);
            grpDays.Size = new Size(115, 257);
            grpDays.TabIndex = 9;
            grpDays.TabStop = false;
            // 
            // radSunday
            // 
            radSunday.AutoSize = true;
            radSunday.Location = new Point(6, 204);
            radSunday.Name = "radSunday";
            radSunday.Size = new Size(54, 24);
            radSunday.TabIndex = 6;
            radSunday.TabStop = true;
            radSunday.Text = "Sun";
            radSunday.UseVisualStyleBackColor = true;
            // 
            // radSaturday
            // 
            radSaturday.AutoSize = true;
            radSaturday.Location = new Point(6, 174);
            radSaturday.Name = "radSaturday";
            radSaturday.Size = new Size(51, 24);
            radSaturday.TabIndex = 5;
            radSaturday.TabStop = true;
            radSaturday.Text = "Sat";
            radSaturday.UseVisualStyleBackColor = true;
            // 
            // radFriday
            // 
            radFriday.AutoSize = true;
            radFriday.Location = new Point(6, 144);
            radFriday.Name = "radFriday";
            radFriday.Size = new Size(46, 24);
            radFriday.TabIndex = 4;
            radFriday.TabStop = true;
            radFriday.Text = "Fri";
            radFriday.UseVisualStyleBackColor = true;
            // 
            // radThursday
            // 
            radThursday.AutoSize = true;
            radThursday.Location = new Point(6, 114);
            radThursday.Name = "radThursday";
            radThursday.Size = new Size(54, 24);
            radThursday.TabIndex = 3;
            radThursday.TabStop = true;
            radThursday.Text = "Thu";
            radThursday.UseVisualStyleBackColor = true;
            // 
            // radWednesday
            // 
            radWednesday.AutoSize = true;
            radWednesday.Location = new Point(6, 84);
            radWednesday.Name = "radWednesday";
            radWednesday.Size = new Size(60, 24);
            radWednesday.TabIndex = 2;
            radWednesday.TabStop = true;
            radWednesday.Text = "Wed";
            radWednesday.UseVisualStyleBackColor = true;
            // 
            // radTuesday
            // 
            radTuesday.AutoSize = true;
            radTuesday.Location = new Point(6, 54);
            radTuesday.Name = "radTuesday";
            radTuesday.Size = new Size(54, 24);
            radTuesday.TabIndex = 1;
            radTuesday.TabStop = true;
            radTuesday.Text = "Tue";
            radTuesday.UseVisualStyleBackColor = true;
            // 
            // radMonday
            // 
            radMonday.AutoSize = true;
            radMonday.Location = new Point(6, 24);
            radMonday.Name = "radMonday";
            radMonday.Size = new Size(60, 24);
            radMonday.TabIndex = 0;
            radMonday.TabStop = true;
            radMonday.Text = "Mon";
            radMonday.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(11, 9);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(576, 65);
            textBox1.TabIndex = 6;
            // 
            // cboSport
            // 
            cboSport.FormattingEnabled = true;
            cboSport.Items.AddRange(new object[] { "Basketball", "Football", "Hockey", "Soccer", "MMA" });
            cboSport.Location = new Point(29, 92);
            cboSport.Margin = new Padding(2);
            cboSport.Name = "cboSport";
            cboSport.Size = new Size(198, 28);
            cboSport.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(175, 380);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(128, 70);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add New";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblSport
            // 
            lblSport.AutoSize = true;
            lblSport.Location = new Point(25, 150);
            lblSport.Name = "lblSport";
            lblSport.Size = new Size(48, 20);
            lblSport.TabIndex = 13;
            lblSport.Text = "Sport:";
            // 
            // lblGame
            // 
            lblGame.AutoSize = true;
            lblGame.Location = new Point(22, 236);
            lblGame.Name = "lblGame";
            lblGame.Size = new Size(51, 20);
            lblGame.TabIndex = 14;
            lblGame.Text = "Game:";
            // 
            // lblOdds
            // 
            lblOdds.AutoSize = true;
            lblOdds.Location = new Point(26, 270);
            lblOdds.Name = "lblOdds";
            lblOdds.Size = new Size(47, 20);
            lblOdds.TabIndex = 15;
            lblOdds.Text = "Odds:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(29, 195);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(44, 20);
            lblDate.TabIndex = 16;
            lblDate.Text = "Date:";
            // 
            // txtSport
            // 
            txtSport.Location = new Point(90, 146);
            txtSport.Name = "txtSport";
            txtSport.Size = new Size(323, 27);
            txtSport.TabIndex = 17;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(90, 188);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(154, 27);
            txtDate.TabIndex = 18;
            // 
            // txtGame
            // 
            txtGame.Location = new Point(90, 229);
            txtGame.Name = "txtGame";
            txtGame.Size = new Size(323, 27);
            txtGame.TabIndex = 19;
            // 
            // txtOddsA
            // 
            txtOddsA.Location = new Point(90, 270);
            txtOddsA.Name = "txtOddsA";
            txtOddsA.Size = new Size(154, 27);
            txtOddsA.TabIndex = 20;
            // 
            // txtOddsH
            // 
            txtOddsH.Location = new Point(259, 270);
            txtOddsH.Name = "txtOddsH";
            txtOddsH.Size = new Size(154, 27);
            txtOddsH.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 320);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 22;
            label1.Text = "label1";
            // 
            // Administration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 50);
            ClientSize = new Size(1139, 462);
            Controls.Add(label1);
            Controls.Add(txtOddsH);
            Controls.Add(txtOddsA);
            Controls.Add(txtGame);
            Controls.Add(txtDate);
            Controls.Add(txtSport);
            Controls.Add(lblDate);
            Controls.Add(lblOdds);
            Controls.Add(lblGame);
            Controls.Add(lblSport);
            Controls.Add(btnAdd);
            Controls.Add(lstGames);
            Controls.Add(btnSubmit);
            Controls.Add(btnEdit);
            Controls.Add(grpDays);
            Controls.Add(textBox1);
            Controls.Add(cboSport);
            ForeColor = Color.White;
            Name = "Administration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration";
            grpDays.ResumeLayout(false);
            grpDays.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstGames;
        private Button btnSubmit;
        private Button btnEdit;
        private GroupBox grpDays;
        private RadioButton radSunday;
        private RadioButton radSaturday;
        private RadioButton radFriday;
        private RadioButton radThursday;
        private RadioButton radWednesday;
        private RadioButton radTuesday;
        private RadioButton radMonday;
        private TextBox textBox1;
        private ComboBox cboSport;
        private Button btnAdd;
        private Label lblSport;
        private Label lblGame;
        private Label lblOdds;
        private Label lblDate;
        private TextBox txtSport;
        private TextBox txtDate;
        private TextBox txtGame;
        private TextBox txtOddsA;
        private TextBox txtOddsH;
        private Label label1;
    }
}