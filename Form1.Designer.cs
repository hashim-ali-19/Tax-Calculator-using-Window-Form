namespace taxcalculator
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
            label1 = new Label();
            label2 = new Label();
            txtNumber = new TextBox();
            txtResult = new TextBox();
            radioButton5 = new RadioButton();
            radioButton10 = new RadioButton();
            btnCalculate = new Button();
            btnReset = new Button();
            btnExit = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            label1.Location = new Point(129, 90);
            label1.Name = "label1";
            label1.Size = new Size(148, 25);
            label1.TabIndex = 0;
            label1.Text = "Enter Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            label2.Location = new Point(129, 148);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 1;
            label2.Text = "Tax Amount";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(314, 84);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(150, 31);
            txtNumber.TabIndex = 2;
            txtNumber.TextChanged += textBox1_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(314, 142);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(150, 31);
            txtResult.TabIndex = 3;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            radioButton5.Location = new Point(283, 246);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(71, 29);
            radioButton5.TabIndex = 4;
            radioButton5.TabStop = true;
            radioButton5.Text = "5%";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // radioButton10
            // 
            radioButton10.AutoSize = true;
            radioButton10.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            radioButton10.Location = new Point(442, 246);
            radioButton10.Name = "radioButton10";
            radioButton10.Size = new Size(82, 29);
            radioButton10.TabIndex = 5;
            radioButton10.TabStop = true;
            radioButton10.Text = "10%";
            radioButton10.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnCalculate.Location = new Point(186, 331);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnReset.Location = new Point(352, 331);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            btnExit.Location = new Point(498, 331);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(266, 9);
            label3.Name = "label3";
            label3.Size = new Size(236, 41);
            label3.TabIndex = 9;
            label3.Text = "Tax Caculator";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalculate);
            Controls.Add(radioButton10);
            Controls.Add(radioButton5);
            Controls.Add(txtResult);
            Controls.Add(txtNumber);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNumber;
        private TextBox txtResult;
        private RadioButton radioButton5;
        private RadioButton radioButton10;
        private Button btnCalculate;
        private Button btnReset;
        private Button btnExit;
        private Label label3;
    }
}
