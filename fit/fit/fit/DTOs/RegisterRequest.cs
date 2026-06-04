using System.ComponentModel.DataAnnotations;
using fit.Models;

namespace fit.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }

        /// <summary>
        /// Allowed values: Admin, Coach, User. Defaults to User if not provided.
        /// </summary>
        public UserRole Role { get; set; } = UserRole.User;
    }
}
