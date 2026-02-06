using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaKBS.Models;
using MvcSegundaPracticaKBS.Repositories;

namespace MvcSegundaPracticaKBS.Controllers
{
    public class ComicController : Controller
    {
        RepositoryComics repo;

        public ComicController()
        {
            this.repo = new RepositoryComics();
        }

        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();

            return View(comics);
        }

        public IActionResult DetailsComic(int idcomic)
        {
            Comic c = this.repo.FindComic(idcomic);
            return View(c);

        }

        public async Task<IActionResult> CreateComic()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateComic(Comic c)
        {
            await this.repo.InsertComic(c.Nombre, c.Imagen, c.Descripcion);

            return RedirectToAction("Index");

        }



    }
}
