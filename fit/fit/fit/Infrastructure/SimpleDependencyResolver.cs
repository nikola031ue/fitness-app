using System;
using System.Collections.Generic;
using System.Web.Http.Dependencies;
using fit.Repositories;
using fit.Services;

namespace fit.Infrastructure
{
    /// <summary>
    /// Minimal dependency resolver — wire up your services here.
    /// Replace with Autofac/Unity/etc. for larger applications.
    /// </summary>
    public class SimpleDependencyResolver : IDependencyResolver
    {
        private readonly IUserRepository _userRepository;
        private readonly ICoachInfoRepository _coachInfoRepository;

        public SimpleDependencyResolver()
        {
            var dbFactory = new DbConnectionFactory();
            _userRepository = new PostgresUserRepository(dbFactory);
            _coachInfoRepository = new PostgresCoachInfoRepository(dbFactory);
        }

        public IDependencyScope BeginScope() => this;

        public object GetService(Type serviceType)
        {
            if (serviceType == typeof(Controllers.AuthController))
                return new Controllers.AuthController(new AuthService(_userRepository));

            if (serviceType == typeof(Controllers.CoachInfoController))
                return new Controllers.CoachInfoController(new CoachInfoService(_coachInfoRepository));

            if (serviceType == typeof(Controllers.ProfileController))
                return new Controllers.ProfileController(new ProfileService(_userRepository, _coachInfoRepository));

            return null;
        }

        public IEnumerable<object> GetServices(Type serviceType) => new List<object>();

        public void Dispose() { }
    }
}
