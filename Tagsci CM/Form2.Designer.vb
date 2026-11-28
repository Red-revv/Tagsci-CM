<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        btnSignUp = New Button()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        txtConfirmPassword = New TextBox()
        cmbRole = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        lblRole = New Label()
        btnBackToLogin = New Button()
        SuspendLayout()
        ' 
        ' btnSignUp
        ' 
        btnSignUp.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnSignUp.Location = New Point(242, 333)
        btnSignUp.Name = "btnSignUp"
        btnSignUp.Size = New Size(172, 69)
        btnSignUp.TabIndex = 0
        btnSignUp.Text = "Sign Up"
        btnSignUp.UseVisualStyleBackColor = False
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(242, 77)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(325, 23)
        txtUsername.TabIndex = 1
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(242, 142)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(325, 23)
        txtPassword.TabIndex = 2
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Location = New Point(242, 213)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.Size = New Size(325, 23)
        txtConfirmPassword.TabIndex = 3
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.FormattingEnabled = True
        cmbRole.Items.AddRange(New Object() {"Student", "Teacher", "Admin"})
        cmbRole.Location = New Point(242, 262)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(121, 23)
        cmbRole.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(154, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(60, 15)
        Label1.TabIndex = 5
        Label1.Text = "Username"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(154, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(57, 15)
        Label2.TabIndex = 6
        Label2.Text = "Password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(107, 216)
        Label3.Name = "Label3"
        Label3.Size = New Size(104, 15)
        Label3.TabIndex = 7
        Label3.Text = "Confirm Password"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(181, 265)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(30, 15)
        lblRole.TabIndex = 8
        lblRole.Text = "Role"
        ' 
        ' btnBackToLogin
        ' 
        btnBackToLogin.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnBackToLogin.ForeColor = Color.Black
        btnBackToLogin.Location = New Point(432, 333)
        btnBackToLogin.Name = "btnBackToLogin"
        btnBackToLogin.Size = New Size(172, 69)
        btnBackToLogin.TabIndex = 9
        btnBackToLogin.Text = "Go To Log In"
        btnBackToLogin.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(btnBackToLogin)
        Controls.Add(lblRole)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(cmbRole)
        Controls.Add(txtConfirmPassword)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(btnSignUp)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSignUp As Button
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents btnBackToLogin As Button
End Class
