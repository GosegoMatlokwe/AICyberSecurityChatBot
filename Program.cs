var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<AICyberSecurityChatBot.Services.CyberSecAiService>();

var app = builder.Build();
app.UseStaticFiles(); // This tells the API to serve your wwwroot/index.html

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseDefaultFiles(); // Tells the server to automatically look for 'index.html'
app.UseStaticFiles();  // Grants the server permission to serve files from the 'wwwroot' folder
app.MapControllers();

app.Run();
