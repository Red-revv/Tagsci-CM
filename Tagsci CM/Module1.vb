Imports System.IO
Imports System.Xml.Serialization


<Serializable>
    Public Class StudentAccount
        Public Property UserID As Integer
        Public Property Username As String
        Public Property Password As String
        Public Property Grade As String
        Public Property Section As String
    End Class

    <Serializable>
    Public Class StudentReport
        Public Property ReportID As Integer
        Public Property UserID As Integer
        Public Property Category As String
        Public Property Description As String
        Public Property PhotoPath As String
        Public Property Status As String
        Public Property DateSubmitted As String
    End Class

    <Serializable>
    Public Class AppDatabase
        Public Property Users As List(Of StudentAccount)
        Public Property Reports As List(Of StudentReport)

        Public Sub New()
            Users = New List(Of StudentAccount)()
            Reports = New List(Of StudentReport)()
        End Sub
    End Class


Public Module DatabaseHelper

        Public ReadOnly DataFolder As String =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "TagScisCaseManager")

        Public ReadOnly DbPath As String =
            Path.Combine(DataFolder, "TagScisDatabase.xml")

        Public ReadOnly PhotoFolder As String =
            Path.Combine(DataFolder, "UploadedPhotos")

        Public CurrentUserID As Integer = 0
        Public CurrentUsername As String = ""

        Private Database As AppDatabase

    Public Sub InitializeDatabase()

            If Not Directory.Exists(DataFolder) Then
                Directory.CreateDirectory(DataFolder)
            End If

            If Not Directory.Exists(PhotoFolder) Then
                Directory.CreateDirectory(PhotoFolder)
            End If

            If File.Exists(DbPath) Then

                Try
                    Dim serializer As New XmlSerializer(
                        GetType(AppDatabase))

                    Using stream As New FileStream(
                        DbPath, FileMode.Open, FileAccess.Read)

                        Database = CType(
                            serializer.Deserialize(stream),
                            AppDatabase)

                    End Using

                Catch ex As Exception

                    MessageBox.Show(
                        "The database could not be loaded: " &
                        ex.Message)

                    Database = New AppDatabase()

                End Try

            Else

                Database = New AppDatabase()
                SaveDatabase()

            End If

            If Database Is Nothing Then
                Database = New AppDatabase()
            End If

            If Database.Users Is Nothing Then
                Database.Users = New List(Of StudentAccount)()
            End If

            If Database.Reports Is Nothing Then
                Database.Reports = New List(Of StudentReport)()
            End If

        End Sub

    Public Sub SaveDatabase()

            If Database Is Nothing Then
                Database = New AppDatabase()
            End If

            If Not Directory.Exists(DataFolder) Then
                Directory.CreateDirectory(DataFolder)
            End If

            Dim serializer As New XmlSerializer(
                GetType(AppDatabase))

            Using stream As New FileStream(
                DbPath, FileMode.Create, FileAccess.Write)

                serializer.Serialize(stream, Database)

            End Using

        End Sub


    Public Function RegisterUser(
            username As String,
            password As String,
            grade As String,
            section As String) As Boolean

            If Database Is Nothing Then
                InitializeDatabase()
            End If

            Dim existingUser = Database.Users.FirstOrDefault(
                Function(u) String.Equals(
                    u.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase))

            If existingUser IsNot Nothing Then
                Return False
            End If

            Dim newUser As New StudentAccount With {
                .UserID = If(Database.Users.Count = 0,
                             1,
                             Database.Users.Max(
                                 Function(u) u.UserID) + 1),
                .Username = username.Trim(),
                .Password = password,
                .Grade = grade,
                .Section = section
            }

            Database.Users.Add(newUser)

            SaveDatabase()

            CurrentUserID = newUser.UserID
            CurrentUsername = newUser.Username

            Return True

        End Function


    Public Function LoginUser(
            username As String,
            password As String) As Boolean

            If Database Is Nothing Then
                InitializeDatabase()
            End If

            Dim foundUser = Database.Users.FirstOrDefault(
                Function(u) String.Equals(
                    u.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase) AndAlso
                    u.Password = password)

            If foundUser IsNot Nothing Then

                CurrentUserID = foundUser.UserID
                CurrentUsername = foundUser.Username

                Return True

            End If

            Return False

        End Function


    Public Function AddReport(
            category As String,
            description As String,
            photoPath As String) As Boolean

            If Database Is Nothing Then
                InitializeDatabase()
            End If

            If CurrentUserID = 0 Then
                Return False
            End If

            Dim savedPhoto As String = ""


        If Not String.IsNullOrWhiteSpace(photoPath) AndAlso
                File.Exists(photoPath) Then

                Dim extension As String =
                    Path.GetExtension(photoPath)

                Dim newFileName As String =
                    Guid.NewGuid().ToString() & extension

                savedPhoto = Path.Combine(
                    PhotoFolder, newFileName)

                File.Copy(photoPath, savedPhoto, True)

            End If

            Dim newReport As New StudentReport With {
                .ReportID = If(Database.Reports.Count = 0,
                               1,
                               Database.Reports.Max(
                                   Function(r) r.ReportID) + 1),
                .UserID = CurrentUserID,
                .Category = category,
                .Description = description,
                .PhotoPath = savedPhoto,
                .Status = "Pending",
                .DateSubmitted = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss")
            }

            Database.Reports.Add(newReport)

            SaveDatabase()

            Return True

        End Function


    Public Function GetUserReports() As List(Of StudentReport)

            If Database Is Nothing Then
                InitializeDatabase()
            End If

            Return Database.Reports.
                Where(Function(r) r.UserID = CurrentUserID).
                OrderByDescending(Function(r) r.ReportID).
                ToList()

        End Function


    Public Function GetReportByID(
            reportID As Integer) As StudentReport

        If Database Is Nothing Then
            InitializeDatabase()
        End If

        Return Database.Reports.FirstOrDefault(
                Function(r) r.ReportID = reportID AndAlso
                            r.UserID = CurrentUserID)

    End Function
    Public Sub UpdateReportStatus(
            reportID As Integer,
            newStatus As String)

            If Database Is Nothing Then
                InitializeDatabase()
            End If

            Dim selectedReport =
                Database.Reports.FirstOrDefault(
                    Function(r) r.ReportID = reportID)

            If selectedReport IsNot Nothing Then

                If newStatus = "Pending" OrElse
                   newStatus = "In Progress" OrElse
                   newStatus = "Resolved" Then

                    selectedReport.Status = newStatus
                    SaveDatabase()

                End If

            End If

        End Sub

    End Module
