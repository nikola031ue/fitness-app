using fit.DTOs;
using fit.Models;
using fit.Repositories;
using System;

namespace fit.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICoachInfoRepository _coachInfoRepository;

        public ProfileService(IUserRepository userRepository, ICoachInfoRepository coachInfoRepository)
        {
            _userRepository = userRepository;
            _coachInfoRepository = coachInfoRepository;
        }

        public ProfileResponse GetProfile(Guid userId, string role)
        {
            var user = _userRepository.GetById(userId);
            if (user == null) return null;

            var response = new ProfileResponse
            {
                UserId = user.Id,
                Role = role,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };

            if (string.Equals(role, UserRole.Coach.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var coach = _coachInfoRepository.GetByUserId(userId);
                if (coach != null)
                {
                    response.Sport = coach.Sport;
                    response.YearsOfExperience = coach.YearsOfExperience;
                    response.City = coach.City;
                    response.Municipality = coach.Municipality;
                    response.WorkingDays = coach.WorkingDays;
                    response.WorkingHoursFrom = coach.WorkingHoursFrom;
                    response.WorkingHoursTo = coach.WorkingHoursTo;
                    response.Certificates = coach.Certificates;
                    response.Bio = coach.Bio;
                    response.ProfileImageUrl = coach.ProfileImageUrl;
                }
            }

            return response;
        }

        public void UpdateProfile(Guid userId, string role, UpdateProfileRequest request)
        {
            if (string.Equals(role, UserRole.Coach.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var coach = new CoachInfo
                {
                    UserId = userId,
                    Sport = request.Sport,
                    YearsOfExperience = request.YearsOfExperience,
                    City = request.City,
                    Municipality = request.Municipality,
                    WorkingDays = request.WorkingDays,
                    WorkingHoursFrom = request.WorkingHoursFrom,
                    WorkingHoursTo = request.WorkingHoursTo,
                    Certificates = request.Certificates,
                    Bio = request.Bio
                };
                _coachInfoRepository.Update(coach);
            }
            else
            {
                _userRepository.UpdateProfile(userId, request.FirstName, request.LastName);
            }
        }
    }
}
