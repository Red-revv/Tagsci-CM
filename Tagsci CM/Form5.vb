Public Class Form5
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnReportIssue.Click
        Me.Hide()
        Form6.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnMyReports.Click
        Me.Hide()
        Form7.Show()
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class