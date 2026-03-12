using SemanticSearch.Services; // Ensure this namespace matches your folder

var builder = WebApplication.CreateBuilder(args);

// --- 1. Register CORS Policy ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 1. Register the Search Engine as a Singleton (Loaded once on i7-6600U startup)
builder.Services.AddSingleton<ISearchService, SearchService>();

// 2. Add standard API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 3. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 4. Added a simple root redirect to help you avoid 404s in the browser
app.MapGet("/", () => Results.Redirect("/openapi/v1.json"));

app.UseAuthorization();

app.UseDefaultFiles(); // Tells it to look for index.html by default
app.UseStaticFiles();  // Enables serving files from wwwroot

app.MapControllers();

app.Run();
