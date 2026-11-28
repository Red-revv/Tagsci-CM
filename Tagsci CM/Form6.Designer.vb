<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        Label1 = New Label()
        ToolStrip1 = New ToolStrip()
        cmbSeverity = New ToolStripComboBox()
        Label2 = New Label()
        txtDetails = New TextBox()
        btnSubmit = New Button()
        txtName = New TextBox()
        txtTitle = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        btnViewHistory = New Button()
        ToolStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(17, 151)
        Label1.Name = "Label1"
        Label1.Size = New Size(115, 32)
        Label1.TabIndex = 0
        Label1.Text = "Category:"
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Dock = DockStyle.None
        ToolStrip1.Items.AddRange(New ToolStripItem() {cmbSeverity})
        ToolStrip1.Location = New Point(169, 158)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(135, 25)
        ToolStrip1.TabIndex = 1
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' cmbSeverity
        ' 
        cmbSeverity.Items.AddRange(New Object() {"Student's Wellbeing", "Facilities and Maintenacne", "Behavioral Concern", "Staff Concern", "Canteen Issues", "Bullying", "Harassment", "Others"})
        cmbSeverity.Name = "cmbSeverity"
        cmbSeverity.Size = New Size(121, 25)
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(17, 204)
        Label2.Name = "Label2"
        Label2.Size = New Size(140, 32)
        Label2.TabIndex = 2
        Label2.Text = "Description:"
        ' 
        ' txtDetails
        ' 
        txtDetails.Location = New Point(169, 204)
        txtDetails.Multiline = True
        txtDetails.Name = "txtDetails"
        txtDetails.Size = New Size(369, 115)
        txtDetails.TabIndex = 3
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnSubmit.Location = New Point(451, 368)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(164, 51)
        btnSubmit.TabIndex = 5
        btnSubmit.Text = "Submit Report"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(158, 83)
        txtName.Name = "txtName"
        txtName.Size = New Size(182, 23)
        txtName.TabIndex = 7
        ' 
        ' txtTitle
        ' 
        txtTitle.Location = New Point(158, 28)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(182, 23)
        txtTitle.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(17, 83)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 32)
        Label3.TabIndex = 9
        Label3.Text = "Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(17, 28)
        Label4.Name = "Label4"
        Label4.Size = New Size(65, 32)
        Label4.TabIndex = 10
        Label4.Text = "Title:"
        ' 
        ' btnViewHistory
        ' 
        btnViewHistory.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnViewHistory.Location = New Point(624, 368)
        btnViewHistory.Name = "btnViewHistory"
        btnViewHistory.Size = New Size(164, 51)
        btnViewHistory.TabIndex = 11
        btnViewHistory.Text = "View Report History"
        btnViewHistory.UseVisualStyleBackColor = False
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(btnViewHistory)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(txtTitle)
        Controls.Add(txtName)
        Controls.Add(btnSubmit)
        Controls.Add(txtDetails)
        Controls.Add(Label2)
        Controls.Add(ToolStrip1)
        Controls.Add(Label1)
        Name = "Form6"
        Text = "Form6"
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents cmbSeverity As ToolStripComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDetails As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnViewHistory As Button
End Class
