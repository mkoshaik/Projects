using CRUDExample.Filters.ActionFilters;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RespositoryContracts;
using ServiceContracts;
using Services;
using Microsoft.EntityFrameworkCore.InMemory;
using ContactsManager.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRUDExample.StartUpExtensions
{
    public static class ConfigureServicesExtension
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration, 
            IWebHostEnvironment environment)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new ResponseHeaderActionFilter("My-Custom-Global-Key", "My-Custom-Global-Value", 2));
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });


            services.AddScoped<ICountriesRepository, CountriesRepository>();
            services.AddScoped<IPersonsRepository, PersonsRepository>();
            services.AddScoped<ICountriesService, CountriesService>();
            services.AddScoped<IPersonsAdderService, PersonsAdderService>();
            services.AddScoped<PersonsGetterService, PersonsGetterService>();
            services.AddScoped<IPersonsGetterService, PersonsGetterServiceWithExcelEdited>();
           // services.AddScoped<IPersonsGetterService, PersonsGetterServiceChild>();
            services.AddScoped<IPersonsSorterService, PersonsSorterService>();
            services.AddScoped<IPersonsUpdaterService, PersonsUpdaterService>();
            services.AddScoped<IPersonsDeleterService, PersonsDeleterService>();

            // CONDITIONAL DATABASE REGISTRATION - BEFORE builder.Build()
            if (environment.IsEnvironment("Test"))
            {
                // Test environment: Use InMemory database
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("DatabaseForTesting");
                });
            }
            else
            {
                // Production/Development: Use SQL Server
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                });
            }

            //Enable Identity in this project
            services.AddIdentity<ApplicationUser, ApplicationRole>((options) => {
                options.Password.RequiredLength = 5;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = false;
                options.Password.RequiredUniqueChars = 3;

            })
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<ApplicationDbContext>().AddUserStore<UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, 
                Guid>>().AddRoleStore<RoleStore<ApplicationRole, ApplicationDbContext, Guid>>();

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
                options.AddPolicy("NotAuthorized", policy =>
                {
                    policy.RequireAssertion(context =>
                    {
                        return !context.User.Identity.IsAuthenticated;
                    });
                });
            });
            services.ConfigureApplicationCookie(options => {
                options.LoginPath = "/Account/Login";
            });
            services.AddHttpLogging(options =>
            {
                options.LoggingFields =
                Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestPropertiesAndHeaders | Microsoft.AspNetCore.HttpLogging
                .HttpLoggingFields.ResponsePropertiesAndHeaders;
            });



        return services; 
        }

    }
}
