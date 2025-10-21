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
        Me.lblTittle = New System.Windows.Forms.Label()
        Me.lblInput = New System.Windows.Forms.Label()
        Me.txtInput = New System.Windows.Forms.TextBox()
        Me.btnDistinct = New System.Windows.Forms.Button()
        Me.btnFilter = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lstOutput = New System.Windows.Forms.ListBox()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblTittle
        '
        Me.lblTittle.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.lblTittle.Location = New System.Drawing.Point(274, 15)
        Me.lblTittle.Name = "lblTittle"
        Me.lblTittle.Size = New System.Drawing.Size(200, 87)
        Me.lblTittle.TabIndex = 0
        Me.lblTittle.Text = "Label1"
        '
        'lblInput
        '
        Me.lblInput.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.lblInput.Location = New System.Drawing.Point(274, 116)
        Me.lblInput.Name = "lblInput"
        Me.lblInput.Size = New System.Drawing.Size(200, 87)
        Me.lblInput.TabIndex = 1
        Me.lblInput.Text = "Label2"
        '
        'txtInput
        '
        Me.txtInput.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.txtInput.Location = New System.Drawing.Point(12, 15)
        Me.txtInput.Multiline = True
        Me.txtInput.Name = "txtInput"
        Me.txtInput.Size = New System.Drawing.Size(256, 90)
        Me.txtInput.TabIndex = 2
        '
        'btnDistinct
        '
        Me.btnDistinct.Location = New System.Drawing.Point(53, 374)
        Me.btnDistinct.Name = "btnDistinct"
        Me.btnDistinct.Size = New System.Drawing.Size(99, 64)
        Me.btnDistinct.TabIndex = 3
        Me.btnDistinct.Text = "Distinct"
        Me.btnDistinct.UseVisualStyleBackColor = True
        '
        'btnFilter
        '
        Me.btnFilter.Location = New System.Drawing.Point(169, 374)
        Me.btnFilter.Name = "btnFilter"
        Me.btnFilter.Size = New System.Drawing.Size(99, 64)
        Me.btnFilter.TabIndex = 4
        Me.btnFilter.Text = "Filter"
        Me.btnFilter.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(290, 374)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(99, 64)
        Me.btnClear.TabIndex = 5
        Me.btnClear.Text = "CLear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lstOutput
        '
        Me.lstOutput.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lstOutput.FormattingEnabled = True
        Me.lstOutput.Location = New System.Drawing.Point(12, 116)
        Me.lstOutput.Name = "lstOutput"
        Me.lstOutput.Size = New System.Drawing.Size(256, 186)
        Me.lstOutput.TabIndex = 6
        '
        'lblResult
        '
        Me.lblResult.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.lblResult.Location = New System.Drawing.Point(274, 219)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(200, 87)
        Me.lblResult.TabIndex = 7
        Me.lblResult.Text = "Label3"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(486, 450)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.lstOutput)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnFilter)
        Me.Controls.Add(Me.btnDistinct)
        Me.Controls.Add(Me.txtInput)
        Me.Controls.Add(Me.lblInput)
        Me.Controls.Add(Me.lblTittle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTittle As Label
    Friend WithEvents lblInput As Label
    Friend WithEvents txtInput As TextBox
    Friend WithEvents btnDistinct As Button
    Friend WithEvents btnFilter As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lstOutput As ListBox
    Friend WithEvents lblResult As Label
End Class
