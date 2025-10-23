using Unidad_3_Tarea.Models.Entities;
using Unidad_3_Tarea.Models.ViewModels;
using Unidad_3_Tarea.Repositories;

namespace Unidad_3_Tarea.Services
{
    public class ClaseService
    {
        public ClaseService(Repository<Clase> ClasesRepository) {
           this.ClasesRepository = ClasesRepository;
        }
        public Repository<Clase> ClasesRepository { get;}
        public ClasesViewModel GetClases()
        {
            ClasesViewModel vm = new ClasesViewModel();
            vm.Clases = ClasesRepository.GetAll().OrderBy(x => x.Nombre)
               .Select(x => new ClasesModel()
               {
                   Id = x.Id,
                   Nombre = x.Nombre ?? "--Sin Nombre--",
                   Descripcion = x.Descripcion ?? ""

               });
            return vm;
        }

    }
}
