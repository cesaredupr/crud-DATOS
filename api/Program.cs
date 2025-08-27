using MongoDB.Bson;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

var mongoConn = Environment.GetEnvironmentVariable("Mongo__ConnectionString") ?? "mongodb://mongo:27017";
var dbName    = Environment.GetEnvironmentVariable("Mongo__Database")         ?? "todoapp";
var colName   = Environment.GetEnvironmentVariable("Mongo__Collection")       ?? "tasks";

var client = new MongoClient(mongoConn);
var db     = client.GetDatabase(dbName);
var tasks  = db.GetCollection<TodoDoc>(colName);

app.MapGet("/", () => Results.Ok(new { service = "api", ok = true }));

app.MapGet("/api/tasks", async () =>
{
    var list = await tasks.Find(Builders<TodoDoc>.Filter.Empty).ToListAsync();
    return Results.Ok(list);
});

app.MapGet("/api/tasks/{id}", async (string id) =>
{
    if (!ObjectId.TryParse(id, out _)) return Results.BadRequest(new { error = "invalid id" });
    var doc = await tasks.Find(x => x.Id == id).FirstOrDefaultAsync();
    return doc is null ? Results.NotFound() : Results.Ok(doc);
});

app.MapPost("/api/tasks", async (TodoCreate input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
        return Results.BadRequest(new { error = "title required" });

    var doc = new TodoDoc
    {
        Id = ObjectId.GenerateNewId().ToString(),
        Title = input.Title.Trim(),
        Description = input.Description,
        Done = input.Done
    };
    await tasks.InsertOneAsync(doc);
    return Results.Created($"/api/tasks/{doc.Id}", doc);
});

app.MapPut("/api/tasks/{id}", async (string id, TodoUpdate input) =>
{
    if (!ObjectId.TryParse(id, out _)) return Results.BadRequest(new { error = "invalid id" });

    var update = Builders<TodoDoc>.Update.Set(x => x.UpdatedAt, DateTime.UtcNow);
    if (input.Title       is not null) update = update.Set(x => x.Title, input.Title);
    if (input.Description is not null) update = update.Set(x => x.Description, input.Description);
    if (input.Done        is not null) update = update.Set(x => x.Done, input.Done.Value);

    var res = await tasks.FindOneAndUpdateAsync<TodoDoc>(
        x => x.Id == id, update,
        new FindOneAndUpdateOptions<TodoDoc> { ReturnDocument = ReturnDocument.After });

    return res is null ? Results.NotFound() : Results.Ok(res);
});

app.MapDelete("/api/tasks/{id}", async (string id) =>
{
    if (!ObjectId.TryParse(id, out _)) return Results.BadRequest(new { error = "invalid id" });
    var res = await tasks.DeleteOneAsync(x => x.Id == id);
    return res.DeletedCount == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();
