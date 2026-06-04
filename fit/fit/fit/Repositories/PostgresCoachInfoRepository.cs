using fit.Repositories;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace fit
{
    public class PostgresCoachInfoRepository : ICoachInfoRepository
    {
        private readonly Infrastructure.DbConnectionFactory _connectionFactory;

        public PostgresCoachInfoRepository(Infrastructure.DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public CoachInfo Create(CoachInfo coachInfo)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    int profileId;

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT INTO coach_profiles
                                (user_id, sport, years_of_experience, city, municipality, certificates, bio, profile_image_url)
                            VALUES
                                (@userId, @sport, @yearsOfExperience, @city, @municipality, @certificates, @bio, @profileImageUrl)
                            RETURNING id";

                        AddParameter(cmd, "userId", coachInfo.UserId);
                        AddParameter(cmd, "sport", coachInfo.Sport);
                        AddParameter(cmd, "yearsOfExperience", coachInfo.YearsOfExperience);
                        AddParameter(cmd, "city", (object)coachInfo.City ?? DBNull.Value);
                        AddParameter(cmd, "municipality", (object)coachInfo.Municipality ?? DBNull.Value);
                        AddParameter(cmd, "certificates", (object)coachInfo.Certificates ?? DBNull.Value);
                        AddParameter(cmd, "bio", (object)coachInfo.Bio ?? DBNull.Value);
                        AddParameter(cmd, "profileImageUrl", (object)coachInfo.ProfileImageUrl ?? DBNull.Value);

                        profileId = Convert.ToInt32(cmd.ExecuteScalar());
                        coachInfo.Id = profileId;
                    }

                    if (coachInfo.WorkingDays != null)
                    {
                        foreach (var day in coachInfo.WorkingDays)
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText = @"
                                    INSERT INTO coach_working_days (coach_profile_id, day_of_week)
                                    VALUES (@profileId, @day)
                                    ON CONFLICT (coach_profile_id, day_of_week) DO NOTHING";
                                AddParameter(cmd, "profileId", profileId);
                                AddParameter(cmd, "day", day);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(coachInfo.WorkingHoursFrom) && !string.IsNullOrEmpty(coachInfo.WorkingHoursTo))
                    {
                        foreach (var day in coachInfo.WorkingDays ?? new List<string>())
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText = @"
                                    INSERT INTO coach_working_hours (coach_profile_id, day_of_week, hours_from, hours_to)
                                    VALUES (@profileId, @day, @hoursFrom::time, @hoursTo::time)
                                    ON CONFLICT (coach_profile_id, day_of_week) DO NOTHING";
                                AddParameter(cmd, "profileId", profileId);
                                AddParameter(cmd, "day", day);
                                AddParameter(cmd, "hoursFrom", coachInfo.WorkingHoursFrom);
                                AddParameter(cmd, "hoursTo", coachInfo.WorkingHoursTo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tx.Commit();
                    return coachInfo;
                }
            }
        }

        public CoachInfo GetByUserId(Guid userId)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                CoachInfo coachInfo = null;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT id, user_id, sport, years_of_experience, city, municipality, certificates, bio, profile_image_url
                        FROM coach_profiles
                        WHERE user_id = @userId";
                    AddParameter(cmd, "userId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        coachInfo = MapCoachInfo(reader);
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT day_of_week FROM coach_working_days
                        WHERE coach_profile_id = @profileId
                        ORDER BY CASE day_of_week
                            WHEN 'Monday'    THEN 1 WHEN 'Tuesday'  THEN 2
                            WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4
                            WHEN 'Friday'    THEN 5 WHEN 'Saturday' THEN 6
                            WHEN 'Sunday'    THEN 7 END";
                    AddParameter(cmd, "profileId", coachInfo.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        coachInfo.WorkingDays = new List<string>();
                        while (reader.Read())
                            coachInfo.WorkingDays.Add(reader.GetString(0));
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT hours_from, hours_to FROM coach_working_hours
                        WHERE coach_profile_id = @profileId
                        LIMIT 1";
                    AddParameter(cmd, "profileId", coachInfo.Id);
                    using (var reader = (NpgsqlDataReader)cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            coachInfo.WorkingHoursFrom = reader.GetTimeSpan(0).ToString(@"hh\:mm");
                            coachInfo.WorkingHoursTo   = reader.GetTimeSpan(1).ToString(@"hh\:mm");
                        }
                    }
                }

                return coachInfo;
            }
        }

        public IEnumerable<CoachInfo> GetAll()
        {
            var coaches = new List<CoachInfo>();

            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT cp.id, cp.user_id, cp.sport, cp.years_of_experience, cp.city, cp.municipality, cp.certificates, cp.bio, cp.profile_image_url,
                               string_agg(wd.day_of_week, ',' ORDER BY
                                   CASE wd.day_of_week
                                       WHEN 'Monday' THEN 1 WHEN 'Tuesday' THEN 2
                                       WHEN 'Wednesday' THEN 3 WHEN 'Thursday' THEN 4
                                       WHEN 'Friday' THEN 5 WHEN 'Saturday' THEN 6
                                       WHEN 'Sunday' THEN 7 END) AS working_days,
                               MIN(wh.hours_from::text) AS hours_from,
                               MIN(wh.hours_to::text)   AS hours_to
                        FROM coach_profiles cp
                        LEFT JOIN (
                            SELECT DISTINCT coach_profile_id, day_of_week
                            FROM coach_working_days
                        ) wd ON wd.coach_profile_id = cp.id
                        LEFT JOIN coach_working_hours wh ON wh.coach_profile_id = cp.id
                        GROUP BY cp.id";

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var coach = MapCoachInfo(reader);
                            var workingDaysRaw = reader.IsDBNull(reader.GetOrdinal("working_days")) ? null : reader.GetString(reader.GetOrdinal("working_days"));
                            coach.WorkingDays = workingDaysRaw != null
                                ? new List<string>(workingDaysRaw.Split(','))
                                : new List<string>();
                            coach.WorkingHoursFrom = reader.IsDBNull(reader.GetOrdinal("hours_from")) ? null : reader.GetString(reader.GetOrdinal("hours_from")).Substring(0, 5);
                            coach.WorkingHoursTo   = reader.IsDBNull(reader.GetOrdinal("hours_to"))   ? null : reader.GetString(reader.GetOrdinal("hours_to")).Substring(0, 5);
                            coaches.Add(coach);
                        }
                    }
                }
            }

            return coaches;
        }

        public void Update(CoachInfo coachInfo)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            UPDATE coach_profiles
                            SET sport = @sport,
                                years_of_experience = @yearsOfExperience,
                                city = @city,
                                municipality = @municipality,
                                certificates = @certificates,
                                bio = @bio
                            WHERE user_id = @userId";
                        AddParameter(cmd, "sport", coachInfo.Sport);
                        AddParameter(cmd, "yearsOfExperience", coachInfo.YearsOfExperience);
                        AddParameter(cmd, "city", (object)coachInfo.City ?? DBNull.Value);
                        AddParameter(cmd, "municipality", (object)coachInfo.Municipality ?? DBNull.Value);
                        AddParameter(cmd, "certificates", (object)coachInfo.Certificates ?? DBNull.Value);
                        AddParameter(cmd, "bio", (object)coachInfo.Bio ?? DBNull.Value);
                        AddParameter(cmd, "userId", coachInfo.UserId);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "DELETE FROM coach_working_hours WHERE coach_profile_id = (SELECT id FROM coach_profiles WHERE user_id = @userId)";
                        AddParameter(cmd, "userId", coachInfo.UserId);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "DELETE FROM coach_working_days WHERE coach_profile_id = (SELECT id FROM coach_profiles WHERE user_id = @userId)";
                        AddParameter(cmd, "userId", coachInfo.UserId);
                        cmd.ExecuteNonQuery();
                    }

                    if (coachInfo.WorkingDays != null)
                    {
                        foreach (var day in coachInfo.WorkingDays)
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText = @"
                                    INSERT INTO coach_working_days (coach_profile_id, day_of_week)
                                    SELECT id, @day FROM coach_profiles WHERE user_id = @userId
                                    ON CONFLICT (coach_profile_id, day_of_week) DO NOTHING";
                                AddParameter(cmd, "day", day);
                                AddParameter(cmd, "userId", coachInfo.UserId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(coachInfo.WorkingHoursFrom) && !string.IsNullOrEmpty(coachInfo.WorkingHoursTo)
                        && coachInfo.WorkingDays != null)
                    {
                        foreach (var day in coachInfo.WorkingDays)
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText = @"
                                    INSERT INTO coach_working_hours (coach_profile_id, day_of_week, hours_from, hours_to)
                                    SELECT id, @day, @hoursFrom::time, @hoursTo::time FROM coach_profiles WHERE user_id = @userId
                                    ON CONFLICT (coach_profile_id, day_of_week) DO NOTHING";
                                AddParameter(cmd, "day", day);
                                AddParameter(cmd, "hoursFrom", coachInfo.WorkingHoursFrom);
                                AddParameter(cmd, "hoursTo", coachInfo.WorkingHoursTo);
                                AddParameter(cmd, "userId", coachInfo.UserId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tx.Commit();
                }
            }
        }

        public void UpdateProfileMedia(Guid userId, string bio, string profileImageUrl)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE coach_profiles SET bio = @bio, profile_image_url = @profileImageUrl WHERE user_id = @userId";
                    AddParameter(cmd, "bio", bio);
                    AddParameter(cmd, "profileImageUrl", profileImageUrl);
                    AddParameter(cmd, "userId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static CoachInfo MapCoachInfo(IDataReader reader)
        {
            return new CoachInfo
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
                Sport = reader.GetString(reader.GetOrdinal("sport")),
                YearsOfExperience = reader.GetInt32(reader.GetOrdinal("years_of_experience")),
                City = reader.IsDBNull(reader.GetOrdinal("city")) ? null : reader.GetString(reader.GetOrdinal("city")),
                Municipality = reader.IsDBNull(reader.GetOrdinal("municipality")) ? null : reader.GetString(reader.GetOrdinal("municipality")),
                Certificates = reader.IsDBNull(reader.GetOrdinal("certificates")) ? null : reader.GetString(reader.GetOrdinal("certificates")),
                Bio = reader.IsDBNull(reader.GetOrdinal("bio")) ? null : reader.GetString(reader.GetOrdinal("bio")),
                ProfileImageUrl = reader.IsDBNull(reader.GetOrdinal("profile_image_url")) ? null : reader.GetString(reader.GetOrdinal("profile_image_url"))
            };
        }

        private static void AddParameter(IDbCommand cmd, string name, object value)
        {
            var param = cmd.CreateParameter();
            param.ParameterName = name;
            param.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(param);
        }
    }
}
