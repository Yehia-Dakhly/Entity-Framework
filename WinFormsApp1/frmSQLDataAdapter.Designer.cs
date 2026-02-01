namespace WinFormsApp1
{
    partial class grdViewProducts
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
            lstProducts = new ListBox();
            btnExecute = new Button();
            gridViewProducts = new DataGridView();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)gridViewProducts).BeginInit();
            SuspendLayout();
            // 
            // lstProducts
            // 
            lstProducts.FormattingEnabled = true;
            lstProducts.Location = new Point(765, 12);
            lstProducts.Name = "lstProducts";
            lstProducts.Size = new Size(471, 384);
            lstProducts.TabIndex = 0;
            lstProducts.SelectedIndexChanged += lstProducts_SelectedIndexChanged;
            // 
            // btnExecute
            // 
            btnExecute.Location = new Point(1117, 409);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(94, 29);
            btnExecute.TabIndex = 1;
            btnExecute.Text = "Execute";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // gridViewProducts
            // 
            gridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridViewProducts.Location = new Point(12, 12);
            gridViewProducts.Name = "gridViewProducts";
            gridViewProducts.RowHeadersWidth = 51;
            gridViewProducts.Size = new Size(720, 384);
            gridViewProducts.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(50, 409);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // grdViewProducts
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 594);
            Controls.Add(btnSave);
            Controls.Add(gridViewProducts);
            Controls.Add(btnExecute);
            Controls.Add(lstProducts);
            Name = "grdViewProducts";
            Text = "frmSQLDataAdapter";
            Load += frmSQLDataAdapter_Load;
            ((System.ComponentModel.ISupportInitialize)gridViewProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstProducts;
        private Button btnExecute;
        private DataGridView gridViewProducts;
        private Button btnSave;
    }
}