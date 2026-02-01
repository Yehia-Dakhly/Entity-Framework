namespace WinFormsApp1
{
    partial class frmCommand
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
            btnExecute = new Button();
            txtProductName = new TextBox();
            label1 = new Label();
            cmbProductIDs = new ComboBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnExecute
            // 
            btnExecute.Location = new Point(694, 409);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(94, 29);
            btnExecute.TabIndex = 0;
            btnExecute.Text = "Execute";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(249, 209);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(267, 27);
            txtProductName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(105, 212);
            label1.Name = "label1";
            label1.Size = new Size(138, 20);
            label1.TabIndex = 2;
            label1.Text = "New Product Name";
            label1.Click += label1_Click;
            // 
            // cmbProductIDs
            // 
            cmbProductIDs.FormattingEnabled = true;
            cmbProductIDs.Location = new Point(249, 130);
            cmbProductIDs.Name = "cmbProductIDs";
            cmbProductIDs.Size = new Size(267, 28);
            cmbProductIDs.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(179, 133);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 4;
            label2.Text = "Items ID";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmCommand
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(cmbProductIDs);
            Controls.Add(label1);
            Controls.Add(txtProductName);
            Controls.Add(btnExecute);
            Name = "frmCommand";
            Text = "frmCommand";
            Load += frmCommand_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExecute;
        private TextBox txtProductName;
        private Label label1;
        private ComboBox cmbProductIDs;
        private Label label2;
    }
}