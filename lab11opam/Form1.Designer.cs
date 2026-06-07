namespace lab11opam
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListBox listBoxStrings;
        private System.Windows.Forms.Label labelI;
        private System.Windows.Forms.TextBox textBoxI;
        private System.Windows.Forms.Label labelJ;
        private System.Windows.Forms.TextBox textBoxJ;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.Label labelResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxStrings = new System.Windows.Forms.ListBox();
            this.labelI = new System.Windows.Forms.Label();
            this.textBoxI = new System.Windows.Forms.TextBox();
            this.labelJ = new System.Windows.Forms.Label();
            this.textBoxJ = new System.Windows.Forms.TextBox();
            this.buttonRun = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
           
            this.listBoxStrings.FormattingEnabled = true;
            this.listBoxStrings.Items.AddRange(new object[] {
            "hello world",
            "my name is john",
            "i love pizza",
            "summer is warm",
            "cats and dogs",
            "book on table",
            "red green blue",
            "water is clear",
            "sun and moon",
            "big small house"});

            this.listBoxStrings.Location = new System.Drawing.Point(12, 12);
            this.listBoxStrings.Name = "listBoxStrings";
            this.listBoxStrings.Size = new System.Drawing.Size(260, 95);
            this.listBoxStrings.TabIndex = 0;

            this.labelI.AutoSize = true;
            this.labelI.Location = new System.Drawing.Point(12, 120);
            this.labelI.Name = "labelI";
            this.labelI.Size = new System.Drawing.Size(80, 15);
            this.labelI.TabIndex = 1;
            this.labelI.Text = "Позиція i:";

            this.textBoxI.Location = new System.Drawing.Point(100, 117);
            this.textBoxI.Name = "textBoxI";
            this.textBoxI.Size = new System.Drawing.Size(50, 23);
            this.textBoxI.TabIndex = 2;
           
            this.labelJ.AutoSize = true;
            this.labelJ.Location = new System.Drawing.Point(170, 120);
            this.labelJ.Name = "labelJ";
            this.labelJ.Size = new System.Drawing.Size(80, 15);
            this.labelJ.TabIndex = 3;
            this.labelJ.Text = "Позиція j:";

            this.textBoxJ.Location = new System.Drawing.Point(258, 117);
            this.textBoxJ.Name = "textBoxJ";
            this.textBoxJ.Size = new System.Drawing.Size(50, 23);
            this.textBoxJ.TabIndex = 4;

            this.buttonRun.Location = new System.Drawing.Point(12, 150);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(260, 35);
            this.buttonRun.TabIndex = 5;
            this.buttonRun.Text = "Пуск";
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);

            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(12, 195);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(260, 60);
            this.labelResult.TabIndex = 6;
            this.labelResult.Text = "Результат: ";
            this.labelResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelResult.BackColor = System.Drawing.Color.White;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 270);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonRun);
            this.Controls.Add(this.textBoxJ);
            this.Controls.Add(this.labelJ);
            this.Controls.Add(this.textBoxI);
            this.Controls.Add(this.labelI);
            this.Controls.Add(this.listBoxStrings);
            this.Name = "Form1";
            this.Text = "Варіант 13 — Поміняти i-ту та j-ту букви";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}