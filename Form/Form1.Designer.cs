namespace TempratureWinForm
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
            ctrlTemprature1 = new ctrlTemprature();
            lblTemprature = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // ctrlTemprature1
            // 
            ctrlTemprature1.Location = new Point(1, 98);
            ctrlTemprature1.Name = "ctrlTemprature1";
            ctrlTemprature1.Size = new Size(499, 461);
            ctrlTemprature1.TabIndex = 0;
            ctrlTemprature1.TemperatureSelected += ctrlTemprature1_TemperatureSelected;
            // 
            // lblTemprature
            // 
            lblTemprature.AutoSize = true;
            lblTemprature.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTemprature.ForeColor = Color.Red;
            lblTemprature.Location = new Point(210, 54);
            lblTemprature.Name = "lblTemprature";
            lblTemprature.Size = new Size(61, 41);
            lblTemprature.TabIndex = 1;
            lblTemprature.Text = "0 C";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(12, 54);
            label2.Name = "label2";
            label2.Size = new Size(192, 41);
            label2.TabIndex = 2;
            label2.Text = " Temprature :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(502, 564);
            Controls.Add(label2);
            Controls.Add(lblTemprature);
            Controls.Add(ctrlTemprature1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ctrlTemprature ctrlTemprature1;
        private Label lblTemprature;
        private Label label2;
    }
}
