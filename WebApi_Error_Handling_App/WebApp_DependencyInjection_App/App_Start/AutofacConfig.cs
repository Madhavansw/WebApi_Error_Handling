using Autofac;
using Autofac.Integration.Mvc;
using System.Reflection;
using System.Web.Mvc;
using WebApp_DependencyInjection_App.Data;
using WebApp_DependencyInjection_App.Repositories;
using WebApp_DependencyInjection_App.Services;
using WebApp_DependencyInjection_App.Services.AutofacDIWebApp.Services;

namespace WebApp_DependencyInjection_App
{

    public static class AutofacConfig
    {
        public static void RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // 1. Register DbContext
            builder.RegisterType<EmployeeDbContext>()
                   .InstancePerRequest();

            // 2. Register Repository
            builder.RegisterType<EmployeeRepository>()
                   .As<IEmployeeRepository>()
                   .InstancePerRequest();

            // 3. Register Service
            builder.RegisterType<EmployeeService>()
                   .As<IEmployeeService>()
                   .InstancePerRequest();

            // 4. Register MVC Controllers
            // Enable Property Injection
            builder.RegisterControllers(Assembly.GetExecutingAssembly())
                   .PropertiesAutowired();

            // 5. Build Autofac container
            var container = builder.Build();

            // 6. Set Autofac as MVC dependency resolver
            DependencyResolver.SetResolver(
                new AutofacDependencyResolver(container));
        }
    }
}

