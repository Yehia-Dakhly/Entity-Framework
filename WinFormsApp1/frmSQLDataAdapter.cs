using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class grdViewProducts : Form
    {
        public grdViewProducts()
        {
            InitializeComponent();
        }

        SqlConnection SqlCN;
        SqlCommand SqlCmd;
        SqlDataAdapter DA;
        DataTable DT;
        private void frmSQLDataAdapter_Load(object sender, EventArgs e)
        {
            SqlCN = new();
            SqlCN.ConnectionString = ConfigurationManager.ConnectionStrings["NorthwindCN"].ConnectionString;

            //SqlCmd = new SqlCommand("Select * from Products", SqlCN);

            //DA = new SqlDataAdapter(SqlCmd);

            DT = new DataTable();

            /// Demo
            //lstProducts.Items.Add(new { ID = 1, Name = "Yehia" });
            //lstProducts.Items.Add(new { ID = 2, Name = "SOo" });
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            SqlCmd = new SqlCommand("Select * from Products where UnitsInStock > @UnitsInStock", SqlCN);
            SqlCmd.Parameters.AddWithValue("@UnitsInStock", 5);

            DA = new SqlDataAdapter(SqlCmd);

            DA.Fill(DT);
            // Open SQL Connection, Execute Select Cmd, Fetch Data into Data Table

            //this.Text = DT.Rows.Count.ToString();
            /// Complex Data Binding
            //lstProducts.DataSource = DT;
            //lstProducts.DisplayMember = "ProductName";
            //lstProducts.ValueMember = "ProductID";

            gridViewProducts.DataSource = DT;
        }

        private void lstProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Text = $"{lstProducts.SelectedValue}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // SqlCommand Builder


            DA.Update(DT);
            /// Execute InsertCommand, UpdateCommand, DeleteCommand!
        }
    }
}
