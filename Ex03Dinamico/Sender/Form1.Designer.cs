namespace Sender
{
    partial class Form1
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
            this.btn_Faturar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Faturar
            // 
            this.btn_Faturar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Faturar.Location = new System.Drawing.Point(1497, 822);
            this.btn_Faturar.Name = "btn_Faturar";
            this.btn_Faturar.Size = new System.Drawing.Size(121, 42);
            this.btn_Faturar.TabIndex = 0;
            this.btn_Faturar.Text = "Faturamento";
            this.btn_Faturar.UseVisualStyleBackColor = true;
            this.btn_Faturar.Click += new System.EventHandler(this.btn_Faturar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1640, 876);
            this.Controls.Add(this.btn_Faturar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_Faturar;
    }
}

