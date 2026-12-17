namespace WinFormsApp1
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
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(39, 79);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(112, 28);
            radioButton1.TabIndex = 0;
            radioButton1.Text = "中杯 40元";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            radioButton1.Click += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(39, 113);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(112, 28);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "大杯 50元";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            radioButton2.Click += radioButton2_CheckedChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(199, 79);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(127, 28);
            checkBox1.TabIndex = 2;
            checkBox1.Text = "珍珠 +10元";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(199, 113);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(127, 28);
            checkBox2.TabIndex = 3;
            checkBox2.Text = "椰果 +10元";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(199, 147);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(127, 28);
            checkBox3.TabIndex = 4;
            checkBox3.Text = "布丁 +15元";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(402, 130);
            button1.Name = "button1";
            button1.Size = new Size(85, 32);
            button1.TabIndex = 5;
            button1.Text = "計算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(402, 83);
            label1.Name = "label1";
            label1.Size = new Size(102, 24);
            label1.TabIndex = 6;
            label1.Text = "總價：0 元";
            // 
            // button2
            // 
            button2.Location = new Point(402, 180);
            button2.Name = "button2";
            button2.Size = new Size(85, 31);
            button2.TabIndex = 7;
            button2.Text = "下一杯";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(402, 228);
            button3.Name = "button3";
            button3.Size = new Size(152, 28);
            button3.TabIndex = 8;
            button3.Text = "計算多杯總價";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(402, 277);
            button4.Name = "button4";
            button4.Size = new Size(111, 33);
            button4.TabIndex = 9;
            button4.Text = "全部重製";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(39, 186);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(357, 124);
            listBox1.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 332);
            Controls.Add(listBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "飲料計價";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private Button button1;
        private Label label1;
        private Button button2;
        private Button button3;
        private Button button4;
        private ListBox listBox1;
    }
}
