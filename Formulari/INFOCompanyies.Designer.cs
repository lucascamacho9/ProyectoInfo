namespace Formulari
{
    partial class INFOCompanyies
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
            this.CompanyiesGridView = new System.Windows.Forms.DataGridView();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CompanyiesGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // CompanyiesGridView
            // 
            this.CompanyiesGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CompanyiesGridView.Location = new System.Drawing.Point(12, 12);
            this.CompanyiesGridView.Name = "CompanyiesGridView";
            this.CompanyiesGridView.RowHeadersWidth = 62;
            this.CompanyiesGridView.RowTemplate.Height = 28;
            this.CompanyiesGridView.Size = new System.Drawing.Size(598, 410);
            this.CompanyiesGridView.TabIndex = 0;
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttonClose.Location = new System.Drawing.Point(657, 382);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(105, 40);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "CLOSE";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // INFOCompanyies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.CompanyiesGridView);
            this.Name = "INFOCompanyies";
            this.Text = "INFOCompanyies";
            this.Load += new System.EventHandler(this.INFOCompanyies_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CompanyiesGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView CompanyiesGridView;
        private System.Windows.Forms.Button buttonClose;
    }
}