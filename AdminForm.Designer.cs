namespace ECAT_Management_System
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Students = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.btnTotalChallans = new System.Windows.Forms.Button();
            this.btnSearchCnic = new System.Windows.Forms.Button();
            this.btnLoadStudents = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.btnLoad = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtApproveChallan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnApprove = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnMarkPaid = new System.Windows.Forms.Button();
            this.txtPayChallan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPayCnic = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dgvSeats = new System.Windows.Forms.DataGridView();
            this.btnLoadSeats = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblSelectedCentre = new System.Windows.Forms.Label();
            this.btnUpdateSeats = new System.Windows.Forms.Button();
            this.btnLoadScores = new System.Windows.Forms.Button();
            this.dgvScores = new System.Windows.Forms.DataGridView();
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.btnLoadQuestions = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnUpdateQ = new System.Windows.Forms.Button();
            this.lblopt = new System.Windows.Forms.Label();
            this.lblopt2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtopt1 = new System.Windows.Forms.TextBox();
            this.txtopt2 = new System.Windows.Forms.TextBox();
            this.txtopt3 = new System.Windows.Forms.TextBox();
            this.txtopt4 = new System.Windows.Forms.TextBox();
            this.cboCorrect = new System.Windows.Forms.ComboBox();
            this.btnAddQ = new System.Windows.Forms.Button();
            this.btnClearQ = new System.Windows.Forms.Button();
            this.nudSeats = new System.Windows.Forms.NumericUpDown();
            this.Students.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeats)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // Students
            // 
            this.Students.Controls.Add(this.tabPage1);
            this.Students.Controls.Add(this.tabPage2);
            this.Students.Controls.Add(this.tabPage3);
            this.Students.Controls.Add(this.tabPage4);
            this.Students.Controls.Add(this.tabPage5);
            this.Students.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Students.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Students.Location = new System.Drawing.Point(0, 0);
            this.Students.Name = "Students";
            this.Students.SelectedIndex = 0;
            this.Students.Size = new System.Drawing.Size(922, 713);
            this.Students.TabIndex = 0;
            this.Students.Tag = "";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvStudents);
            this.tabPage1.Controls.Add(this.btnTotalChallans);
            this.tabPage1.Controls.Add(this.btnSearchCnic);
            this.tabPage1.Controls.Add(this.btnLoadStudents);
            this.tabPage1.Location = new System.Drawing.Point(4, 31);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(914, 678);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Students";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(10, 111);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersWidth = 62;
            this.dgvStudents.RowTemplate.Height = 28;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(832, 482);
            this.dgvStudents.TabIndex = 3;
            this.dgvStudents.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellContentClick);
            // 
            // btnTotalChallans
            // 
            this.btnTotalChallans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(35)))), ((int)(((byte)(90)))));
            this.btnTotalChallans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTotalChallans.ForeColor = System.Drawing.Color.White;
            this.btnTotalChallans.Location = new System.Drawing.Point(346, 10);
            this.btnTotalChallans.Name = "btnTotalChallans";
            this.btnTotalChallans.Size = new System.Drawing.Size(147, 56);
            this.btnTotalChallans.TabIndex = 2;
            this.btnTotalChallans.Text = "Total Challans";
            this.btnTotalChallans.UseVisualStyleBackColor = false;
            this.btnTotalChallans.Click += new System.EventHandler(this.btnTotalChallans_Click);
            // 
            // btnSearchCnic
            // 
            this.btnSearchCnic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(102)))), ((int)(((byte)(8)))));
            this.btnSearchCnic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchCnic.ForeColor = System.Drawing.Color.White;
            this.btnSearchCnic.Location = new System.Drawing.Point(155, 10);
            this.btnSearchCnic.Name = "btnSearchCnic";
            this.btnSearchCnic.Size = new System.Drawing.Size(185, 56);
            this.btnSearchCnic.TabIndex = 1;
            this.btnSearchCnic.Text = " Search by CNIC";
            this.btnSearchCnic.UseVisualStyleBackColor = false;
            this.btnSearchCnic.Click += new System.EventHandler(this.btnSearchCnic_Click);
            // 
            // btnLoadStudents
            // 
            this.btnLoadStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(113)))), ((int)(((byte)(163)))));
            this.btnLoadStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadStudents.ForeColor = System.Drawing.Color.White;
            this.btnLoadStudents.Location = new System.Drawing.Point(10, 10);
            this.btnLoadStudents.Name = "btnLoadStudents";
            this.btnLoadStudents.Size = new System.Drawing.Size(122, 56);
            this.btnLoadStudents.TabIndex = 0;
            this.btnLoadStudents.Text = "Load ";
            this.btnLoadStudents.UseVisualStyleBackColor = false;
            this.btnLoadStudents.Click += new System.EventHandler(this.btnLoadStudents_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tabPage2.Location = new System.Drawing.Point(4, 31);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(914, 678);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Payments";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvPending);
            this.groupBox3.Controls.Add(this.btnLoad);
            this.groupBox3.ForeColor = System.Drawing.Color.Black;
            this.groupBox3.Location = new System.Drawing.Point(24, 368);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(875, 290);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Pending Payments";
            // 
            // dgvPending
            // 
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Location = new System.Drawing.Point(0, 27);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersWidth = 62;
            this.dgvPending.RowTemplate.Height = 28;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(869, 216);
            this.dgvPending.TabIndex = 2;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(82)))), ((int)(((byte)(118)))));
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(727, 249);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(142, 41);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load Pending";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtApproveChallan);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnApprove);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(24, 213);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(417, 149);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Approve by Challan Only";
            // 
            // txtApproveChallan
            // 
            this.txtApproveChallan.Location = new System.Drawing.Point(144, 45);
            this.txtApproveChallan.Name = "txtApproveChallan";
            this.txtApproveChallan.Size = new System.Drawing.Size(220, 28);
            this.txtApproveChallan.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "Challan No";
            // 
            // btnApprove
            // 
            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(82)))), ((int)(((byte)(118)))));
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(274, 90);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(137, 53);
            this.btnApprove.TabIndex = 1;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnMarkPaid);
            this.groupBox1.Controls.Add(this.txtPayChallan);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtPayCnic);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(24, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(423, 172);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mark Challan as Paid";
            // 
            // btnMarkPaid
            // 
            this.btnMarkPaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(132)))), ((int)(((byte)(73)))));
            this.btnMarkPaid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkPaid.ForeColor = System.Drawing.Color.White;
            this.btnMarkPaid.Location = new System.Drawing.Point(274, 116);
            this.btnMarkPaid.Name = "btnMarkPaid";
            this.btnMarkPaid.Size = new System.Drawing.Size(143, 40);
            this.btnMarkPaid.TabIndex = 1;
            this.btnMarkPaid.Text = "Mark Paid";
            this.btnMarkPaid.UseVisualStyleBackColor = false;
            this.btnMarkPaid.Click += new System.EventHandler(this.btnMarkPaid_Click);
            // 
            // txtPayChallan
            // 
            this.txtPayChallan.Location = new System.Drawing.Point(111, 82);
            this.txtPayChallan.Name = "txtPayChallan";
            this.txtPayChallan.Size = new System.Drawing.Size(220, 28);
            this.txtPayChallan.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "Challan No";
            // 
            // txtPayCnic
            // 
            this.txtPayCnic.Location = new System.Drawing.Point(111, 33);
            this.txtPayCnic.Name = "txtPayCnic";
            this.txtPayCnic.Size = new System.Drawing.Size(220, 28);
            this.txtPayCnic.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "CNIC";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Controls.Add(this.btnLoadSeats);
            this.tabPage3.Controls.Add(this.dgvSeats);
            this.tabPage3.Location = new System.Drawing.Point(4, 31);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(914, 678);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Seats";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btnClearQ);
            this.tabPage4.Controls.Add(this.btnAddQ);
            this.tabPage4.Controls.Add(this.groupBox5);
            this.tabPage4.Controls.Add(this.button1);
            this.tabPage4.Controls.Add(this.btnUpdateQ);
            this.tabPage4.Controls.Add(this.btnLoadQuestions);
            this.tabPage4.Controls.Add(this.dgvQuestions);
            this.tabPage4.Location = new System.Drawing.Point(4, 31);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(914, 678);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Questions";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.btnLoadScores);
            this.tabPage5.Controls.Add(this.dgvScores);
            this.tabPage5.Location = new System.Drawing.Point(4, 31);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(914, 678);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Scores";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dgvSeats
            // 
            this.dgvSeats.AllowUserToAddRows = false;
            this.dgvSeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeats.Location = new System.Drawing.Point(8, 6);
            this.dgvSeats.Name = "dgvSeats";
            this.dgvSeats.RowHeadersWidth = 62;
            this.dgvSeats.RowTemplate.Height = 28;
            this.dgvSeats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeats.Size = new System.Drawing.Size(600, 280);
            this.dgvSeats.TabIndex = 0;
            this.dgvSeats.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSeats_CellContentClick);
            this.dgvSeats.SelectionChanged += new System.EventHandler(this.dgvSeats_SelectionChanged);
            // 
            // btnLoadSeats
            // 
            this.btnLoadSeats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(113)))), ((int)(((byte)(163)))));
            this.btnLoadSeats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadSeats.ForeColor = System.Drawing.Color.White;
            this.btnLoadSeats.Location = new System.Drawing.Point(704, 161);
            this.btnLoadSeats.Name = "btnLoadSeats";
            this.btnLoadSeats.Size = new System.Drawing.Size(123, 45);
            this.btnLoadSeats.TabIndex = 1;
            this.btnLoadSeats.Text = "Load Seats";
            this.btnLoadSeats.UseVisualStyleBackColor = false;
            this.btnLoadSeats.Click += new System.EventHandler(this.btnLoadSeats_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.nudSeats);
            this.groupBox4.Controls.Add(this.lblSelectedCentre);
            this.groupBox4.Controls.Add(this.btnUpdateSeats);
            this.groupBox4.ForeColor = System.Drawing.Color.Black;
            this.groupBox4.Location = new System.Drawing.Point(19, 319);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(355, 128);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Update Filled Seats";
            // 
            // lblSelectedCentre
            // 
            this.lblSelectedCentre.AutoSize = true;
            this.lblSelectedCentre.Location = new System.Drawing.Point(6, 33);
            this.lblSelectedCentre.Name = "lblSelectedCentre";
            this.lblSelectedCentre.Size = new System.Drawing.Size(172, 22);
            this.lblSelectedCentre.TabIndex = 4;
            this.lblSelectedCentre.Text = "(select a row above)";
            // 
            // btnUpdateSeats
            // 
            this.btnUpdateSeats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(132)))), ((int)(((byte)(73)))));
            this.btnUpdateSeats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSeats.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSeats.Location = new System.Drawing.Point(215, 62);
            this.btnUpdateSeats.Name = "btnUpdateSeats";
            this.btnUpdateSeats.Size = new System.Drawing.Size(134, 60);
            this.btnUpdateSeats.TabIndex = 1;
            this.btnUpdateSeats.Text = "Update";
            this.btnUpdateSeats.UseVisualStyleBackColor = false;
            this.btnUpdateSeats.Click += new System.EventHandler(this.btnUpdateSeats_Click);
            // 
            // btnLoadScores
            // 
            this.btnLoadScores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(113)))), ((int)(((byte)(163)))));
            this.btnLoadScores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadScores.ForeColor = System.Drawing.Color.White;
            this.btnLoadScores.Location = new System.Drawing.Point(732, 133);
            this.btnLoadScores.Name = "btnLoadScores";
            this.btnLoadScores.Size = new System.Drawing.Size(145, 68);
            this.btnLoadScores.TabIndex = 3;
            this.btnLoadScores.Text = "Load Scores";
            this.btnLoadScores.UseVisualStyleBackColor = false;
            this.btnLoadScores.Click += new System.EventHandler(this.btnLoadScores_Click);
            // 
            // dgvScores
            // 
            this.dgvScores.AllowUserToAddRows = false;
            this.dgvScores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScores.Location = new System.Drawing.Point(18, 6);
            this.dgvScores.Name = "dgvScores";
            this.dgvScores.RowHeadersWidth = 62;
            this.dgvScores.RowTemplate.Height = 28;
            this.dgvScores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScores.Size = new System.Drawing.Size(660, 423);
            this.dgvScores.TabIndex = 2;
            // 
            // dgvQuestions
            // 
            this.dgvQuestions.AllowUserToAddRows = false;
            this.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuestions.Location = new System.Drawing.Point(10, 86);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.RowHeadersWidth = 62;
            this.dgvQuestions.RowTemplate.Height = 28;
            this.dgvQuestions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuestions.Size = new System.Drawing.Size(380, 460);
            this.dgvQuestions.TabIndex = 3;
            this.dgvQuestions.SelectionChanged += new System.EventHandler(this.dgvQuestions_SelectionChanged);
            // 
            // btnLoadQuestions
            // 
            this.btnLoadQuestions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(113)))), ((int)(((byte)(163)))));
            this.btnLoadQuestions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadQuestions.ForeColor = System.Drawing.Color.White;
            this.btnLoadQuestions.Location = new System.Drawing.Point(10, 6);
            this.btnLoadQuestions.Name = "btnLoadQuestions";
            this.btnLoadQuestions.Size = new System.Drawing.Size(123, 45);
            this.btnLoadQuestions.TabIndex = 4;
            this.btnLoadQuestions.Text = "Load";
            this.btnLoadQuestions.UseVisualStyleBackColor = false;
            this.btnLoadQuestions.Click += new System.EventHandler(this.btnLoadQuestions_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(43)))), ((int)(((byte)(33)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(152, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 63);
            this.button1.TabIndex = 5;
            this.button1.Text = "Delete Question";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cboCorrect);
            this.groupBox5.Controls.Add(this.txtopt4);
            this.groupBox5.Controls.Add(this.txtopt3);
            this.groupBox5.Controls.Add(this.txtopt2);
            this.groupBox5.Controls.Add(this.txtopt1);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.lblopt2);
            this.groupBox5.Controls.Add(this.lblopt);
            this.groupBox5.Controls.Add(this.txtQuestion);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.ForeColor = System.Drawing.Color.Black;
            this.groupBox5.Location = new System.Drawing.Point(425, 86);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(481, 500);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Add / Update Question";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Location = new System.Drawing.Point(29, 70);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(446, 176);
            this.txtQuestion.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 22);
            this.label4.TabIndex = 4;
            this.label4.Text = "Question";
            // 
            // btnUpdateQ
            // 
            this.btnUpdateQ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnUpdateQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateQ.ForeColor = System.Drawing.Color.White;
            this.btnUpdateQ.Location = new System.Drawing.Point(634, 608);
            this.btnUpdateQ.Name = "btnUpdateQ";
            this.btnUpdateQ.Size = new System.Drawing.Size(137, 62);
            this.btnUpdateQ.TabIndex = 1;
            this.btnUpdateQ.Text = "Update Question";
            this.btnUpdateQ.UseVisualStyleBackColor = false;
            this.btnUpdateQ.Click += new System.EventHandler(this.btnUpdateQ_Click);
            // 
            // lblopt
            // 
            this.lblopt.AutoSize = true;
            this.lblopt.Location = new System.Drawing.Point(25, 272);
            this.lblopt.Name = "lblopt";
            this.lblopt.Size = new System.Drawing.Size(80, 22);
            this.lblopt.TabIndex = 6;
            this.lblopt.Text = "Option A";
            // 
            // lblopt2
            // 
            this.lblopt2.AutoSize = true;
            this.lblopt2.Location = new System.Drawing.Point(25, 319);
            this.lblopt2.Name = "lblopt2";
            this.lblopt2.Size = new System.Drawing.Size(80, 22);
            this.lblopt2.TabIndex = 7;
            this.lblopt2.Text = "Option B";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 369);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 22);
            this.label7.TabIndex = 8;
            this.label7.Text = "Option C";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(25, 417);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 22);
            this.label8.TabIndex = 9;
            this.label8.Text = "Option D";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(25, 463);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(127, 22);
            this.label9.TabIndex = 10;
            this.label9.Text = "Correct Option";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txtopt1
            // 
            this.txtopt1.Location = new System.Drawing.Point(163, 269);
            this.txtopt1.Name = "txtopt1";
            this.txtopt1.Size = new System.Drawing.Size(220, 28);
            this.txtopt1.TabIndex = 11;
            // 
            // txtopt2
            // 
            this.txtopt2.Location = new System.Drawing.Point(163, 313);
            this.txtopt2.Name = "txtopt2";
            this.txtopt2.Size = new System.Drawing.Size(220, 28);
            this.txtopt2.TabIndex = 12;
            // 
            // txtopt3
            // 
            this.txtopt3.Location = new System.Drawing.Point(163, 369);
            this.txtopt3.Name = "txtopt3";
            this.txtopt3.Size = new System.Drawing.Size(220, 28);
            this.txtopt3.TabIndex = 13;
            // 
            // txtopt4
            // 
            this.txtopt4.Location = new System.Drawing.Point(163, 417);
            this.txtopt4.Name = "txtopt4";
            this.txtopt4.Size = new System.Drawing.Size(220, 28);
            this.txtopt4.TabIndex = 14;
            // 
            // cboCorrect
            // 
            this.cboCorrect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCorrect.FormattingEnabled = true;
            this.cboCorrect.Location = new System.Drawing.Point(163, 460);
            this.cboCorrect.Name = "cboCorrect";
            this.cboCorrect.Size = new System.Drawing.Size(220, 30);
            this.cboCorrect.TabIndex = 15;
            // 
            // btnAddQ
            // 
            this.btnAddQ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(132)))), ((int)(((byte)(73)))));
            this.btnAddQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQ.ForeColor = System.Drawing.Color.White;
            this.btnAddQ.Location = new System.Drawing.Point(487, 608);
            this.btnAddQ.Name = "btnAddQ";
            this.btnAddQ.Size = new System.Drawing.Size(126, 62);
            this.btnAddQ.TabIndex = 7;
            this.btnAddQ.Text = "Add Question";
            this.btnAddQ.UseVisualStyleBackColor = false;
            this.btnAddQ.Click += new System.EventHandler(this.btnAddQ_Click);
            // 
            // btnClearQ
            // 
            this.btnClearQ.BackColor = System.Drawing.Color.Salmon;
            this.btnClearQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearQ.ForeColor = System.Drawing.Color.White;
            this.btnClearQ.Location = new System.Drawing.Point(777, 617);
            this.btnClearQ.Name = "btnClearQ";
            this.btnClearQ.Size = new System.Drawing.Size(123, 45);
            this.btnClearQ.TabIndex = 8;
            this.btnClearQ.Text = "Clear";
            this.btnClearQ.UseVisualStyleBackColor = false;
            this.btnClearQ.Click += new System.EventHandler(this.btnClearQ_Click);
            // 
            // nudSeats
            // 
            this.nudSeats.Location = new System.Drawing.Point(10, 79);
            this.nudSeats.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudSeats.Name = "nudSeats";
            this.nudSeats.Size = new System.Drawing.Size(111, 28);
            this.nudSeats.TabIndex = 5;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 713);
            this.Controls.Add(this.Students);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Admin Dashboard — ECAT";
            this.Students.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeats)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Students;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Button btnLoadStudents;
        private System.Windows.Forms.Button btnTotalChallans;
        private System.Windows.Forms.Button btnSearchCnic;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPayCnic;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPayChallan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.TextBox txtApproveChallan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Button btnLoadSeats;
        private System.Windows.Forms.DataGridView dgvSeats;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblSelectedCentre;
        private System.Windows.Forms.Button btnUpdateSeats;
        private System.Windows.Forms.Button btnLoadScores;
        private System.Windows.Forms.DataGridView dgvScores;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnLoadQuestions;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnUpdateQ;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblopt2;
        private System.Windows.Forms.Label lblopt;
        private System.Windows.Forms.ComboBox cboCorrect;
        private System.Windows.Forms.TextBox txtopt4;
        private System.Windows.Forms.TextBox txtopt3;
        private System.Windows.Forms.TextBox txtopt2;
        private System.Windows.Forms.TextBox txtopt1;
        private System.Windows.Forms.Button btnClearQ;
        private System.Windows.Forms.Button btnAddQ;
        private System.Windows.Forms.NumericUpDown nudSeats;
    }
}