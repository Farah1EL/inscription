using System.ComponentModel.DataAnnotations;

namespace inscription.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(20) ]
        public string login { get; set; }
        [Required]

        public string password { get; set; }
        [Required, MaxLength(20)]

        public string nom { get; set; }
        [Required, MaxLength(20)]

        public string prenom { get; set; }
        public int tantatives { get; set; } = 0;


        public Boolean bloque {  get; set; }=false;
    }
}
