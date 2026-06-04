using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace fit
{
    public class CoachInfoRequest
    {
        [Required]
        public string Sport { get; set; }

        [Required]
        [Range(0, 100)]
        public int YearsOfExperience { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Municipality { get; set; }

        [Required]
        public List<string> WorkingDays { get; set; }

        [Required]
        public string WorkingHoursFrom { get; set; }

        [Required]
        public string WorkingHoursTo { get; set; }

        public string Certificates { get; set; }

        public string Bio { get; set; }

        public string ProfileImageUrl { get; set; }
    }
}
