namespace TempratureWinForm
{
    partial class ctrlTemprature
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtTemprature = new TextBox();
            label1 = new Label();
            btnAdd = new Button();
            btnSub = new Button();
            btnOk = new Button();
            btnClearHistory = new Button();
            gbControlPanel = new GroupBox();
            lbHistory = new ListBox();
            gbControlPanel.SuspendLayout();
            SuspendLayout();
            // 
            // txtTemprature
            // 
            txtTemprature.Location = new Point(126, 26);
            txtTemprature.Name = "txtTemprature";
            txtTemprature.Size = new Size(318, 27);
            txtTemprature.TabIndex = 0;
            txtTemprature.KeyPress += txtTemprature_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 33);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "Temprature";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(134, 81);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(49, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSub
            // 
            btnSub.Location = new Point(189, 81);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(49, 29);
            btnSub.TabIndex = 3;
            btnSub.Text = "_";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(244, 81);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(49, 29);
            btnOk.TabIndex = 4;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnClearHistory
            // 
            btnClearHistory.Location = new Point(299, 81);
            btnClearHistory.Name = "btnClearHistory";
            btnClearHistory.Size = new Size(145, 29);
            btnClearHistory.TabIndex = 5;
            btnClearHistory.Text = "Clear History";
            btnClearHistory.UseVisualStyleBackColor = true;
            btnClearHistory.Click += btnClearHistory_Click;
            // 
            // gbControlPanel
            // 
            gbControlPanel.Controls.Add(txtTemprature);
            gbControlPanel.Controls.Add(btnClearHistory);
            gbControlPanel.Controls.Add(label1);
            gbControlPanel.Controls.Add(btnOk);
            gbControlPanel.Controls.Add(btnAdd);
            gbControlPanel.Controls.Add(btnSub);
            gbControlPanel.Location = new Point(3, 17);
            gbControlPanel.Name = "gbControlPanel";
            gbControlPanel.Size = new Size(482, 121);
            gbControlPanel.TabIndex = 6;
            gbControlPanel.TabStop = false;
            gbControlPanel.Text = "ControlPanel";
            // 
            // lbHistory
            // 
            lbHistory.FormattingEnabled = true;
            lbHistory.Location = new Point(9, 144);
            lbHistory.Name = "lbHistory";
            lbHistory.Size = new Size(476, 304);
            lbHistory.TabIndex = 7;
            // 
            // ctrlTemprature
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbHistory);
            Controls.Add(gbControlPanel);
            Name = "ctrlTemprature";
            Size = new Size(508, 458);
            gbControlPanel.ResumeLayout(false);
            gbControlPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtTemprature;
        private Label label1;
        private Button btnAdd;
        private Button btnSub;
        private Button btnOk;
        private Button btnClearHistory;
        private GroupBox gbControlPanel;
        private ListBox lbHistory;
    }
}
