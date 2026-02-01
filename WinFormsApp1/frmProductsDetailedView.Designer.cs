namespace WinFormsApp1
{
    partial class frmProductsDetailedView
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
            lblProductID = new Label();
            txtProductName = new TextBox();
            numUnitsInStock = new NumericUpDown();
            btnPrev = new Button();
            btnNext = new Button();
            ((System.ComponentModel.ISupportInitialize)numUnitsInStock).BeginInit();
            SuspendLayout();
            // 
            // lblProductID
            // 
            lblProductID.AutoSize = true;
            lblProductID.Location = new Point(64, 128);
            lblProductID.Name = "lblProductID";
            lblProductID.Size = new Size(50, 20);
            lblProductID.TabIndex = 0;
            lblProductID.Text = "label1";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(64, 160);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(125, 27);
            txtProductName.TabIndex = 1;
            // 
            // numUnitsInStock
            // 
            numUnitsInStock.Location = new Point(64, 206);
            numUnitsInStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numUnitsInStock.Name = "numUnitsInStock";
            numUnitsInStock.Size = new Size(150, 27);
            numUnitsInStock.TabIndex = 2;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(36, 253);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(94, 29);
            btnPrev.TabIndex = 3;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(136, 253);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 4;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // frmProductsDetailedView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNext);
            Controls.Add(btnPrev);
            Controls.Add(numUnitsInStock);
            Controls.Add(txtProductName);
            Controls.Add(lblProductID);
            Name = "frmProductsDetailedView";
            Text = "frmProductsDetailedView";
            Load += frmProductsDetailedView_Load;
            ((System.ComponentModel.ISupportInitialize)numUnitsInStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProductID;
        private TextBox txtProductName;
        private NumericUpDown numUnitsInStock;
        private Button btnPrev;
        private Button btnNext;
    }
}