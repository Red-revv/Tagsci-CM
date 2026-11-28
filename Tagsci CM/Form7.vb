Imports System.IO

Public Class Form7
    Dim filePath As String = "history.txt"

    ' Load saved reports automatically when Form7 opens
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If File.Exists(filePath) Then
            lstHistory.Items.AddRange(File.ReadAllLines(filePath))
        Else
            lstHistory.Items.Add("No reports found.")
        End If
    End Sub

    Private Sub btnMainPage_Click(sender As Object, e As EventArgs) Handles btnMainPage.Click
        Form5.Show()
        Me.Close()
    End Sub
End Class
