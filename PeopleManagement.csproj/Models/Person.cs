using System.ComponentModel.DataAnnotations;

namespace PeopleManagement.Models;

public class Person
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(50)]
    public string SecondName { get; set; } = "";

    [MaxLength(50)]
    public string? ThirdName { get; set; }

    [Range(0, 150)]
    public int Age { get; set; }
}
