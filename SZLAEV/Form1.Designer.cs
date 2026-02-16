namespace SZLAEV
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
            this.indulas = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.erkezes = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.labelFelnott = new System.Windows.Forms.Label();
            this.labelGyerek = new System.Windows.Forms.Label();
            this.numGyerek = new System.Windows.Forms.NumericUpDown();
            this.numFelnott = new System.Windows.Forms.NumericUpDown();
            this.btnVasarol = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numGyerek)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFelnott)).BeginInit();
            this.SuspendLayout();

            this.indulas.FormattingEnabled = true;
            this.indulas.Location = new System.Drawing.Point(101, 72);
            this.indulas.Name = "indulas";
            this.indulas.Size = new System.Drawing.Size(120, 95);
            this.indulas.TabIndex = 0;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(136, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "indulás";

            this.erkezes.FormattingEnabled = true;
            this.erkezes.Location = new System.Drawing.Point(540, 72);
            this.erkezes.Name = "erkezes";
            this.erkezes.Size = new System.Drawing.Size(120, 95);
            this.erkezes.TabIndex = 2;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(579, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "érkezés";

            this.labelFelnott.AutoSize = true;
            this.labelFelnott.Location = new System.Drawing.Point(188, 220);
            this.labelFelnott.Name = "labelFelnott";
            this.labelFelnott.Size = new System.Drawing.Size(33, 13);
            this.labelFelnott.TabIndex = 4;
            this.labelFelnott.Text = "felnőt";

            this.labelGyerek.AutoSize = true;
            this.labelGyerek.Location = new System.Drawing.Point(418, 220);
            this.labelGyerek.Name = "labelGyerek";
            this.labelGyerek.Size = new System.Drawing.Size(39, 13);
            this.labelGyerek.TabIndex = 5;
            this.labelGyerek.Text = "gyerek";

            this.numGyerek.Location = new System.Drawing.Point(481, 218);
            this.numGyerek.Name = "numGyerek";
            this.numGyerek.Size = new System.Drawing.Size(120, 20);
            this.numGyerek.TabIndex = 6;

            this.numFelnott.Location = new System.Drawing.Point(227, 218);
            this.numFelnott.Name = "numFelnott";
            this.numFelnott.Size = new System.Drawing.Size(120, 20);
            this.numFelnott.TabIndex = 7;

            this.btnVasarol.Location = new System.Drawing.Point(364, 284);
            this.btnVasarol.Name = "btnVasarol";
            this.btnVasarol.Size = new System.Drawing.Size(75, 23);
            this.btnVasarol.TabIndex = 8;
            this.btnVasarol.Text = "vásárlás";
            this.btnVasarol.UseVisualStyleBackColor = true;
            this.btnVasarol.Click += new System.EventHandler(this.btnVasarol_Click);

            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.25F);
            this.label3.Location = new System.Drawing.Point(242, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 26);
            this.label3.TabIndex = 9;
            this.label3.Text = "178ft/km";

            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.25F);
            this.label4.Location = new System.Drawing.Point(487, 189);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 26);
            this.label4.TabIndex = 10;
            this.label4.Text = "142ft/km";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnVasarol);
            this.Controls.Add(this.numFelnott);
            this.Controls.Add(this.numGyerek);
            this.Controls.Add(this.labelGyerek);
            this.Controls.Add(this.labelFelnott);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.erkezes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.indulas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGyerek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFelnott)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox indulas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox erkezes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelFelnott;
        private System.Windows.Forms.Label labelGyerek;
        private System.Windows.Forms.NumericUpDown numGyerek;
        private System.Windows.Forms.NumericUpDown numFelnott;
        private System.Windows.Forms.Button btnVasarol;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

