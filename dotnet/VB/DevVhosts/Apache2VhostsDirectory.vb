Imports System.IO
Imports System.Text.Json

Public Class Apache2VhostsDirectory
    Private Shared _instance As Apache2VhostsDirectory
    Private Shared _defaultPath As String = "C:\Program Files (x86)\Apache Software Foundation\Apache2.2\conf\vhosts"

    Public ReadOnly Property DirectoryName() As String
        Get
            Dim envValue As String = Environment.GetEnvironmentVariable("DEVVHOSTS_VHOST_DIRECTORY")
            If Not String.IsNullOrWhiteSpace(envValue) Then
                Return envValue.Trim()
            End If

            Dim jsonFilePath As String = Path.Combine(AppContext.BaseDirectory, "appsettings.json")
            If File.Exists(jsonFilePath) Then
                Using settings As JsonDocument = JsonDocument.Parse(File.ReadAllText(jsonFilePath))
                    Dim configuredPath As JsonElement
                    If settings.RootElement.TryGetProperty("VhostDirectory", configuredPath) AndAlso configuredPath.ValueKind = JsonValueKind.String Then
                        Dim configuredPathValue As String = configuredPath.GetString()
                        If Not String.IsNullOrWhiteSpace(configuredPathValue) Then
                            Return configuredPathValue.Trim()
                        End If
                    End If
                End Using
            End If

            Return _defaultPath
        End Get
    End Property

    Private Sub New()

    End Sub

    Public Shared Function GetInstance() As Apache2VhostsDirectory
        If _instance Is Nothing Then
            _instance = New Apache2VhostsDirectory
        End If
        Return _instance
    End Function

    Public Function GetVhosts() As IEnumerable(Of Apache2Vhost)
        If Directory.Exists(DirectoryName) Then
            Return From f In Directory.GetFiles(DirectoryName)
                Where f.EndsWith(".conf")
                Select New Apache2Vhost(f)
        Else
            Return Nothing
        End If
    End Function
End Class
