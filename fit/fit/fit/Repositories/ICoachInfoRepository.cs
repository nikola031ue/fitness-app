using fit.Models;
using System;
using System.Collections.Generic;

namespace fit.Repositories
{
    public interface ICoachInfoRepository
    {
        CoachInfo Create(CoachInfo coachInfo);
        CoachInfo GetByUserId(Guid userId);
        IEnumerable<CoachInfo> GetAll();
        void Update(CoachInfo coachInfo);
        void UpdateProfileMedia(Guid userId, string bio, string profileImageUrl);
    }
}
