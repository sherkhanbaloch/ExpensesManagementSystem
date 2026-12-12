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
    public partial class frmAddExpenses : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmAddExpenses()
        {
            InitializeComponent();

            this.Load += FrmAddExpenses_Load;
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnReset.Click += BtnReset_Click;
            btnUpload.Click += BtnUpload_Click;
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Select Receipt Image";
                openFileDialog.FileName = "";
                openFileDialog.Filter = "Images Files | *.jpg; *.jpeg; *.png; *.gif; *.tif;";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Load(openFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                MainClass.ResetTextBoxes(this);
                crud.FetchAccountID("select count(expenseID)+1 as 'ID' from tbl_Expenses", IDTxt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (IDTxt.Text != "" && dateTimePicker1.Text != "" && descriptionTxt.Text != "" && typeCmb.SelectedValue != null && amountTxt.Text != "")
                {
                    crud.UpdateData("update tbl_Expenses set expenseDate = '" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "', expenseDescription = '" + descriptionTxt.Text + "', expenseAmount = '" + amountTxt.Text + "', categoryID = '" + typeCmb.SelectedValue + "', userID = '" + frmLogin.userID + "', entryTiming = '" + DateTime.Now.ToString() + "' where expenseID = '" + IDTxt.Text + "'");
                    MainClass.ResetTextBoxes(this);
                    crud.FetchAccountID("select count(expenseID)+1 as 'ID' from tbl_Expenses", IDTxt);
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
                if (IDTxt.Text != "" && dateTimePicker1.Text != "" && descriptionTxt.Text != "" && typeCmb.SelectedValue != null && amountTxt.Text != "")
                {
                    crud.InsertData("insert into tbl_Expenses values ('" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "', '" + descriptionTxt.Text + "', '" + amountTxt.Text + "', '" + typeCmb.SelectedValue + "', '', '" + frmLogin.userID + "', '" + DateTime.Now.ToString() + "')");
                    MainClass.ResetTextBoxes(this);
                    crud.FetchAccountID("select count(expenseID)+1 as 'ID' from tbl_Expenses", IDTxt);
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

        private void FrmAddExpenses_Load(object sender, EventArgs e)
        {
            try
            {
                if (btnSave.Enabled == true)
                {
                    crud.FetchAccountID("select count(expenseID)+1 as 'ID' from tbl_Expenses", IDTxt);
                }
                crud.FetchDataInComboBox("select * from vw_ViewCategories", typeCmb, "Category", "ID");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }
    }
}
