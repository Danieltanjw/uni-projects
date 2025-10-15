using ICT2106Module3.Components.Scheduler;
using ICT2106Module3.Components.StaffManagement;
using ICT2106Module3.DataSource;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.RequestMapper;
using ICT2106Module3.Components.PublicAreas;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.BarFridge;
using ICT2106Module3.Components.Authenticate;
using ICT2106Module3.Components.Payment;
using ICT2106Module3.Components.Requests;
using ICT2106Module3.DataSource.RequestGateway;
using ICT2106Module3.Components.CleaningStatus;
using ICT2106Module3.Components.Notification;
using ICT2106Module3.Components.Count;
using ICT2106Module3.Components.Requests;

namespace ICT2106Module3
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
            
            //Dependency Injection
            services.AddScoped<IHouseKeepingDB, HouseKeepingDB>();
            services.AddScoped<IStaffGateway, StaffGateway>();
            services.AddScoped<IStaffManagement, StaffManagement>();
            services.AddScoped<IStaffScheduleMapper, StaffScheduleMapper>();
            services.AddScoped<IAssignmentGateway, AssignmentGateway>();
            services.AddScoped<IStaffShiftGateway, StaffShiftGateway>();
            services.AddScoped<IScheduleBuilder, ScheduleBuilder>();
            services.AddScoped<INotification, Notification>();
            
            //team-5 injection
            services.AddScoped<ICount, GuestRoomControl>();
            services.AddScoped<ICount, PublicAreaControl>();
            services.AddScoped<IGuestRoom, GuestRoomControl>();
            services.AddScoped<IPublicArea, PublicAreaControl>();
            services.AddScoped<IBarFridge, BarFridgeControl>();
            services.AddScoped<iPostCharge, PostCharge>();

            services.AddScoped<IAuthenticate, Authenticate>();
            services.AddScoped<IScheduler, Scheduler>();
            services.AddScoped<AssignmentFactory, AssignmentFactory>();
            services.AddScoped<StaffFactory, StaffFactory>();
            
            //Team 3 Injection
            services.AddScoped<ILaundryService,LaundryServiceManagement>();
            services.AddScoped<ILaundryServiceMapper, LaundryServiceMapper>();
            services.AddScoped<IGeneralRequest, GeneralRequestManagement>();
            services.AddScoped<IGeneralRequestMapper, GeneralRequestMapper>();
            services.AddScoped<IRoomService, RoomServiceManagement>();
            services.AddScoped<IRoomServiceMapper, RoomServiceMapper>();
            services.AddScoped<IPricedItem, PricedItemManagement>();
            services.AddScoped<IPricedItemMapper, PricedItemMapper>();
            services.AddScoped<ILostAndFoundGateway, LostAndFoundGateway>();
            services.AddScoped<ILostAndFound, LostAndFoundManagement>();
            services.AddScoped<IMaintenanceIssueGateway, MaintenanceIssueGateway>();
            services.AddScoped<IMaintenance, MaintenanceManagement>();

            services.AddSession();

            //db injection
            services.AddDbContext<HouseKeepingDB>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("ApplicationContext")));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error404");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=login}/{id?}");
                
                endpoints.MapControllerRoute(
                    name: "GuestRoomController",
                    pattern: "{controller=GuestRoom}/{action=GuestRoomList}/{id?}");
                
                endpoints.MapControllerRoute(
                    name: "PublicAreaController",
                    pattern: "{controller=PublicArea}/{action=PublicAreaList}/{id?}");


                endpoints.MapControllerRoute(
                    name: "BarFridgeController",
                    pattern: "{controller=BarFridgeController}/{action=BarFridgeList}/{id?}");

                endpoints.MapControllerRoute(
                    name: "StaffManagement",
                    pattern: "{controller=StaffManagement}/{action=ManageStaff}/{id?}");

                endpoints.MapControllerRoute(
                    name: "Notification",
                    pattern: "{controller=Notification}/{action=AssignmentComplete}/{id?}");

                endpoints.MapControllerRoute(
                    name: "Scheduler",
                    pattern: "{controller=Scheduler}/{action=OverallSchedulePage}/{id?}");

                endpoints.MapControllerRoute(
                   name: "LostAndFoundController",
                   pattern: "{controller=LostAndFoundController}/{action=LostAndFound}/{id?}");

            });
        }
    }
}