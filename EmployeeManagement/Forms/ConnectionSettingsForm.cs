using System;
using System.Configuration;
using System.Windows.Forms;

namespace EmployeeManagement.Forms
{
    public partial class ConnectionSettingsForm : Form
    {
        public string ConnectionString { get; private set; }

        public ConnectionSettingsForm()
        {
            InitializeComponent();
            LoadCurrentConnectionString();
        }

        private void LoadCurrentConnectionString()
        {
            txtConnectionString.Text = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
            {
                MessageBox.Show("Please enter a connection string.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConnectionString = txtConnectionString.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadCurrentConnectionString();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
            {
                MessageBox.Show("Please enter a connection string first.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(txtConnectionString.Text.Trim()))
                {
                    connection.Open();
                    MessageBox.Show("Connection successful!", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "Test Result", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
