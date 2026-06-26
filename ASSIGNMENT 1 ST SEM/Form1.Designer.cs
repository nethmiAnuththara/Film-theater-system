namespace ASSIGNMENT_1_ST_SEM
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            label1 = new Label();
            tickets = new ListBox();
            groupBox1 = new GroupBox();
            qt = new Label();
            textBox1 = new TextBox();
            groupBox2 = new GroupBox();
            checkedListBox1 = new CheckedListBox();
            groupBox3 = new GroupBox();
            radioButton5 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            button2 = new Button();
            label2 = new Label();
            billValue = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 64, 0);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(98, 40);
            button1.TabIndex = 0;
            button1.Text = "DOOR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(128, 128, 255);
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe Script", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(134, 9);
            label1.Name = "label1";
            label1.Size = new Size(571, 75);
            label1.TabIndex = 1;
            label1.Text = "Wellawaththa CINEMA";
            // 
            // tickets
            // 
            tickets.BackColor = Color.FromArgb(192, 255, 192);
            tickets.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tickets.FormattingEnabled = true;
            tickets.ItemHeight = 28;
            tickets.Items.AddRange(new object[] { "Standard Tickets", "VIP", "3D Tickets", "Student  Tickets", "Boking Tickets", "Family Tickets" });
            tickets.Location = new Point(131, 17);
            tickets.Name = "tickets";
            tickets.Size = new Size(163, 172);
            tickets.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Cyan;
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.Controls.Add(tickets);
            groupBox1.Controls.Add(qt);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 133);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 257);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "TICKETS";
            // 
            // qt
            // 
            qt.AutoSize = true;
            qt.BackColor = Color.Black;
            qt.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            qt.ForeColor = SystemColors.ButtonHighlight;
            qt.Location = new Point(45, 205);
            qt.Name = "qt";
            qt.Size = new Size(113, 32);
            qt.TabIndex = 6;
            qt.Text = "Quantity";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.MenuHighlight;
            textBox1.Location = new Point(183, 195);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 43);
            textBox1.TabIndex = 5;
            // 
            // groupBox2
            // 
            groupBox2.BackgroundImage = (Image)resources.GetObject("groupBox2.BackgroundImage");
            groupBox2.Controls.Add(checkedListBox1);
            groupBox2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(383, 133);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 257);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "FOOD";
            // 
            // checkedListBox1
            // 
            checkedListBox1.BackColor = Color.FromArgb(255, 128, 255);
            checkedListBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "POPCORN", "CHIPS", "PASTRY", "MASHMELOWS" });
            checkedListBox1.Location = new Point(37, 67);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(216, 136);
            checkedListBox1.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.BackgroundImage = (Image)resources.GetObject("groupBox3.BackgroundImage");
            groupBox3.Controls.Add(radioButton5);
            groupBox3.Controls.Add(radioButton4);
            groupBox3.Controls.Add(radioButton3);
            groupBox3.Controls.Add(radioButton2);
            groupBox3.Controls.Add(radioButton1);
            groupBox3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = SystemColors.ButtonHighlight;
            groupBox3.Location = new Point(691, 133);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(272, 257);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "BEVERAGES";
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.BackColor = Color.FromArgb(255, 255, 192);
            radioButton5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton5.ForeColor = SystemColors.ActiveCaptionText;
            radioButton5.Location = new Point(27, 205);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(165, 35);
            radioButton5.TabIndex = 4;
            radioButton5.TabStop = true;
            radioButton5.Text = "FRUIT JUICE";
            radioButton5.UseVisualStyleBackColor = false;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.BackColor = Color.FromArgb(255, 255, 192);
            radioButton4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton4.ForeColor = SystemColors.ActiveCaptionText;
            radioButton4.Location = new Point(27, 164);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(109, 35);
            radioButton4.TabIndex = 3;
            radioButton4.TabStop = true;
            radioButton4.Text = "SPRITE";
            radioButton4.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.BackColor = Color.FromArgb(255, 255, 192);
            radioButton3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton3.ForeColor = SystemColors.ActiveCaptionText;
            radioButton3.Location = new Point(27, 123);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(156, 35);
            radioButton3.TabIndex = 2;
            radioButton3.TabStop = true;
            radioButton3.Text = "COCACOLA";
            radioButton3.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.FromArgb(255, 255, 192);
            radioButton2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton2.ForeColor = SystemColors.ActiveCaptionText;
            radioButton2.Location = new Point(27, 82);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(95, 35);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "PEPSI";
            radioButton2.UseVisualStyleBackColor = false;
            radioButton2.Click += radioButton2_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.FromArgb(255, 255, 192);
            radioButton1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            radioButton1.ForeColor = SystemColors.ActiveCaptionText;
            radioButton1.Location = new Point(27, 41);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(111, 35);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "WATER";
            radioButton1.UseVisualStyleBackColor = false;
            radioButton1.Click += radioButton1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(195, 491);
            button2.Name = "button2";
            button2.Size = new Size(217, 52);
            button2.TabIndex = 7;
            button2.Text = "CALCULATE";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(432, 497);
            label2.Name = "label2";
            label2.Size = new Size(337, 46);
            label2.TabIndex = 8;
            label2.Text = "Total Bill Value (Rs.)";
            // 
            // billValue
            // 
            billValue.BackColor = Color.Red;
            billValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            billValue.Location = new Point(787, 492);
            billValue.Name = "billValue";
            billValue.Size = new Size(176, 51);
            billValue.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(985, 568);
            Controls.Add(billValue);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "CINEMA";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private ListBox tickets;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private CheckedListBox checkedListBox1;
        private GroupBox groupBox3;
        private RadioButton radioButton5;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private TextBox textBox1;
        private Label qt;
        private Button button2;
        private Label label2;
        private TextBox billValue;
    }
}
