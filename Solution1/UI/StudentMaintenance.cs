
using System;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class StudentMaintenance : Form
    {
        private readonly StudentRepository _studentRepository;
        private readonly AssessmentRepository _assessmentRepository;

        private int selectedStudentId = 0;

        public StudentMaintenance()
        {
            InitializeComponent();

            _studentRepository = new StudentRepository();
            _assessmentRepository = new AssessmentRepository();

            _studentRepository.SeedSampleStudents();

            cbGender.Items.Clear();
            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;

            // STUDENT TYPE
            cbStudentType.Items.Clear();
            cbStudentType.Items.Add("New Student");
            cbStudentType.Items.Add("Transferee");
            cbStudentType.Items.Add("Returning Student");
            cbStudentType.DropDownStyle = ComboBoxStyle.DropDownList;

            cbStudentType.SelectedIndexChanged +=
                cbStudentType_SelectedIndexChanged;

            cbStudentType.SelectedIndex = 0;

            UpdateStudentTypeFields();

            // CONNECT DROP BUTTON
            WireDropButton();

            LoadStudents();
        }

        // CONNECT DROP BUTTON AUTOMATICALLY
        private void WireDropButton()
        {
            foreach (Control control in GetAllControls(this))
            {
                Button dropButton = control as Button;

                if (dropButton != null &&
                    (dropButton.Text.Trim().Equals(
                        "DROP",
                        StringComparison.OrdinalIgnoreCase) ||
                     dropButton.Name.IndexOf(
                        "drop",
                        StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    dropButton.Click -= btnDrop_Click;
                    dropButton.Click += btnDrop_Click;
                }
            }
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control nested in GetAllControls(child))
                    yield return nested;
            }
        }

        // NAME VALIDATION
        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name.Trim(), @"^[\p{L}\s'-]+$");
        }

        // CONTACT VALIDATION
        private bool IsValidContact(string contact)
        {
            return !string.IsNullOrWhiteSpace(contact) &&
                   Regex.IsMatch(contact.Trim(), @"^[0-9]+$");
        }

        // AGE VALIDATION
        private bool IsAtLeastSixYearsOld()
        {
            DateTime birthDate = dtpDateOfBirth.Value.Date;
            DateTime today = DateTime.Today;

            if (birthDate > today)
                return false;

            return birthDate <= today.AddYears(-6);
        }

        // STUDENT TYPE FIELDS
        private void UpdateStudentTypeFields()
        {
            bool isNewStudent =
                cbStudentType.Text == "New Student";

            txtPreviousSchool.Enabled = !isNewStudent;
            txtPreviousSchoolYear.Enabled = !isNewStudent;

            if (isNewStudent)
            {
                txtPreviousSchool.Clear();
                txtPreviousSchoolYear.Clear();
            }
        }

        // STUDENT TYPE EVENT
        private void cbStudentType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UpdateStudentTypeFields();
        }

        // FORM VALIDATION
        private bool ValidateStudentForm()
        {
            if (string.IsNullOrWhiteSpace(txtLRN.Text))
            {
                MessageBox.Show("Please enter the LRN.");
                txtLRN.Focus();
                return false;
            }

            if (!IsValidName(txtLastName.Text))
            {
                MessageBox.Show("Last Name must contain letters only.");
                txtLastName.Focus();
                return false;
            }

            if (!IsValidName(txtFirstName.Text))
            {
                MessageBox.Show("First Name must contain letters only.");
                txtFirstName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtMiddleName.Text) &&
                !IsValidName(txtMiddleName.Text))
            {
                MessageBox.Show("Middle Name must contain letters only.");
                txtMiddleName.Focus();
                return false;
            }

            if (cbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender.");
                cbGender.Focus();
                return false;
            }

            if (!IsAtLeastSixYearsOld())
            {
                MessageBox.Show(
                    "Student must be at least 6 years old to register/enroll.\n\n" +
                    "Please check the Date of Birth.",
                    "Age Requirement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dtpDateOfBirth.Focus();
                return false;
            }

            if (!IsValidContact(txtContactInfo.Text))
            {
                MessageBox.Show("Contact Number must contain numbers only.");
                txtContactInfo.Focus();
                return false;
            }

            if (!IsValidName(txtGuardianName.Text))
            {
                MessageBox.Show("Guardian Name must contain letters only.");
                txtGuardianName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRelationship.Text))
            {
                MessageBox.Show("Please enter the Relationship.");
                txtRelationship.Focus();
                return false;
            }

            if (!IsValidContact(txtGuardianContactInfo.Text))
            {
                MessageBox.Show("Guardian Contact must contain numbers only.");
                txtGuardianContactInfo.Focus();
                return false;
            }

            if (cbStudentType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Student Type.");
                cbStudentType.Focus();
                return false;
            }

            if (cbStudentType.Text != "New Student")
            {
                if (string.IsNullOrWhiteSpace(txtPreviousSchool.Text))
                {
                    MessageBox.Show("Please enter the Previous School.");
                    txtPreviousSchool.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPreviousSchoolYear.Text))
                {
                    MessageBox.Show("Please enter the Previous School Year.");
                    txtPreviousSchoolYear.Focus();
                    return false;
                }
            }

            return true;
        }

        // LOAD STUDENTS
        private void LoadStudents()
        {
            try
            {
                dgvStudents.AutoGenerateColumns = true;
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = _studentRepository.GetAll();

                ApplyStudentGridDesign();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // APPLY DATAGRIDVIEW DESIGN
        private void ApplyStudentGridDesign()
        {
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvStudents.ScrollBars = ScrollBars.Both;
            dgvStudents.RowHeadersVisible = true;
            dgvStudents.RowHeadersWidth = 60;

            dgvStudents.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvStudents.ColumnHeadersHeight = 23;
            dgvStudents.RowTemplate.Height = 30;

            dgvStudents.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvStudents.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvStudents.DefaultCellStyle.SelectionBackColor =
                SystemColors.Highlight;

            dgvStudents.DefaultCellStyle.SelectionForeColor =
                SystemColors.HighlightText;

            dgvStudents.RowsDefaultCellStyle.SelectionBackColor =
                SystemColors.Highlight;

            dgvStudents.RowsDefaultCellStyle.SelectionForeColor =
                SystemColors.HighlightText;

            dgvStudents.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            dgvStudents.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            dgvStudents.GridColor = Color.LightGray;
            dgvStudents.BackgroundColor = SystemColors.Window;

            dgvStudents.AllowUserToResizeColumns = true;
            dgvStudents.AllowUserToResizeRows = false;

            CustomizeStudentGrid();
        }

        // SET COLUMN WIDTH AND HEADER
        private void SetStudentColumn(
            string columnName,
            string headerText,
            int width)
        {
            if (dgvStudents.Columns.Contains(columnName))
            {
                dgvStudents.Columns[columnName].HeaderText = headerText;
                dgvStudents.Columns[columnName].Width = width;
            }
        }

        // CUSTOMIZE STUDENT DATAGRIDVIEW
        private void CustomizeStudentGrid()
        {
            if (dgvStudents.Columns.Count == 0)
                return;

            if (dgvStudents.Columns.Contains("StudentId"))
                dgvStudents.Columns["StudentId"].Visible = false;

            if (dgvStudents.Columns.Contains("FullName"))
                dgvStudents.Columns["FullName"].Visible = false;

            SetStudentColumn("StudentType", "Student Type", 200);
            SetStudentColumn("LRN", "LRN", 120);
            SetStudentColumn("LastName", "Last Name", 185);
            SetStudentColumn("FirstName", "First Name", 188);
            SetStudentColumn("MiddleName", "Middle Name", 180);
            SetStudentColumn("Gender", "Gender", 110);
            SetStudentColumn("DateOfBirth", "Date of Birth", 150);
            SetStudentColumn("ContactNo", "Contact Number", 160);
            SetStudentColumn("GuardianName", "Guardian Name", 200);
            SetStudentColumn("Relationship", "Relationship", 150);
            SetStudentColumn("GuardianContact", "Guardian Contact", 170);
            SetStudentColumn("Address", "Address", 280);
            SetStudentColumn("PreviousSchool", "Previous School", 250);
            SetStudentColumn("PreviousSchoolYear", "Previous School Year", 180);
            SetStudentColumn("HasBirthCertificate", "Birth Certificate", 160);
            SetStudentColumn("HasGoodMoral", "Good Moral", 140);
            SetStudentColumn("HasForm138", "Form 138", 130);

            if (dgvStudents.Columns.Contains("StudentType"))
                dgvStudents.Columns["StudentType"].DisplayIndex = 0;
        }

        // GET STUDENT FROM FORM
        private Student GetStudentFromForm()
        {
            return new Student
            {
                StudentId = selectedStudentId,
                LRN = txtLRN.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),

                MiddleName =
                    string.IsNullOrWhiteSpace(txtMiddleName.Text)
                    ? null
                    : txtMiddleName.Text.Trim(),

                Gender = cbGender.Text,
                DateOfBirth = dtpDateOfBirth.Value,
                ContactNo = txtContactInfo.Text.Trim(),
                GuardianName = txtGuardianName.Text.Trim(),
                Relationship = txtRelationship.Text.Trim(),
                GuardianContact = txtGuardianContactInfo.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                StudentType = cbStudentType.Text,

                PreviousSchool =
                    cbStudentType.Text == "New Student"
                    ? null
                    : txtPreviousSchool.Text.Trim(),

                PreviousSchoolYear =
                    cbStudentType.Text == "New Student"
                    ? null
                    : txtPreviousSchoolYear.Text.Trim(),

                HasBirthCertificate = chkBirthCertificate.Checked,
                HasGoodMoral = chkGoodMoral.Checked,
                HasForm138 = chkForm138.Checked
            };
        }

        // CLEAR FORM
        private void ClearForm()
        {
            selectedStudentId = 0;

            txtLRN.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();

            cbGender.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Today;

            txtContactInfo.Clear();
            txtGuardianName.Clear();
            txtRelationship.Clear();
            txtGuardianContactInfo.Clear();
            txtAddress.Clear();

            cbStudentType.SelectedIndex = 0;

            txtPreviousSchool.Clear();
            txtPreviousSchoolYear.Clear();

            UpdateStudentTypeFields();

            chkBirthCertificate.Checked = false;
            chkGoodMoral.Checked = false;
            chkForm138.Checked = false;

            dgvStudents.ClearSelection();
        }

        // HOME
        private void btnHome_Click(object sender, EventArgs e)
        {
            RegistrarLandingPage HomeForm =
                new RegistrarLandingPage();

            HomeForm.Show();
            this.Hide();
        }

        private void btnStudentMaintenance_Click(
            object sender, EventArgs e)
        {
        }

        // STUDENT ASSESSMENT
        private void btnStudentAssesssment_Click(
            object sender, EventArgs e)
        {
            StudentAssessment StudentAssessmentForm =
                new StudentAssessment();

            StudentAssessmentForm.Show();
            this.Hide();
        }

        // SEARCH STUDENT ACCOUNT
        private void btnSearchStudentAccount_Click(
            object sender, EventArgs e)
        {
            SearchStudentAccountREG SearchStudentAccount =
                new SearchStudentAccountREG();

            SearchStudentAccount.Show();
            this.Hide();
        }

        // STUDENT INFORMATION REPORT
        private void btnStudentInformationReport_Click(
            object sender, EventArgs e)
        {
            StudentInformationReport studentInformationReportForm =
                new StudentInformationReport();

            studentInformationReportForm.Show();
            this.Hide();
        }

        // LOGOUT
        private void buttonLogOut_Click(
            object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void StudentMaintenance_Load(
            object sender, EventArgs e)
        {
        }

        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateStudentForm())
                    return;

                Student student = GetStudentFromForm();

                _studentRepository.Add(student);

                MessageBox.Show("Student added successfully!");

                LoadStudents();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        // SELECT STUDENT
        private void dgvStudents_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            selectedStudentId =
                Convert.ToInt32(row.Cells["StudentId"].Value);

            txtLRN.Text = row.Cells["LRN"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtMiddleName.Text = row.Cells["MiddleName"].Value?.ToString();

            cbGender.Text = row.Cells["Gender"].Value?.ToString();

            if (row.Cells["DateOfBirth"].Value != null)
            {
                dtpDateOfBirth.Value =
                    Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            }

            txtContactInfo.Text = row.Cells["ContactNo"].Value?.ToString();
            txtGuardianName.Text = row.Cells["GuardianName"].Value?.ToString();
            txtRelationship.Text = row.Cells["Relationship"].Value?.ToString();
            txtGuardianContactInfo.Text = row.Cells["GuardianContact"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();

            cbStudentType.Text =
                row.Cells["StudentType"].Value?.ToString()
                ?? "New Student";

            txtPreviousSchool.Text =
                row.Cells["PreviousSchool"].Value?.ToString();

            txtPreviousSchoolYear.Text =
                row.Cells["PreviousSchoolYear"].Value?.ToString();

            UpdateStudentTypeFields();

            chkBirthCertificate.Checked =
                Convert.ToBoolean(row.Cells["HasBirthCertificate"].Value);

            chkGoodMoral.Checked =
                Convert.ToBoolean(row.Cells["HasGoodMoral"].Value);

            chkForm138.Checked =
                Convert.ToBoolean(row.Cells["HasForm138"].Value);
        }

        // UPDATE STUDENT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId == 0)
                {
                    MessageBox.Show("Please select a student first.");
                    return;
                }

                if (!ValidateStudentForm())
                    return;

                Student student = GetStudentFromForm();

                _studentRepository.Update(student);

                MessageBox.Show("Student updated successfully!");

                LoadStudents();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        // DELETE STUDENT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId == 0)
                {
                    MessageBox.Show(
                        "Please select a student first.",
                        "No Student Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                bool isEnrolled =
                    _assessmentRepository.HasAnyEnrollment(selectedStudentId);

                if (isEnrolled)
                {
                    MessageBox.Show(
                        "This student cannot be deleted because the student is already enrolled.\n\n" +
                        "Enrolled student records must be maintained in the system.",
                        "Delete Restricted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _studentRepository.Delete(selectedStudentId);

                    MessageBox.Show(
                        "Student deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadStudents();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete student: " + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SEARCH STUDENT
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearchStudents.Text.Trim();

                dgvStudents.DataSource = null;

                dgvStudents.DataSource =
                    string.IsNullOrWhiteSpace(searchText)
                    ? _studentRepository.GetAll()
                    : _studentRepository.Search(searchText);

                ApplyStudentGridDesign();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // DROP ENROLLMENT
      
private void btnDrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId <= 0)
                {
                    MessageBox.Show(
                        "Please select a student from the table first.",
                        "No Student Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to drop this student's latest active enrollment?",
                    "Confirm Enrollment Drop",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                bool dropped =
                    _assessmentRepository.DropLatestEnrollment(
                        selectedStudentId);

                if (!dropped)
                {
                    MessageBox.Show(
                        "No active enrollment was found for this student.",
                        "No Active Enrollment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                MessageBox.Show(
                    "The student's enrollment has been successfully dropped. The student record and enrollment history have been preserved.",
                    "Enrollment Dropped Successfully",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStudents();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to drop the enrollment: " + ex.Message,
                    "Enrollment Drop Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(
            object sender, PaintEventArgs e)
        {
        }
    }
}
