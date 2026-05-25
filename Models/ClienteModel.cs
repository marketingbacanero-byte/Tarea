using System.ComponentModel.DataAnnotations;

namespace Tarea.Models
{
    public class ClienteModel
    {
        public int id { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombres { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Apellidos { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(10, ErrorMessage = "Excedio el número de caracteres permitido")]
        public string Identidad { get; set; }      
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido")]
        public string Correo { get; set; }

        

    }
}
