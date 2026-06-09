var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços MVC com suporte a Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware de erros em desenvolvimento
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

// Rota padrão — aponta para AlunoController, action Cadastrar
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Aluno}/{action=Cadastrar}/{id?}");

app.Run();
