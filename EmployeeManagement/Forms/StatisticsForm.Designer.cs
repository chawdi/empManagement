namespace EmployeeManagement.Forms
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.grpParameters = new System.Windows.Forms.GroupBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.rbFired = new System.Windows.Forms.RadioButton();
            this.rbHired = new System.Windows.Forms.RadioButton();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.chartStatistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvStatistics = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.grpParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistics)).BeginInit();
            this.SuspendLayout();

            this.grpParameters.Controls.Add(this.btnGenerate);
            this.grpParameters.Controls.Add(this.rbFired);
            this.grpParameters.Controls.Add(this.rbHired);
            this.grpParameters.Controls.Add(this.dtpDateTo);
            this.grpParameters.Controls.Add(this.lblDateTo);
            this.grpParameters.Controls.Add(this.dtpDateFrom);
            this.grpParameters.Controls.Add(this.lblDateFrom);
            this.grpParameters.Controls.Add(this.cmbStatus);
            this.grpParameters.Controls.Add(this.lblStatus);
            this.grpParameters.Location = new System.Drawing.Point(12, 12);
            this.grpParameters.Name = "grpParameters";
            this.grpParameters.Size = new System.Drawing.Size(760, 120);
            this.grpParameters.TabIndex = 0;
            this.grpParameters.TabStop = false;
            this.grpParameters.Text = "Parameters";

            this.btnGenerate.Location = new System.Drawing.Point(679, 80);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(75, 23);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.rbFired.AutoSize = true;
            this.rbFired.Location = new System.Drawing.Point(200, 80);
            this.rbFired.Name = "rbFired";
            this.rbFired.Size = new System.Drawing.Size(47, 17);
            this.rbFired.TabIndex = 7;
            this.rbFired.Text = "Fired";
            this.rbFired.UseVisualStyleBackColor = true;

            this.rbHired.AutoSize = true;
            this.rbHired.Checked = true;
            this.rbHired.Location = new System.Drawing.Point(120, 80);
            this.rbHired.Name = "rbHired";
            this.rbHired.Size = new System.Drawing.Size(50, 17);
            this.rbHired.TabIndex = 6;
            this.rbHired.TabStop = true;
            this.rbHired.Text = "Hired";
            this.rbHired.UseVisualStyleBackColor = true;

            this.dtpDateTo.Location = new System.Drawing.Point(400, 45);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(150, 20);
            this.dtpDateTo.TabIndex = 5;

            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Location = new System.Drawing.Point(397, 29);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(46, 13);
            this.lblDateTo.TabIndex = 4;
            this.lblDateTo.Text = "Date To:";

            this.dtpDateFrom.Location = new System.Drawing.Point(200, 45);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(150, 20);
            this.dtpDateFrom.TabIndex = 3;
 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Location = new System.Drawing.Point(197, 29);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(56, 13);
            this.lblDateFrom.TabIndex = 2;
            this.lblDateFrom.Text = "Date From:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(20, 45);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(150, 21);
            this.cmbStatus.TabIndex = 1;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(17, 29);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 13);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status:";

            chartArea1.Name = "Main";
            this.chartStatistics.ChartAreas.Add(chartArea1);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            this.chartStatistics.Legends.Add(legend1);
            this.chartStatistics.Location = new System.Drawing.Point(12, 150);
            this.chartStatistics.Name = "chartStatistics";
            series1.ChartArea = "Main";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartStatistics.Series.Add(series1);
            this.chartStatistics.Size = new System.Drawing.Size(460, 300);
            this.chartStatistics.TabIndex = 1;
            this.chartStatistics.Text = "chart1";

            this.dgvStatistics.AllowUserToAddRows = false;
            this.dgvStatistics.AllowUserToDeleteRows = false;
            this.dgvStatistics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatistics.Location = new System.Drawing.Point(488, 150);
            this.dgvStatistics.Name = "dgvStatistics";
            this.dgvStatistics.ReadOnly = true;
            this.dgvStatistics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatistics.Size = new System.Drawing.Size(284, 300);
            this.dgvStatistics.TabIndex = 2;

            this.btnExport.Location = new System.Drawing.Point(697, 456);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 23);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 491);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvStatistics);
            this.Controls.Add(this.chartStatistics);
            this.Controls.Add(this.grpParameters);
            this.MinimumSize = new System.Drawing.Size(800, 530);
            this.Name = "StatisticsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Employee Statistics";
            this.grpParameters.ResumeLayout(false);
            this.grpParameters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatistics)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpParameters;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.RadioButton rbFired;
        private System.Windows.Forms.RadioButton rbHired;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics;
        private System.Windows.Forms.DataGridView dgvStatistics;
        private System.Windows.Forms.Button btnExport;
    }
}
