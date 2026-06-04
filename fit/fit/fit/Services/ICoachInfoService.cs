using fit.DTOs;
using fit.Models;
using System;
using System.Collections.Generic;

namespace fit.Services
{
    public interface ICoachInfoService
    {
        CoachInfo Save(Guid userId, CoachInfoRequest request);
        CoachInfo GetByUserId(Guid userId);
        IEnumerable<CoachInfo> GetAll();
        void UpdateProfileMedia(UpdateProfileMediaRequest request);
    }
}
