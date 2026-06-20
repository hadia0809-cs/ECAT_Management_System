using System;
using System.Drawing;
using System.Windows.Forms;
using ECAT_Management_System.BL;
using ECAT_Management_System.DL;
using ECAT_Management_System.UI;

namespace ECAT_Management_System
{
    public partial class StudentForm : Form
    {
        private StudentBL _appStudent; 

        public StudentForm()
        {
            InitializeComponent();

            btnNavChallan.Click += new EventHandler(btnNavChallan_Click);
            btnNavPayment.Click += new EventHandler(btnNavPayment_Click);
            btnNavFillApp.Click += new EventHandler(btnNavFillApp_Click);
            btnNavAppStatus.Click += new EventHandler(btnNavAppStatus_Click);
            btnNavAttempt.Click += new EventHandler(btnNavAttempt_Click);
            btnNavResult.Click += new EventHandler(btnNavResult_Click);
            btnNavBack.Click += new EventHandler(btnNavBack_Click);

            btnGenerateChallan.Click += new EventHandler(btnGenerateChallan_Click);
            btnCheckPayment.Click += new EventHandler(btnCheckPayment_Click);
            btnFindStudent.Click += new EventHandler(btnFindStudent_Click);
            btnCheckStatus.Click += new EventHandler(btnCheckStatus_Click);
            btnGetResult.Click += new EventHandler(btnGetResult_Click);

            // Show the challan panel first by default
            ShowPanel(null); // all hidden except the default content in panel1
        }

        // ==================== NAVIGATION ====================

        private void ShowPanel(Panel target)
        {
            // Hide all overlay panels
            panelPayment.Visible = false;
            panelAppStatus.Visible = false;
            panelFillApp.Visible = false;
            panelResultBox.Visible = false;
            panel2.Visible = false;

            // Hide the default challan controls in panel1
            // (they live directly in panel1, not in a sub-panel)
            lbltitle.Visible = true;
            lblName.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            txtChallanName.Visible = true;
            txtChallanCnic.Visible = true;
            btnGenerateChallan.Visible = true;

            if (target != null)
            {
                // If showing another panel, hide the challan controls
                lbltitle.Visible = false;
                lblName.Visible = false;
                label1.Visible = false;
                label2.Visible = false;
                txtChallanName.Visible = false;
                txtChallanCnic.Visible = false;
                btnGenerateChallan.Visible = false;

                target.Visible = true;
            }
        }

        private void btnNavChallan_Click(object sender, EventArgs e)
        {
            ShowPanel(null); // show default challan view in panel1
        }

        private void btnNavPayment_Click(object sender, EventArgs e)
        {
            ShowPanel(panelPayment);
        }

        private void btnNavFillApp_Click(object sender, EventArgs e)
        {
            ShowPanel(panelFillApp);
        }

        private void btnNavAppStatus_Click(object sender, EventArgs e)
        {
            ShowPanel(panelAppStatus);
        }

        private void btnNavAttempt_Click(object sender, EventArgs e)
        {
            AttemptECATForm examForm = new AttemptECATForm();
            examForm.ShowDialog();
        }

        private void btnNavResult_Click(object sender, EventArgs e)
        {
            ShowPanel(panel2);
            panelResultBox.Visible = false;  // reset result box on each visit
            txtResultCnic.Clear();
            txtResultChallan.Clear();
            lblResName.Text = "Full Name:";
            lblResFather.Text = "Father Name:";
            lblResScore.Text = "Score:";
        }

        private void btnNavBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ==================== GENERATE CHALLAN ====================

        private void btnGenerateChallan_Click(object sender, EventArgs e)
        {
            string name = txtChallanName.Text.Trim();
            string cnic = txtChallanCnic.Text.Trim();

            if (!ValidationUtility.ValidName(name))
            {
                MessageBox.Show("Name must contain letters and spaces only!", "Invalid Name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtChallanName.Focus();
                return;
            }

            if (!ValidationUtility.ValidCnic(cnic))
            {
                MessageBox.Show("CNIC must be exactly 13 digits!", "Invalid CNIC",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtChallanCnic.Focus();
                return;
            }

            try
            {
                int challanNo = ChallanDL.GetNextChallanNumber();
                StudentBL student = new StudentBL(name, cnic, challanNo);
                StudentDL.AddStudent(student);

                int studentId = StudentDL.GetStudentIdByCnic(cnic);
                if (studentId == -1)
                {
                    MessageBox.Show("Error generating challan. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ChallanDL.CreateChallan(studentId, challanNo);

                MessageBox.Show(
                    "Challan Generated Successfully!\n\n" +
                    "Name:       " + name + "\n" +
                    "CNIC:       " + cnic + "\n" +
                    "Challan No: " + challanNo + "\n\n" +
                    "Please note your Challan No for future use!",
                    "Challan Generated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtChallanName.Clear();
                txtChallanCnic.Clear();
                txtChallanName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== VIEW PAYMENT STATUS ====================

        private void btnCheckPayment_Click(object sender, EventArgs e)
        {
            string cnic = txtCheckCnic.Text.Trim();
            int challanNo;

            if (string.IsNullOrWhiteSpace(cnic))
            {
                MessageBox.Show("Please enter your CNIC!", "Missing Field",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCheckCnic.Focus();
                return;
            }

            if (!int.TryParse(txtCheckChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Please enter a valid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCheckChallan.Focus();
                return;
            }

            try
            {
                string status = ChallanDL.GetPaymentStatus(cnic, challanNo);

                if (status == null || status == "")
                {
                    lblPaymentResult.Text = "Student not found!";
                    lblPaymentResult.ForeColor = Color.Red;
                }
                else
                {
                    lblPaymentResult.Text = "Payment Status:  " + status;
                    lblPaymentResult.ForeColor = (status == "Paid") ? Color.LimeGreen : Color.OrangeRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== FILL APPLICATION ====================

        private void btnFindStudent_Click(object sender, EventArgs e)
        {
            // textBox2 = Challan input, textBox1 = CNIC input (as named in designer)
            string cnic = textBox1.Text.Trim();
            int challanNo;

            if (!ValidationUtility.ValidCnic(cnic))
            {
                MessageBox.Show("Please enter a valid 13-digit CNIC!", "Invalid CNIC",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (!int.TryParse(textBox2.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Please enter a valid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            try
            {
                _appStudent = StudentDL.FindStudentByCnicAndChallan(cnic, challanNo);

                if (_appStudent == null)
                {
                    MessageBox.Show(
                        "No student found with that CNIC and Challan Number.\n" +
                        "Please generate a challan first!",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pre-fill fields with existing data
                txtAppName.Text = _appStudent.Name;
                txtAppFather.Text = _appStudent.FatherName;
                txtAppDob.Text = _appStudent.Dob;
                txtAppMatric.Text = _appStudent.Matric;
                txtAppInter.Text = _appStudent.Inter;
                txtAppEmail.Text = _appStudent.Email;

                // Set ComboBox selections
                if (!string.IsNullOrWhiteSpace(_appStudent.Gender))
                    cboAppGender.SelectedItem = _appStudent.Gender;

                MessageBox.Show(
                    "Student found! Please fill in all details and click Submit Application.",
                    "Student Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NOTE: btnSubmitApp is not in the designer — you need to add it.
        // If you add a Submit button to groupBox1, wire it here:
        private void btnSubmitApp_Click(object sender, EventArgs e)
        {
            if (_appStudent == null)
            {
                MessageBox.Show("Please find your student record first using CNIC and Challan!",
                    "No Student Loaded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Validate all fields ──

            if (!ValidationUtility.ValidName(txtAppName.Text.Trim()))
            {
                MessageBox.Show("Full Name must contain letters and spaces only!", "Invalid Name");
                txtAppName.Focus(); return;
            }

            if (!ValidationUtility.ValidName(txtAppFather.Text.Trim()))
            {
                MessageBox.Show("Father Name must contain letters and spaces only!", "Invalid Name");
                txtAppFather.Focus(); return;
            }

            if (!ValidationUtility.ValidDob(txtAppDob.Text.Trim()))
            {
                MessageBox.Show("Invalid Date of Birth! Use format DD/MM/YYYY", "Invalid DOB");
                txtAppDob.Focus(); return;
            }

            if (cboAppGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your gender!", "Missing Field");
                cboAppGender.Focus(); return;
            }

            if (!ValidationUtility.ValidMarks(txtAppMatric.Text.Trim()))
            {
                MessageBox.Show("Invalid Matric marks! Use format: obtained/total  e.g. 900/1100", "Invalid Marks");
                txtAppMatric.Focus(); return;
            }

            if (!ValidationUtility.ValidMarks(txtAppInter.Text.Trim()))
            {
                MessageBox.Show("Invalid Inter marks! Use format: obtained/total  e.g. 450/550", "Invalid Marks");
                txtAppInter.Focus(); return;
            }

            if (!ValidationUtility.ValidEmail(txtAppEmail.Text.Trim()))
            {
                MessageBox.Show("Invalid email! Email must contain @gmail and .com", "Invalid Email");
                txtAppEmail.Focus(); return;
            }

            // ── All valid — save to DB ──

            try
            {
                _appStudent.Name = txtAppName.Text.Trim();
                _appStudent.FatherName = txtAppFather.Text.Trim();
                _appStudent.Dob = txtAppDob.Text.Trim();
                _appStudent.Gender = cboAppGender.SelectedItem.ToString();
                _appStudent.Matric = txtAppMatric.Text.Trim();
                _appStudent.Inter = txtAppInter.Text.Trim();
                _appStudent.Email = txtAppEmail.Text.Trim();
                _appStudent.Status = "Submitted";

                StudentDL.UpdateApplication(_appStudent);

                MessageBox.Show("Application submitted successfully!", "Submitted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear all fields
                _appStudent = null;
                textBox1.Clear(); textBox2.Clear();
                txtAppName.Clear(); txtAppFather.Clear();
                txtAppDob.Clear(); txtAppMatric.Clear();
                txtAppInter.Clear(); txtAppEmail.Clear();
                cboAppGender.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== APPLICATION STATUS ====================

        private void btnCheckStatus_Click(object sender, EventArgs e)
        {
            string cnic = txtStatusCnic.Text.Trim();
            int challanNo;

            if (string.IsNullOrWhiteSpace(cnic))
            {
                MessageBox.Show("Please enter your CNIC!", "Missing Field",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStatusCnic.Focus();
                return;
            }

            if (!int.TryParse(txtStatusChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Please enter a valid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStatusChallan.Focus();
                return;
            }

            try
            {
                StudentBL student = StudentDL.FindStudentByCnicAndChallan(cnic, challanNo);

                if (student == null)
                {
                    lblStatusResult.Text = "Student not found!";
                    lblStatusResult.ForeColor = Color.Red;
                }
                else
                {
                    lblStatusResult.Text = "Application Status:  " + student.Status;
                    lblStatusResult.ForeColor = (student.Status == "Submitted") ? Color.Green : Color.OrangeRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== VIEW RESULT ====================

        private void btnGetResult_Click(object sender, EventArgs e)
        {
            string cnic = txtResultCnic.Text.Trim();
            int challanNo;

            if (string.IsNullOrWhiteSpace(cnic))
            {
                MessageBox.Show("Please enter your CNIC!", "Missing Field",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResultCnic.Focus();
                return;
            }

            if (!int.TryParse(txtResultChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Please enter a valid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResultChallan.Focus();
                return;
            }

            try
            {
                QuestionDL.LoadQuestions();
                StudentBL student = StudentDL.FindStudentByCnicAndChallan(cnic, challanNo);

                if (student == null)
                {
                    panelResultBox.Visible = false;
                    MessageBox.Show("No student found with that CNIC and Challan Number.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!student.Attempted)
                {
                    panelResultBox.Visible = false;
                    MessageBox.Show("You have not attempted the ECAT exam yet.", "Not Attempted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Populate labels
                lblResName.Text = "Full Name:       " + student.Name;
                lblResFather.Text = "Father Name:  " + student.FatherName;
                lblResScore.Text = "Score:   " + student.Score + " / " + QuestionDL.Questions.Count;

                lblResScore.Font = new Font("Microsoft Sans Serif", 13F, FontStyle.Bold);
                lblResScore.ForeColor = Color.Green;

                // Show result box — panel2 stays visible, result box appears inside it
                panelResultBox.Visible = true;
                panelResultBox.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtChallanName_TextChanged(object sender, EventArgs e)
        {

        }

        private void StudentForm_Load(object sender, EventArgs e)
        {

        }
    }
}