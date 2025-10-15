namespace FinalProjects
{
    partial class Main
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
            cboSport = new ComboBox();
            btnSelectBet = new Button();
            textBox1 = new TextBox();
            grpDays = new GroupBox();
            radSunday = new RadioButton();
            radSaturday = new RadioButton();
            radFriday = new RadioButton();
            radThursday = new RadioButton();
            radWednesday = new RadioButton();
            radTuesday = new RadioButton();
            radMonday = new RadioButton();
            btnView = new Button();
            lstGames = new ListBox();
            btnAddFunds = new Button();
            lblFunds = new Label();
            Search = new TextBox();
            lblSearch = new Label();
            label1 = new Label();
            btnSlots = new Button();
            btnApplyFilters = new Button();
            pictureBox1 = new PictureBox();
            grpDays.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cboSport
            // 
            cboSport.FormattingEnabled = true;
            cboSport.Items.AddRange(new object[] { "Basketball", "Football", "Hockey", "Soccer", "MMA" });
            cboSport.Location = new Point(10, 251);
            cboSport.Margin = new Padding(2);
            cboSport.Name = "cboSport";
            cboSport.Size = new Size(198, 28);
            cboSport.TabIndex = 1;
            cboSport.SelectedIndexChanged += cboSport_SelectedIndexChanged;
            // 
            // btnSelectBet
            // 
            btnSelectBet.ForeColor = Color.Black;
            btnSelectBet.Location = new Point(211, 422);
            btnSelectBet.Margin = new Padding(2);
            btnSelectBet.Name = "btnSelectBet";
            btnSelectBet.Size = new Size(128, 70);
            btnSelectBet.TabIndex = 3;
            btnSelectBet.Text = "Select Bet";
            btnSelectBet.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(10, 52);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(329, 84);
            textBox1.TabIndex = 1;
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
            grpDays.Location = new Point(224, 140);
            grpDays.Margin = new Padding(2);
            grpDays.Name = "grpDays";
            grpDays.Padding = new Padding(2);
            grpDays.Size = new Size(115, 257);
            grpDays.TabIndex = 3;
            grpDays.TabStop = false;
            // 
            // radSunday
            // 
            radSunday.AutoSize = true;
            radSunday.Location = new Point(7, 205);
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
            radSaturday.Location = new Point(7, 175);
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
            radFriday.Location = new Point(7, 145);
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
            radThursday.Location = new Point(7, 115);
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
            radWednesday.Location = new Point(7, 85);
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
            radTuesday.Location = new Point(7, 55);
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
            radMonday.Location = new Point(7, 25);
            radMonday.Name = "radMonday";
            radMonday.Size = new Size(60, 24);
            radMonday.TabIndex = 0;
            radMonday.TabStop = true;
            radMonday.Text = "Mon";
            radMonday.UseVisualStyleBackColor = true;
            // 
            // btnView
            // 
            btnView.ForeColor = Color.Black;
            btnView.Location = new Point(28, 422);
            btnView.Name = "btnView";
            btnView.Size = new Size(128, 70);
            btnView.TabIndex = 4;
            btnView.Text = "View Bets";
            btnView.UseVisualStyleBackColor = true;
            // 
            // lstGames
            // 
            lstGames.FormattingEnabled = true;
            lstGames.Location = new Point(356, 52);
            lstGames.Name = "lstGames";
            lstGames.Size = new Size(551, 444);
            lstGames.TabIndex = 5;
            // 
            // btnAddFunds
            // 
            btnAddFunds.ForeColor = Color.Black;
            btnAddFunds.Location = new Point(1000, 12);
            btnAddFunds.Name = "btnAddFunds";
            btnAddFunds.Size = new Size(26, 29);
            btnAddFunds.TabIndex = 6;
            btnAddFunds.Text = "+";
            btnAddFunds.UseVisualStyleBackColor = true;
            // 
            // lblFunds
            // 
            lblFunds.BorderStyle = BorderStyle.FixedSingle;
            lblFunds.Location = new Point(1032, 12);
            lblFunds.Name = "lblFunds";
            lblFunds.Size = new Size(95, 29);
            lblFunds.TabIndex = 7;
            // 
            // Search
            // 
            Search.Location = new Point(10, 182);
            Search.Name = "Search";
            Search.Size = new Size(198, 27);
            Search.TabIndex = 8;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(13, 156);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(56, 20);
            lblSearch.TabIndex = 9;
            lblSearch.Text = "Search:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 227);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 10;
            label1.Text = "Pick a Sport:";
            // 
            // btnSlots
            // 
            btnSlots.Image = Properties.Resources.Slot_machines;
            btnSlots.Location = new Point(10, 511);
            btnSlots.Name = "btnSlots";
            btnSlots.Size = new Size(1117, 192);
            btnSlots.TabIndex = 11;
            btnSlots.UseVisualStyleBackColor = true;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.ForeColor = Color.Black;
            btnApplyFilters.Location = new Point(10, 345);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(198, 47);
            btnApplyFilters.TabIndex = 12;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Screenshot_John_Cena;
            pictureBox1.Location = new Point(913, 52);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(214, 493);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 50);
            ClientSize = new Size(1139, 715);
            Controls.Add(btnSlots);
            Controls.Add(pictureBox1);
            Controls.Add(btnApplyFilters);
            Controls.Add(label1);
            Controls.Add(lblSearch);
            Controls.Add(Search);
            Controls.Add(lblFunds);
            Controls.Add(btnAddFunds);
            Controls.Add(lstGames);
            Controls.Add(btnView);
            Controls.Add(btnSelectBet);
            Controls.Add(grpDays);
            Controls.Add(textBox1);
            Controls.Add(cboSport);
            ForeColor = Color.White;
            Margin = new Padding(2);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main";
            Load += Main_Load;
            grpDays.ResumeLayout(false);
            grpDays.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cboSport;
        private TextBox textBox1;
        private Button btnSelectBet;
        private GroupBox grpDays;
        private RadioButton radSunday;
        private RadioButton radSaturday;
        private RadioButton radFriday;
        private RadioButton radThursday;
        private RadioButton radWednesday;
        private RadioButton radTuesday;
        private RadioButton radMonday;
        private Button btnView;
        private ListBox lstGames;
        private Button btnAddFunds;
        private Label lblFunds;
        private TextBox Search;
        private Label lblSearch;
        private Label label1;
        private Button btnSlots;
        private Button btnApplyFilters;
        private PictureBox pictureBox1;
    }
}