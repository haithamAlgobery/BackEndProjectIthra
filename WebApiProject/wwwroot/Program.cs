using SignalRTest.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ≈÷«›… SignalR
builder.Services.AddSignalR();

var app = builder.Build();





// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();  // „Â„ ·Ê » ‘€· HTML „‰ ‰›” «·„‘—Ê⁄

app.MapHub<ChatHub>("/chatHub"); // Â–« „”«— Hub


////  ‘€Ì· SignalR
//app.MapHub<UploadHub>("/uploadHub");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
