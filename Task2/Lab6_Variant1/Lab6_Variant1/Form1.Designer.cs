namespace Lab6_Variant1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            this.btnGenerate.Location = new System.Drawing.Point(20, 20);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(250, 40);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "1. Згенерувати масив (1.6 ГБ)";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.btnFindMax.Enabled = false;
            this.btnFindMax.Location = new System.Drawing.Point(300, 20);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(250, 40);
            this.btnFindMax.TabIndex = 1;
            this.btnFindMax.Text = "2. Знайти максимум (S vs P)";
            this.btnFindMax.UseVisualStyleBackColor = true;
            this.btnFindMax.Click += new System.EventHandler(this.btnFindMax_Click);

            this.lblStatus.Location = new System.Drawing.Point(20, 75);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(530, 20);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Статус: Очікування...";
  
            this.progressBar.Location = new System.Drawing.Point(20, 100);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(530, 23);
            this.progressBar.TabIndex = 3;

            this.txtResults.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtResults.Location = new System.Drawing.Point(20, 140);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(530, 300);
            this.txtResults.TabIndex = 4;

            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnFindMax);
            this.Controls.Add(this.btnGenerate);
            this.Name = "Form1";
            this.Text = "Лабораторна №6: Паралельні обчислення";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnFindMax;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox txtResults;
    }
}