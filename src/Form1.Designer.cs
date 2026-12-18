namespace AutoClicker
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
            btnStart = new Button();
            btnStop = new Button();
            txbSegundos = new TextBox();
            label1 = new Label();
            label2 = new Label();
            rbMouse = new RadioButton();
            rbKey = new RadioButton();
            cmbKeyList = new ComboBox();
            rbFrase = new RadioButton();
            txbFrase = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txbIntervaloLetra = new TextBox();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.Location = new Point(53, 282);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(120, 44);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            btnStop.Location = new Point(284, 282);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(120, 44);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // txbSegundos
            // 
            txbSegundos.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            txbSegundos.Location = new Point(204, 45);
            txbSegundos.Name = "txbSegundos";
            txbSegundos.Size = new Size(200, 33);
            txbSegundos.TabIndex = 2;
            txbSegundos.Text = "1000";
            txbSegundos.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(49, 48);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 3;
            label1.Text = "Tempo de click:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(304, 81);
            label2.Name = "label2";
            label2.Size = new Size(100, 15);
            label2.TabIndex = 4;
            label2.Text = "1000 = 1 segundo";
            // 
            // rbMouse
            // 
            rbMouse.AutoSize = true;
            rbMouse.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            rbMouse.Location = new Point(53, 110);
            rbMouse.Name = "rbMouse";
            rbMouse.Size = new Size(79, 25);
            rbMouse.TabIndex = 5;
            rbMouse.TabStop = true;
            rbMouse.Text = "Mouse";
            rbMouse.UseVisualStyleBackColor = true;
            // 
            // rbKey
            // 
            rbKey.AutoSize = true;
            rbKey.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            rbKey.Location = new Point(204, 110);
            rbKey.Name = "rbKey";
            rbKey.Size = new Size(71, 25);
            rbKey.TabIndex = 6;
            rbKey.TabStop = true;
            rbKey.Text = "Tecla:";
            rbKey.UseVisualStyleBackColor = true;
            // 
            // cmbKeyList
            // 
            cmbKeyList.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            cmbKeyList.FormattingEnabled = true;
            cmbKeyList.Location = new Point(283, 109);
            cmbKeyList.Name = "cmbKeyList";
            cmbKeyList.Size = new Size(121, 29);
            cmbKeyList.TabIndex = 7;
            // 
            // rbFrase
            // 
            rbFrase.AutoSize = true;
            rbFrase.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            rbFrase.Location = new Point(53, 158);
            rbFrase.Name = "rbFrase";
            rbFrase.Size = new Size(71, 25);
            rbFrase.TabIndex = 8;
            rbFrase.TabStop = true;
            rbFrase.Text = "Frase:";
            rbFrase.UseVisualStyleBackColor = true;
            // 
            // txbFrase
            // 
            txbFrase.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txbFrase.Location = new Point(130, 157);
            txbFrase.Name = "txbFrase";
            txbFrase.Size = new Size(274, 29);
            txbFrase.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(304, 220);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 12;
            label3.Text = "1000 = 1 segundo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(49, 195);
            label4.Name = "label4";
            label4.Size = new Size(213, 17);
            label4.TabIndex = 11;
            label4.Text = "Tempo de cada letra para a frase:";
            // 
            // txbIntervaloLetra
            // 
            txbIntervaloLetra.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txbIntervaloLetra.Location = new Point(268, 192);
            txbIntervaloLetra.Name = "txbIntervaloLetra";
            txbIntervaloLetra.Size = new Size(136, 25);
            txbIntervaloLetra.TabIndex = 10;
            txbIntervaloLetra.Text = "1000";
            txbIntervaloLetra.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 354);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(txbIntervaloLetra);
            Controls.Add(txbFrase);
            Controls.Add(rbFrase);
            Controls.Add(cmbKeyList);
            Controls.Add(rbKey);
            Controls.Add(rbMouse);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txbSegundos);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "AutoClicker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnStop;
        private TextBox txbSegundos;
        private Label label1;
        private Label label2;
        private RadioButton rbMouse;
        private RadioButton rbKey;
        private ComboBox cmbKeyList;
        private RadioButton rbFrase;
        private TextBox txbFrase;
        private Label label3;
        private Label label4;
        private TextBox txbIntervaloLetra;
    }
}
