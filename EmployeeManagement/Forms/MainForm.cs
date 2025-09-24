using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeManagement.DataAccess;
using EmployeeManagement.Models;

namespace EmployeeManagement.Forms
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private List<Employee> employees;
        private List<KeyValuePair<int, string>> statuses;
        private List<KeyValuePair<int, string>> departments;
        private List<KeyValuePair<int, string>> posts;

        public MainForm()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            dbHelper = new DatabaseHelper();
            
            if (!dbHelper.TestConnection())
            {
                MessageBox.Show("Failed to connect to database. Please check your connection string.", 
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadReferenceData();
            
            LoadEmployees();
        }

        private void LoadReferenceData()
        {
            try
            {
                statuses = dbHelper.GetStatuses();
                departments = dbHelper.GetDepartments();
                posts = dbHelper.GetPosts();

                cmbStatus.DataSource = new List<KeyValuePair<int, string>>(statuses);
                cmbStatus.DisplayMember = "Value";
                cmbStatus.ValueMember = "Key";
                cmbStatus.SelectedIndex = -1;

                cmbDepartment.DataSource = new List<KeyValuePair<int, string>>(departments);
                cmbDepartment.DisplayMember = "Value";
                cmbDepartment.ValueMember = "Key";
                cmbDepartment.SelectedIndex = -1;

                cmbPost.DataSource = new List<KeyValuePair<int, string>>(posts);
                cmbPost.DisplayMember = "Value";
                cmbPost.ValueMember = "Key";
                cmbPost.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reference data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                int? statusId = cmbStatus.SelectedValue as int?;
                int? depId = cmbDepartment.SelectedValue as int?;
                int? postId = cmbPost.SelectedValue as int?;
                string lastNamePart = txtLastName.Text.Trim();

                employees = dbHelper.GetEmployees(statusId, depId, postId, lastNamePart);
                RefreshDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDataGridView()
        {
            dgvEmployees.DataSource = employees;
            
            if (dgvEmployees.Columns.Count > 0)
            {
                dgvEmployees.Columns["Id"].Visible = false;
                dgvEmployees.Columns["FullName"].HeaderText = "Full Name";
                dgvEmployees.Columns["StatusName"].HeaderText = "Status";
                dgvEmployees.Columns["DepName"].HeaderText = "Department";
                dgvEmployees.Columns["PostName"].HeaderText = "Position";
                dgvEmployees.Columns["DateEmploy"].HeaderText = "Hire Date";
                dgvEmployees.Columns["DateUneploy"].HeaderText = "Fire Date";

                dgvEmployees.Columns["DateEmploy"].DefaultCellStyle.Format = "yyyy-MM-dd";
                dgvEmployees.Columns["DateUneploy"].DefaultCellStyle.Format = "yyyy-MM-dd";

                foreach (DataGridViewColumn column in dgvEmployees.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.Automatic;
                }

                dgvEmployees.CellFormatting += DgvEmployees_CellFormatting;
            }
        }

        private void DgvEmployees_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var employee = employees[e.RowIndex];
                if (employee.IsFired && dgvEmployees.Columns[e.ColumnIndex].Name == "FullName")
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = -1;
            cmbDepartment.SelectedIndex = -1;
            cmbPost.SelectedIndex = -1;
            txtLastName.Clear();
            LoadEmployees();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            var statisticsForm = new StatisticsForm(dbHelper);
            statisticsForm.ShowDialog();
        }

        private void btnConnectionSettings_Click(object sender, EventArgs e)
        {
            var connectionForm = new ConnectionSettingsForm();
            if (connectionForm.ShowDialog() == DialogResult.OK)
            {
                dbHelper = new DatabaseHelper(connectionForm.ConnectionString);
                if (dbHelper.TestConnection())
                {
                    LoadReferenceData();
                    LoadEmployees();
                    MessageBox.Show("Connection updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to connect with new connection string.", 
                        "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
