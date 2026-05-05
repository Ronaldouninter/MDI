namespace MDI
{
    partial class FrmConvertidor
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
            this.ComboBOpciones = new System.Windows.Forms.ComboBox();
            this.TextValor = new System.Windows.Forms.TextBox();
            this.BtnConvertir = new System.Windows.Forms.Button();
            this.LblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ComboBOpciones
            // 
            this.ComboBOpciones.FormattingEnabled = true;
            this.ComboBOpciones.Location = new System.Drawing.Point(12, 38);
            this.ComboBOpciones.Name = "ComboBOpciones";
            this.ComboBOpciones.Size = new System.Drawing.Size(218, 24);
            this.ComboBOpciones.TabIndex = 0;
            // 
            // TextValor
            // 
            this.TextValor.Location = new System.Drawing.Point(267, 39);
            this.TextValor.Name = "TextValor";
            this.TextValor.Size = new System.Drawing.Size(156, 22);
            this.TextValor.TabIndex = 1;
            // 
            // BtnConvertir
            // 
            this.BtnConvertir.Location = new System.Drawing.Point(472, 39);
            this.BtnConvertir.Name = "BtnConvertir";
            this.BtnConvertir.Size = new System.Drawing.Size(118, 23);
            this.BtnConvertir.TabIndex = 2;
            this.BtnConvertir.Text = "Convertir";
            this.BtnConvertir.UseVisualStyleBackColor = true;
            this.BtnConvertir.Click += new System.EventHandler(this.BtnConvertir_Click);
            // 
            // LblResultado
            // 
            this.LblResultado.AutoSize = true;
            this.LblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblResultado.Location = new System.Drawing.Point(618, 38);
            this.LblResultado.Name = "LblResultado";
            this.LblResultado.Size = new System.Drawing.Size(122, 29);
            this.LblResultado.TabIndex = 3;
            this.LblResultado.Text = "Resultado";
            // 
            // FrmConvertidor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 188);
            this.Controls.Add(this.LblResultado);
            this.Controls.Add(this.BtnConvertir);
            this.Controls.Add(this.TextValor);
            this.Controls.Add(this.ComboBOpciones);
            this.Name = "FrmConvertidor";
            this.Text = "FrmConvertidor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ComboBOpciones;
        private System.Windows.Forms.TextBox TextValor;
        private System.Windows.Forms.Button BtnConvertir;
        private System.Windows.Forms.Label LblResultado;
    }
}