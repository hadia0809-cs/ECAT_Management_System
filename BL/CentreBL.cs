using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAT_Management_System.BL
{
    public class CentreBL
    {
        public int CentreId;
        public string CentreName;
        public int TotalSeats;
        public int FilledSeats;

        public CentreBL()
        {
            CentreId = 0;
            CentreName = "";
            TotalSeats = 0;
            FilledSeats = 0;
        }

        public CentreBL(int centreId, string centreName, int totalSeats, int filledSeats)
        {
            CentreId = centreId;
            CentreName = centreName;
            TotalSeats = totalSeats;
            FilledSeats = filledSeats;
        }

        public int GetAvailableSeats()
        {
            return TotalSeats - FilledSeats;
        }
    }
}