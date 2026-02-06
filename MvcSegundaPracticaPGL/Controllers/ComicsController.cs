using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaPGL.Models;
using MvcSegundaPracticaPGL.Repositories;

namespace MvcSegundaPracticaPGL.Controllers
{
    public class ComicsController : Controller
    {
        RepositoryComics repo;

        public ComicsController()
        {
            this.repo = new RepositoryComics();
        }
        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();
            return View(comics);
        }

        public IActionResult Details(int id)
        {
            Comic comic = this.repo.FindComic(id);
            return View(comic);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Comic comic)
        {
            await this.repo.CreateComic(comic);
            ViewData["MENSAJE"] = "Comic creado";
            return RedirectToAction("Index");
            //Comic comic = this.repo.FindComic(id);
            //return View(comic);
        }
    }
}
