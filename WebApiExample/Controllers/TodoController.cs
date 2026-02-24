using Microsoft.AspNetCore.Mvc;
using WebApiExample.Models;

namespace Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private static List<TodoItem> _items = new();
    private static int _nextId = 1;

    // Параметр id здесь лишний - метод GetAll не должен принимать id
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_items);
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)   // метод получения сущности
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TodoItem item) // метод создания сущности
    {
        item.Id = _nextId++;
        _items.Add(item);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] TodoItem update) // метод обновления сущности 
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();

        item.Title = update.Title;
        item.IsDone = update.IsDone;

        return NoContent();
    }

    [HttpDelete("{id}")] 
    public IActionResult Delete(int id) // метод удаления сущности
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        _items.Remove(item);
        return NoContent();
    }
}

public class TodoItem 
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsDone { get; set; }
}
