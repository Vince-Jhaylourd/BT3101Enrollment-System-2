
using BusinessLogic.Repository;
using Model;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class SectionManagement : Form
    {
        private readonly SectionRepository _sectionRepository =
            new SectionRepository();

        private int selectedSectionId = 0;
        private bool selectedSectionIsActive = true;

        public SectionManagement()
        {
            InitializeComponent();

            cbGradeLevel.Items.Clear();
            cbGradeLevel.Items.AddRange(new object[]
            {
                "Grade 1", "Grade 2", "Grade 3",
                "Grade 4", "Grade 5", "Grade 6"
            });

            LoadSections();

            dgvSections.CellFormatting += dgvSections_CellFormatting;
        }

        // LOAD SECTIONS
        private void LoadSections()
        {
            var sections = _sectionRepository.GetAllSections();

            dgvSections.DataSource = null;
            dgvSections.AutoGenerateColumns = true;
            dgvSections.DataSource = sections;

            if (dgvSections.Columns["SectionId"] != null)
                dgvSections.Columns["SectionId"].Visible = false;

            dgvSections.Columns["SectionName"].HeaderText = "Section";
            dgvSections.Columns["GradeLevel"].HeaderText = "Grade Level";
            dgvSections.Columns["SchoolYear"].HeaderText = "School Year";
            dgvSections.Columns["Capacity"].HeaderText = "Capacity";
            dgvSections.Columns["EnrolledCount"].HeaderText = "Enrolled Students";
            dgvSections.Columns["AvailableCapacity"].HeaderText = "Available Slots";
            dgvSections.Columns["IsFull"].HeaderText = "Full";
            dgvSections.Columns["IsActive"].HeaderText = "Status";
            dgvSections.Columns["DisplayText"].Visible = false;

            dgvSections.Refresh();
        }

        // DISPLAY ACTIVE / INACTIVE
        private void dgvSections_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSections.Columns[e.ColumnIndex].Name == "IsActive")
            {
                if (e.Value != null)
                {
                    int active = Convert.ToInt32(e.Value);

                    e.Value = active == 1 ? "Active" : "Inactive";
                    e.FormattingApplied = true;
                }
            }
        }

        // ADD SECTION
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSectionName.Text) ||
                string.IsNullOrWhiteSpace(cbGradeLevel.Text) ||
                string.IsNullOrWhiteSpace(txtSchoolYear.Text))
            {
                MessageBox.Show("Please complete all section details.");
                return;
            }

            Section section = new Section
            {
                SectionName = txtSectionName.Text.Trim(),
                GradeLevel = cbGradeLevel.Text,
                SchoolYear = txtSchoolYear.Text.Trim(),
                Capacity = (int)nudCapacity.Value,
                IsActive = 1
            };

            try
            {
                if (_sectionRepository.AddSection(section))
                {
                    MessageBox.Show("Section saved successfully!");
                    LoadSections();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Section was not saved.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // UPDATE SECTION
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSectionId == 0)
            {
                MessageBox.Show("Please select a section first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSectionName.Text) ||
                string.IsNullOrWhiteSpace(cbGradeLevel.Text) ||
                string.IsNullOrWhiteSpace(txtSchoolYear.Text))
            {
                MessageBox.Show("Please complete all section details.");
                return;
            }

            Section section = new Section
            {
                SectionId = selectedSectionId,
                SectionName = txtSectionName.Text.Trim(),
                GradeLevel = cbGradeLevel.Text,
                SchoolYear = txtSchoolYear.Text.Trim(),
                Capacity = (int)nudCapacity.Value,
                IsActive = selectedSectionIsActive ? 1 : 0
            };

            try
            {
                if (_sectionRepository.UpdateSection(section))
                {
                    MessageBox.Show("Section updated successfully!");
                    LoadSections();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("No section was updated.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update section: " + ex.Message);
            }
        }

        // DEACTIVATE / REACTIVATE SECTION
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSectionId == 0)
            {
                MessageBox.Show("Please select a section first.");
                return;
            }

            int studentCount =
                _sectionRepository.GetStudentCount(selectedSectionId);

            string action = selectedSectionIsActive
                ? "deactivate"
                : "reactivate";

            string message = selectedSectionIsActive
                ? "Are you sure you want to deactivate this section?\n\n" +
                  "Currently enrolled students: " + studentCount +
                  "\nExisting enrollment records will be preserved."
                : "Are you sure you want to reactivate this section?";

            if (MessageBox.Show(
                message,
                "Confirm " + action,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            bool success = selectedSectionIsActive
                ? _sectionRepository.DeactivateSection(selectedSectionId)
                : _sectionRepository.ReactivateSection(selectedSectionId);

            if (success)
            {
                MessageBox.Show("Section " + action + "d successfully!");
                LoadSections();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Unable to " + action + " section.");
            }
        }

        // CLEAR
        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedSectionId = 0;
            selectedSectionIsActive = true;

            txtSectionName.Clear();
            cbGradeLevel.SelectedIndex = -1;
            txtSchoolYear.Clear();
            nudCapacity.Value = 40;

            dgvSections.ClearSelection();

            btnDelete.Text = "Deactivate";
        }

        // SELECT SECTION
        private void dgvSections_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSections.Rows[e.RowIndex];

            selectedSectionId =
                Convert.ToInt32(row.Cells["SectionId"].Value);

            txtSectionName.Text =
                row.Cells["SectionName"].Value.ToString();

            cbGradeLevel.Text =
                row.Cells["GradeLevel"].Value.ToString();

            txtSchoolYear.Text =
                row.Cells["SchoolYear"].Value.ToString();

            nudCapacity.Value =
                Convert.ToDecimal(row.Cells["Capacity"].Value);

            selectedSectionIsActive =
                Convert.ToInt32(row.Cells["IsActive"].Value) == 1;

            btnDelete.Text = selectedSectionIsActive
                ? "Deactivate"
                : "Reactivate";
        }

        // NAVIGATION
        private void btnHome_Click(object sender, EventArgs e)
        {
            AdminLandingPage homeForm = new AdminLandingPage();
            homeForm.Show();
            Hide();
        }

        private void btnSectionManagement_Click(object sender, EventArgs e)
        {
            SectionManagement sectionForm = new SectionManagement();
            sectionForm.Show();
            Hide();
        }

        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountADMIN studentForm =
                new SearchStudentAccountADMIN();

            studentForm.Show();
            Hide();
        }

        private void btnPaymentHistoryReceipst_Click(object sender, EventArgs e)
        {
            PaymentHistoryReceipts paymentForm =
                new PaymentHistoryReceipts();

            paymentForm.Show();
            Hide();
        }

        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            Student_InformationReport studentinfoForm =
                new Student_InformationReport();

            studentinfoForm.Show();
            Hide();
        }

        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }
    }
}
