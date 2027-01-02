var builder = WebApplication.CreateBuilder(args);
//before the build 
var app = builder.Build();
//configure the HTTP request pipeline.
app.Run();