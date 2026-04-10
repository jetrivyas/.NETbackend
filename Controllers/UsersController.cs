using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

// Controller for CRUD operations on users using an in-memory list
[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    // In-memory user store (no database required)
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Name = "Alice", Email = "alice@example.com" },
        new User { Id = 2, Name = "Bob", Email = "bob@example.com" }
    };

    // GET /users - Retrieve all users
    [HttpGet]
    public IActionResult GetAll() => Ok(Users);

    // GET /users/{id} - Retrieve a user by ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        return user is null ? NotFound(new { error = $"User {id} not found." }) : Ok(user);
    }

    // POST /users - Create a new user
    [HttpPost]
    public IActionResult Create([FromBody] User user)
    {
        // Auto-assign next available ID
        user.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 1;
        Users.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // PUT /users/{id} - Update an existing user
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] User updated)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound(new { error = $"User {id} not found." });

        user.Name = updated.Name;
        user.Email = updated.Email;
        return Ok(user);
    }

    // DELETE /users/{id} - Remove a user by ID
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound(new { error = $"User {id} not found." });

        Users.Remove(user);
        return NoContent();
    }
}
