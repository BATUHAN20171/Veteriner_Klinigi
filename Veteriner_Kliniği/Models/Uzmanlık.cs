using System.ComponentModel.DataAnnotations;

namespace Veteriner_Kliniği.Models;

public class Uzmanlık
{
    public int id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string ad { get; set; } = "";

    public List<Veteriner> veterinerler { get; set; } = new();
}
