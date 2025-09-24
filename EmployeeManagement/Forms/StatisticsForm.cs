using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using EmployeeManagement.DataAccess;
using EmployeeManagement.Models;

namespace EmployeeManagement.Forms
{
    public partial class StatisticsForm : Form
    {
        private DatabaseHelper dbHelper;
        private List<KeyValuePair<int, string>> statuses;

        public StatisticsForm(DatabaseHelper databaseHelper)
        {
            InitializeComponent();
            dbHelper = databaseHelper;
            InitializeData();
        }

        private void InitializeData()
        {
            try
            {
                statuses = dbHelper.GetStatuses();
                cmbStatus.DataSource = new List<KeyValuePair<int, string>>(statuses);
                cmbStatus.DisplayMember = "Value";
                cmbStatus.ValueMember = "Key";
                cmbStatus.SelectedIndex = 0;

                dtpDateTo.Value = DateTime.Today;
                dtpDateFrom.Value = DateTime.Today.AddDays(-30);

                InitializeChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeChart()
        {
            chartStatistics.Series.Clear();
            chartStatistics.ChartAreas.Clear();
            
            var chartArea = new ChartArea("Main");
            chartArea.AxisX.Title = "Date";
            chartArea.AxisY.Title = "Employee Count";
            chartArea.AxisX.MajorGrid.Enabled = true;
            chartArea.AxisY.MajorGrid.Enabled = true;
            chartArea.AxisX.LabelStyle.Format = "MM/dd";
            chartStatistics.ChartAreas.Add(chartArea);

            chartStatistics.Legend.Clear();
            var legend = new Legend("Legend1");
            legend.Docking = Docking.Top;
            chartStatistics.Legends.Add(legend);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                int statusId = (int)cmbStatus.SelectedValue;
                DateTime dateFrom = dtpDateFrom.Value.Date;
                DateTime dateTo = dtpDateTo.Value.Date.AddDays(1).AddSeconds(-1); // End of day

                List<StatisticsData> statistics;

                if (rbHired.Checked)
                {
                    statistics = dbHelper.GetEmployStats(statusId, dateFrom, dateTo);
                    DisplayStatistics(statistics, "Hired Employees");
                }
                else
                {
                    statistics = dbHelper.GetUnemployStats(statusId, dateFrom, dateTo);
                    DisplayStatistics(statistics, "Fired Employees");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating statistics: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (cmbStatus.SelectedValue == null)
            {
                MessageBox.Show("Please select a status.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDateFrom.Value > dtpDateTo.Value)
            {
                MessageBox.Show("Date From cannot be greater than Date To.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!rbHired.Checked && !rbFired.Checked)
            {
                MessageBox.Show("Please select a mode (Hired or Fired).", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void DisplayStatistics(List<StatisticsData> statistics, string title)
        {
            chartStatistics.Series.Clear();
            dgvStatistics.DataSource = statistics;

            if (statistics.Count == 0)
            {
                MessageBox.Show("No data found for the selected criteria.", "No Data", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvStatistics.Columns.Count > 0)
            {
                dgvStatistics.Columns["Date"].HeaderText = "Date";
                dgvStatistics.Columns["Count"].HeaderText = "Count";
                dgvStatistics.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }

            var series = new Series(title);
            series.ChartType = SeriesChartType.Column;
            series.Color = rbHired.Checked ? Color.Green : Color.Red;
            series.BorderWidth = 2;

            foreach (var stat in statistics)
            {
                series.Points.AddXY(stat.Date, stat.Count);
            }

            chartStatistics.Series.Add(series);
            chartStatistics.Titles.Clear();
            chartStatistics.Titles.Add(new Title(title, Docking.Top, new Font("Arial", 12, FontStyle.Bold), Color.Black));
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvStatistics.DataSource == null)
            {
                MessageBox.Show("No data to export. Please generate statistics first.", "Export Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var statistics = (List<StatisticsData>)dgvStatistics.DataSource;
                    using (var writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("Date,Count");
                        foreach (var stat in statistics)
                        {
                            writer.WriteLine($"{stat.Date:yyyy-MM-dd},{stat.Count}");
                        }
                    }
                    MessageBox.Show("Data exported successfully!", "Export Complete", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
