using Microsoft.EntityFrameworkCore;
using Motqin.Data;
using Motqin.Dtos.Competitions;
using Motqin.Enums;

namespace Motqin.Services
{
    public interface ICompetitionService
    {
        Task<IEnumerable<Acheivement>> GetTopNUsersByAcheivement(int n);
        Task<IEnumerable<Referal>> GetTopNUsersByReferal(int n);
        Task<IEnumerable<Streak>> GetTopNUsersByStreak(int n);
    }

    public class CompetitionService : ICompetitionService
    {
        private readonly AppDbContext context;

        public CompetitionService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Referal>> GetTopNUsersByReferal(int n)
        {
            return await context.Users
                .Select(u => new Referal
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    ReferalNo = u.InvitedUsers.Count
                })
                .OrderByDescending(x => x.ReferalNo)
                .Take(n)
                .ToListAsync();
        }
        public async Task<IEnumerable<Streak>> GetTopNUsersByStreak(int n)
        {
            return await context.Users
                .Select(u => new Streak
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    DaysNo = u.LoginStreak
                })
                .OrderByDescending(x => x.DaysNo)
                .Take(n)
                .ToListAsync();
        }
        public async Task<IEnumerable<Acheivement>> GetTopNUsersByAcheivement(int n)
        {
            var (startOfWeek, endOfWeek) = GetCurrentWeekRange();
            return await context.StudySessions
                .Where(s =>
                    s.Status == StudySessionStatuses.Completed &&
                    s.Start >= startOfWeek &&
                    s.Start < endOfWeek)
                .GroupBy(s => s.UserID)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalMinutes = g.Sum(x => x.DurationMinutes)
                })
                .OrderByDescending(x => x.TotalMinutes)
                .Take(n)
                .Join(
                    context.Users,
                    x => x.UserId,
                    u => u.Id,
                    (x, u) => new Acheivement()
                    {
                        UserId = u.Id,
                        UserName = u.UserName,
                        Duration = x.TotalMinutes
                    })
                .ToListAsync();
        }


        private static (DateTime Start, DateTime End) GetCurrentWeekRange()
        {
            var today = DateTime.UtcNow.Date;

            var start = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);

            if (today.DayOfWeek == DayOfWeek.Sunday)
                start = today.AddDays(-6);

            return (start, start.AddDays(7));
        }
    }
}
