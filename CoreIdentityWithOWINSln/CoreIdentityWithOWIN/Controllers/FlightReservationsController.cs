using CoreIdentityWithOWIN.Models;
using CoreIdentityWithOWIN.Repositories;
using CoreIdentityWithOWIN.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace CoreIdentityWithOWIN.Controllers

{
    [Authorize]
    public class FlightReservationsController : Controller
    {
        private readonly IFlightReservationRepository _repo;
        private readonly IWebHostEnvironment _env;

        public FlightReservationsController(IFlightReservationRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        public async Task<IActionResult> Index(string searchTerm, string sortOrder, bool? isPaid, int? page)
        {
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.FareSortParm = sortOrder == "fare_asc" ? "fare_desc" : "fare_asc";
            ViewBag.CurrentFilter = isPaid;

            var reservations = await _repo.GetReservationsAsync(searchTerm, sortOrder);

            if (isPaid.HasValue)
            {
                reservations = reservations.Where(r => r.IsPaid == isPaid.Value).ToList();
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;
            var pagedList = reservations.ToPagedList(pageNumber, pageSize);

            ViewBag.AllFlightsList = await _repo.GetAllFlightsAsync();
            ViewBag.CurrentSort = sortOrder;
            ViewBag.SearchTerm = searchTerm;

            return View(pagedList);
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var flights = (await _repo.GetFlightInfosAsync()).ToList(); 
            var airlines = (await _repo.GetAirlinesAsync()).ToList();

            var viewModel = new FlightReservationViewModel
            {
                Airlines = airlines,
                AvailableFlights = flights,
                BookingDate = DateTime.Now
            };

            
            ViewBag.AvailableFlights = flights;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Create", viewModel);
            }
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FlightReservationViewModel model)
        {
            ModelState.Remove("TransitRouteFlights");
            foreach (var key in ModelState.Keys.Where(k => k.Contains("TransitRouteFlights")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid)
            {
                var reservation = new FlightReservation
                {
                    PassengerName = model.PassengerName,
                    PassportNumber = model.PassportNumber,
                    BookingDate = model.BookingDate,
                    MobileNo = model.MobileNo,
                    IsPaid = model.IsPaid,
                    FlightFare = model.FlightFare
                };

                if (model.ProfileFile != null)
                {
                    string imageFileName = await SaveImageFile(model.ProfileFile);
                    reservation.ImageUrl = "~/Images/" + imageFileName;
                }
                else
                {
                    reservation.ImageUrl = "~/Images/NoImage.png";
                }

                var createdReservation = await _repo.AddReservationAsync(reservation);

                if (model.TransitRouteFlights != null && model.TransitRouteFlights.Any())
                {
                    await _repo.AddTransitRoutesAsync(createdReservation.FlightReservationId, model.TransitRouteFlights.ToList());
                }

                // SPA Success Response
                return Json(new { success = true, message = "Reservation Created Successfully!" });
            }

            return Json(new { success = false, message = "Validation Failed!" });
        }

        [HttpGet]
       
        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _repo.GetReservationByIdAsync(id);
            if (reservation == null) return NotFound();

            
            var airlines = (await _repo.GetAirlinesAsync()).ToList();
            var flights = (await _repo.GetFlightInfosAsync()).ToList();

            var viewModel = new FlightReservationViewModel
            {
                FlightReservationId = reservation.FlightReservationId,
                PassengerName = reservation.PassengerName,
                PassportNumber = reservation.PassportNumber,
                BookingDate = reservation.BookingDate,
                MobileNo = reservation.MobileNo,
                IsPaid = reservation.IsPaid,
                FlightFare = reservation.FlightFare,
                ImageUrl = reservation.ImageUrl,
                TransitRouteFlights = reservation.TransitRouteFlights.ToList(),
                Airlines = airlines,
                AvailableFlights = flights
            };

            
            ViewBag.AvailableFlights = flights;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Edit", viewModel);
            }
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FlightReservationViewModel model, string OldImageUrl)
        {
            ModelState.Remove("TransitRouteFlights");
            foreach (var key in ModelState.Keys.Where(k => k.Contains("TransitRouteFlights")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid)
            {
                var existingReservation = await _repo.GetReservationByIdAsync(model.FlightReservationId);
                if (existingReservation == null) return NotFound();

                if (model.ProfileFile != null)
                {
                    DeleteExistingImage(existingReservation.ImageUrl);
                    string imageFileName = await SaveImageFile(model.ProfileFile);
                    existingReservation.ImageUrl = "~/Images/" + imageFileName;
                }
                else
                {
                    existingReservation.ImageUrl = OldImageUrl;
                }

                existingReservation.PassengerName = model.PassengerName;
                existingReservation.PassportNumber = model.PassportNumber;
                existingReservation.BookingDate = model.BookingDate;
                existingReservation.MobileNo = model.MobileNo;
                existingReservation.IsPaid = model.IsPaid;
                existingReservation.FlightFare = model.FlightFare;

                await _repo.UpdateReservationAsync(existingReservation);
                await _repo.DeleteTransitRoutesByReservationIdAsync(model.FlightReservationId);

                if (model.TransitRouteFlights != null)
                {
                    await _repo.AddTransitRoutesAsync(model.FlightReservationId, model.TransitRouteFlights.ToList());
                }

                // SPA Success Response
                return Json(new { success = true, message = "Updated Successfully!" });
            }

            return Json(new { success = false, message = "Update Failed!" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _repo.GetReservationByIdAsync(id);
            if (reservation != null)
            {
                DeleteExistingImage(reservation.ImageUrl);
                await _repo.DeleteReservationAsync(id);
            }
            return Json(new { success = true, message = "Deleted Successfully!" });
        }

        private async Task<string> SaveImageFile(IFormFile profileFile)
        {
            string uniqueName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profileFile.FileName);
            var uploadFolder = Path.Combine(_env.WebRootPath, "Images");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            var filePath = Path.Combine(uploadFolder, uniqueName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await profileFile.CopyToAsync(fileStream);
            }
            return uniqueName;
        }

        private void DeleteExistingImage(string? imageUrl)
        {
            if (!string.IsNullOrEmpty(imageUrl) && !imageUrl.Contains("NoImage.png"))
            {
                string relativePath = imageUrl.Replace("~/", "").Replace("/", "\\");
                string fullPath = Path.Combine(_env.WebRootPath, relativePath);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetFlightDetails(int id)
        {
            var flight = await _repo.GetFlightInfosAsync();
            var selectedFlight = flight.FirstOrDefault(f => f.FlightInfoId == id);
            return Json(selectedFlight);
        }
    }
}