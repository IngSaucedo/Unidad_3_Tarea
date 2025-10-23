using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unidad_3_Tarea.Models.Entities;
using Unidad_3_Tarea.Models.ViewModels;
using Unidad_3_Tarea.Services;

namespace Unidad_3_Tarea.Controllers
{
    public class HomeController : Controller
    {

        public HomeController(ClaseService claseservice) {
            this.ClaseService = claseservice;
        }

        private readonly ClaseService ClaseService;

        public IActionResult Index()
        {
            var vm = ClaseService.GetClases();
           
            return View(vm);
        }
    }
}
