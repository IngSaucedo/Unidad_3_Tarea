namespace Unidad_3_Tarea.Models.ViewModels
{
    public class DetallesViewModel
    {
        public int id { get; set; }
        public string nombre { get; set; } = null!;
        public string observaciones { get; set; } = null!;
        public string habitad { get; set; } = null!;
        public int idclase { get; set; }
        public double peso { get; set; }
        public int tamaño { get; set; }

    }
}
