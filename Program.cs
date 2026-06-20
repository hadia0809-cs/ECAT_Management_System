using ECAT_Management_System.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECAT_Management_System
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                CentreDL.SeedDefaultCentres();
                CentreDL.LoadCentreDetails();
                QuestionDL.LoadQuestions();
                StudentDL.LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error!\n\n" + ex.Message +
                    "\n\nCheck that MySQL is running and the database exists.",
                    "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainMenuForm());
        }
    }
}
