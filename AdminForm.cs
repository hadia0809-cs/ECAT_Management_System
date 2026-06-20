using ECAT_Management_System.BL;
using ECAT_Management_System.DL;
using ECAT_Management_System.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECAT_Management_System
{
    public partial class AdminForm : Form
    {
        private int _selectedCentreId = -1;
        private int _selectedQuestionId = -1;
        public AdminForm()
        {
            InitializeComponent();
        }
        private void StyleGrid(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnLoadStudents_Click(object sender, EventArgs e)
        {
            try
            {
                dgvStudents.Columns.Clear();
                dgvStudents.Columns.Add("Name", "Name");
                dgvStudents.Columns.Add("CNIC", "CNIC");
                dgvStudents.Columns.Add("Challan", "Challan No");
                dgvStudents.Columns.Add("Payment", "Payment");
                dgvStudents.Columns.Add("Status", "Application");
                dgvStudents.Columns.Add("Program", "Program");

                dgvStudents.Columns["Name"].Width = 160;
                dgvStudents.Columns["CNIC"].Width = 130;
                dgvStudents.Columns["Challan"].Width = 85;
                dgvStudents.Columns["Payment"].Width = 90;
                dgvStudents.Columns["Status"].Width = 120;
                dgvStudents.Columns["Program"].Width = 100;
                StyleGrid(dgvStudents);

                dgvStudents.Rows.Clear();
                List<StudentBL> students = StudentDL.GetAllStudents();

                foreach (StudentBL s in students)
                {
                    if (!string.IsNullOrWhiteSpace(s.Name))
                    {
                        int i = dgvStudents.Rows.Add(s.Name, s.CNIC,
                            s.Challan == 0 ? "N/A" : s.Challan.ToString(),
                            s.Payment, s.Status, s.Program);

                        if (s.Payment == "Paid")
                            dgvStudents.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 218);
                        else
                            dgvStudents.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                    }
                }

                MessageBox.Show($"Loaded {dgvStudents.Rows.Count} students.", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchCnic_Click(object sender, EventArgs e)
        {
            string cnic = Microsoft.VisualBasic.Interaction.InputBox(
               "Enter CNIC to search (13 digits):", "Search by CNIC");
            if (string.IsNullOrWhiteSpace(cnic)) return;

            try
            {
                dgvStudents.Columns.Clear();
                dgvStudents.Columns.Add("Name", "Name");
                dgvStudents.Columns.Add("CNIC", "CNIC");
                dgvStudents.Columns.Add("Challan", "Challan No");
                dgvStudents.Columns.Add("Payment", "Payment");
                dgvStudents.Columns.Add("Status", "Application");
                StyleGrid(dgvStudents);

                dgvStudents.Rows.Clear();
                List<StudentBL> results = StudentDL.FindStudentsByCnic(cnic);

                if (results.Count == 0)
                {
                    MessageBox.Show("No student found with CNIC: " + cnic, "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (StudentBL s in results)
                    dgvStudents.Rows.Add(s.Name, s.CNIC, s.Challan, s.Payment, s.Status);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTotalChallans_Click(object sender, EventArgs e)
        {
            try
            {
                int total = StudentDL.GetTotalChallansGenerated();
                MessageBox.Show("Total Challans Generated: " + total, "Total Challans",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            string cnic = txtPayCnic.Text.Trim();

            if (!ValidationUtility.ValidCnic(cnic))
            {
                MessageBox.Show("CNIC must be exactly 13 digits!", "Invalid CNIC",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int challanNo;
            if (!int.TryParse(txtPayChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Invalid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool result = ChallanDL.MarkPaid(cnic, challanNo);
                if (result)
                {
                    MessageBox.Show("Payment marked as Paid!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPayCnic.Clear();
                    txtPayChallan.Clear();
                }
                else
                    MessageBox.Show("Student not found with that CNIC and Challan!", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            int challanNo;
            if (!int.TryParse(txtApproveChallan.Text.Trim(), out challanNo))
            {
                MessageBox.Show("Invalid Challan Number!", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool result = ChallanDL.ApprovePayment(challanNo);
                if (result)
                {
                    MessageBox.Show("Payment Approved!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtApproveChallan.Clear();
                }
                else
                    MessageBox.Show("Challan not found!", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPending.Columns.Clear();
                dgvPending.Columns.Add("Name", "Name");
                dgvPending.Columns.Add("CNIC", "CNIC");
                dgvPending.Columns.Add("Challan", "Challan No");
                dgvPending.Columns.Add("Status", "Payment Status");
                StyleGrid(dgvPending);

                dgvPending.Rows.Clear();
                List<StudentBL> pending = StudentDL.GetPendingPayments();

                foreach (StudentBL s in pending)
                    dgvPending.Rows.Add(s.Name, s.CNIC, s.Challan, s.Payment);

                if (pending.Count == 0)
                    MessageBox.Show("No pending payments!", "All Clear",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadSeats_Click(object sender, EventArgs e)
        {
            try
            {
                CentreDL.LoadCentreDetails();

                dgvSeats.Columns.Clear();
                dgvSeats.Columns.Add("CentreId", "ID");
                dgvSeats.Columns.Add("Centre", "Centre Name");
                dgvSeats.Columns.Add("Total", "Total Seats");
                dgvSeats.Columns.Add("Filled", "Filled Seats");
                dgvSeats.Columns.Add("Available", "Available");
                StyleGrid(dgvSeats);

                dgvSeats.Columns["CentreId"].Width = 40;
                dgvSeats.Columns["Centre"].Width = 150;

                dgvSeats.Rows.Clear();
                foreach (CentreBL c in CentreDL.Centres)
                    dgvSeats.Rows.Add(c.CentreId, c.CentreName,
                        c.TotalSeats, c.FilledSeats, c.GetAvailableSeats());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSeats_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dgvSeats_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSeats.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSeats.SelectedRows[0];
                _selectedCentreId = Convert.ToInt32(row.Cells["CentreId"].Value);
                lblSelectedCentre.Text = row.Cells["Centre"].Value.ToString();
                nudSeats.Maximum = Convert.ToInt32(row.Cells["Total"].Value);
                nudSeats.Value = Convert.ToInt32(row.Cells["Filled"].Value);
            }
        }

        private void btnUpdateSeats_Click(object sender, EventArgs e)
        {
            if (_selectedCentreId == -1)
            {
                MessageBox.Show("Please select a centre from the grid!", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CentreDL.UpdateFilledSeats(_selectedCentreId, (int)nudSeats.Value);
                MessageBox.Show("Seats updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoadSeats_Click(sender, e); // refresh grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadQuestions_Click(object sender, EventArgs e)
        {
            try
            {
                QuestionDL.LoadQuestions();

                dgvQuestions.Columns.Clear();
                dgvQuestions.Columns.Add("QId", "ID");
                dgvQuestions.Columns.Add("Question", "Question");
                dgvQuestions.Columns.Add("Correct", "Answer");
                StyleGrid(dgvQuestions);

                dgvQuestions.Columns["QId"].Width = 40;
                dgvQuestions.Columns["Question"].Width = 270;
                dgvQuestions.Columns["Correct"].Width = 55;

                dgvQuestions.Rows.Clear();
                foreach (QuestionBL q in QuestionDL.Questions)
                    dgvQuestions.Rows.Add(q.QuestionId, q.Question, q.CorrectOption);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvQuestions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvQuestions.SelectedRows.Count > 0)
            {
                _selectedQuestionId = Convert.ToInt32(dgvQuestions.SelectedRows[0].Cells["QId"].Value);
                foreach (QuestionBL q in QuestionDL.Questions)
                {
                    if (q.QuestionId == _selectedQuestionId)
                    {
                        txtQuestion.Text = q.Question;
                        txtopt1.Text = q.Option1;
                        txtopt2.Text = q.Option2;
                        txtopt3.Text = q.Option3;
                        txtopt4.Text = q.Option4;
                        cboCorrect.SelectedItem = q.CorrectOption;
                        break;
                    }
                }
            }
        }
        private bool ValidateQuestionFields()
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Text)) { MessageBox.Show("Enter question text!"); return false; }
            if (string.IsNullOrWhiteSpace(txtopt1.Text)) { MessageBox.Show("Enter Option A!"); return false; }
            if (string.IsNullOrWhiteSpace(txtopt2.Text)) { MessageBox.Show("Enter Option B!"); return false; }
            if (string.IsNullOrWhiteSpace(txtopt3.Text)) { MessageBox.Show("Enter Option C!"); return false; }
            if (string.IsNullOrWhiteSpace(txtopt4.Text)) { MessageBox.Show("Enter Option D!"); return false; }
            if (cboCorrect.SelectedIndex == -1) { MessageBox.Show("Select correct option!"); return false; }
            return true;
        }

        private void ClearQuestionFields()
        {
            txtQuestion.Clear();
            txtopt1.Clear(); txtopt2.Clear(); txtopt3.Clear(); txtopt4.Clear();
            cboCorrect.SelectedIndex = -1;
        }

        private void btnAddQ_Click(object sender, EventArgs e)
        {
            if (!ValidateQuestionFields()) return;
            if (QuestionDL.Questions.Count >= QuestionDL.MaxQuestions)
            {
                MessageBox.Show("Max 20 questions allowed!", "Limit Reached",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                QuestionDL.AddQuestion(new QuestionBL(
                    txtQuestion.Text.Trim(), txtopt1.Text.Trim(), txtopt2.Text.Trim(),
                    txtopt3.Text.Trim(), txtopt4.Text.Trim(), cboCorrect.SelectedItem.ToString()));

                MessageBox.Show("Question added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoadQuestions_Click(sender, e);
                ClearQuestionFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearQ_Click(object sender, EventArgs e)
        {
            ClearQuestionFields();
            _selectedQuestionId = -1;
        }

        private void btnUpdateQ_Click(object sender, EventArgs e)
        {
            if (_selectedQuestionId == -1) { MessageBox.Show("Select a question from the list!"); return; }
            if (!ValidateQuestionFields()) return;

            try
            {
                QuestionDL.UpdateQuestion(_selectedQuestionId, new QuestionBL(
                    _selectedQuestionId,
                    txtQuestion.Text.Trim(), txtopt1.Text.Trim(), txtopt2.Text.Trim(),
                    txtopt3.Text.Trim(), txtopt4.Text.Trim(), cboCorrect.SelectedItem.ToString()));

                MessageBox.Show("Question updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoadQuestions_Click(sender, e);
                ClearQuestionFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_selectedQuestionId == -1) { MessageBox.Show("Select a question from the list!"); return; }
            if (!ValidateQuestionFields()) return;

            try
            {
                QuestionDL.UpdateQuestion(_selectedQuestionId, new QuestionBL(
                    _selectedQuestionId,
                    txtQuestion.Text.Trim(), txtopt1.Text.Trim(), txtopt2.Text.Trim(),
                    txtopt3.Text.Trim(), txtopt4.Text.Trim(), cboCorrect.SelectedItem.ToString()));

                MessageBox.Show("Question updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoadQuestions_Click(sender, e);
                ClearQuestionFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadScores_Click(object sender, EventArgs e)
        {
            try
            {
                dgvScores.Columns.Clear();
                dgvScores.Columns.Add("Name", "Student Name");
                dgvScores.Columns.Add("CNIC", "CNIC");
                dgvScores.Columns.Add("Score", "Score");
                StyleGrid(dgvScores);

                dgvScores.Columns["Name"].Width = 200;
                dgvScores.Columns["CNIC"].Width = 140;
                dgvScores.Columns["Score"].Width = 80;

                dgvScores.Rows.Clear();
                List<StudentBL> students = StudentDL.GetStudentsWithScores();

                foreach (StudentBL s in students)
                    dgvScores.Rows.Add(s.Name, s.CNIC, s.Score);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
