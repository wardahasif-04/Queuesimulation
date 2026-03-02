namespace Queuesimulation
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtLambda = new TextBox();
            txtMu = new TextBox();
            txtCa = new TextBox();
            txtCs = new TextBox();
            button1 = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            lblRho = new Label();
            lblWq = new Label();
            lblW = new Label();
            lblLq = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            comboModel = new ComboBox();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(238, 238, 238);
            label1.Location = new Point(24, 134);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 0;
            label1.Text = "Select model :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(238, 238, 238);
            label2.Location = new Point(27, 193);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 2;
            label2.Text = "Arrival rate";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(238, 238, 238);
            label3.Location = new Point(24, 260);
            label3.Name = "label3";
            label3.Size = new Size(80, 17);
            label3.TabIndex = 3;
            label3.Text = "Service rate";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(238, 238, 238);
            label4.Location = new Point(24, 335);
            label4.Name = "label4";
            label4.Size = new Size(90, 17);
            label4.TabIndex = 4;
            label4.Text = "Coefficent Ca";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(238, 238, 238);
            label5.Location = new Point(27, 407);
            label5.Name = "label5";
            label5.Size = new Size(93, 17);
            label5.TabIndex = 5;
            label5.Text = "Coefficient Cs";
            label5.Click += label5_Click;
            // 
            // txtLambda
            // 
            txtLambda.BorderStyle = BorderStyle.FixedSingle;
            txtLambda.Location = new Point(27, 225);
            txtLambda.Name = "txtLambda";
            txtLambda.Size = new Size(100, 23);
            txtLambda.TabIndex = 6;
            txtLambda.Text = "txtLambda";
            txtLambda.TextChanged += textBox1_TextChanged;
            // 
            // txtMu
            // 
            txtMu.BorderStyle = BorderStyle.FixedSingle;
            txtMu.Location = new Point(26, 296);
            txtMu.Name = "txtMu";
            txtMu.Size = new Size(100, 23);
            txtMu.TabIndex = 7;
            txtMu.Text = "txtMu";
            txtMu.TextChanged += textBox2_TextChanged;
            // 
            // txtCa
            // 
            txtCa.BorderStyle = BorderStyle.FixedSingle;
            txtCa.Location = new Point(26, 368);
            txtCa.Name = "txtCa";
            txtCa.Size = new Size(100, 23);
            txtCa.TabIndex = 8;
            txtCa.Text = "txtCa";
            txtCa.TextChanged += textBox3_TextChanged;
            // 
            // txtCs
            // 
            txtCs.BorderStyle = BorderStyle.FixedSingle;
            txtCs.Location = new Point(26, 447);
            txtCs.Name = "txtCs";
            txtCs.Size = new Size(100, 23);
            txtCs.TabIndex = 9;
            txtCs.Text = "txtCs";
            txtCs.TextChanged += textBox4_TextChanged;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.Black;
            button1.Location = new Point(24, 493);
            button1.Name = "button1";
            button1.Size = new Size(154, 23);
            button1.TabIndex = 10;
            button1.Text = "RunSimulation";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(238, 238, 238);
            label6.Location = new Point(27, 60);
            label6.Name = "label6";
            label6.Size = new Size(69, 17);
            label6.TabIndex = 11;
            label6.Text = "Utiliztion:";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(238, 238, 238);
            label7.Location = new Point(27, 96);
            label7.Name = "label7";
            label7.Size = new Size(33, 17);
            label7.TabIndex = 12;
            label7.Text = "Wq:";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(238, 238, 238);
            label8.Location = new Point(27, 135);
            label8.Name = "label8";
            label8.Size = new Size(25, 17);
            label8.TabIndex = 13;
            label8.Text = "W:";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(238, 238, 238);
            label9.Location = new Point(27, 165);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(27, 17);
            label9.TabIndex = 14;
            label9.Text = ":Lq";
            label9.Click += label9_Click;
            // 
            // lblRho
            // 
            lblRho.AutoSize = true;
            lblRho.Location = new Point(136, 60);
            lblRho.Name = "lblRho";
            lblRho.Size = new Size(40, 15);
            lblRho.TabIndex = 15;
            lblRho.Text = "0.0000";
            lblRho.Click += lblRho_Click;
            // 
            // lblWq
            // 
            lblWq.AutoSize = true;
            lblWq.Location = new Point(136, 96);
            lblWq.Name = "lblWq";
            lblWq.Size = new Size(40, 15);
            lblWq.TabIndex = 16;
            lblWq.Text = "0.0000";
            lblWq.Click += lblwq_Click;
            // 
            // lblW
            // 
            lblW.AutoSize = true;
            lblW.Location = new Point(136, 135);
            lblW.Name = "lblW";
            lblW.Size = new Size(40, 15);
            lblW.TabIndex = 17;
            lblW.Text = "0.0000";
            lblW.Click += label12_Click;
            // 
            // lblLq
            // 
            lblLq.AutoSize = true;
            lblLq.Location = new Point(136, 165);
            lblLq.Name = "lblLq";
            lblLq.Size = new Size(40, 15);
            lblLq.TabIndex = 18;
            lblLq.Text = "0.0000";
            lblLq.Click += label13_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(238, 238, 238);
            label10.Location = new Point(24, 100);
            label10.Name = "label10";
            label10.Size = new Size(228, 21);
            label10.TabIndex = 19;
            label10.Text = "Model configuration metrics";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(238, 238, 238);
            label11.Location = new Point(22, 21);
            label11.Name = "label11";
            label11.Size = new Size(108, 21);
            label11.TabIndex = 20;
            label11.Text = "Performance";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.FlatStyle = FlatStyle.Flat;
            label12.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(287, 20);
            label12.Name = "label12";
            label12.Size = new Size(333, 32);
            label12.TabIndex = 21;
            label12.Text = "Generalize Queue Simulator";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // comboModel
            // 
            comboModel.FormattingEnabled = true;
            comboModel.Items.AddRange(new object[] { "M/M/1", "M/G/1", "G/G/1" });
            comboModel.Location = new Point(24, 157);
            comboModel.Name = "comboModel";
            comboModel.Size = new Size(121, 23);
            comboModel.TabIndex = 22;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(lblLq);
            groupBox1.Controls.Add(lblRho);
            groupBox1.Controls.Add(lblW);
            groupBox1.Controls.Add(lblWq);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(372, 111);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(248, 259);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "performance";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            ClientSize = new Size(906, 543);
            Controls.Add(groupBox1);
            Controls.Add(comboModel);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(button1);
            Controls.Add(txtCs);
            Controls.Add(txtCa);
            Controls.Add(txtMu);
            Controls.Add(txtLambda);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtLambda;
        private TextBox txtMu;
        private TextBox txtCa;
        private TextBox txtCs;
        private Button button1;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lblRho;
        private Label lblWq;
        private Label lblW;
        private Label lblLq;
        private Label label10;
        private Label label11;
        private Label label12;
        private ComboBox comboModel;
        private GroupBox groupBox1;
    }
}
