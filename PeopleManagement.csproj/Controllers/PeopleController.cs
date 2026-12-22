using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleManagement.Data;
using PeopleManagement.Models;

namespace PeopleManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeopleController : ControllerBase
{
    private readonly AppDbContext _db;

    public PeopleController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Person>>> GetAll()
    {
        return await _db.People.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Person>> GetById(int id)
    {
        var person = await _db.People.FindAsync(id);
        if (person == null) return NotFound();
        return person;
    }

    [HttpPost]
    public async Task<ActionResult<Person>> Create(Person person)
    {
        person.Id = 0;
        _db.People.Add(person);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Person input)
    {
        var person = await _db.People.FindAsync(id);
        if (person == null) return NotFound();

        person.FirstName = input.FirstName;
        person.SecondName = input.SecondName;
        person.ThirdName = input.ThirdName;
        person.Age = input.Age;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var person = await _db.People.FindAsync(id);
        if (person == null) return NotFound();

        _db.People.Remove(person);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
