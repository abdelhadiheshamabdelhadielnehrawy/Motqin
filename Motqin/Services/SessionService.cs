using Motqin.Data;
using Motqin.Models.Session;
using System.Threading.Tasks;

namespace Motqin.Services
{
    public interface ISessionService
    {
        Task<StudySession?> GetById(int id);
    }

    public class SessionService : ISessionService
    {
        private readonly AppDbContext context;

        public SessionService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<StudySession?> GetById(int id) => await context.StudySessions.FindAsync(id);
    }
}
