using System.ComponentModel.DataAnnotations;

namespace CarManagementStudio.Models;

public abstract class BaseModel
{
    [Key]
    public int Id { get; set; }
}
