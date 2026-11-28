Imports System.IO

Public Class Form6
    Dim filePath As String = "history.txt"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbSeverity.SelectedIndex = 0
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtName.Text = "" Or txtTitle.Text = "" Or txtDetails.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Exit Sub
        End If

        Dim entry As String = $"[{DateTime.Now:MM/dd/yyyy HH:mm}] ({cmbSeverity.Text}) {txtTitle.Text} - By {txtName.Text}: {txtDetails.Text}"
        File.AppendAllText(filePath, entry & Environment.NewLine)

        txtName.Clear()
        txtTitle.Clear()
        txtDetails.Clear()
        MessageBox.Show("Report saved!")
    End Sub

    ' Open Form2 to view history
    Private Sub btnViewHistory_Click(sender As Object, e As EventArgs) Handles btnViewHistory.Click
        Form7.Show()
        Me.Hide()
    End Sub
End Class
