using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementStudio.Models;

[Table("IdCards")]
public class IdCard:BaseModel
{
    public string? CardNumber { get; set; }
    public DateTime ExpirationDate { get; set; }

    [StringLength(11,MinimumLength =11)]
    public string? PersonalNumber { get; set; }

    [ForeignKey("Person")]
    public int UserId { get; set; }
    public Person? Person { get; set; }
}
