using Microsoft.EntityFrameworkCore;
using ToDoApi;

var builder = WebApplication.CreateBuilder(args);

//Add DI - AddService
builder.Services.AddDbContext<ToDoDB>(opt => opt.UseInMemoryDatabase("TodoList"));

var app = builder.Build();

//Configure pipeline - UseMethod .. 

app.MapGet("/todoitems",async(ToDoDB db)=>await db.Todos.ToListAsync());
app.MapGet("/todoitems/{id}", async (int id, ToDoDB db) => await db.Todos.FindAsync(id));
app.MapPost("/todoitems", async (ToDoItem todo, ToDoDB db) =>
{
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todoitems/{todo.Id}", todo);
});
app.MapPut("/todoitems/{id}", async (int id, ToDoItem inputTodo, ToDoDB db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo == null) return Results.NotFound();
    todo.Name = inputTodo.Name;
    todo.IsComplete = inputTodo.IsComplete;
    await db.SaveChangesAsync();
    return Results.NoContent();

});

app.MapDelete("/todoitems/{id}", async (int id, ToDoDB db) => {
    if (await db.Todos.FindAsync(id) is ToDoItem todo)
    {
        db.Todos.Remove(todo);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
    return Results.NotFound();


});


app.Run();
