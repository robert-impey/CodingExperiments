Imports Microsoft.EntityFrameworkCore
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        Dim connectionString = builder.Configuration.GetConnectionString("SchoolOrganisation")
        builder.Services.AddDbContext(Of SchoolOrganisationEntities)(
            Sub(options)
                options.UseSqlServer(connectionString)
            End Sub)

        Dim app = builder.Build()
        app.UseDefaultFiles()
        app.UseStaticFiles()
        TeacherApi.MapTeacherEndpoints(app)
        app.Run()
    End Sub
End Module
