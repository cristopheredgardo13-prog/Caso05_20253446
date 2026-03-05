using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Caso05_20253446
{
    partial class FrmPrincipal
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
            btnCredito = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(273, 9);
            label1.Name = "label1";
            label1.Size = new Size(239, 27);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(98, 155);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(286, 51);
            btnCredito.TabIndex = 2;
            btnCredito.Text = "VENTA AL CREDITO";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // button2
            // 
            button2.Location = new Point(430, 155);
            button2.Name = "button2";
            button2.Size = new Size(286, 51);
            button2.TabIndex = 3;
            button2.Text = "VENTA AL CONTADO";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(btnCredito);
            Controls.Add(label1);
            Name = "FrmPrincipal";
            Text = "FORMULARIO PRINCIPAL";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button btnCredito;
        private Button button2;
    }
}
