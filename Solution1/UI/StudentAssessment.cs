
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class StudentAssessment : Form
    {
        private readonly StudentRepository _studentRepository;
        private readonly AssessmentRepository _assessmentRepository;
        private readonly SectionRepository _sectionRepository;

        private int selectedStudentId = 0;
        private string selectedEnrollmentSchoolYear = string.Empty;

        public StudentAssessment()
        {
            InitializeComponent();

            _studentRepository = new StudentRepository();
            _assessmentRepository = new AssessmentRepository();
            _sectionRepository = new SectionRepository();

            WireDropButton();
            LoadStudents();
            CustomizeStudentGrid();
            PopulateEnrollmentStatusColumn();
        }

        // CONNECT DROP BUTTON
        private void WireDropButton()
        {
            foreach (Control control in GetAllControls(this))
            {
                Button dropButton = control as Button;

                if (dropButton != null &&
                    (dropButton.Name.IndexOf(
                        "drop",
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                     dropButton.Text.Trim().Equals(
                        "DROP",
                        StringComparison.OrdinalIgnoreCase)))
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

        // DROP BUTTON
        private void btnDrop_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId <= 0)
                {
                    MessageBox.Show(
                        "Please select a student from the assessed students list first.",
                        "No Student Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string schoolYear = selectedEnrollmentSchoolYear;

                if (string.IsNullOrWhiteSpace(schoolYear))
                    schoolYear = txtSchoolYear.Text.Trim();

                if (string.IsNullOrWhiteSpace(schoolYear))
                {
                    MessageBox.Show(
                        "Please select the student's school year first.",
                        "Missing School Year",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to drop this student's enrollment for school year " + schoolYear + "?",
                    "Confirm Enrollment Drop",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                _assessmentRepository.DropEnrollment(
                    selectedStudentId,
                    schoolYear);

                MessageBox.Show(
                    "The student's enrollment has been successfully marked as DROP. The enrollment history has been preserved.",
                    "Drop Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                selectedStudentId = 0;
                selectedEnrollmentSchoolYear = string.Empty;

                LoadStudents();
                LoadAvailableSections();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to drop enrollment: " + ex.Message,
                    "Drop Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // LOAD STUDENTS AND ASSESSED STUDENTS
        private void LoadStudents()
        {
            try
            {
                // LOAD ALL STUDENTS
                dgvListofStudents.AutoGenerateColumns = true;
                dgvListofStudents.DataSource = null;
                dgvListofStudents.DataSource = _studentRepository.GetAll();

                dgvListofStudents.ReadOnly = true;
                dgvListofStudents.AllowUserToAddRows = false;
                dgvListofStudents.AllowUserToDeleteRows = false;
                dgvListofStudents.MultiSelect = false;

                dgvListofStudents.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvListofStudents.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;

                dgvListofStudents.ScrollBars = ScrollBars.Both;

                CustomizeStudentGrid();

                // LOAD ASSESSED STUDENTS
                dgvListofStudents1.AutoGenerateColumns = true;
                dgvListofStudents1.DataSource = null;
                dgvListofStudents1.DataSource =
                    _assessmentRepository.GetAssessedStudents();

                if (dgvListofStudents1.Columns["StudentId"] != null)
                    dgvListofStudents1.Columns["StudentId"].Visible = false;

                if (dgvListofStudents1.Columns["TotalFees"] != null)
                    dgvListofStudents1.Columns["TotalFees"]
                        .DefaultCellStyle.Format = "₱#,##0.00";

                if (dgvListofStudents1.Columns["Discount"] != null)
                    dgvListofStudents1.Columns["Discount"]
                        .DefaultCellStyle.Format = "₱#,##0.00";

                if (dgvListofStudents1.Columns["TotalPaid"] != null)
                    dgvListofStudents1.Columns["TotalPaid"]
                        .DefaultCellStyle.Format = "₱#,##0.00";

                if (dgvListofStudents1.Columns["Balance"] != null)
                    dgvListofStudents1.Columns["Balance"]
                        .DefaultCellStyle.Format = "₱#,##0.00";

                dgvListofStudents1.ReadOnly = true;
                dgvListofStudents1.AllowUserToAddRows = false;

                dgvListofStudents1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvListofStudents1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CUSTOMIZE STUDENT LIST
        private void CustomizeStudentGrid()
        {
            if (dgvListofStudents.Columns["StudentId"] != null)
                dgvListofStudents.Columns["StudentId"].Visible = false;

            if (dgvListofStudents.Columns["FullName"] != null)
                dgvListofStudents.Columns["FullName"].Visible = false;

            SetStudentColumn("StudentType", "Student Type", 200);
            SetStudentColumn("LRN", "LRN", 120);
            SetStudentColumn("LastName", "Last Name", 150);
            SetStudentColumn("FirstName", "First Name", 150);
            SetStudentColumn("MiddleName", "Middle Name", 140);
            SetStudentColumn("Gender", "Gender", 100);
            SetStudentColumn("DateOfBirth", "Date of Birth", 130);
            SetStudentColumn("ContactNo", "Contact Number", 150);
            SetStudentColumn("GuardianName", "Guardian Name", 180);
            SetStudentColumn("Relationship", "Relationship", 130);
            SetStudentColumn("GuardianContact", "Guardian Contact", 150);
            SetStudentColumn("Address", "Address", 280);
            SetStudentColumn("PreviousSchool", "Previous School", 250);

            SetStudentColumn(
                "PreviousSchoolYear",
                "Previous School Year",
                170
            );

            if (dgvListofStudents.Columns["StudentType"] != null)
            {
                dgvListofStudents.Columns["StudentType"].DisplayIndex = 0;
            }
        }

        // SET COLUMN HEADER AND WIDTH
        private void SetStudentColumn(
            string columnName,
            string headerText,
            int width)
        {
            if (dgvListofStudents.Columns[columnName] != null)
            {
                dgvListofStudents.Columns[columnName].HeaderText =
                    headerText;

                dgvListofStudents.Columns[columnName].Width = width;
            }
        }

        // LOAD ALL SECTIONS
        private void LoadAvailableSections()
        {
            try
            {
                string gradeLevel = cbGradelevel.Text.Trim();
                string schoolYear = txtSchoolYear.Text.Trim();

                cbSection.DataSource = null;

                if (string.IsNullOrWhiteSpace(gradeLevel) ||
                    string.IsNullOrWhiteSpace(schoolYear))
                {
                    return;
                }

                var sections = _sectionRepository.GetSectionsWithCapacity(
                    gradeLevel,
                    schoolYear
                );

                cbSection.DisplayMember = "DisplayText";
                cbSection.ValueMember = "SectionId";
                cbSection.DataSource = sections;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load sections: " + ex.Message,
                    "Section Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SEARCH STUDENTS
        private void SearchStudents()
        {
            string searchText = txtSearchStudent.Text.Trim().ToLower();

            var students = _studentRepository.GetAll();

            var filteredStudents = students
                .Where(student =>
                    (student.LRN ?? "").ToLower().Contains(searchText) ||
                    (student.FirstName ?? "").ToLower().Contains(searchText) ||
                    (student.LastName ?? "").ToLower().Contains(searchText) ||
                    (student.StudentType ?? "").ToLower().Contains(searchText))
                .ToList();

            dgvListofStudents.DataSource = null;
            dgvListofStudents.DataSource = filteredStudents;

            CustomizeStudentGrid();
            PopulateEnrollmentStatusColumn();
        }

        // CALCULATE ASSESSMENT
        private void CalculateAssessment(object sender, EventArgs e)
        {
            string gradeLevel = cbGradelevel.Text.Trim();

            decimal tuition =
                _assessmentRepository.GetTuitionFee(gradeLevel);

            decimal mandatoryFees =
                _assessmentRepository.GetMandatorySchoolFees(gradeLevel);

            string discountText = cbDiscountSchoolarship.Text
                .Replace("%", "")
                .Trim();

            decimal discountPercent = 0;
            decimal.TryParse(discountText, out discountPercent);

            decimal discount =
                _assessmentRepository.CalculateDiscount(
                    tuition,
                    discountPercent
                );

            decimal total =
                _assessmentRepository.CalculateTotalAssessment(
                    tuition,
                    mandatoryFees,
                    discount
                );

            lblTuition.Text = "₱" + tuition.ToString("N2");
            lblMandatorySchoolFees.Text =
                "₱" + mandatoryFees.ToString("N2");

            lblDiscount.Text = "₱" + discount.ToString("N2");
            lblTotalAssessment.Text = "₱" + total.ToString("N2");
        }

        // NAVIGATION
        private void btnHome_Click(object sender, EventArgs e)
        {
            RegistrarLandingPage HomeForm =
                new RegistrarLandingPage();

            HomeForm.Show();
            this.Hide();
        }

        private void btnStudentMaintenance_Click(object sender, EventArgs e)
        {
            StudentMaintenance StudentMaintenanceForm =
                new StudentMaintenance();

            StudentMaintenanceForm.Show();
            this.Hide();
        }

        private void btnStudentAssesssment_Click(object sender, EventArgs e)
        {
            StudentAssessment StudentAssessmentForm =
                new StudentAssessment();

            StudentAssessmentForm.Show();
            this.Hide();
        }

        private void btnSearchStudentAccount_Click(object sender, EventArgs e)
        {
            SearchStudentAccountREG SearchStudentAccount =
                new SearchStudentAccountREG();

            SearchStudentAccount.Show();
            this.Hide();
        }

        private void btnStudentInformationReport_Click(object sender, EventArgs e)
        {
            StudentInformationReport studentInformationReportForm =
                new StudentInformationReport();

            studentInformationReportForm.Show();
            this.Hide();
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

        // DISCOUNT CHANGED
        private void cbDiscountSchoolarship_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CalculateAssessment(sender, e);
        }

        // GRADE LEVEL CHANGED
        private void cbGradelevel_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CalculateAssessment(sender, e);
            LoadAvailableSections();
        }

        // REFRESH SECTIONS WHEN SCHOOL YEAR CHANGES
        private void txtSchoolYear_TextChanged(object sender, EventArgs e)
        {
            LoadAvailableSections();
        }

        // COMPUTE AND SAVE ASSESSMENT
        private void btnComputeSaveAssessment_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedStudentId == 0)
                {
                    MessageBox.Show("Please select a student first.");
                    return;
                }

                string gradeLevel = cbGradelevel.Text.Trim();
                string schoolYear = txtSchoolYear.Text.Trim();

                if (string.IsNullOrWhiteSpace(gradeLevel))
                {
                    MessageBox.Show("Please select a Grade Level.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(schoolYear))
                {
                    MessageBox.Show("Please enter a School Year.");
                    return;
                }

                var selectedStudent = _studentRepository.GetAll()
                    .FirstOrDefault(s => s.StudentId == selectedStudentId);

                if (selectedStudent == null)
                {
                    MessageBox.Show("Student record not found.");
                    return;
                }

                List<string> missingRequirements =
                    new List<string>();

                if (!selectedStudent.HasForm138)
                {
                    missingRequirements.Add("Form 138");
                }

                if (missingRequirements.Count > 0)
                {
                    MessageBox.Show(
                        "Enrollment cannot continue because the following requirements are missing:\n\n" +
                        string.Join("\n", missingRequirements.Select(
                            item => "• " + item)) +
                        "\n\nPlease complete the requirements in Student Maintenance.",
                        "Incomplete Requirements",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // CHECK EXISTING ENROLLMENT
                if (_assessmentRepository.HasEnrollment(
                    selectedStudentId, schoolYear))
                {
                    MessageBox.Show(
                        "This student is already enrolled and assessed for this school year."
                    );

                    return;
                }

                // CALCULATE FEES
                decimal tuition =
                    _assessmentRepository.GetTuitionFee(gradeLevel);

                decimal mandatoryFees =
                    _assessmentRepository.GetMandatorySchoolFees(gradeLevel);

                string discountText = cbDiscountSchoolarship.Text
                    .Replace("%", "")
                    .Trim();

                decimal discountPercent = 0;
                decimal.TryParse(discountText, out discountPercent);

                decimal discount =
                    _assessmentRepository.CalculateDiscount(
                        tuition,
                        discountPercent
                    );

                decimal total =
                    _assessmentRepository.CalculateTotalAssessment(
                        tuition,
                        mandatoryFees,
                        discount
                    );

                // CHECK SELECTED SECTION
                if (cbSection.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Section.");
                    return;
                }

                Section selectedSection =
                    cbSection.SelectedItem as Section;

                if (selectedSection == null)
                {
                    MessageBox.Show("Invalid section selection.");
                    return;
                }

                if (selectedSection.IsFull)
                {
                    MessageBox.Show(
                        "This section is already FULL. Please select another section.",
                        "Section Full",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                int sectionId = selectedSection.SectionId;

                // SAVE ENROLLMENT AND ASSESSMENT
                _assessmentRepository.CreateEnrollmentAndAssessment(
                    selectedStudentId,
                    sectionId,
                    schoolYear,
                    total,
                    discount
                );

                // UPDATE ASSESSMENT LABELS
                lblTuition.Text = "₱" + tuition.ToString("N2");

                lblMandatorySchoolFees.Text =
                    "₱" + mandatoryFees.ToString("N2");

                lblDiscount.Text = "₱" + discount.ToString("N2");

                lblTotalAssessment.Text =
                    "₱" + total.ToString("N2");

                MessageBox.Show(
                    "Assessment and enrollment saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // REFRESH STUDENT AND SECTION LISTS
                LoadStudents();
                LoadAvailableSections();

                selectedStudentId = 0;
                selectedEnrollmentSchoolYear = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save assessment: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECT STUDENT// DISPLAY ENROLLMENT STATUS IN STUDENT INFORMATION GRID
        private void PopulateEnrollmentStatusColumn()
        {
            if (dgvListofStudents.Columns["EnrollmentStatus"] == null)
            {
                DataGridViewTextBoxColumn statusColumn =
                    new DataGridViewTextBoxColumn();

                statusColumn.Name = "EnrollmentStatus";
                statusColumn.HeaderText = "Enrollment Status";
                statusColumn.ReadOnly = true;
                statusColumn.Width = 140;

                dgvListofStudents.Columns.Add(statusColumn);
            }

            foreach (DataGridViewRow row in dgvListofStudents.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["StudentId"].Value == null)
                    continue;

                int studentId = Convert.ToInt32(
                    row.Cells["StudentId"].Value);

                row.Cells["EnrollmentStatus"].Value =
                    _assessmentRepository.GetLatestEnrollmentStatus(studentId);
            }
        }
        private void dgvListofStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedStudentId = Convert.ToInt32(
                    dgvListofStudents.Rows[e.RowIndex]
                    .Cells["StudentId"].Value
                );

                selectedEnrollmentSchoolYear = string.Empty;

                MessageBox.Show("Student selected successfully.");
            }
        }

        // SELECT ASSESSED STUDENT
        private void dgvListofStudents1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedStudentId = Convert.ToInt32(
                    dgvListofStudents1.Rows[e.RowIndex]
                    .Cells["StudentId"].Value
                );

                selectedEnrollmentSchoolYear = Convert.ToString(
                    dgvListofStudents1.Rows[e.RowIndex]
                    .Cells["SchoolYear"].Value
                );
            }
        }

        // FIND STUDENT
        private void btnFindStudent_Click(object sender, EventArgs e)
        {
            SearchStudents();
        }
    }
}
