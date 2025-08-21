using System.Windows.Forms;
using System.Drawing;

namespace _20Numeros
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            txtNumero = new TextBox();
            btnAdd = new Button();
            label = new Label();
            SuspendLayout();
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 30F);
            txtNumero.Location = new Point(420, 180);
            txtNumero.Margin = new Padding(4, 3, 4, 3);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(116, 61);
            txtNumero.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(544, 190);
            btnAdd.Margin = new Padding(4, 3, 4, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(153, 41);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Enviar";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 30F);
            label.Location = new Point(326, 54);
            label.Name = "label";
            label.Size = new Size(429, 54);
            label.TabIndex = 2;
            label.Text = "Entre com 20 Números";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 397);
            Controls.Add(label);
            Controls.Add(txtNumero);
            Controls.Add(btnAdd);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Entre com 20 Números";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Button btnAdd;
        private Label label;
    }
}
