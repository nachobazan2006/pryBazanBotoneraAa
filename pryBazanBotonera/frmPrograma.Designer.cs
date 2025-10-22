namespace pryBazanBotonera
{
    partial class frmPrograma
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
            lblNombre = new Label();
            btnIzquierda = new Button();
            btnDerecha = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(284, 92);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(83, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // btnIzquierda
            // 
            btnIzquierda.Location = new Point(94, 268);
            btnIzquierda.Name = "btnIzquierda";
            btnIzquierda.Size = new Size(98, 38);
            btnIzquierda.TabIndex = 1;
            btnIzquierda.Text = "<--";
            btnIzquierda.UseVisualStyleBackColor = true;
            btnIzquierda.Click += btnIzquierda_Click;
            // 
            // btnDerecha
            // 
            btnDerecha.Location = new Point(438, 271);
            btnDerecha.Name = "btnDerecha";
            btnDerecha.Size = new Size(88, 33);
            btnDerecha.TabIndex = 2;
            btnDerecha.Text = "-->";
            btnDerecha.UseVisualStyleBackColor = true;
            btnDerecha.Click += btnDerecha_Click;
            // 
            // frmPrograma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(667, 450);
            Controls.Add(btnDerecha);
            Controls.Add(btnIzquierda);
            Controls.Add(lblNombre);
            Name = "frmPrograma";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Button btnIzquierda;
        private Button btnDerecha;
    }
}