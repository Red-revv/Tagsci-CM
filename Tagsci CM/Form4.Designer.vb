<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        chkConfirm = New CheckBox()
        chkAgree = New CheckBox()
        btnProceed = New Button()
        TextBox1 = New TextBox()
        SuspendLayout()
        ' 
        ' chkConfirm
        ' 
        chkConfirm.AutoSize = True
        chkConfirm.Location = New Point(134, 344)
        chkConfirm.Name = "chkConfirm"
        chkConfirm.Size = New Size(288, 19)
        chkConfirm.TabIndex = 0
        chkConfirm.Text = "I have read and agreed to the terms of Agreement"
        chkConfirm.UseVisualStyleBackColor = True
        ' 
        ' chkAgree
        ' 
        chkAgree.AutoSize = True
        chkAgree.Location = New Point(134, 369)
        chkAgree.Name = "chkAgree"
        chkAgree.Size = New Size(240, 19)
        chkAgree.TabIndex = 1
        chkAgree.Text = "I have accepted the terms of agreements"
        chkAgree.UseVisualStyleBackColor = True
        ' 
        ' btnProceed
        ' 
        btnProceed.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnProceed.Location = New Point(282, 397)
        btnProceed.Name = "btnProceed"
        btnProceed.Size = New Size(168, 41)
        btnProceed.TabIndex = 2
        btnProceed.Text = "Proceed"
        btnProceed.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = Color.LightGray
        TextBox1.Location = New Point(157, 12)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.ReadOnly = True
        TextBox1.ScrollBars = ScrollBars.Vertical
        TextBox1.Size = New Size(409, 326)
        TextBox1.TabIndex = 3
        TextBox1.Text = resources.GetString("TextBox1.Text")
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(TextBox1)
        Controls.Add(btnProceed)
        Controls.Add(chkAgree)
        Controls.Add(chkConfirm)
        Name = "Form4"
        Text = "Form4"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents chkConfirm As CheckBox
    Friend WithEvents chkAgree As CheckBox
    Friend WithEvents btnProceed As Button
    Friend WithEvents TextBox1 As TextBox
End Class
