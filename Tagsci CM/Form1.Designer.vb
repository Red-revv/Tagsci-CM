<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        btnSignUp = New Button()
        lnkLogin = New LinkLabel()
        picLogo = New PictureBox()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnSignUp
        ' 
        btnSignUp.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnSignUp.Location = New Point(285, 292)
        btnSignUp.Name = "btnSignUp"
        btnSignUp.Size = New Size(217, 75)
        btnSignUp.TabIndex = 0
        btnSignUp.Text = "Sign Up"
        btnSignUp.UseVisualStyleBackColor = False
        ' 
        ' lnkLogin
        ' 
        lnkLogin.AutoSize = True
        lnkLogin.Location = New Point(294, 389)
        lnkLogin.Name = "lnkLogin"
        lnkLogin.Size = New Size(181, 15)
        lnkLogin.TabIndex = 1
        lnkLogin.TabStop = True
        lnkLogin.Text = "Already have an account? Log in!"
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = SystemColors.AppWorkspace
        picLogo.Image = CType(resources.GetObject("picLogo.Image"), Image)
        picLogo.Location = New Point(250, 37)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(287, 240)
        picLogo.SizeMode = PictureBoxSizeMode.StretchImage
        picLogo.TabIndex = 2
        picLogo.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(732, 450)
        Controls.Add(picLogo)
        Controls.Add(lnkLogin)
        Controls.Add(btnSignUp)
        Name = "Form1"
        Text = "Form1"
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSignUp As Button
    Friend WithEvents lnkLogin As LinkLabel
    Friend WithEvents picLogo As PictureBox

End Class
