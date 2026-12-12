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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

            this.Load += FrmLogin_Load;
            btnLogin.Click += BtnLogin_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Do You Want To Exit Application?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (userNameTxt.Text != "" && passwordTxt.Text != "")
                {
                    signIn();
                }
                else
                {
                    MessageBox.Show("Fill All The Required Fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        public static string userID, userName, userPassword;

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        public void signIn()
        {
            MainClass.dbConnection.Open();
            string qry = "select * from tbl_Users where userName = '" + userNameTxt.Text + "' and userPassword = '" + passwordTxt.Text + "' and userStatus = 1";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.dbConnection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                userID = dt.Rows[0]["userID"].ToString();
                userName = dt.Rows[0]["userName"].ToString();
                userPassword = dt.Rows[0]["userPassword"].ToString();
                frmDashboard frm = new frmDashboard();
                this.Hide();
                frm.Show();
            }
            else
            {
                MessageBox.Show("Invalid User Name or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.dbConnection.Close();
        }
    }
}
