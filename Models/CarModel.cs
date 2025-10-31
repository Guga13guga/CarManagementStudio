using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementStudio.Models;

[Table("Cars")]
public class CarModel:BaseModel
{
    [StringLength(50)]
    public string? Make { get; set; }

    [StringLength(50,MinimumLength =3)]
    public string? Model { get; set; }
    public DateTime Year { get; set; }
    public string? Color { get; set; }

    [ForeignKey("Person")]
    public int PersonId { get; set; }
    public Person? Person { get; set; }
}
