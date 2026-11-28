Imports System.IO

Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Dim filePath As String = "users.txt"

    ' --- LOAD ROLES INTO COMBOBOX ---
    Private Sub SignUpForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.Items.Add("Student")
        cmbRole.Items.Add("Teacher")
        cmbRole.Items.Add("Admin")
        cmbRole.SelectedIndex = 0 ' Selects "Student" by default
    End Sub

    ' --- SIGN UP BUTTON ---
    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        ' 1. Check for empty fields
        If txtUsername.Text = "" Or txtPassword.Text = "" Or txtConfirmPassword.Text = "" Or cmbRole.Text = "" Then
            MessageBox.Show("Please fill in all fields and select a role.")
            Exit Sub
        End If

        ' 2. Check if passwords match
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match!")
            Exit Sub
        End If

        ' 3. Check if username already exists
        If File.Exists(filePath) Then
            For Each line As String In File.ReadAllLines(filePath)
                Dim savedUser As String = line.Split(","c)(0)
                If savedUser.ToLower() = txtUsername.Text.ToLower() Then
                    MessageBox.Show("Username already exists. Please choose another.")
                    Exit Sub
                End If
            Next
        End If
        ' 4. Save username, password, and role to users.txt
        Dim accountData As String = txtUsername.Text & "," & txtPassword.Text & "," & cmbRole.Text
        File.AppendAllText(filePath, accountData & Environment.NewLine)

        MessageBox.Show("Account created as " & cmbRole.Text & "! You can now log in.")

        ' Go back to Login Form
        Form3.Show()
        Me.Close()
    End Sub

    ' --- BACK TO LOGIN BUTTON ---
    Private Sub btnBackToLogin_Click(sender As Object, e As EventArgs) Handles btnBackToLogin.Click
        Form3.Show()
        Me.Close()
    End Sub

    Private Sub txtConfirmPassword_TextChanged(sender As Object, e As EventArgs) Handles txtConfirmPassword.TextChanged

    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub
End Class
