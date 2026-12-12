using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpensesManagementSystem
{
    public partial class frmBalanceSheet : Form
    {
        public frmBalanceSheet()
        {
            InitializeComponent();

            this.Load += FrmBalanceSheet_Load;
        }

        DataTable dt = new DataTable();

        private void FrmBalanceSheet_Load(object sender, EventArgs e)
        {
            try
            {
                dt.Columns.Add("Date", typeof(string));
                dt.Columns.Add("Description", typeof(string));
                dt.Columns.Add("Category", typeof(string));
                dt.Columns.Add("Income", typeof(int));
                dt.Columns.Add("Expense", typeof(int));
                dt.Columns.Add("Balance", typeof(int));

                MainClass.styleDataGridView(dataGridView1);
                ShowData();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        // Custom Methods
        public void ShowData()
        {
            int balance = 0;
            MainClass.dbConnection.Open();
            string qry = "select * from vw_BalanceSheet order by Date";
            SqlCommand cmd = new SqlCommand(qry, MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int income = Convert.ToInt32(reader["Income"]);
                int expense = Convert.ToInt32(reader["Expense"]);
                balance += income - expense;

                dt.Rows.Add(reader["Date"], reader["Description"], reader["Category"], reader["Income"], reader["Expense"], balance);
            }

            MainClass.dbConnection.Close();

            dataGridView1.DataSource = dt;
        }
    }
}
