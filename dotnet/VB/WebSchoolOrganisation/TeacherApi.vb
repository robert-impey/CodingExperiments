Imports Microsoft.AspNetCore.Builder
Imports Microsoft.EntityFrameworkCore
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks

Public Module TeacherApi
    Public Sub MapTeacherEndpoints(app As WebApplication)
        Dim getTeachers As Func(Of SchoolOrganisationEntities, Task(Of List(Of String))) =
            Async Function(context As SchoolOrganisationEntities) As Task(Of List(Of String))
                Return Await context.Teachers.AsNoTracking().OrderBy(Function(teacher) teacher.Name).Select(Function(teacher) teacher.Name).ToListAsync()
            End Function
        app.MapGet("/api/teachers", getTeachers)

        Dim getCountries As Func(Of SchoolOrganisationEntities, Task(Of List(Of Country))) =
            Async Function(context As SchoolOrganisationEntities) As Task(Of List(Of Country))
                Return Await context.Countries.AsNoTracking().OrderBy(Function(country) country.Name).ToListAsync()
            End Function
        app.MapGet("/api/countries", getCountries)
    End Sub
End Module
