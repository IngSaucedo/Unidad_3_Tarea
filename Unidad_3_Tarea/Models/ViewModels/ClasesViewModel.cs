namespace Unidad_3_Tarea.Models.ViewModels
{
    public class ClasesViewModel
    {
        public IEnumerable<ClasesModel> Clases { get; set; } = null!;
    }
    public class ClasesModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

    }
}
