Imports System.Windows

Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnProceed.Click
        If chkConfirm.Checked AndAlso chkAgree.Checked Then

            Form5.Show()
            Me.Hide()

        Else

            MessageBox.Show(
            "Please agree to both the Terms of Agreement and Privacy Policy before continuing.",
            "Agreement Required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )

        End If

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class