using ECAT_Management_System.BL;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.DL
{
    public class QuestionDL
    {
        public const int MaxQuestions = 20;
        public static List<QuestionBL> Questions = new List<QuestionBL>();

        public static void LoadQuestions()
        {
            Questions.Clear();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT question_id, question_text, option1, option2, option3, option4, correct_option FROM questions";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Questions.Add(new QuestionBL(
                            reader.GetInt32("question_id"),
                            reader.GetString("question_text"),
                            reader.GetString("option1"),
                            reader.GetString("option2"),
                            reader.GetString("option3"),
                            reader.GetString("option4"),
                            reader.GetString("correct_option")
                        ));
                    }
                }
            }
        }

        public static void AddQuestion(QuestionBL question)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                string countQuery = "SELECT COUNT(*) FROM questions";
                using (MySqlCommand countCmd = new MySqlCommand(countQuery, con))
                {
                    int count = Convert.ToInt32(countCmd.ExecuteScalar());
                    if (count >= MaxQuestions)
                    {
                        return;
                    }
                }

                string query = @"INSERT INTO questions (question_text, option1, option2, option3, option4, correct_option)
                                 VALUES (@question, @o1, @o2, @o3, @o4, @correct)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@question", question.Question);
                    cmd.Parameters.AddWithValue("@o1", question.Option1);
                    cmd.Parameters.AddWithValue("@o2", question.Option2);
                    cmd.Parameters.AddWithValue("@o3", question.Option3);
                    cmd.Parameters.AddWithValue("@o4", question.Option4);
                    cmd.Parameters.AddWithValue("@correct", question.CorrectOption);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteQuestion(int questionId)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "DELETE FROM questions WHERE question_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", questionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateQuestion(int questionId, QuestionBL updatedQuestion)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"UPDATE questions
                                 SET question_text = @question,
                                     option1 = @o1,
                                     option2 = @o2,
                                     option3 = @o3,
                                     option4 = @o4,
                                     correct_option = @correct
                                 WHERE question_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@question", updatedQuestion.Question);
                    cmd.Parameters.AddWithValue("@o1", updatedQuestion.Option1);
                    cmd.Parameters.AddWithValue("@o2", updatedQuestion.Option2);
                    cmd.Parameters.AddWithValue("@o3", updatedQuestion.Option3);
                    cmd.Parameters.AddWithValue("@o4", updatedQuestion.Option4);
                    cmd.Parameters.AddWithValue("@correct", updatedQuestion.CorrectOption);
                    cmd.Parameters.AddWithValue("@id", questionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}