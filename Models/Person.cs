using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementStudio.Models;

[Table("Persons")]
public class Person:BaseModel
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int Age { get; set; }

    public DateTime Birthday { get; set; }

    public List<ContactInfo>? ContactInfos { get; set; }

    public List<CarModel>? Cars { get; set; }

    public IdCard? IdCard { get; set; }
}
