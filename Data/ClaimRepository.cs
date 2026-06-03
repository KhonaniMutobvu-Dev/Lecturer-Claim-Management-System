using CLAIM.MANAGEMENT.PORTAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace CLAIM.MANAGEMENT.PORTAL.Data
{
    // This acts as your database
    public static class ClaimRepository
    {
        public static List<Claim> Claims = new List<Claim>();
        public static List<Lecturer> Lecturers = new List<Lecturer>();

        static ClaimRepository()
        {
            // Initialize with some sample data for testing if needed
        }
    }
}
