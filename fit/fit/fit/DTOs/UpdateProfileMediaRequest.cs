using System;

namespace fit.DTOs
{
    public class UpdateProfileMediaRequest
    {
        public Guid UserId { get; set; }
        public string Bio { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
