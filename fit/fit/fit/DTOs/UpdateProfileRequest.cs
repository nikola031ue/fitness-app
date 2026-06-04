using System.Collections.Generic;

namespace fit.DTOs
{
    public class UpdateProfileRequest
    {
        // User fields
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Coach fields
        public string Sport { get; set; }
        public int YearsOfExperience { get; set; }
        public string City { get; set; }
        public string Municipality { get; set; }
        public List<string> WorkingDays { get; set; }
        public string WorkingHoursFrom { get; set; }
        public string WorkingHoursTo { get; set; }
        public string Certificates { get; set; }
        public string Bio { get; set; }
    }
}
