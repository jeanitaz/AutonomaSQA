using Actividad_Autonoma_QA.Services;
using Microsoft.AspNetCore.Mvc;

namespace Actividad_Autonoma_QA.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokemonService _service;

        public PokemonController(PokemonService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _service.GetPokemonsAsync();
            return View(lista);
        }

        public async Task<IActionResult> Details(string url)
        {
            if (string.IsNullOrEmpty(url))
                return RedirectToAction("Index");

            var pokemon = await _service.GetPokemonAsync(url);
            return View(pokemon);
        }
    }
}
