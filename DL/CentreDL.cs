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
    public class CentreDL
    {
        public static List<CentreBL> Centres = new List<CentreBL>();

        public static void SeedDefaultCentres()
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = @"
                    INSERT IGNORE INTO centres (centre_name, total_seats, filled_seats) VALUES
                    ('Lahore', 500, 0),
                    ('Gujranwala', 100, 0),
                    ('Islamabad', 300, 0),
                    ('Faisalabad', 100, 0);";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void LoadCentreDetails()
        {
            Centres.Clear();

            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT centre_id, centre_name, total_seats, filled_seats FROM centres";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Centres.Add(new CentreBL(
                            reader.GetInt32("centre_id"),
                            reader.GetString("centre_name"),
                            reader.GetInt32("total_seats"),
                            reader.GetInt32("filled_seats")
                        ));
                    }
                }
            }
        }

        public static void UpdateFilledSeats(int centreId, int filledSeats)
        {
            using (MySqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "UPDATE centres SET filled_seats = @filledSeats WHERE centre_id = @centreId";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@filledSeats", filledSeats);
                    cmd.Parameters.AddWithValue("@centreId", centreId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}