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
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            StudentForm sf = new StudentForm();
            sf.ShowDialog();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            string user = Microsoft.VisualBasic.Interaction.InputBox("Enter Username:", "Admin Login");
            if (string.IsNullOrWhiteSpace(user)) return;

            string pass = Microsoft.VisualBasic.Interaction.InputBox("Enter Password:", "Admin Login");
            if (string.IsNullOrWhiteSpace(pass)) return;

            if (user == "admin" && pass == "ECAT2025")
            {
                AdminForm af = new AdminForm();
                af.ShowDialog();
            }
            else
            {
                MessageBox.Show("Wrong username or password!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
