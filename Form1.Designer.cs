namespace Conversor_de_numeros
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
            btnConverter = new Button();
            label1 = new Label();
            txtNumero = new TextBox();
            label2 = new Label();
            lblHexadecimal = new Label();
            lblBinario = new Label();
            label4 = new Label();
            lblOctal = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnConverter
            // 
            btnConverter.Location = new Point(106, 90);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(150, 46);
            btnConverter.TabIndex = 0;
            btnConverter.Text = "Converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(106, 46);
            label1.Name = "label1";
            label1.Size = new Size(211, 32);
            label1.TabIndex = 1;
            label1.Text = "Digite um numero";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(323, 46);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(200, 39);
            txtNumero.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(106, 156);
            label2.Name = "label2";
            label2.Size = new Size(173, 32);
            label2.TabIndex = 3;
            label2.Text = "Hexadecimal =";
            // 
            // lblHexadecimal
            // 
            lblHexadecimal.AutoSize = true;
            lblHexadecimal.Location = new Point(285, 156);
            lblHexadecimal.Name = "lblHexadecimal";
            lblHexadecimal.Size = new Size(118, 32);
            lblHexadecimal.TabIndex = 4;
            lblHexadecimal.Text = "Resultado";
            // 
            // lblBinario
            // 
            lblBinario.AutoSize = true;
            lblBinario.Location = new Point(224, 224);
            lblBinario.Name = "lblBinario";
            lblBinario.Size = new Size(118, 32);
            lblBinario.TabIndex = 6;
            lblBinario.Text = "Resultado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(107, 224);
            label4.Name = "label4";
            label4.Size = new Size(111, 32);
            label4.TabIndex = 5;
            label4.Text = "Binario =";
            // 
            // lblOctal
            // 
            lblOctal.AutoSize = true;
            lblOctal.Location = new Point(205, 287);
            lblOctal.Name = "lblOctal";
            lblOctal.Size = new Size(118, 32);
            lblOctal.TabIndex = 8;
            lblOctal.Text = "Resultado";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(107, 287);
            label5.Name = "label5";
            label5.Size = new Size(92, 32);
            label5.TabIndex = 7;
            label5.Text = "Octal =";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOctal);
            Controls.Add(label5);
            Controls.Add(lblBinario);
            Controls.Add(label4);
            Controls.Add(lblHexadecimal);
            Controls.Add(label2);
            Controls.Add(txtNumero);
            Controls.Add(label1);
            Controls.Add(btnConverter);
            Name = "Form1";
            Text = "Conversor de numeros";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConverter;
        private Label label1;
        private TextBox txtNumero;
        private Label label2;
        private Label lblHexadecimal;
        private Label lblBinario;
        private Label label4;
        private Label lblOctal;
        private Label label5;
    }
}
