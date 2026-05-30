using System;
using System.IO;
using System.Windows.Forms;

namespace StudyDayTracker
{
    public partial class Form1 : Form
    {
        private readonly string dataFolder;
        private readonly string dataFilePath;

        public Form1()
        {
            InitializeComponent();

            dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "StudyDayTracker");

            dataFilePath = Path.Combine(dataFolder, "StudyRecords.txt");

            cmbSubject.SelectedIndex = 0;
            rdoHappy.Checked = true;

            LoadSavedRecords();

            lblStatus.Text = "Application started. Saved records loaded.";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Please enter the student name.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return;
            }

            if (cmbSubject.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a subject.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string mood = GetSelectedMood();

            StudyRecord record = new StudyRecord
            {
                StudentName = txtName.Text.Trim(),
                Subject = cmbSubject.Text,
                Minutes = (int)numMinutes.Value,
                Mood = mood,
                StudyDate = dtpStudyDate.Value
            };

            lstRecords.Items.Add(record.ToString());

            SaveAllRecords();

            lblStatus.Text = "New study record added and saved.";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstRecords.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a record to remove.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the selected record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lstRecords.Items.RemoveAt(lstRecords.SelectedIndex);
                SaveAllRecords();

                lblStatus.Text = "Selected record deleted and saved file updated.";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to delete all saved study records?",
                "Clear History",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                lstRecords.Items.Clear();
                SaveAllRecords();

                ClearInputFields();

                lblStatus.Text = "All saved records were cleared.";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lstRecords.Items.Count == 0)
            {
                MessageBox.Show(
                    "There are no records to save.",
                    "Empty Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            saveFileDialog1.Title = "Save Study Report";
            saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog1.FileName = "StudyDay_Report.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog1.FileName))
                {
                    writer.WriteLine("StudyDay Tracker Report");
                    writer.WriteLine("=======================");
                    writer.WriteLine();

                    foreach (object item in lstRecords.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }

                lblStatus.Text = "Report exported successfully.";

                MessageBox.Show(
                    "Report saved successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void newEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearInputFields();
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
                "StudyDay Tracker\n\n" +
                "This Windows Forms application records student study activities.\n\n" +
                "Features:\n" +
                "- Add study records\n" +
                "- Delete selected records\n" +
                "- Save report to a text file\n" +
                "- Automatically load previous records\n" +
                "- Automatically update saved data",
                "About StudyDay Tracker",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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

            if (rdoTired.Checked)
            {
                return "Tired";
            }

            return "Not selected";
        }

        private void ClearInputFields()
        {
            txtName.Clear();
            cmbSubject.SelectedIndex = 0;
            numMinutes.Value = 30;
            dtpStudyDate.Value = DateTime.Today;
            rdoHappy.Checked = true;
            txtName.Focus();
        }

        private void LoadSavedRecords()
        {
            try
            {
                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                if (File.Exists(dataFilePath))
                {
                    string[] records = File.ReadAllLines(dataFilePath);

                    foreach (string record in records)
                    {
                        if (!string.IsNullOrWhiteSpace(record))
                        {
                            lstRecords.Items.Add(record);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Saved records could not be loaded.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SaveAllRecords()
        {
            try
            {
                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                using (StreamWriter writer = new StreamWriter(dataFilePath, false))
                {
                    foreach (object item in lstRecords.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Records could not be saved.\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}