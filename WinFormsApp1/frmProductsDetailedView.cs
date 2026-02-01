using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmProductsDetailedView : Form
    {
        public frmProductsDetailedView()
        {
            InitializeComponent();
        }

        SqlConnection SqlCN = new(ConfigurationManager.ConnectionStrings["NorthwindCN"].ConnectionString);
        SqlCommand SqlCmd;
        SqlDataAdapter DA;
        DataTable DT;

        private void frmProductsDetailedView_Load(object sender, EventArgs e)
        {
            SqlCmd = new SqlCommand("Select * from Products", SqlCN);
            DA = new SqlDataAdapter(SqlCmd);
            DT = new();
            DA.Fill(DT);
            // To Move through DataSoure
            ProductBindingSource = new BindingSource(DT, "");
            // Simple Data Binding
            //lblProductID.DataBindings.Add("Text", DT, "ProductID");
            //txtProductName.DataBindings.Add("Text", DT, "ProductName");
            //numUnitsInStock.DataBindings.Add("Value", DT, "UnitsInStock");

            lblProductID.DataBindings.Add("Text", ProductBindingSource, "ProductID");
            txtProductName.DataBindings.Add("Text", ProductBindingSource, "ProductName");
            numUnitsInStock.DataBindings.Add("Value", ProductBindingSource, "UnitsInStock");
        }
        BindingSource ProductBindingSource;
        private void btnNext_Click(object sender, EventArgs e)
        {
            ProductBindingSource.MoveNext();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            ProductBindingSource.MovePrevious();
        }
    }
}
