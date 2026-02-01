using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        SqlConnection SqlCN;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            SqlCN = new SqlConnection();
            //SqlCN.ConnectionString = "Data Source=.;Initial Catalog=Northwind;Integrated Security=true";
            /// Data Source = IP of the server or name
            /// Initial Catalog = Name of Inital DB
            /// Integrated Security, True: Windows Auth, False: SQL Auth -> Must Encrypt the Text Don't Use as it (Plaintext) (ILSpy!)

            SqlCN.ConnectionString = 
                ConfigurationManager.ConnectionStrings["NorthwindCN"].ConnectionString;
            this.Text = ConfigurationManager.AppSettings["BranchID"];

            SqlCN.StateChange += (sender, e) => this.Text = $"State Was {e.OriginalState}, And Changed To {e.CurrentState}";
            SqlCN.InfoMessage += (sender, e) => MessageBox.Show(e.Message); /// Warning in SQL DB
            this.FormClosed += (sender, e) => SqlCN?.Dispose();
        }
        /// Username And Password!
        // Encrypt
        // Take From User in RunTime and Concat
        // in Config File But Encrypted!
        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (SqlCN.State == ConnectionState.Closed)
            {
                SqlCN.Open();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (SqlCN.State == ConnectionState.Open)
            {
                SqlCN.Close();
            }
        }

        private void btnChangeDB_Click(object sender, EventArgs e)
        {
            if(SqlCN.State == ConnectionState.Open)
            {
                SqlCN.ChangeDatabase("ITI");
            }
        }
    }
}
