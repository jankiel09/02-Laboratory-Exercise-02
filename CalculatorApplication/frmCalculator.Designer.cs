namespace CalculatorApplication
{
    partial class frmCalculator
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCalculator));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtBoxInput1 = new TextBox();
            txtBoxInput2 = new TextBox();
            btnEqual = new Button();
            cbOperator = new ComboBox();
            lblDisplayTotal = new Label();
            errorProvider1 = new ErrorProvider(components);
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(19, 31);
            label1.Name = "label1";
            label1.Size = new Size(180, 19);
            label1.TabIndex = 0;
            label1.Text = "Enter First Number:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 106);
            label2.Name = "label2";
            label2.Size = new Size(189, 19);
            label2.TabIndex = 1;
            label2.Text = "Enter Second Number:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(127, 157);
            label3.Name = "label3";
            label3.Size = new Size(72, 19);
            label3.TabIndex = 2;
            label3.Text = "Answer:";
            // 
            // txtBoxInput1
            // 
            txtBoxInput1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxInput1.Location = new Point(207, 29);
            txtBoxInput1.Name = "txtBoxInput1";
            txtBoxInput1.Size = new Size(150, 29);
            txtBoxInput1.TabIndex = 3;
            // 
            // txtBoxInput2
            // 
            txtBoxInput2.Location = new Point(207, 104);
            txtBoxInput2.Multiline = true;
            txtBoxInput2.Name = "txtBoxInput2";
            txtBoxInput2.Size = new Size(150, 29);
            txtBoxInput2.TabIndex = 4;
            // 
            // btnEqual
            // 
            btnEqual.BackColor = Color.White;
            btnEqual.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnEqual.ForeColor = Color.Black;
            btnEqual.Location = new Point(249, 207);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(108, 30);
            btnEqual.TabIndex = 6;
            btnEqual.Text = "Calculate";
            btnEqual.UseVisualStyleBackColor = false;
            btnEqual.Click += btnEqual_Click;
            // 
            // cbOperator
            // 
            cbOperator.FormattingEnabled = true;
            cbOperator.Location = new Point(207, 69);
            cbOperator.Name = "cbOperator";
            cbOperator.Size = new Size(79, 23);
            cbOperator.TabIndex = 7;
            cbOperator.SelectedIndexChanged += cbOperator_SelectedIndexChanged;
            // 
            // lblDisplayTotal
            // 
            lblDisplayTotal.BackColor = Color.White;
            lblDisplayTotal.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDisplayTotal.ForeColor = Color.Black;
            lblDisplayTotal.Location = new Point(205, 155);
            lblDisplayTotal.Name = "lblDisplayTotal";
            lblDisplayTotal.Size = new Size(79, 22);
            lblDisplayTotal.TabIndex = 8;
            lblDisplayTotal.Click += lblDisplayTotal_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(109, 70);
            label4.Name = "label4";
            label4.Size = new Size(90, 19);
            label4.TabIndex = 9;
            label4.Text = "Operator:";
            // 
            // frmCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(375, 255);
            Controls.Add(label4);
            Controls.Add(lblDisplayTotal);
            Controls.Add(cbOperator);
            Controls.Add(btnEqual);
            Controls.Add(txtBoxInput2);
            Controls.Add(txtBoxInput1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmCalculator";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBoxInput1;
        private TextBox txtBoxInput2;
        private TextBox textBox3;
        private Button btnEqual;
        private ComboBox cbOperator;
        private Label lblDisplayTotal;
        private ErrorProvider errorProvider1;
        private Label label4;
    }
}
