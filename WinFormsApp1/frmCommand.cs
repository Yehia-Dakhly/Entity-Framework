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
    public partial class frmCommand : Form
    {
        public frmCommand()
        {
            InitializeComponent();
            SqlCN = new SqlConnection();
            SqlCN.ConnectionString = ConfigurationManager.ConnectionStrings["NorthwindCN"].ConnectionString;
           
            SqlCmd = new SqlCommand();
            SqlCmd.Connection = SqlCN;

            //SqlCmd.CommandType = CommandType.Text; 
            //SqlCmd.CommandText = "select Count(*) from Products";

            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = "UpdateProductByID";
            /// You Must Add The Parameters The SP Take Here
            SqlCmd.Parameters.Add("@ID", SqlDbType.Int);
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 23);

        }
        SqlConnection SqlCN;
        SqlCommand SqlCmd;

        /// NonQuery -> insert, update, delete. These Return Only The Number of Rows Affected.
        /// ExecuteReader -> Return Row or Rows (Connected, ReadOnly)
        /// XMLReader -> For XML
        /// ExecuteScaler -> The Query Return Single Value (Aggregate Functions)
        #region Execute Scaler
        //private void btnExecute_Click1(object sender, EventArgs e)
        //{
        //    if (SqlCN.State == ConnectionState.Closed) 
        //    {
        //        SqlCN.Open();
        //    }

        //    if (int.TryParse(SqlCmd.ExecuteScalar()?.ToString() ?? "0", out int result))
        //    {
        //        this.Text = $"Product Count {result}";
        //    }
    
        //    SqlCN.Close();
        //} 
        #endregion
        private void btnExecute_Click(object sender, EventArgs e)
        {
            if (SqlCN.State == ConnectionState.Closed)
            {
                SqlCN.Open();
            }
            /// you Must Set SqlParameters Value Before Run The Command!
            /// From TextBox
            /// From Dropdown List

            //SqlCmd.Parameters["@ID"].Value = 10;
            //SqlCmd.Parameters["@Name"].Value = "Books";

            if (int.TryParse(cmbProductIDs.SelectedItem?.ToString() ?? string.Empty, out int PrdID))
            {

                if (SqlCN.State == ConnectionState.Closed)
                {
                    SqlCN.Open();
                }
                SqlCmd.Parameters["@ID"].Value = PrdID;
                SqlCmd.Parameters["@Name"].Value = txtProductName.Text;
                int R = SqlCmd.ExecuteNonQuery();

            this.Text = $"{R.ToString()} Rows Affected";
            SqlCN.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmCommand_Load(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("Select ProductID from Products", SqlCN);
            // Must Use SQL Parameters NOT Concat!
            SqlCN.Open();
            /// Wrapper To Wrap Data, No Data Till Now!
            SqlDataReader reader = sqlCommand.ExecuteReader();

            //cmbProductIDs.DataSource = reader;XXXX
            while (reader.Read())
            {
                //cmbProductIDs.Items.Add(reader["ProductID"]);
                cmbProductIDs.Items.Add(reader.GetInt32("ProductID"));
            }
            SqlCN.Close();
        }
    }
}
