using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.DL
{
    public class ChallanDL
    {
        public static int GetNextChallanNumber()
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT IFNULL(MAX(challan_no), 1000) + 1 FROM challans";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void CreateChallan(int studentId, int challanNo)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"INSERT INTO challans (challan_no, student_id, payment_status)
                                 VALUES (@challanNo, @studentId, 'Pending')";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@challanNo", challanNo);
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool MarkPaid(string cnic, int challanNo)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"UPDATE challans c
                                 INNER JOIN students s ON c.student_id = s.student_id
                                 SET c.payment_status = 'Paid'
                                 WHERE s.cnic = @cnic AND c.challan_no = @challanNo";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);
                    cmd.Parameters.AddWithValue("@challanNo", challanNo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool ApprovePayment(int challanNo)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "UPDATE challans SET payment_status = 'Paid' WHERE challan_no = @challanNo";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@challanNo", challanNo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static string GetPaymentStatus(string cnic, int challanNo)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"SELECT c.payment_status
                                 FROM challans c
                                 INNER JOIN students s ON c.student_id = s.student_id
                                 WHERE s.cnic = @cnic AND c.challan_no = @challanNo
                                 LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cnic", cnic);
                    cmd.Parameters.AddWithValue("@challanNo", challanNo);

                    object result = cmd.ExecuteScalar();
                    return result == null ? "Invalid Input!" : result.ToString();
                }
            }
        }
    }
}
