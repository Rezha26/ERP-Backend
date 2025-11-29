using System.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ERPMono.Repository;
using ERPMono.Services;
using backend.Repositories;
using ERPMono.Repository.Master;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ERPMono.Repository.Purchase;
using Npgsql;
using ERPMono.Repository.Production;

namespace WebApplication1
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        //This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            string[] urlCors = Configuration.GetSection("urlCors").Get<List<string>>().ToArray();

            services.AddCors(); //This new
            services.AddHttpClient();//This new
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                    builder =>
                    {
                        builder.WithOrigins(urlCors)
                                            .AllowAnyHeader()
                                            .AllowAnyMethod();
                    });
            });

            var builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json")
                            .AddEnvironmentVariables();
            var config = builder.Build();
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = true;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "ERPMono",
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("1234567890123456789")),
                    ValidAudience = "ERPMonoUser",
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("ApiReader", policy => policy.RequireClaim("scope", "api.read"));
            });
            services.AddCors(options => options.AddPolicy("HMSCorsPolicy", builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()
            ));
            services.AddControllers();

            services.AddScoped<GeneralService>();
            services.AddScoped<ItemRepository>();
            services.AddScoped<SupplierRepository>();
            services.AddScoped<GoodReceivedRepository>();
            services.AddScoped<InvoiceDPRepository>();
            services.AddScoped<CategoryRepository>();
            services.AddScoped<CustomerRepository>();
            services.AddScoped<FinanceRepository>();
            services.AddScoped<KasbankRepository>();
            services.AddScoped<BranchRepository>();
            services.AddScoped<TOPRepository>();
            services.AddScoped<mRoleRepository>();



            services.AddScoped<PekerjaRepository>();
            services.AddScoped<WorkRepository>();
            services.AddScoped<LainyaRepository>();
            services.AddScoped<BranchRepository>();
            services.AddScoped<PurchaseOrderRepository>();
            services.AddScoped<ReturPembelianRepository>();


            services.AddScoped<MutasiStockRepository >();


            services.AddScoped<MaterialRequestRepository>();



            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "API", Version = "v1" });

                // auth
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Masukkan 'Bearer' diikuti dengan token",
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
                //auth
            });
            services.Configure<IISServerOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });
        }

        //This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("swagger/v1/swagger.json", "API v1");
                c.RoutePrefix = string.Empty;
            }

            );
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseCors(//This new
                options => options.WithOrigins("*").AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin()//This new
            );
            //app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
