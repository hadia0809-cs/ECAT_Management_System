using System;
using System.Collections.Generic;

    namespace ECAT_Management_System.UI
    {
    public class ValidationUtility
    {
        public static bool ValidUsername(string user)
        {
            if (string.IsNullOrWhiteSpace(user))
            {
                return false;
            }

            foreach (char c in user)
            {
                if (!char.IsLetter(c))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool ValidPassword(string pass)
        {
            if (string.IsNullOrWhiteSpace(pass) || pass.Length != 8)
            {
                return false;
            }

            for (int i = 0; i < 4; i++)
            {
                if (!char.IsLetter(pass[i]))
                {
                    return false;
                }
            }

            for (int i = 4; i < 8; i++)
            {
                if (!char.IsDigit(pass[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool ValidCnic(string cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic) || cnic.Length != 13)
            {
                return false;
            }

            foreach (char c in cnic)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool ValidPhoneNo(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length != 11)
            {
                return false;
            }

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool ValidMarks(string marks)
        {
            if (string.IsNullOrWhiteSpace(marks))
            {
                return false;
            }

            int slashCount = 0;
            int slashIndex = -1;

            for (int i = 0; i < marks.Length; i++)
            {
                if (marks[i] == '/')
                {
                    slashCount++;
                    slashIndex = i;
                }
                else if (!char.IsDigit(marks[i]))
                {
                    return false;
                }
            }

            if (slashCount != 1 || slashIndex <= 0 || slashIndex >= marks.Length - 1)
            {
                return false;
            }

            int obtained = int.Parse(marks.Substring(0, slashIndex));
            int total = int.Parse(marks.Substring(slashIndex + 1));

            return total > 0 && obtained >= 0 && obtained <= total;
        }

        public static bool ValidProgram(string program)
        {
            return program == "Pre eng" || program == "Ics" || program == "Pre med";
        }

        public static bool ValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && email.Contains("@gmail") && email.Contains(".com");
        }

        public static bool ValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            foreach (char c in name)
            {
                if (!(char.IsLetter(c) || c == ' '))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool ValidDob(string dob)
        {
            if (string.IsNullOrWhiteSpace(dob) || dob.Length != 10 || dob[2] != '/' || dob[5] != '/')
            {
                return false;
            }

            for (int i = 0; i < dob.Length; i++)
            {
                if (i == 2 || i == 5)
                {
                    continue;
                }

                if (!char.IsDigit(dob[i]))
                {
                    return false;
                }
            }

            int day = int.Parse(dob.Substring(0, 2));
            int month = int.Parse(dob.Substring(3, 2));
            int year = int.Parse(dob.Substring(6, 4));

            return day >= 1 && day <= 31 && month >= 1 && month <= 12 && year >= 1900;
        }
    }
}