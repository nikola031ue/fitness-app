using System;
using System.Collections.Generic;

namespace fit.DTOs
{
    public class ProfileResponse
    {
        public Guid UserId { get; set; }
        public string Role { get; set; }

        // User fields
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        // Coach fields (null for regular users)
        public string Sport { get; set; }
        public int? YearsOfExperience { get; set; }
        public string City { get; set; }
        public string Municipality { get; set; }
        public List<string> WorkingDays { get; set; }
        public string WorkingHoursFrom { get; set; }
        public string WorkingHoursTo { get; set; }
        public string Certificates { get; set; }
        public string Bio { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
