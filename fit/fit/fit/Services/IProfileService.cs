using fit.DTOs;
using System;

namespace fit.Services
{
    public interface IProfileService
    {
        ProfileResponse GetProfile(Guid userId, string role);
        void UpdateProfile(Guid userId, string role, UpdateProfileRequest request);
    }
}
