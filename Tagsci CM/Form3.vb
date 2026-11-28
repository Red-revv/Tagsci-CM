Imports System.IO

Public Class Form3
    Dim filePath As String = "users.txt"

    ' --- LOAD ROLES INTO COMBOBOX ---
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.Items.Clear()
        cmbRole.Items.Add("Student")
        cmbRole.Items.Add("Teacher")
        cmbRole.Items.Add("Admin")
        cmbRole.SelectedIndex = 0 ' Selects "Student" by default
    End Sub

    ' --- LOGIN BUTTON ---
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' 1. Check for empty inputs
        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text.Trim() = "" OrElse cmbRole.Text.Trim() = "" Then
            MessageBox.Show("Please enter your username, password, and role.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Check if users.txt exists
        If Not File.Exists(filePath) Then
            MessageBox.Show("No accounts found. Please sign up first.", "No Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Select Case

            Case If cmbRole.text = "Teacher"
                    Form8.Show()
                Me.Close()

            Case If cmbRole.text = "Stdent"
                    Form4.Show()
                Me.Close()
        End Select


        ' 3. Verify username, password, and role
        Dim targetAccount As String = txtUsername.Text.Trim() & "," & txtPassword.Text.Trim() & "," & cmbRole.Text.Trim()
        Dim isAuthenticated As Boolean = False

        For Each line As String In File.ReadAllLines(filePath)
            If line.Trim() = targetAccount Then
                isAuthenticated = True
                Exit For
            End If
        Next

        ' 4. Open Form4 if login matches
        If isAuthenticated Then
            MessageBox.Show("Welcome, " & txtUsername.Text.Trim() & " (" & cmbRole.Text & ")!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim nextForm As New Form4()
            nextForm.StartPosition = FormStartPosition.CenterScreen
            nextForm.Show()
            nextForm.BringToFront()

            ' Clear password box before hiding Form3
            txtPassword.Clear()
            Me.Hide()
        Else
            MessageBox.Show("Incorrect username, password, or role.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' --- GO TO SIGN UP BUTTON ---
    Private Sub btnGoToSignUp_Click(sender As Object, e As EventArgs) Handles btnGoToSignUp.Click
        Dim signUpForm As New Form2()
        signUpForm.StartPosition = FormStartPosition.CenterScreen
        signUpForm.Show()
        Me.Hide()
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub

    Private Sub cmbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRole.SelectedIndexChanged

    End Sub
End Class
