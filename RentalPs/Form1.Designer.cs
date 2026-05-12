namespace RentalPs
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
            lblStok = new Label();
            txtNama = new TextBox();
            txtJumlah = new TextBox();
            btnSewa = new Button();
            btnBalik = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 42);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 1;
            label1.Text = "Nama :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 88);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 2;
            label2.Text = "Jumlah :";
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(732, 20);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(25, 15);
            lblStok.TabIndex = 3;
            lblStok.Text = "100";
            lblStok.Click += lblStok_Click;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(137, 39);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(100, 23);
            txtNama.TabIndex = 4;
            // 
            // txtJumlah
            // 
            txtJumlah.Location = new Point(137, 80);
            txtJumlah.Name = "txtJumlah";
            txtJumlah.Size = new Size(100, 23);
            txtJumlah.TabIndex = 5;
            // 
            // btnSewa
            // 
            btnSewa.Location = new Point(57, 132);
            btnSewa.Name = "btnSewa";
            btnSewa.Size = new Size(75, 23);
            btnSewa.TabIndex = 6;
            btnSewa.Text = "Sewa";
            btnSewa.UseVisualStyleBackColor = true;
            btnSewa.Click += btnSewa_Click;
            // 
            // btnBalik
            // 
            btnBalik.Location = new Point(176, 132);
            btnBalik.Name = "btnBalik";
            btnBalik.Size = new Size(75, 23);
            btnBalik.TabIndex = 7;
            btnBalik.Text = "Balik";
            btnBalik.UseVisualStyleBackColor = true;
            btnBalik.Click += btnBalik_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBalik);
            Controls.Add(btnSewa);
            Controls.Add(txtJumlah);
            Controls.Add(txtNama);
            Controls.Add(lblStok);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblStok;
        private TextBox txtNama;
        private TextBox txtJumlah;
        private Button btnSewa;
        private Button btnBalik;
    }
}
