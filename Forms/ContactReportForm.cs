using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ContactManagementSystem.Database;

namespace ContactManagementSystem.Forms
{
    public partial class ContactReportForm : Form
    {
        private readonly ContactRepository _contactRepository = new ContactRepository();
        private DataTable _reportData;
        private int _printRowIndex;

        public ContactReportForm()
        {
            InitializeComponent();
        }

        private void ContactReportForm_Load(object sender, EventArgs e)
        {
            _reportData = _contactRepository.GetAll();
            dgvReport.DataSource = _reportData;
            if (dgvReport.Columns.Contains("Id"))
                dgvReport.Columns["Id"].Visible = false;

            lblSummary.Text = "Total contacts in report: " + _reportData.Rows.Count;
        }

        /// <summary>
        /// Prints the contact list using the system print dialog.
        /// </summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_reportData == null || _reportData.Rows.Count == 0)
            {
                MessageBox.Show("No contacts to print.");
                return;
            }

            _printRowIndex = 0;

            PrintDocument document = new PrintDocument();
            document.DocumentName = "Contact List Report";
            document.PrintPage += PrintDocument_PrintPage;

            PrintDialog dialog = new PrintDialog();
            dialog.Document = document;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                document.Print();
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = e.MarginBounds.Top;
            float left = e.MarginBounds.Left;
            Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font rowFont = new Font("Segoe UI", 9);

            e.Graphics.DrawString("Contact Management System - Contact Report", headerFont, Brushes.Black, left, y);
            y += 30;

            e.Graphics.DrawString("Name | Phone | Email | Address", headerFont, Brushes.Black, left, y);
            y += 25;

            int rowsPerPage = 35;
            int count = 0;

            while (_printRowIndex < _reportData.Rows.Count && count < rowsPerPage)
            {
                DataRow row = _reportData.Rows[_printRowIndex];
                string line = row["FullName"] + " | " + row["PhoneNumber"] + " | " +
                              row["Email"] + " | " + row["Address"];
                e.Graphics.DrawString(line, rowFont, Brushes.Black, left, y);
                y += 18;
                _printRowIndex++;
                count++;
            }

            e.HasMorePages = _printRowIndex < _reportData.Rows.Count;
        }

        /// <summary>
        /// Exports the grid data to a CSV file.
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_reportData == null || _reportData.Rows.Count == 0)
            {
                MessageBox.Show("No contacts to export.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV files (*.csv)|*.csv";
            saveDialog.FileName = "contacts_report.csv";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName))
                {
                    writer.WriteLine("FullName,PhoneNumber,Email,Address");
                    foreach (DataRow row in _reportData.Rows)
                    {
                        writer.WriteLine(
                            "\"" + row["FullName"] + "\"," +
                            "\"" + row["PhoneNumber"] + "\"," +
                            "\"" + row["Email"] + "\"," +
                            "\"" + row["Address"] + "\"");
                    }
                }

                MessageBox.Show("Report exported successfully.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
