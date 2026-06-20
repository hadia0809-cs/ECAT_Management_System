namespace ECAT_Management_System
{
    partial class AttemptECATForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Declare all controls ──
            this.panelLogin = new System.Windows.Forms.Panel();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblCnicHint = new System.Windows.Forms.Label();
            this.lblLoginCnic = new System.Windows.Forms.Label();
            this.txtExamCnic = new System.Windows.Forms.TextBox();
            this.lblLoginChallan = new System.Windows.Forms.Label();
            this.txtExamChallan = new System.Windows.Forms.TextBox();
            this.btnStartExam = new System.Windows.Forms.Button();

            this.panelExam = new System.Windows.Forms.Panel();
            this.lblProgress = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.btnNext = new System.Windows.Forms.Button();

            this.panelLogin.SuspendLayout();
            this.panelExam.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════
            // panelLogin
            // ════════════════════════════════════════
            this.panelLogin.Controls.Add(this.lblLoginTitle);
            this.panelLogin.Controls.Add(this.lblCnicHint);
            this.panelLogin.Controls.Add(this.lblLoginCnic);
            this.panelLogin.Controls.Add(this.txtExamCnic);
            this.panelLogin.Controls.Add(this.lblLoginChallan);
            this.panelLogin.Controls.Add(this.txtExamChallan);
            this.panelLogin.Controls.Add(this.btnStartExam);
            this.panelLogin.Location = new System.Drawing.Point(20, 30);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(560, 380);
            this.panelLogin.TabIndex = 0;

            // lblLoginTitle
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblLoginTitle.Location = new System.Drawing.Point(120, 30);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Text = "Enter Details to Begin Exam";

            // lblLoginCnic
            this.lblLoginCnic.AutoSize = true;
            this.lblLoginCnic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblLoginCnic.Location = new System.Drawing.Point(60, 120);
            this.lblLoginCnic.Name = "lblLoginCnic";
            this.lblLoginCnic.Text = "CNIC:";

            // txtExamCnic
            this.txtExamCnic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtExamCnic.Location = new System.Drawing.Point(160, 117);
            this.txtExamCnic.MaxLength = 13;
            this.txtExamCnic.Name = "txtExamCnic";
            this.txtExamCnic.Size = new System.Drawing.Size(260, 26);
            this.txtExamCnic.TabIndex = 1;

            // lblCnicHint
            this.lblCnicHint.AutoSize = true;
            this.lblCnicHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblCnicHint.ForeColor = System.Drawing.Color.Gray;
            this.lblCnicHint.Location = new System.Drawing.Point(160, 148);
            this.lblCnicHint.Name = "lblCnicHint";
            this.lblCnicHint.Text = "(13 digits, no dashes)";

            // lblLoginChallan
            this.lblLoginChallan.AutoSize = true;
            this.lblLoginChallan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblLoginChallan.Location = new System.Drawing.Point(60, 180);
            this.lblLoginChallan.Name = "lblLoginChallan";
            this.lblLoginChallan.Text = "Challan No:";

            // txtExamChallan
            this.txtExamChallan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtExamChallan.Location = new System.Drawing.Point(160, 177);
            this.txtExamChallan.Name = "txtExamChallan";
            this.txtExamChallan.Size = new System.Drawing.Size(260, 26);
            this.txtExamChallan.TabIndex = 2;

            // btnStartExam
            this.btnStartExam.BackColor = System.Drawing.Color.FromArgb(30, 132, 73);
            this.btnStartExam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartExam.FlatAppearance.BorderSize = 0;
            this.btnStartExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.btnStartExam.ForeColor = System.Drawing.Color.White;
            this.btnStartExam.Location = new System.Drawing.Point(200, 250);
            this.btnStartExam.Name = "btnStartExam";
            this.btnStartExam.Size = new System.Drawing.Size(160, 50);
            this.btnStartExam.TabIndex = 3;
            this.btnStartExam.Text = "Start Exam";
            this.btnStartExam.UseVisualStyleBackColor = false;
            this.btnStartExam.Click += new System.EventHandler(this.btnStartExam_Click);

            // ════════════════════════════════════════
            // panelExam
            // ════════════════════════════════════════
            this.panelExam.Controls.Add(this.lblProgress);
            this.panelExam.Controls.Add(this.progressBar);
            this.panelExam.Controls.Add(this.lblQuestion);
            this.panelExam.Controls.Add(this.rbA);
            this.panelExam.Controls.Add(this.rbB);
            this.panelExam.Controls.Add(this.rbC);
            this.panelExam.Controls.Add(this.rbD);
            this.panelExam.Controls.Add(this.btnNext);
            this.panelExam.Location = new System.Drawing.Point(20, 20);
            this.panelExam.Name = "panelExam";
            this.panelExam.Size = new System.Drawing.Size(560, 430);
            this.panelExam.TabIndex = 1;
            this.panelExam.Visible = false;

            // lblProgress
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblProgress.ForeColor = System.Drawing.Color.Gray;
            this.lblProgress.Location = new System.Drawing.Point(0, 5);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Text = "Question 1 of 10";

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(0, 28);
            this.progressBar.Minimum = 0;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(555, 16);
            this.progressBar.TabIndex = 1;

            // lblQuestion
            this.lblQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.Location = new System.Drawing.Point(0, 55);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(555, 100);
            this.lblQuestion.TabIndex = 2;
            this.lblQuestion.Text = "Question text appears here...";

            // rbA
            this.rbA.AutoSize = true;
            this.rbA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rbA.Location = new System.Drawing.Point(20, 170);
            this.rbA.Name = "rbA";
            this.rbA.TabIndex = 3;
            this.rbA.Text = "A.  Option A";
            this.rbA.UseVisualStyleBackColor = true;

            // rbB
            this.rbB.AutoSize = true;
            this.rbB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rbB.Location = new System.Drawing.Point(20, 210);
            this.rbB.Name = "rbB";
            this.rbB.TabIndex = 4;
            this.rbB.Text = "B.  Option B";
            this.rbB.UseVisualStyleBackColor = true;

            // rbC
            this.rbC.AutoSize = true;
            this.rbC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rbC.Location = new System.Drawing.Point(20, 250);
            this.rbC.Name = "rbC";
            this.rbC.TabIndex = 5;
            this.rbC.Text = "C.  Option C";
            this.rbC.UseVisualStyleBackColor = true;

            // rbD
            this.rbD.AutoSize = true;
            this.rbD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rbD.Location = new System.Drawing.Point(20, 290);
            this.rbD.Name = "rbD";
            this.rbD.TabIndex = 6;
            this.rbD.Text = "D.  Option D";
            this.rbD.UseVisualStyleBackColor = true;

            // btnNext
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(36, 113, 163);
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(410, 360);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(140, 50);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "Next \u2192";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // ════════════════════════════════════════
            // AttemptECATForm
            // ════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 480);
            this.Controls.Add(this.panelLogin);
            this.Controls.Add(this.panelExam);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AttemptECATForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ECAT Exam";

            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            this.panelExam.ResumeLayout(false);
            this.panelExam.PerformLayout();
            this.ResumeLayout(false);
        }

        // ── Control declarations ──
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginCnic;
        private System.Windows.Forms.TextBox txtExamCnic;
        private System.Windows.Forms.Label lblCnicHint;
        private System.Windows.Forms.Label lblLoginChallan;
        private System.Windows.Forms.TextBox txtExamChallan;
        private System.Windows.Forms.Button btnStartExam;

        private System.Windows.Forms.Panel panelExam;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.Button btnNext;
    }
}