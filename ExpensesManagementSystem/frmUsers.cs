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
    public partial class frmUsers : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmUsers()
        {
            InitializeComponent();

            this.Load += FrmUsers_Load;
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnReset.Click += BtnReset_Click;
            btnRefresh.Click += BtnRefresh_Click;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dataGridView1.Columns["UpdateLink"].Index)
                {
                    btnSave.Enabled = false;
                    btnReset.Enabled = false;
                    btnUpdate.Enabled = true;
                    IDTxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    userNameTxt.Text = dataGridView1.CurrentRow.Cells["User Name"].Value.ToString();
                    passwordTxt.Text = dataGridView1.CurrentRow.Cells["Password"].Value.ToString();
                }
                else if (e.ColumnIndex == dataGridView1.Columns["DeleteLink"].Index)
                {
                    DialogResult dialog = MessageBox.Show("Are You Sure You Want To Delete This Record.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialog == DialogResult.Yes)
                    {
                        crud.DeleteData("update tbl_Users set userStatus = 0 where userID = '" + dataGridView1.CurrentRow.Cells["ID"].Value + "'");
                        crud.FetchDataInGridView("select * from vw_ViewUsers", dataGridView1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void BtnReset_Click(object sender, EventArgs e)
        {

        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (IDTxt.Text != "" && userNameTxt.Text != "" && passwordTxt.Text != "")
                {
                    crud.UpdateData("update tbl_Users set userName = '" + userNameTxt.Text + "', userPassword = '" + passwordTxt.Text + "' where userID = '" + IDTxt.Text + "'");
                    MainClass.ResetTextBoxes(groupBox1);
                    crud.FetchDataInGridView("select * from vw_ViewUsers", dataGridView1);
                    crud.FetchAccountID("select count(userID)+1 as 'ID' from tbl_Users", IDTxt);
                    btnSave.Enabled = true;
                    btnReset.Enabled = true;
                    btnUpdate.Enabled = false;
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IDTxt.Text != "" && userNameTxt.Text != "" && passwordTxt.Text != "")
                {
                    crud.InsertData("insert into tbl_Users values ('" + userNameTxt.Text + "', '" + passwordTxt.Text + "', 1)");
                    MainClass.ResetTextBoxes(groupBox1);
                    crud.FetchDataInGridView("select * from vw_ViewUsers", dataGridView1);
                    crud.FetchAccountID("select count(userID)+1 as 'ID' from tbl_Users", IDTxt);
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

        private void FrmUsers_Load(object sender, EventArgs e)
        {
            try
            {
                crud.FetchAccountID("select count(userID)+1 as 'ID' from tbl_Users", IDTxt);
                crud.FetchDataInGridView("select * from vw_ViewUsers", dataGridView1);
                MainClass.DataGridViewLinkColumn(dataGridView1, "UpdateLink", "Update", "Update", Color.Blue);
                MainClass.DataGridViewLinkColumn(dataGridView1, "DeleteLink", "Delete", "Delete", Color.Red);
                MainClass.styleDataGridView(dataGridView1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }
    }
}
