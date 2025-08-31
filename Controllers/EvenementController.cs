using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using UserApp.Models;
using UserApp.Services.Interfaces;

namespace UserApp.Controllers
{
    public class EvenementController : Controller
    {
        private readonly IEvenementService _evenementService;
        private readonly ILogger<EvenementController> _logger;
        private readonly ISportService _sportService;
        private readonly ICityService _cityService;
        public EvenementController(
            IEvenementService evenementService,
            ILogger<EvenementController> logger,
            ISportService sportService,
            ICityService cityService)
        {
            _evenementService = evenementService;
            _logger = logger;
            _sportService = sportService;
            _cityService = cityService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            var evenement = await _evenementService.GetEvenementByIdWithClubAsync(id);

            if (evenement == null)
            {
                _logger.LogWarning("Détail de l’événement introuvable pour l’ID {Id}", id);
                return NotFound();
            }

            return View(evenement);
        }

        private void ChargerFiltres()
        {
            ViewBag.Sports = _sportService.GetAllSports();
            ViewBag.Villes = _cityService.GetAllVilles();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> PageEvenement(
            string? searchTerm,
            string? sport,
            string? city,
            decimal? maxPrice,
            DateTime? date,
            string? dateFilter,
            int page = 1,
            int pageSize = 6,
            bool onlyAvailable = false)
        {
            var pagedResult = await _evenementService.GetEvenementsWithFilterAsync(
                searchTerm, sport, city, maxPrice, date, dateFilter, page, pageSize, onlyAvailable);

            int totalPages = (int)Math.Ceiling((double)pagedResult.TotalCount / pageSize);

            ViewData["searchTerm"] = searchTerm;
            ViewData["sport"] = sport;
            ViewData["city"] = city;
            ViewData["maxPrice"] = maxPrice;
            ViewData["date"] = date?.ToString("yyyy-MM-dd");
            ViewData["dateFilter"] = dateFilter;
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;
            ViewData["onlyAvailable"] = onlyAvailable;

            ChargerFiltres();

            return View(pagedResult.Items);
        }
    }
}
