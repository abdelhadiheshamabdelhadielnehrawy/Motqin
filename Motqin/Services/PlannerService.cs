using Microsoft.EntityFrameworkCore;
using Motqin.Data;
using Motqin.Dtos.Planner;
using Motqin.Models;

namespace Motqin.Services
{
    public interface IPlannerService
    {
        Task<FreeTime> AddFreeTime(FreetimeDto freeTime);
        Task DeleteFreeTime(int id);
        Task<UserLessons> AddLessonToBeStudied(ToBeStudiedDto userLesson);
    }

    public class PlannerService : IPlannerService
    {
        private readonly AppDbContext context;

        public PlannerService(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<FreeTime> AddFreeTime(FreetimeDto freeTime)
        {
            var freetime = new FreeTime() { 
                UserId = freeTime.UserId,
                StartTime = freeTime.StartTime,
                EndTime = freeTime.EndTime,
                StartDate = freeTime.StartDate,
                EndDate = freeTime.EndDate,
                Days = freeTime.Days
            };
            await context.UserFreeTimes.AddAsync(freetime);
            await context.SaveChangesAsync();
            return freetime;
        }

        public async Task DeleteFreeTime(int id)
        {
            var freetime = await context.UserFreeTimes.FindAsync(id);
            if (freetime == null) return;
            context.UserFreeTimes.Remove(freetime);
            await context.SaveChangesAsync();
        }

        public async Task<UserLessons> AddLessonToBeStudied(ToBeStudiedDto userLesson)
        {
            var userlesson = new UserLessons()
            {
                UserId = userLesson.UserId,
                LessonId = userLesson.LessonId,
                Complted = false
            };
            await context.UserToBeStudiedLessons.AddAsync(userlesson);
            await context.SaveChangesAsync();
            return userlesson;
        }
    }
}
