using Contacts.Domain;
using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.GetContacts;
using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Storage;
using Contacts.Storages;
using Microsoft.EntityFrameworkCore;




namespace Contacts
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            var Connection = builder.Configuration.GetConnectionString("Postgres");
            builder.Services.AddDbContextPool<DbContextContacts>(x => x.UseNpgsql(Connection));


            builder.Services.AddTransient<DbContextContacts>();

            builder.Services.AddScoped<ICreateContactStorage, CreateContactStorage>()
                .AddScoped<IGetAllContactsStorage, GetAllContactsStorage>()
                .AddScoped<IUpdateContactStorage, UpdateContactStorage>()
                .AddScoped<IDeleteContactStorage, DeleteContactStorage>();


            builder.Services.AddScoped<CreateContactUseCase>()
                .AddScoped<GetAllContactsUseCase>()
                .AddScoped<UpdateContactUseCase>()
                .AddScoped<DeleteContactUseCase>();

            builder.Services.AddSingleton<IUnitOfWork>(s => new UnitOfWork(s));

            var app = builder.Build();



            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            else
            {
                // Автоматическая миграция
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<DbContextContacts>();
                    db.Database.Migrate(); // применяет все доступные миграции
                }
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
