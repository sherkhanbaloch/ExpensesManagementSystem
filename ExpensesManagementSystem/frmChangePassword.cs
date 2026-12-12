using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpensesManagementSystem
{
    public partial class frmChangePassword : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmChangePassword()
        {
            InitializeComponent();

            this.Load += FrmChangePassword_Load;
            btnChange.Click += BtnChange_Click;
        }

        private void BtnChange_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentTxt.Text != "" && newPasswordTxt.Text != "")
                {
                    if (frmLogin.userPassword == currentTxt.Text)
                    {
                        crud.UpdateData("update tbl_Users set userPassword = '" + newPasswordTxt.Text + "' where userID = '" + frmLogin.userID + "'");
                        MainClass.ResetTextBoxes(this);
                    }
                    else
                    {
                        MessageBox.Show("Current Password Doesn't Match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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

        private void FrmChangePassword_Load(object sender, EventArgs e)
        {

        }
    }
}
