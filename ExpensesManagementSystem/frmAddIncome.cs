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
    public partial class frmAddIncome : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmAddIncome()
        {
            InitializeComponent();

            this.Load += FrmAddIncome_Load;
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
                crud.FetchAccountID("select count(incomeID)+1 as 'ID' from tbl_Income", IDTxt);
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
                if (IDTxt.Text != "" && dateTimePicker1.Text != "" && descriptionTxt.Text != "" && amountTxt.Text != "")
                {
                    crud.UpdateData("update tbl_Income set incomeDate = '" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "', incomeDescription = '" + descriptionTxt.Text + "', incomeAmount = '" + amountTxt.Text + "', categoryID = '" + typeCmb.SelectedValue + "', userID = '" + frmLogin.userID + "', entryTiming = '" + DateTime.Now.ToString() + "' where incomeID = '" + IDTxt.Text + "'");
                    MainClass.ResetTextBoxes(this);
                    crud.FetchAccountID("select count(incomeID)+1 as 'ID' from tbl_Income", IDTxt);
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
                if (IDTxt.Text != "" && descriptionTxt.Text != "" && amountTxt.Text != "")
                {
                    crud.InsertData("insert into tbl_Income values ('" + Convert.ToDateTime(dateTimePicker1.Value.ToString("dd-MM-yyy")) + "', '" + descriptionTxt.Text + "', '" + amountTxt.Text + "', '" + typeCmb.SelectedValue + "', '', '" + frmLogin.userID + "', '" + DateTime.Now.ToString() + "')");
                    MainClass.ResetTextBoxes(this);
                    crud.FetchAccountID("select count(incomeID)+1 as 'ID' from tbl_Income", IDTxt);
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

        private void FrmAddIncome_Load(object sender, EventArgs e)
        {
            try
            {
                if (btnSave.Enabled == true)
                {
                    crud.FetchAccountID("select count(incomeID)+1 as 'ID' from tbl_Income", IDTxt);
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
