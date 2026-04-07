using Demo1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers;

public class FilmController : Controller
{
    public static List<Film> Films = new()
    {
        new Film
        {
            Id = 1,
            Titre = "Star Wars",
            Genre = "SF",
            Annee = 1977
        },
        new Film
        {
            Id = 2,
            Titre = "Le hobbit",
            Genre = "Aventure",
            Annee = 2012
        },
        new Film
        {
            Id = 3,
            Titre = "Indiana Jones",
            Genre = "Aventure",
            Annee = 1981
        },
        new Film
        {
            Id = 4,
            Titre = "Titanic",
            Genre = "Drame",
            Annee = 1997
        },
        new Film
        {
            Id = 5,
            Titre = "Avatar 3",
            Genre = "SF",
            Annee = 2025
        },
        new Film
        {
            Id = 6,
            Titre = "Scream 7",
            Genre = "Horreur",
            Annee = 2026
        }
    };
    public List<string> Genres { get; set; }
    
    public IActionResult Index(string? genre = null)
    {
        List<Film> filmFiltrer = string.IsNullOrEmpty(genre)
            ? Films
            : Films.Where(f => f.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();
        Genres = Films.Select(f => f.Genre).Distinct().ToList();
        var vm = new FilmViewModel
        {
            Films = filmFiltrer,
            Genres = Genres
        };

        ViewData["Genre"] = genre;

        return View(vm);
    }

    public IActionResult Details(int id)
    {
        Film? film = Films.FirstOrDefault(f => f.Id == id);
        if (film == null)
        {
            return NotFound();
        }
        TempData["Message"] = "Mon super site de films 😋";
        return View(film);
    }
    
    public IActionResult About()
    {
        int totalFilms = Films.Count;

        int totalGenres = Films
            .Select(f => f.Genre)
            .Distinct()
            .Count();

        Film? plusAncien = Films.OrderBy(f => f.Annee).FirstOrDefault();
        Film? plusRecent = Films.OrderByDescending(f => f.Annee).FirstOrDefault();

        string? genrePopulaire = Films
            .GroupBy(f => f.Genre)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key;

        ViewBag.TotalFilms = totalFilms;
        ViewBag.TotalGenres = totalGenres;
        ViewBag.PlusAncien = plusAncien?.Titre;
        ViewBag.PlusRecent = plusRecent?.Titre;
        ViewBag.GenrePopulaire = genrePopulaire;
        return View();
    }
    [HttpGet]
    public IActionResult Ajouter()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Ajouter(Film film)
    {
        if (!ModelState.IsValid)
        {
            return View(film);
        }

        int id = Films.Select(f => f.Id).Max();
        film.Id = id + 1;
        Films.Add(film);
        TempData["AddFilmSuccess"] = "Le film a bien été ajouté";
        return RedirectToAction("Index");
    }
}

public class FilmViewModel
{
    public List<Film> Films { get; set; }
    public List<string> Genres { get; set; }
}