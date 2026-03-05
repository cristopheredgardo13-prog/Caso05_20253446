using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Caso05_20253446
{
    partial class frmContado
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCliente = new TextBox();
            label4 = new Label();
            txtRuc = new TextBox();
            label5 = new Label();
            label7 = new Label();
            lblHora = new Label();
            label6 = new Label();
            label8 = new Label();
            cboProducto = new ComboBox();
            label9 = new Label();
            txtCantidad = new TextBox();
            lblFecha = new Label();
            button1 = new Button();
            lvDetalle = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            label10 = new Label();
            lblMonto = new Label();
            label12 = new Label();
            lstResumen = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 9);
            label1.Name = "label1";
            label1.Size = new Size(241, 16);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS AL CONTADO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 37);
            label2.Name = "label2";
            label2.Size = new Size(112, 15);
            label2.TabIndex = 1;
            label2.Text = "DATOS DEL CLIENTE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 62);
            label3.Name = "label3";
            label3.Size = new Size(149, 15);
            label3.TabIndex = 2;
            label3.Text = "CLIENTE O RAZON SOCIAL";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(27, 80);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(290, 23);
            txtCliente.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(395, 62);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 4;
            label4.Text = "RUC";
            // 
            // txtRuc
            // 
            txtRuc.Location = new Point(395, 80);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(93, 23);
            txtRuc.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(578, 62);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 6;
            label5.Text = "FECHA";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(684, 62);
            label7.Name = "label7";
            label7.Size = new Size(40, 15);
            label7.TabIndex = 8;
            label7.Text = "HORA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(684, 88);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(40, 15);
            lblHora.TabIndex = 9;
            lblHora.Text = "HORA";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 137);
            label6.Name = "label6";
            label6.Size = new Size(114, 15);
            label6.TabIndex = 10;
            label6.Text = "DATOS DE LA VENTA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 163);
            label8.Name = "label8";
            label8.Size = new Size(158, 15);
            label8.TabIndex = 11;
            label8.Text = "SELECCIONE UN PRODUCTO";
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(27, 194);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(241, 23);
            cboProducto.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(377, 163);
            label9.Name = "label9";
            label9.Size = new Size(132, 15);
            label9.TabIndex = 13;
            label9.Text = "CANTIDAD SOLICITADA";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(395, 194);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(93, 23);
            txtCantidad.TabIndex = 14;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(578, 88);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(40, 15);
            lblFecha.TabIndex = 15;
            lblFecha.Text = "HORA";
            // 
            // button1
            // 
            button1.Location = new Point(574, 190);
            button1.Name = "button1";
            button1.Size = new Size(179, 27);
            button1.TabIndex = 16;
            button1.Text = "ADQUIRIR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvDetalle.Location = new Point(27, 232);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(726, 79);
            lvDetalle.TabIndex = 17;
            lvDetalle.UseCompatibleStateImageBehavior = false;
            lvDetalle.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ITEM";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "DESCRIPCIÓN DEL PRODUCTO";
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "CANTIDAD";
            columnHeader3.Width = 90;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "PRECIO";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SUBTOTAL";
            columnHeader5.Width = 120;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(531, 324);
            label10.Name = "label10";
            label10.Size = new Size(87, 15);
            label10.TabIndex = 18;
            label10.Text = "NETO A PAGAR";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(531, 374);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(87, 15);
            lblMonto.TabIndex = 19;
            lblMonto.Text = "NETO A PAGAR";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(28, 324);
            label12.Name = "label12";
            label12.Size = new Size(60, 15);
            label12.TabIndex = 20;
            label12.Text = "RESUMEN";
            // 
            // lstResumen
            // 
            lstResumen.FormattingEnabled = true;
            lstResumen.Location = new Point(28, 352);
            lstResumen.Name = "lstResumen";
            lstResumen.Size = new Size(220, 124);
            lstResumen.TabIndex = 21;
            // 
            // frmContado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 486);
            Controls.Add(lstResumen);
            Controls.Add(label12);
            Controls.Add(lblMonto);
            Controls.Add(label10);
            Controls.Add(lvDetalle);
            Controls.Add(button1);
            Controls.Add(lblFecha);
            Controls.Add(txtCantidad);
            Controls.Add(label9);
            Controls.Add(cboProducto);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(lblHora);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(txtRuc);
            Controls.Add(label4);
            Controls.Add(txtCliente);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmContado";
            Text = "frmContado";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtCliente;
        private Label label4;
        private TextBox txtRuc;
        private Label label5;
        private Label label7;
        private Label lblHora;
        private Label label6;
        private Label label8;
        private ComboBox cboProducto;
        private Label label9;
        private TextBox txtCantidad;
        private Label lblFecha;
        private Button button1;
        private ListView lvDetalle;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Label label10;
        private Label lblMonto;
        private Label label12;
        private ListBox lstResumen;
    }
}