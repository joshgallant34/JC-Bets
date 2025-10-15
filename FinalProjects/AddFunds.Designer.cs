namespace FinalProjects
{
    partial class AddFunds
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddFunds));
            btnCancel = new Button();
            btnAdd = new Button();
            lblTotal = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(187, 155);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 67);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(27, 155);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 67);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Funds";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(49, 51);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(103, 20);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Account Total:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 108);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 4;
            label1.Text = "Select Amount:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(187, 44);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(136, 27);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(187, 101);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "$0.00";
            textBox2.Size = new Size(136, 27);
            textBox2.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7F);
            label2.Location = new Point(12, 234);
            label2.Name = "label2";
            label2.Size = new Size(340, 150);
            label2.TabIndex = 7;
            label2.Text = resources.GetString("label2.Text");
            // 
            // AddFunds
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 50);
            ClientSize = new Size(359, 395);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(lblTotal);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            ForeColor = Color.White;
            Name = "AddFunds";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wallet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnAdd;
        private Label lblTotal;
        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label2;
    }
}