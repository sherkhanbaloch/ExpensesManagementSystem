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
    public partial class frmViewExpenses : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmViewExpenses()
        {
            InitializeComponent();

            this.Load += FrmViewExpenses_Load;
            btnAddNew.Click += BtnAddNew_Click;
            btnRefresh.Click += BtnRefresh_Click;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
            btnSearch.Click += BtnSearch_Click;
            searchCmb.SelectedIndexChanged += SearchCmb_SelectedIndexChanged;
        }

        private void SearchCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                crud.dt.DefaultView.RowFilter = string.Format("Category LIKE '%" + searchCmb.SelectedItem + "%'", searchCmb.SelectedItem);
                netAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                crud.FetchDataInGridView("select * from vw_ViewExpenses where Date between '" + fromDate.Value.ToString("yyyy-MM-dd") + "' and '" + toDate.Value.ToString("yyyy-MM-dd") + "'", dataGridView1);
                netAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dataGridView1.Columns["UpdateLink"].Index)
                {
                    frmAddExpenses frm = new frmAddExpenses();
                    frm.btnSave.Enabled = false;
                    frm.btnReset.Enabled = false;
                    frm.btnUpdate.Enabled = true;
                    frm.IDTxt.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
                    frm.dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Date"].Value);
                    frm.descriptionTxt.Text = dataGridView1.CurrentRow.Cells["Description"].Value.ToString();
                    frm.amountTxt.Text = dataGridView1.CurrentRow.Cells["Amount"].Value.ToString();
                    frm.typeCmb.SelectedValue = dataGridView1.CurrentRow.Cells["CategoryID"].Value.ToString();
                    frm.typeCmb.SelectedItem = dataGridView1.CurrentRow.Cells["Category"].Value.ToString();
                    frm.ShowDialog();
                }
                else if (e.ColumnIndex == dataGridView1.Columns["DeleteLink"].Index)
                {
                    DialogResult dialog = MessageBox.Show("Are You Sure You Want To Delete This Record.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialog == DialogResult.Yes)
                    {
                        crud.DeleteData("update tbl_Expenses set expensesStatus = 0 where expenseID = '" + dataGridView1.CurrentRow.Cells["ID"].Value + "'");
                        crud.FetchDataInGridView("select * from vw_ViewExpenses", dataGridView1);
                        netAmount();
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
            try
            {
                crud.FetchDataInGridView("select * from vw_ViewExpenses", dataGridView1);
                netAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddExpenses frm = new frmAddExpenses();
                frm.ShowDialog();
                crud.FetchDataInGridView("select * from vw_ViewExpenses", dataGridView1);
                netAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void FrmViewExpenses_Load(object sender, EventArgs e)
        {
            try
            {
                crud.FetchDataInGridView("select * from vw_ViewExpenses", dataGridView1);
                MainClass.DataGridViewLinkColumn(dataGridView1, "UpdateLink", "Update", "Update", Color.Blue);
                MainClass.DataGridViewLinkColumn(dataGridView1, "DeleteLink", "Delete", "Delete", Color.Red);
                MainClass.styleDataGridView(dataGridView1);
                loadTypes();
                netAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        public void loadTypes()
        {
            MainClass.dbConnection.Open();
            SqlCommand cmd = new SqlCommand("select Category from vw_ViewCategories", MainClass.dbConnection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                searchCmb.Items.Add(reader["Category"].ToString());
            }
            MainClass.dbConnection.Close();
        }


        public void netAmount()
        {
            int sum = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells["Amount"].Value);
            }

            lblTotalAmount.Text = sum.ToString();
        }
    }
}
