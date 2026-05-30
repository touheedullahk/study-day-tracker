using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StudyDayTracker
{
    public partial class Form1 : Form
    {
        private readonly List<StudyRecord> records = new List<StudyRecord>();

        public Form1()
        {
            InitializeComponent();
            cmbSubject.SelectedIndex = 0;
            rdoHappy.Checked = true;
            lblStatus.Text = "Ready - enter your study details.";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the student name.", "Missing Name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            StudyRecord record = new StudyRecord
            {
                StudentName = txtName.Text.Trim(),
                Subject = cmbSubject.Text,
                Minutes = Convert.ToInt32(numMinutes.Value),
                Mood = GetSelectedMood(),
                StudyDate = dtpStudyDate.Value.Date
            };

            records.Add(record);
            lstRecords.Items.Add(record);
            lblStatus.Text = "Entry added successfully. Total entries: " + records.Count;
        }

        private string GetSelectedMood()
        {
            if (rdoHappy.Checked)
            {
                return "Happy";
            }

            if (rdoOkay.Checked)
            {
                return "Okay";
            }

            return "Tired";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstRecords.SelectedIndex < 0)
            {
                MessageBox.Show("Select an entry from the list first.", "Remove Entry",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = lstRecords.SelectedIndex;
            records.RemoveAt(selectedIndex);
            lstRecords.Items.RemoveAt(selectedIndex);
            lblStatus.Text = "Selected entry removed.";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            cmbSubject.SelectedIndex = 0;
            numMinutes.Value = 30;
            dtpStudyDate.Value = DateTime.Today;
            rdoHappy.Checked = true;
            records.Clear();
            lstRecords.Items.Clear();
            txtName.Focus();
            lblStatus.Text = "All fields and study records were cleared.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (records.Count == 0)
            {
                MessageBox.Show("There are no entries to save yet.", "Save Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog1.FileName = "StudyDay_Report.txt";
            saveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string[] lines = records.Select(record => record.ToString()).ToArray();
                File.WriteAllLines(saveFileDialog1.FileName, lines, Encoding.UTF8);
                lblStatus.Text = "Report saved successfully.";
                MessageBox.Show("Study report saved successfully.", "Save Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult choice = MessageBox.Show(
                "Are you sure you want to close StudyDay Tracker?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                Close();
            }
        }

        private void newEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            cmbSubject.SelectedIndex = 0;
            numMinutes.Value = 30;
            dtpStudyDate.Value = DateTime.Today;
            rdoHappy.Checked = true;
            txtName.Focus();
            lblStatus.Text = "Ready for a new entry.";
        }

        private void saveReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSave_Click(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnExit_Click(sender, e);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "StudyDay Tracker\n\nA simple WinForms application for recording study time and mood.\nCreated for the OOP GUI assignment.",
                "About StudyDay Tracker",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
