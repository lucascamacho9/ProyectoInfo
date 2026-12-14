namespace Formulari
{
    partial class Companyia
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.companyia1Box = new System.Windows.Forms.TextBox();
            this.correu1Box = new System.Windows.Forms.TextBox();
            this.telefon1Box = new System.Windows.Forms.TextBox();
            this.buttonCompanyia = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 136);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(261, 115);
            this.label1.TabIndex = 0;
            this.label1.Text = "CORREU ELECTRONIC";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(79, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(199, 38);
            this.label2.TabIndex = 1;
            this.label2.Text = "COMPANYIA";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(79, 235);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 38);
            this.label3.TabIndex = 2;
            this.label3.Text = "TELÈFON";
            // 
            // companyia1Box
            // 
            this.companyia1Box.Location = new System.Drawing.Point(295, 93);
            this.companyia1Box.Name = "companyia1Box";
            this.companyia1Box.Size = new System.Drawing.Size(286, 26);
            this.companyia1Box.TabIndex = 3;
            // 
            // correu1Box
            // 
            this.correu1Box.Location = new System.Drawing.Point(295, 162);
            this.correu1Box.Name = "correu1Box";
            this.correu1Box.Size = new System.Drawing.Size(286, 26);
            this.correu1Box.TabIndex = 4;
            // 
            // telefon1Box
            // 
            this.telefon1Box.Location = new System.Drawing.Point(295, 245);
            this.telefon1Box.Name = "telefon1Box";
            this.telefon1Box.Size = new System.Drawing.Size(286, 26);
            this.telefon1Box.TabIndex = 5;
            // 
            // buttonCompanyia
            // 
            this.buttonCompanyia.BackColor = System.Drawing.Color.Lime;
            this.buttonCompanyia.Location = new System.Drawing.Point(333, 310);
            this.buttonCompanyia.Name = "buttonCompanyia";
            this.buttonCompanyia.Size = new System.Drawing.Size(208, 71);
            this.buttonCompanyia.TabIndex = 6;
            this.buttonCompanyia.Text = "VEURE/AFEGIR COMPNAYIA";
            this.buttonCompanyia.UseVisualStyleBackColor = false;
            this.buttonCompanyia.Click += new System.EventHandler(this.buttonCompanyia_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button1.Location = new System.Drawing.Point(619, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(169, 56);
            this.button1.TabIndex = 7;
            this.button1.Text = "VEURE TOTES LES COMPNAYIES";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttonClose.Location = new System.Drawing.Point(659, 393);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(129, 45);
            this.buttonClose.TabIndex = 8;
            this.buttonClose.Text = "CLOSE";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button2.Location = new System.Drawing.Point(659, 297);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(129, 45);
            this.button2.TabIndex = 9;
            this.button2.Text = "ELIMINAR";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Companyia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonCompanyia);
            this.Controls.Add(this.telefon1Box);
            this.Controls.Add(this.correu1Box);
            this.Controls.Add(this.companyia1Box);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Companyia";
            this.Text = "Companyia";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox companyia1Box;
        private System.Windows.Forms.TextBox correu1Box;
        private System.Windows.Forms.TextBox telefon1Box;
        private System.Windows.Forms.Button buttonCompanyia;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button button2;
    }
}