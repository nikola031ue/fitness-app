using System;
using System.Collections.Generic;

namespace fit
{
    public class CoachInfo
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string Sport { get; set; }
        public int YearsOfExperience { get; set; }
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
