using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpensesManagementSystem
{
    public partial class frmDashboard : Form
    {
        CrudOperations crud = new CrudOperations();

        public frmDashboard()
        {
            InitializeComponent();

            this.Load += FrmDashboard_Load;
            btnIncome.Click += BtnIncome_Click;
            btnExpenses.Click += BtnExpenses_Click;
            btnUsers.Click += BtnUsers_Click;
            btnCategories.Click += BtnCategories_Click;
            btnCalculator.Click += BtnCalculator_Click;
            btnLogOut.Click += BtnLogOut_Click;
            btnChangePassword.Click += BtnChangePassword_Click;
            btnBackup.Click += BtnBackup_Click;
            timer1.Tick += Timer1_Tick;
            incomePB.Click += IncomePB_Click;
            expensesPB.Click += ExpensesPB_Click;
            categoriesPB.Click += CategoriesPB_Click;
            calculatorPB.Click += CalculatorPB_Click;
            backupPB.Click += BackupPB_Click;
            changePasswordPB.Click += ChangePasswordPB_Click;
            usersPB.Click += UsersPB_Click;
            btnBalanceSheet.Click += BtnBalanceSheet_Click;
        }

        private void BtnBalanceSheet_Click(object sender, EventArgs e)
        {
            frmBalanceSheet frm = new frmBalanceSheet();
            frm.Show();
        }

        private void UsersPB_Click(object sender, EventArgs e)
        {
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
            counters();
        }

        private void ChangePasswordPB_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void BackupPB_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string qry = "BACKUP DATABASE ExpensesManagemetSystem TO DISK = '" + folderBrowserDialog.SelectedPath + "ExpensesManagemetSystem " + DateTime.Now.ToString("dd-MM-yyyy hh-mm-ss") + ".bak'";
                    crud.UpdateData(qry);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void CalculatorPB_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Windows\System32\calc.exe");
        }

        private void CategoriesPB_Click(object sender, EventArgs e)
        {
            frmCategories frm = new frmCategories();
            frm.ShowDialog();
            counters();
        }

        private void ExpensesPB_Click(object sender, EventArgs e)
        {
            frmViewExpenses frm = new frmViewExpenses();
            frm.ShowDialog();
            LoadData();
        }

        private void IncomePB_Click(object sender, EventArgs e)
        {
            frmViewIncome frm = new frmViewIncome();
            frm.ShowDialog();
            LoadData();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            lblDateandTime.Text = "Current System Date && Time: " + DateTime.Now.ToString();
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string qry = "BACKUP DATABASE ExpensesManagemetSystem TO DISK = '" + folderBrowserDialog.SelectedPath + "ExpensesManagemetSystem " + DateTime.Now.ToString("dd-MM-yyyy hh-mm-ss") + ".bak'";
                    crud.UpdateData(qry);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void BtnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Do You Want To Log Out?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialog == DialogResult.Yes)
            {
                this.Close();
                frmLogin frm = new frmLogin();
                frm.Show();
            }
        }

        private void BtnCalculator_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Windows\System32\calc.exe");
        }

        private void BtnCategories_Click(object sender, EventArgs e)
        {
            frmCategories frm = new frmCategories();
            frm.ShowDialog();
            counters();
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
            counters();
        }

        private void BtnExpenses_Click(object sender, EventArgs e)
        {
            frmViewExpenses frm = new frmViewExpenses();
            frm.ShowDialog();
            LoadData();
        }

        private void BtnIncome_Click(object sender, EventArgs e)
        {
            frmViewIncome frm = new frmViewIncome();
            frm.ShowDialog();
            LoadData();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                MainClass.dbConnection.Close();

                lblUserName.Text = frmLogin.userName;
                lblLoginTime.Text = DateTime.Now.ToString();

                LoadData();
                counters();

                timer1.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.dbConnection.Close();
            }
        }

        public void LoadData()
        {
            crud.FetchDataInLabel("select isnull(SUM(Amount), 0) as TotalIncome from vw_ViewIncome", lblTotalIncome);
            crud.FetchDataInLabel("select isnull(SUM(Amount), 0) as TotalExpense from vw_ViewExpenses", lblTotalExpense);
            crud.FetchDataInLabel("select isnull(SUM(Amount), 0) as amount from vw_ViewIncome where Format(Date, 'yyyy-MM') = '" + DateTime.Now.ToString("yyyy-MM") + "'", lblMonthlyIncome);
            crud.FetchDataInLabel("select isnull(SUM(Amount), 0) as amount from vw_ViewExpenses where Format(Date, 'yyyy-MM') = '" + DateTime.Now.ToString("yyyy-MM") + "'", lblMonthlyExpenses);

            double income = Convert.ToDouble(lblTotalIncome.Text);
            double expenses = Convert.ToDouble(lblTotalExpense.Text);

            if (income > expenses)
            {
                double profit = income - expenses;
                lblTotalProfit.Text = profit.ToString();
                lblTotalLoss.Text = "0";
            }
            else if (income < expenses)
            {
                double loss = expenses - income;
                lblTotalLoss.Text = loss.ToString();
                lblTotalProfit.Text = "0";
            }
        }

        public void counters()
        {
            crud.FetchDataInLabel("select count(ID) from vw_ViewCategories", lblCategories);
            crud.FetchDataInLabel("select count(ID) from vw_ViewUsers", lblUsers);
        }

    }
}
