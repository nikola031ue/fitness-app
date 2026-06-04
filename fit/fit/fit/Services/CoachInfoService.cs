using fit.DTOs;
using fit.Models;
using fit.Repositories;
using fit.Services;
using System;
using System.Collections.Generic;

namespace fit
{
    public class CoachInfoService : ICoachInfoService
    {
        private readonly ICoachInfoRepository _coachInfoRepository;

        public CoachInfoService(ICoachInfoRepository coachInfoRepository)
        {
            _coachInfoRepository = coachInfoRepository;
        }

        public CoachInfo Save(Guid userId, CoachInfoRequest request)
        {
            var coachInfo = new CoachInfo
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
                Bio = request.Bio,
                ProfileImageUrl = request.ProfileImageUrl
            };

            return _coachInfoRepository.Create(coachInfo);
        }

        public CoachInfo GetByUserId(Guid userId)
        {
            return _coachInfoRepository.GetByUserId(userId);
        }

        public IEnumerable<CoachInfo> GetAll()
        {
            return _coachInfoRepository.GetAll();
        }

        public void UpdateProfileMedia(UpdateProfileMediaRequest request)
        {
            _coachInfoRepository.UpdateProfileMedia(request.UserId, request.Bio, request.ProfileImageUrl);
        }
    }
}
