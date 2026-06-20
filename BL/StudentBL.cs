using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.BL
{
    public class StudentBL
    {
        public int StudentId;
        public string Name;
        public string FatherName;
        public string CNIC;
        public string Status;
        public string Matric;
        public string Inter;
        public string Dob;
        public string Email;
        public string Phone;
        public string Program;
        public string Gender;

        public int Challan;
        public string Payment;
        public int Score;
        public bool Attempted;

        public StudentBL()
        {
            StudentId = 0;
            Name = "";
            FatherName = "";
            CNIC = "";
            Status = "Not Submitted";
            Matric = "";
            Inter = "";
            Dob = "";
            Email = "";
            Phone = "";
            Program = "";
            Gender = "";
            Challan = 0;
            Payment = "Pending";
            Score = -1;
            Attempted = false;
        }

        public StudentBL(string name, string cnic, int challan)
        {
            StudentId = 0;
            Name = name;
            FatherName = "";
            CNIC = cnic;
            Status = "Not Submitted";
            Matric = "";
            Inter = "";
            Dob = "";
            Email = "";
            Phone = "";
            Program = "";
            Gender = "";
            Challan = challan;
            Payment = "Pending";
            Score = -1;
            Attempted = false;
        }

       
    }
}