using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Caso05_20253446
{
    partial class frmCredito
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
            txtCliente = new TextBox();
            label3 = new Label();
            txtRuc = new TextBox();
            label4 = new Label();
            lblFecha = new Label();
            label6 = new Label();
            lblHora = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            cboProducto = new ComboBox();
            txtCantidad = new TextBox();
            btnAdquirir = new Button();
            lvDetalle = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            label9 = new Label();
            cboLetras = new ComboBox();
            btnMostrar = new Button();
            lvResumen = new ListView();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            label10 = new Label();
            lblMonto = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 0;
            label1.Text = "DATOS DEL CLIENTE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 36);
            label2.Name = "label2";
            label2.Size = new Size(149, 15);
            label2.TabIndex = 1;
            label2.Text = "CLIENTE O RAZÓN SOCIAL";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(32, 54);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(271, 23);
            txtCliente.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(350, 36);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 3;
            label3.Text = "RUC";
            // 
            // txtRuc
            // 
            txtRuc.Location = new Point(350, 54);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(98, 23);
            txtRuc.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(566, 36);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 5;
            label4.Text = "FECHA";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(566, 62);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(44, 15);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "FECHA";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(695, 36);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 7;
            label6.Text = "HORA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(695, 62);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(40, 15);
            lblHora.TabIndex = 8;
            lblHora.Text = "HORA";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 112);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 9;
            label5.Text = "DATOS DE LA VENTA";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(32, 147);
            label7.Name = "label7";
            label7.Size = new Size(158, 15);
            label7.TabIndex = 10;
            label7.Text = "SELECCIONE UN PRODUCTO";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(332, 147);
            label8.Name = "label8";
            label8.Size = new Size(132, 15);
            label8.TabIndex = 11;
            label8.Text = "CANTIDAD SOLICITADA";
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(32, 165);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(220, 23);
            cboProducto.TabIndex = 12;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(337, 165);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(111, 23);
            txtCantidad.TabIndex = 13;
            // 
            // btnAdquirir
            // 
            btnAdquirir.Location = new Point(581, 160);
            btnAdquirir.Name = "btnAdquirir";
            btnAdquirir.Size = new Size(154, 28);
            btnAdquirir.TabIndex = 14;
            btnAdquirir.Text = "ADQUIRIR";
            btnAdquirir.UseVisualStyleBackColor = true;
            btnAdquirir.Click += btnAdquirir_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvDetalle.Location = new Point(32, 194);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(703, 94);
            lvDetalle.TabIndex = 15;
            lvDetalle.UseCompatibleStateImageBehavior = false;
            lvDetalle.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ITEM";
            columnHeader1.Width = 90;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "DESCRIPCIÓN DEL PRODUCTO";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 190;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "CANTIDAD";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 90;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "PRECIO";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 90;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SUBTOTAL";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 100;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(32, 307);
            label9.Name = "label9";
            label9.Size = new Size(136, 15);
            label9.TabIndex = 16;
            label9.Text = "OPCIONES DEL CREDITO";
            // 
            // cboLetras
            // 
            cboLetras.FormattingEnabled = true;
            cboLetras.Location = new Point(32, 325);
            cboLetras.Name = "cboLetras";
            cboLetras.Size = new Size(182, 23);
            cboLetras.TabIndex = 17;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(32, 368);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(176, 31);
            btnMostrar.TabIndex = 18;
            btnMostrar.Text = "MOSTRAR RESUMEN";
            btnMostrar.UseVisualStyleBackColor = true;
            // 
            // lvResumen
            // 
            lvResumen.Columns.AddRange(new ColumnHeader[] { columnHeader6, columnHeader7 });
            lvResumen.Location = new Point(281, 307);
            lvResumen.Name = "lvResumen";
            lvResumen.Size = new Size(258, 92);
            lvResumen.TabIndex = 19;
            lvResumen.UseCompatibleStateImageBehavior = false;
            lvResumen.View = View.Details;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "N° Letra";
            columnHeader6.Width = 140;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Monto";
            columnHeader7.TextAlign = HorizontalAlignment.Center;
            columnHeader7.Width = 140;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(608, 307);
            label10.Name = "label10";
            label10.Size = new Size(101, 15);
            label10.TabIndex = 20;
            label10.Text = "MONTO A PAGAR";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(608, 347);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(87, 15);
            lblMonto.TabIndex = 21;
            lblMonto.Text = "NETO A PAGAR";
            // 
            // frmCredito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMonto);
            Controls.Add(label10);
            Controls.Add(lvResumen);
            Controls.Add(btnMostrar);
            Controls.Add(cboLetras);
            Controls.Add(label9);
            Controls.Add(lvDetalle);
            Controls.Add(btnAdquirir);
            Controls.Add(txtCantidad);
            Controls.Add(cboProducto);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(lblHora);
            Controls.Add(label6);
            Controls.Add(lblFecha);
            Controls.Add(label4);
            Controls.Add(txtRuc);
            Controls.Add(label3);
            Controls.Add(txtCliente);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmCredito";
            Text = "frmCredito";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCliente;
        private Label label3;
        private TextBox txtRuc;
        private Label label4;
        private Label lblFecha;
        private Label label6;
        private Label lblHora;
        private Label label5;
        private Label label7;
        private Label label8;
        private ComboBox cboProducto;
        private TextBox txtCantidad;
        private Button btnAdquirir;
        private ListView lvDetalle;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Label label9;
        private ComboBox cboLetras;
        private Button btnMostrar;
        private ListView lvResumen;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Label label10;
        private Label lblMonto;
    }
}