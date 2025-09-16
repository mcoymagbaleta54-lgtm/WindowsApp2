<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtAgelnput = New System.Windows.Forms.TextBox()
        Me.btnValidateAge = New System.Windows.Forms.Button()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtAgelnput
        '
        Me.txtAgelnput.Location = New System.Drawing.Point(377, 60)
        Me.txtAgelnput.Name = "txtAgelnput"
        Me.txtAgelnput.Size = New System.Drawing.Size(100, 20)
        Me.txtAgelnput.TabIndex = 0
        '
        'btnValidateAge
        '
        Me.btnValidateAge.Location = New System.Drawing.Point(510, 151)
        Me.btnValidateAge.Name = "btnValidateAge"
        Me.btnValidateAge.Size = New System.Drawing.Size(75, 23)
        Me.btnValidateAge.TabIndex = 1
        Me.btnValidateAge.Text = "Button1"
        Me.btnValidateAge.UseVisualStyleBackColor = True
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.Location = New System.Drawing.Point(307, 160)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(39, 13)
        Me.lblResult.TabIndex = 2
        Me.lblResult.Text = "Label1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.btnValidateAge)
        Me.Controls.Add(Me.txtAgelnput)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtAgelnput As TextBox
    Friend WithEvents btnValidateAge As Button
    Friend WithEvents lblResult As Label
End Class
