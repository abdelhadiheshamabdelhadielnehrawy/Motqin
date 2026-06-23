using Motqin.Data;
using Motqin.Models.Session;
using System.Threading.Tasks;

namespace Motqin.Services
{
    public interface ISessionService
    {
        Task<SpacedRepetitionSession?> GetById(int id);
    }

    public class SessionService : ISessionService
    {
        private readonly AppDbContext context;

        public SessionService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<SpacedRepetitionSession?> GetById(int id) => await context.SpacedRepetitionSessions.FindAsync(id);
    }
}
