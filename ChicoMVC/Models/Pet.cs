using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChicoMVC.Models
{
    [Table("Pet")]
    public class Pet
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo {0} é obrigatório.")]
        public string NomePet { get; set; }
        
        public DateTime? DataNascimento{ get; set; }


        public Tutor Tutor { get; set; }
        public int? TutorId { get; set; }

    }
}