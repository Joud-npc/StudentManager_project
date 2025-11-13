using System.ComponentModel.DataAnnotations;

namespace StudentManager.Models
{
    // Représente un étudiant dans l'application
    public class Student
    {
        // Id sera automatiquement utilisé par EF comme clé primaire
        public int Id { get; set; }

        [Required(ErrorMessage = "Le prénom est requis")]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100)]
        public string LastName { get; set; }

        // Champ optionnel : âge
        [Range(0, 150)]
        public int? Age { get; set; }
    }
}