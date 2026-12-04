
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movies.Client.ApiServices;
using Movies.Client.Models;
[Authorize]
public class MoviesController : Controller
{
    private readonly IMovieApiService _movieApiService;
    
    public MoviesController(IMovieApiService movieApiService)
    {
        _movieApiService = movieApiService;
    }

    // GET: MOVIES
    public async Task<IActionResult> Index()    
    {
        return View(await _movieApiService.GetMovies());
    }

    // GET: MOVIES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _movieApiService.GetMovie(id.Value);
        return movie is null ? NotFound() : View(movie);
    }

    // GET: MOVIES/Create
    [Authorize(Roles = "admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: MOVIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create([Bind("Title,Rating,Genre,ReleaseDate,ImageUrl,Owner")] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        await _movieApiService.CreateMovie(movie);
        return RedirectToAction(nameof(Index));
    }

    // GET: MOVIES/Edit/5
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _movieApiService.GetMovie(id.Value);
        return movie is null ? NotFound() : View(movie);
    }

    // POST: MOVIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Rating,Genre,ReleaseDate,ImageUrl,Owner")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        await _movieApiService.UpdateMovie(movie);
        return RedirectToAction(nameof(Index));
    }

    // GET: MOVIES/Delete/5
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _movieApiService.GetMovie(id.Value);
        return movie is null ? NotFound() : View(movie);
    }

    // POST: MOVIES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _movieApiService.DeleteMovie(id);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> OnlyAdmin()
    {
        var userInfo = await _movieApiService.GetUserInfo();
        return View(userInfo);
    }

    public async Task Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    }
}
