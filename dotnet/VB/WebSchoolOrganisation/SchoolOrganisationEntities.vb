Imports Microsoft.EntityFrameworkCore

Public Class Teacher
    Public Property Id As Integer
    Public Property Name As String = String.Empty
End Class

Public Class Country
    Public Property Id As Integer
    Public Property Name As String = String.Empty
End Class

Public Class SchoolOrganisationEntities
    Inherits DbContext

    Public Sub New(options As DbContextOptions(Of SchoolOrganisationEntities))
        MyBase.New(options)
    End Sub

    Public ReadOnly Property Teachers As DbSet(Of Teacher)
        Get
            Return Me.Set(Of Teacher)()
        End Get
    End Property

    Public ReadOnly Property Countries As DbSet(Of Country)
        Get
            Return Me.Set(Of Country)()
        End Get
    End Property

    Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
        MyBase.OnModelCreating(modelBuilder)

        modelBuilder.Entity(Of Teacher)(Sub(entity)
                                            entity.ToTable("Teacher", "dbo")
                                            entity.HasKey(Function(teacher) New With {teacher.Id, teacher.Name})
                                            entity.Property(Function(teacher) teacher.Id).ValueGeneratedNever()
                                            entity.Property(Function(teacher) teacher.Name).HasMaxLength(50).IsRequired()
                                        End Sub)

        modelBuilder.Entity(Of Country)(Sub(entity)
                                            entity.ToTable("Country", "dbo")
                                            entity.HasKey(Function(country) country.Id)
                                            entity.Property(Function(country) country.Id).ValueGeneratedNever()
                                            entity.Property(Function(country) country.Name).IsRequired()
                                        End Sub)
    End Sub
End Class
