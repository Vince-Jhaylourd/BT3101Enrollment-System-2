
using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class StudentMaintenance : Form
    {
        private readonly StudentRepository _studentRepository;
        private int selectedStudentId = 0;

        public StudentMaintenance()
        {
            InitializeComponent();

            _studentRepository = new StudentRepository();

            _studentRepository.SeedSampleStudents();

            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadStudents();
        }

        // NAME VALIDATION
        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(
                       name.Trim(),
                       @"^[\p{L}\s'-]+$"
                   );
        }

        // CONTACT VALIDATION
        private bool IsValidContact(string contact)
        {
            return !string.IsNullOrWhiteSpace(contact) &&
                   Regex.IsMatch(contact.Trim(), @"^[0-9]+$");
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

            // MIDDLE NAME IS OPTIONAL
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

                dgvStudents.ReadOnly = true;
                dgvStudents.AllowUserToAddRows = false;

                dgvStudents.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvStudents.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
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

                MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                    ? null
                    : txtMiddleName.Text.Trim(),

                Gender = cbGender.Text,
                DateOfBirth = dtpDateOfBirth.Value,
                ContactNo = txtContactInfo.Text.Trim(),
                GuardianName = txtGuardianName.Text.Trim(),
                Relationship = txtRelationship.Text.Trim(),
                GuardianContact = txtGuardianContactInfo.Text.Trim(),
                Address = txtAddress.Text.Trim(),

                // DOCUMENT REQUIREMENTS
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

            // CLEAR DOCUMENT CHECKBOXES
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

        private void btnStudentMaintenance_Click(object sender, EventArgs e)
        {
        }

        // STUDENT ASSESSMENT
        private void btnStudentAssesssment_Click(object sender, EventArgs e)
        {
            StudentAssessment StudentAssessmentForm =
                new StudentAssessment();

            StudentAssessmentForm.Show();
            this.Hide();
        }

        // SEARCH STUDENT ACCOUNT
        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountREG SearchStudentAccount =
                new SearchStudentAccountREG();

            SearchStudentAccount.Show();
            this.Hide();
        }

        // STUDENT INFORMATION REPORT
        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            StudentInformationReport studentInformationReportForm =
                new StudentInformationReport();

            studentInformationReportForm.Show();
            this.Hide();
        }

        // LOGOUT
        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Restart();
            }

            this.Hide();
        }

        private void StudentMaintenance_Load(object sender, EventArgs e)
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

            txtContactInfo.Text =
                row.Cells["ContactNo"].Value?.ToString();

            txtGuardianName.Text =
                row.Cells["GuardianName"].Value?.ToString();

            txtRelationship.Text =
                row.Cells["Relationship"].Value?.ToString();

            txtGuardianContactInfo.Text =
                row.Cells["GuardianContact"].Value?.ToString();

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString();

            // RESTORE DOCUMENT CHECKBOXES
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
                    MessageBox.Show("Please select a student first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    _studentRepository.Delete(selectedStudentId);

                    MessageBox.Show("Student deleted successfully!");

                    LoadStudents();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
