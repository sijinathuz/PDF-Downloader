using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace TraX.Transaction.Service
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }


        public void ConfigureServices(IServiceCollection services)
        {
            var connectionString =
                Configuration.GetConnectionString("JobConnection");


            services.AddHangfire(config =>
            {
                config.SetDataCompatibilityLevel(
                    CompatibilityLevel.Version_170)

                .UseSimpleAssemblyNameTypeSerializer()

                .UseRecommendedSerializerSettings()

                .UseSqlServerStorage(
                    connectionString,
                    new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout =
                            TimeSpan.FromMinutes(5),

                        SlidingInvisibilityTimeout =
                            TimeSpan.FromMinutes(5),

                        QueuePollInterval =
                            TimeSpan.FromMinutes(1),

                        UseRecommendedIsolationLevel = true,

                        DisableGlobalLocks = true,

                        SchemaName = "TransactionJobs"
                    });
            });


            services.AddHangfireServer();


            // Register PDF service
            services.AddScoped<ITransactionScreening,
                TransactionScreeningProcess>();


            // Angular/API controllers
            services.AddControllers();
        }


        public void Configure(
            IApplicationBuilder app,
            IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }


            app.UseRouting();


            app.UseHangfireDashboard("/jobs");


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();


                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync(
                        "Transaction Service Running");
                });

            });
        }
    }
}