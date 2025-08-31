using System.Collections.Generic;
using System.Threading.Tasks;
using UserApp.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UserApp.ViewModels;

public interface IReservationService
{
    Task<List<Reservation>> GetUserReservationsAsync(string userId);
    Task<bool> TryCreateReservationAsync(ReservationViewModel model, string userId, ModelStateDictionary modelState);
    Task<bool> CancelReservationAsync(int reservationId, string userId);
    Task<List<Reservation>> GetPastReservationsAsync(string userId);
    Task<Dictionary<string, List<Reservation>>> GetSpectateursParEvenementAsync(string organisateurId);
}
