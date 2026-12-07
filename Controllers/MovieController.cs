using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Services;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Controllers
{
    [Route("Movie")]
    public class MovieController : Controller
    {
        private readonly IMovieService _movies;
        private readonly IRentalService _rentals;
        private readonly ICustomerService _customerService;

        public MovieController(IMovieService movies, IRentalService rentals, ICustomerService customerService)
        {
            _movies = movies;
            _rentals = rentals;
            _customerService = customerService;
        }

        private static readonly List<Customer> customers = new()
        {
            new Customer { Id = 1, Name = "Customer 1" },
            new Customer { Id = 2, Name = "Customer 2" },
            new Customer { Id = 3, Name = "Customer 3" },
        };

        private async Task LoadGenresAsync(Guid? selectedId = null)
        {
            var genres = await _movies.GetGenresAsync();
            ViewData["GenreId"] = new SelectList(genres, "Id", "Name", selectedId);
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            pageSize = Math.Clamp(pageSize, 1, 50);
            var result = await _movies.GetPagedAsync(sortOrder, page, pageSize);
            var totalPages = Math.Max(1, (int)Math.Ceiling(result.TotalCount / (double)pageSize));

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParam"] = sortOrder == "name" ? "name_desc" : "name";
            ViewData["GenreSortParam"] = sortOrder == "genre" ? "genre_desc" : "genre";
            ViewData["Page"] = result.Page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;

            return View(result.Items);
        }

        [Route("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var vm = await _movies.GetDetailsAsync(id);
            if (vm == null) return NotFound();

            var allCustomers = await _customerService.GetAllAsync();
            ViewData["CustomerId"] = new SelectList(allCustomers, "Id", "Name");
            return View(vm);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,ImageUrl,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            await _movies.CreateAsync(movie);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();

            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ImageUrl,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            if (!await _movies.UpdateAsync(movie)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost("Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movies.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Rent/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int id, int customerId)
        {
            var result = await _rentals.RentAsync(id, customerId);
            TempData[result.Success ? "Success" : "Error"] = result.Success ? "Film loué avec succès." : result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost("AddReview/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, string author, int rating, string? comment, string? tags)
        {
            if (await _movies.AddReviewAsync(id, author, rating, comment, tags))
                TempData["Success"] = "Avis ajouté.";
            else
                TempData["Error"] = "L'auteur est obligatoire et la note doit être entre 1 et 5.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [Route("List")]
        public async Task<IActionResult> List()
            => View(await _movies.GetAllOrderedAsync());

        [Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int? month, int year)
        {
            if (month == null)
            {
                return Content($"Films sortis en {year}");
            }
            return Content($"Films sortis en {month}/{year}");
        }

        [Route("Customers")]
        public IActionResult Customers()
        {
            var viewModel = new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = customers
            };
            return View(viewModel);
        }

        [Route("CustomerDetails/{id:int}")]
        public IActionResult CustomerDetails(int id)
        {
            var customer = customers.FirstOrDefault(c => c.Id == id);

            if (customer == null)
            {
                return Content("Client introuvable");
            }
            return Content($"Client : {customer.Name}");
        }
    }
}