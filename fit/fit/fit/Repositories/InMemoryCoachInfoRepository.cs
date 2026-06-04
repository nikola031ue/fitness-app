using fit.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace fit.Repositories
{
    public class InMemoryCoachInfoRepository : ICoachInfoRepository
    {
        private readonly List<CoachInfo> _coachInfos = new List<CoachInfo>();
        private int _nextId = 1;

        public CoachInfo Create(CoachInfo coachInfo)
        {
            coachInfo.Id = _nextId++;
            _coachInfos.Add(coachInfo);
            return coachInfo;
        }

        public CoachInfo GetByUserId(Guid userId)
        {
            return _coachInfos.FirstOrDefault(c => c.UserId == userId);
        }

        public IEnumerable<CoachInfo> GetAll()
        {
            return _coachInfos.ToList();
        }

        public void Update(CoachInfo coachInfo)
        {
            var existing = _coachInfos.FirstOrDefault(c => c.UserId == coachInfo.UserId);
            if (existing == null) return;
            existing.Sport = coachInfo.Sport;
            existing.YearsOfExperience = coachInfo.YearsOfExperience;
            existing.City = coachInfo.City;
            existing.Municipality = coachInfo.Municipality;
            existing.WorkingDays = coachInfo.WorkingDays;
            existing.WorkingHoursFrom = coachInfo.WorkingHoursFrom;
            existing.WorkingHoursTo = coachInfo.WorkingHoursTo;
            existing.Certificates = coachInfo.Certificates;
            existing.Bio = coachInfo.Bio;
        }

        public void UpdateProfileMedia(Guid userId, string bio, string profileImageUrl)
        {
            var coachInfo = _coachInfos.FirstOrDefault(c => c.UserId == userId);
            if (coachInfo != null)
            {
                coachInfo.Bio = bio;
                coachInfo.ProfileImageUrl = profileImageUrl;
            }
        }
    }
}
