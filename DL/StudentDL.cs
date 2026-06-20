using ECAT_Management_System.BL;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.DL
{
    public class StudentDL
    {
        public static List<StudentBL> Students = new List<StudentBL>();

        private static string FormatDobForDisplay(object dbValue) 
        {
            if (dbValue == DBNull.Value)
            {
                return "";
            }

            return Convert.ToDateTime(dbValue).ToString("dd/MM/yyyy");
        }

        private static DateTime? ParseDob(string dob)
        {
            if (string.IsNullOrWhiteSpace(dob))
            {
                return null;
            }

            DateTime parsedDate;
            if (DateTime.TryParseExact(dob, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                return parsedDate;
            }

            if (DateTime.TryParse(dob, out parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

        private static StudentBL MapStudent(MySqlDataReader reader)
        {
            StudentBL student = new StudentBL();
            student.StudentId = Convert.ToInt32(reader["student_id"]);
            student.Name = reader["name"].ToString();
            student.FatherName = reader["father_name"].ToString();
            student.CNIC = reader["cnic"].ToString();
            student.Status = reader["status"].ToString();
            student.Matric = reader["matric_marks"].ToString();
            student.Inter = reader["inter_marks"].ToString();
            student.Dob = FormatDobForDisplay(reader["dob"]);
            student.Email = reader["email"].ToString();
            student.Phone = reader["phone"].ToString();
            student.Program = reader["program"].ToString();
            student.Gender = reader["gender"].ToString();
            student.Score = Convert.ToInt32(reader["score"]);
            student.Attempted = Convert.ToBoolean(reader["attempted"]);

            if (reader["challan_no"] != DBNull.Value)
            {
                student.Challan = Convert.ToInt32(reader["challan_no"]);
            }

            if (reader["payment_status"] != DBNull.Value)
            {
                student.Payment = reader["payment_status"].ToString();
            }

            return student;
        }

        public static void LoadStudents()
        {
            Students.Clear();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 LEFT JOIN challans c ON s.student_id = c.student_id
                                 ORDER BY s.student_id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Students.Add(MapStudent(reader));
                    }
                }
            }
        }

        public static void AddStudent(StudentBL student)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"INSERT INTO students
                                 (name, father_name, cnic, status, matric_marks, inter_marks, dob, email, phone, program, gender, score, attempted)
                                 VALUES
                                 (@name, @fatherName, @cnic, @status, @matric, @inter, @dob, @email, @phone, @program, @gender, @score, @attempted)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", student.Name);
                    cmd.Parameters.AddWithValue("@fatherName", string.IsNullOrWhiteSpace(student.FatherName) ? (object)DBNull.Value : student.FatherName);
                    cmd.Parameters.AddWithValue("@cnic", student.CNIC);
                    cmd.Parameters.AddWithValue("@status", student.Status);
                    cmd.Parameters.AddWithValue("@matric", string.IsNullOrWhiteSpace(student.Matric) ? (object)DBNull.Value : student.Matric);
                    cmd.Parameters.AddWithValue("@inter", string.IsNullOrWhiteSpace(student.Inter) ? (object)DBNull.Value : student.Inter);

                    DateTime? dob = ParseDob(student.Dob);
                    cmd.Parameters.AddWithValue("@dob", dob.HasValue ? (object)dob.Value : DBNull.Value);

                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(student.Email) ? (object)DBNull.Value : student.Email);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(student.Phone) ? (object)DBNull.Value : student.Phone);
                    cmd.Parameters.AddWithValue("@program", string.IsNullOrWhiteSpace(student.Program) ? (object)DBNull.Value : student.Program);
                    cmd.Parameters.AddWithValue("@gender", string.IsNullOrWhiteSpace(student.Gender) ? (object)DBNull.Value : student.Gender);
                    cmd.Parameters.AddWithValue("@score", student.Score);
                    cmd.Parameters.AddWithValue("@attempted", student.Attempted);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int GetStudentIdByCnic(string cnic)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT student_id FROM students WHERE cnic = @cnic LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);
                    object result = cmd.ExecuteScalar();
                    return result == null ? -1 : Convert.ToInt32(result);
                }
            }
        }

        public static StudentBL FindStudentByCnic(string cnic)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 LEFT JOIN challans c ON s.student_id = c.student_id
                                 WHERE s.cnic = @cnic
                                 LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapStudent(reader);
                        }
                    }
                }
            }

            return null;
        }

        public static StudentBL FindStudentByCnicAndChallan(string cnic, int challanNo)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 INNER JOIN challans c ON s.student_id = c.student_id
                                 WHERE s.cnic = @cnic AND c.challan_no = @challanNo
                                 LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);
                    cmd.Parameters.AddWithValue("@challanNo", challanNo);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapStudent(reader);
                        }
                    }
                }
            }

            return null;
        }

        public static List<StudentBL> FindStudentsByCnic(string cnic)
        {
            List<StudentBL> list = new List<StudentBL>();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 LEFT JOIN challans c ON s.student_id = c.student_id
                                 WHERE s.cnic = @cnic";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapStudent(reader));
                        }
                    }
                }
            }

            return list;
        }

        public static int GetTotalChallansGenerated()
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM challans";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<StudentBL> GetAllStudents()
        {
            List<StudentBL> list = new List<StudentBL>();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 LEFT JOIN challans c ON s.student_id = c.student_id
                                 ORDER BY s.student_id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }

            return list;
        }

        public static List<StudentBL> GetPendingPayments()
        {
            List<StudentBL> list = new List<StudentBL>();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 INNER JOIN challans c ON s.student_id = c.student_id
                                 WHERE c.payment_status = 'Pending'
                                 ORDER BY s.student_id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }

            return list;
        }

        public static List<StudentBL> GetStudentsWithScores()
        {
            List<StudentBL> list = new List<StudentBL>();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.student_id, s.name, s.father_name, s.cnic, s.status, s.matric_marks,
                                        s.inter_marks, s.dob, s.email, s.phone, s.program, s.gender,
                                        s.score, s.attempted,
                                        c.challan_no, c.payment_status
                                 FROM students s
                                 LEFT JOIN challans c ON s.student_id = c.student_id
                                 WHERE s.score <> -1
                                 ORDER BY s.student_id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }

            return list;
        }

        public static void UpdateApplication(StudentBL student)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"UPDATE students
                                 SET name = @name,
                                     father_name = @fatherName,
                                     status = @status,
                                     matric_marks = @matric,
                                     inter_marks = @inter,
                                     dob = @dob,
                                     email = @email,
                                     phone = @phone,
                                     program = @program,
                                     gender = @gender,
                                     score = @score,
                                     attempted = @attempted
                                 WHERE student_id = @studentId";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", student.Name);
                    cmd.Parameters.AddWithValue("@fatherName", string.IsNullOrWhiteSpace(student.FatherName) ? (object)DBNull.Value : student.FatherName);
                    cmd.Parameters.AddWithValue("@status", student.Status);
                    cmd.Parameters.AddWithValue("@matric", string.IsNullOrWhiteSpace(student.Matric) ? (object)DBNull.Value : student.Matric);
                    cmd.Parameters.AddWithValue("@inter", string.IsNullOrWhiteSpace(student.Inter) ? (object)DBNull.Value : student.Inter);

                    DateTime? dob = ParseDob(student.Dob);
                    cmd.Parameters.AddWithValue("@dob", dob.HasValue ? (object)dob.Value : DBNull.Value);

                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(student.Email) ? (object)DBNull.Value : student.Email);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(student.Phone) ? (object)DBNull.Value : student.Phone);
                    cmd.Parameters.AddWithValue("@program", string.IsNullOrWhiteSpace(student.Program) ? (object)DBNull.Value : student.Program);
                    cmd.Parameters.AddWithValue("@gender", string.IsNullOrWhiteSpace(student.Gender) ? (object)DBNull.Value : student.Gender);
                    cmd.Parameters.AddWithValue("@score", student.Score);
                    cmd.Parameters.AddWithValue("@attempted", student.Attempted);
                    cmd.Parameters.AddWithValue("@studentId", student.StudentId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }                       
}