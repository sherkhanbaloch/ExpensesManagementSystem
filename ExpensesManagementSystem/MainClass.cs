using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpensesManagementSystem
{
    class MainClass
    {
        // Connection String of Database
        public static SqlConnection dbConnection = new SqlConnection("Data Source=DESKTOP-NVI25PQ;Initial Catalog=ExpensesManagementSystem;Persist Security Info=True;User ID=\"Afaque Buledi\";Password=afaque@awbsoftwares");

        // Styling Data Grid View
        public static void styleDataGridView(DataGridView dataGridView)
        {
            dataGridView.BackgroundColor = Color.White;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.RowHeadersVisible = false;
            dataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 61, 73);
            dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.DefaultCellStyle.BackColor = Color.White;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.ReadOnly = true;
            //dataGridView.Columns["ID"].Width = 50;
        }

        public static void DataGridViewLinkColumn(DataGridView dataGridView, string LinkName, string HeaderText, string LinkText, Color LinkColor)
        {
            DataGridViewLinkColumn linkColumn = new DataGridViewLinkColumn();
            linkColumn.Name = LinkName;
            linkColumn.HeaderText = HeaderText;
            linkColumn.Text = LinkText;
            linkColumn.LinkBehavior = LinkBehavior.HoverUnderline;
            linkColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            linkColumn.LinkColor = LinkColor;
            linkColumn.VisitedLinkColor = LinkColor;
            linkColumn.UseColumnTextForLinkValue = true;
            linkColumn.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.Columns.Add(linkColumn);
        }

        public static void ResetTextBoxes(Form form)
        {
            foreach (Control controlName in form.Controls)
            {
                if (controlName is TextBox)
                {
                    TextBox textBox = (TextBox)controlName;
                    textBox.Text = "";
                }
            }
        }
        public static void ResetTextBoxes(GroupBox groupBox)
        {
            foreach (Control controlName in groupBox.Controls)
            {
                if (controlName is TextBox)
                {
                    TextBox textBox = (TextBox)controlName;
                    textBox.Text = "";
                }
            }
        }
    }
}
