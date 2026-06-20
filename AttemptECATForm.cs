using ECAT_Management_System.BL;
using ECAT_Management_System.DL;
using System;
using System.Windows.Forms;

namespace ECAT_Management_System
{
    public partial class AttemptECATForm : Form
    {
        private StudentBL _student;       // the logged-in student
        private int _currentIndex = 0;    

        public AttemptECATForm()
        {
            InitializeComponent();
        }

        private void btnStartExam_Click(object sender, EventArgs e)
        {
            string cnic = txtExamCnic.Text.Trim();
            int challanNo;

            // ── Basic input checks ──
            if (string.IsNullOrWhiteSpace(cnic))
            {
                MessageBox.Show("Please enter your CNIC!", "Missing Field",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExamCnic.Focus();
                return;
            }

            if (cnic.Length != 13)
            {
                MessageBox.Show("CNIC must be exactly 13 digits!", "Invalid CNIC",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExamCnic.Focus();
                return;
            }

            if (!int.TryParse(txtExamChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Please enter a valid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExamChallan.Focus();
                return;
            }

            try
            {
          
                _student = StudentDL.FindStudentByCnicAndChallan(cnic, challanNo);

                if (_student == null)
                {
                    MessageBox.Show(
                        "No student found with that CNIC and Challan Number.\n" +
                        "Please check your details and try again.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                if (_student.Status != "Submitted")
                {
                    MessageBox.Show(
                        "Your application has not been submitted yet!\n\n" +
                        "Please fill and submit your application first.",
                        "Application Not Submitted",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

             
                if (_student.Payment != "Paid")
                {
                    MessageBox.Show(
                        "Your challan fee has not been paid yet!\n\n" +
                        "Please pay the fee and ask the admin to mark it as paid.",
                        "Payment Pending",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

             
                if (_student.Attempted)
                {
                    MessageBox.Show(
                        "You have already attempted the ECAT exam.\n" +
                        "You cannot attempt it again.",
                        "Already Attempted",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

               
                QuestionDL.LoadQuestions();

                if (QuestionDL.Questions.Count == 0)
                {
                    MessageBox.Show(
                        "No questions have been added to the system yet.\n" +
                        "Please contact the admin.",
                        "No Questions Available",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

           
                _student.Score = 0;
                _currentIndex = 0;

                progressBar.Maximum = QuestionDL.Questions.Count;
                progressBar.Value = 0;

                panelLogin.Visible = false;
                panelExam.Visible = true;

                ShowQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowQuestion()
        {
            // If all questions done, finish
            if (_currentIndex >= QuestionDL.Questions.Count)
            {
                FinishExam();
                return;
            }

            QuestionBL q = QuestionDL.Questions[_currentIndex];

            // Update progress label and bar
            lblProgress.Text = "Question " + (_currentIndex + 1) +
                                 " of " + QuestionDL.Questions.Count;
            progressBar.Value = _currentIndex;

            // Show question text
            lblQuestion.Text = "Q" + (_currentIndex + 1) + ".  " + q.Question;

            // Show options
            rbA.Text = "A.   " + q.Option1;
            rbB.Text = "B.   " + q.Option2;
            rbC.Text = "C.   " + q.Option3;
            rbD.Text = "D.   " + q.Option4;

           
            rbA.Checked = false;
            rbB.Checked = false;
            rbC.Checked = false;
            rbD.Checked = false;

            // Change button text on last question
            if (_currentIndex == QuestionDL.Questions.Count - 1)
                btnNext.Text = "Finish \u2713";
            else
                btnNext.Text = "Next \u2192";
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            // Force student to pick an answer
            if (!rbA.Checked && !rbB.Checked && !rbC.Checked && !rbD.Checked)
            {
                MessageBox.Show(
                    "Please select an answer before proceeding!",
                    "No Answer Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected answer letter
            string selected;
            if (rbA.Checked) selected = "A";
            else if (rbB.Checked) selected = "B";
            else if (rbC.Checked) selected = "C";
            else selected = "D";

            // Compare with correct answer — add 1 to score if correct
            QuestionBL current = QuestionDL.Questions[_currentIndex];
            if (selected == current.CorrectOption)
                _student.Score++;

            // Move to next question
            _currentIndex++;
            ShowQuestion();
        }

     
        private void FinishExam()
        {
            try
            {
                _student.Attempted = true;
                StudentDL.UpdateApplication(_student);

                panelExam.Visible = false;

                MessageBox.Show(
                    "ECAT Exam Completed!\n\n" +
                    "Name:   " + _student.Name + "\n" +
                    "Score:  " + _student.Score + " / " + QuestionDL.Questions.Count + "\n\n" +
                    "Your result has been saved. You can view it in the Student Portal.",
                    "Exam Completed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving your result: " + ex.Message + "\n\n" +
                    "Please contact the admin.",
                    "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
       
            if (panelExam.Visible && _currentIndex < QuestionDL.Questions.Count)
            {
                DialogResult result = MessageBox.Show(
                    "The exam is still in progress!\n\n" +
                    "If you close now, your progress will NOT be saved.\n" +
                    "Are you sure you want to exit?",
                    "Exam In Progress",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // stop the form from closing
                    return;
                }
            }

            base.OnFormClosing(e);
        }
    }
}