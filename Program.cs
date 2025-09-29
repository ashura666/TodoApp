using TodoApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.UseDefaultFiles();
app.UseStaticFiles();

var todos = new List<TodoApp.Models.TodoItems>
{
    new TodoApp.Models.TodoItems { Id = 1, Title = "Task 1", IsDone = false }
};
int nextId = todos.Any() ? todos.Max(t => t.Id) : 0;

app.MapGet("/api/todos", () => Results.Ok(todos));

app.MapPost("/api/todos", (TodoApp.Models.TodoItems item) =>
{
    item.Id = Interlocked.Increment(ref nextId);
    todos.Add(item);
    return Results.Created($"/api/todos/{item.Id}", item);
});

app.MapPut("/api/todos/{id}/toggle", (int id) =>
{
    var t = todos.FirstOrDefault(x => x.Id == id);
    if (t is null) return Results.NotFound();
    t.IsDone = !t.IsDone;
    return Results.Ok(t);
});

app.MapDelete("/api/todos/{id}", (int id) =>
{
    var t = todos.FirstOrDefault(x => x.Id == id);
    if (t is null) return Results.NotFound();
    todos.Remove(t);
    return Results.NoContent();
});

app.Run();
