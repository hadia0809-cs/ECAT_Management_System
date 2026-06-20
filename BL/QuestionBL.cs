using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.BL
{
    public class QuestionBL
    {
        public int QuestionId;
        public string Question;
        public string Option1;
        public string Option2;
        public string Option3;
        public string Option4;
        public string CorrectOption;

       
        public QuestionBL(string question, string option1, string option2, string option3, string option4, string correctOption)
        {
            Question = question;
            Option1 = option1;
            Option2 = option2;
            Option3 = option3;
            Option4 = option4;
            CorrectOption = correctOption;
        }

        public QuestionBL(int questionId, string question, string option1, string option2, string option3, string option4, string correctOption)
        {
            QuestionId = questionId;
            Question = question;
            Option1 = option1;
            Option2 = option2;
            Option3 = option3;
            Option4 = option4;
            CorrectOption = correctOption;
        }
    }
}