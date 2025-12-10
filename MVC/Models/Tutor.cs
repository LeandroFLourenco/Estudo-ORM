namespace ChicoMVC.Models
{
    public class Tutor
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public int? PetId { get; set; }
        public Pet Pet { get; set; }
    }
}
