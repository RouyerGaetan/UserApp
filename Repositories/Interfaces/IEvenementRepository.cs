using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserApp.Models;

namespace UserApp.Repositories.Interfaces
{
    public interface IEvenementRepository
    {
        Task<Evenement?> GetByIdAsync(int id);
        Task<Evenement?> GetByIdWithClubAsync(int id);

        Task<IEnumerable<Evenement>> GetAllAsync();
        Task<IEnumerable<Evenement>> GetFilteredAsync(string? searchTerm, string? sport, string? city, decimal? maxPrice, DateTime? date, string? dateFilter, int page, int pageSize, bool onlyAvailable);
        Task<IEnumerable<Evenement>> GetEvenementsByClubIdAsync(int clubId);

        Task<int> GetCountFilteredAsync(string? searchTerm, string? sport, string? city, decimal? maxPrice, DateTime? date, string? dateFilter, bool onlyAvailable);
        Task AddAsync(Evenement evenement);
        Task UpdateAsync(Evenement evenement);
        Task DeleteAsync(Evenement evenement);
        Task<bool> IsOwnerAsync(int evenementId, string userId);
    }
}
