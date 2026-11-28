<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        btnMainPage = New Button()
        lstHistory = New ListBox()
        SuspendLayout()
        ' 
        ' btnMainPage
        ' 
        btnMainPage.Location = New Point(633, 393)
        btnMainPage.Name = "btnMainPage"
        btnMainPage.Size = New Size(155, 45)
        btnMainPage.TabIndex = 0
        btnMainPage.Text = "Back To Main Page"
        btnMainPage.UseVisualStyleBackColor = True
        ' 
        ' lstHistory
        ' 
        lstHistory.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        lstHistory.FormattingEnabled = True
        lstHistory.Location = New Point(12, 79)
        lstHistory.Name = "lstHistory"
        lstHistory.Size = New Size(609, 289)
        lstHistory.TabIndex = 1
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(lstHistory)
        Controls.Add(btnMainPage)
        Name = "Form7"
        Text = "Form7"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnMainPage As Button
    Friend WithEvents lstHistory As ListBox
End Class
