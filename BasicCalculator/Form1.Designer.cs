namespace BasicCalculator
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
            this.label1 = new System.Windows.Forms.Label();
            this.Num1Text = new System.Windows.Forms.TextBox();
            this.Num2Text = new System.Windows.Forms.TextBox();
            this.OperationCB = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TotalText = new System.Windows.Forms.TextBox();
            this.CalculateButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Basic calculator";
            // 
            // Num1Text
            // 
            this.Num1Text.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Num1Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Num1Text.Location = new System.Drawing.Point(34, 54);
            this.Num1Text.Name = "Num1Text";
            this.Num1Text.Size = new System.Drawing.Size(196, 26);
            this.Num1Text.TabIndex = 1;
            // 
            // Num2Text
            // 
            this.Num2Text.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Num2Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Num2Text.Location = new System.Drawing.Point(34, 160);
            this.Num2Text.Name = "Num2Text";
            this.Num2Text.Size = new System.Drawing.Size(196, 26);
            this.Num2Text.TabIndex = 2;
            // 
            // OperationCB
            // 
            this.OperationCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OperationCB.FormattingEnabled = true;
            this.OperationCB.Location = new System.Drawing.Point(114, 107);
            this.OperationCB.Name = "OperationCB";
            this.OperationCB.Size = new System.Drawing.Size(50, 28);
            this.OperationCB.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 232);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "TOTAL:";
            // 
            // TotalText
            // 
            this.TotalText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TotalText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalText.Location = new System.Drawing.Point(34, 255);
            this.TotalText.Name = "TotalText";
            this.TotalText.Size = new System.Drawing.Size(196, 26);
            this.TotalText.TabIndex = 5;
            // 
            // CalculateButton
            // 
            this.CalculateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(90)))), ((int)(((byte)(64)))));
            this.CalculateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CalculateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CalculateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.CalculateButton.Location = new System.Drawing.Point(102, 306);
            this.CalculateButton.Name = "CalculateButton";
            this.CalculateButton.Size = new System.Drawing.Size(128, 46);
            this.CalculateButton.TabIndex = 6;
            this.CalculateButton.Text = "CALCULATE";
            this.CalculateButton.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(279, 392);
            this.Controls.Add(this.CalculateButton);
            this.Controls.Add(this.TotalText);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.OperationCB);
            this.Controls.Add(this.Num2Text);
            this.Controls.Add(this.Num1Text);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "FrmBasicCalculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Num1Text;
        private System.Windows.Forms.TextBox Num2Text;
        private System.Windows.Forms.ComboBox OperationCB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TotalText;
        private System.Windows.Forms.Button CalculateButton;
    }
}

