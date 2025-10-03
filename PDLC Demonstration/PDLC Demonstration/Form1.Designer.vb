<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnGo = New System.Windows.Forms.Button()
        Me.lbladultprice = New System.Windows.Forms.Label()
        Me.txtadultprice = New System.Windows.Forms.TextBox()
        Me.txtchildamount = New System.Windows.Forms.TextBox()
        Me.txtadultamount = New System.Windows.Forms.TextBox()
        Me.txtchildprice = New System.Windows.Forms.TextBox()
        Me.lblchildprice = New System.Windows.Forms.Label()
        Me.lbladultamount = New System.Windows.Forms.Label()
        Me.lblchildamount = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnGo
        '
        Me.btnGo.BackColor = System.Drawing.Color.YellowGreen
        Me.btnGo.Location = New System.Drawing.Point(138, 230)
        Me.btnGo.Name = "btnGo"
        Me.btnGo.Size = New System.Drawing.Size(93, 40)
        Me.btnGo.TabIndex = 0
        Me.btnGo.Text = "GO"
        Me.btnGo.UseVisualStyleBackColor = False
        '
        'lbladultprice
        '
        Me.lbladultprice.AutoSize = True
        Me.lbladultprice.Location = New System.Drawing.Point(12, 34)
        Me.lbladultprice.Name = "lbladultprice"
        Me.lbladultprice.Size = New System.Drawing.Size(149, 15)
        Me.lbladultprice.TabIndex = 1
        Me.lbladultprice.Text = "please enter the adult price"
        '
        'txtadultprice
        '
        Me.txtadultprice.Location = New System.Drawing.Point(12, 52)
        Me.txtadultprice.Name = "txtadultprice"
        Me.txtadultprice.Size = New System.Drawing.Size(100, 23)
        Me.txtadultprice.TabIndex = 2
        '
        'txtchildamount
        '
        Me.txtchildamount.Location = New System.Drawing.Point(12, 224)
        Me.txtchildamount.Name = "txtchildamount"
        Me.txtchildamount.Size = New System.Drawing.Size(100, 23)
        Me.txtchildamount.TabIndex = 3
        '
        'txtadultamount
        '
        Me.txtadultamount.Location = New System.Drawing.Point(12, 168)
        Me.txtadultamount.Name = "txtadultamount"
        Me.txtadultamount.Size = New System.Drawing.Size(100, 23)
        Me.txtadultamount.TabIndex = 4
        '
        'txtchildprice
        '
        Me.txtchildprice.Location = New System.Drawing.Point(12, 105)
        Me.txtchildprice.Name = "txtchildprice"
        Me.txtchildprice.Size = New System.Drawing.Size(100, 23)
        Me.txtchildprice.TabIndex = 5
        '
        'lblchildprice
        '
        Me.lblchildprice.AutoSize = True
        Me.lblchildprice.Location = New System.Drawing.Point(12, 87)
        Me.lblchildprice.Name = "lblchildprice"
        Me.lblchildprice.Size = New System.Drawing.Size(148, 15)
        Me.lblchildprice.TabIndex = 6
        Me.lblchildprice.Text = "please enter the child price"
        '
        'lbladultamount
        '
        Me.lbladultamount.AutoSize = True
        Me.lbladultamount.Location = New System.Drawing.Point(12, 150)
        Me.lbladultamount.Name = "lbladultamount"
        Me.lbladultamount.Size = New System.Drawing.Size(184, 15)
        Me.lbladultamount.TabIndex = 7
        Me.lbladultamount.Text = "please enter the amount of adults"
        '
        'lblchildamount
        '
        Me.lblchildamount.AutoSize = True
        Me.lblchildamount.Location = New System.Drawing.Point(12, 206)
        Me.lblchildamount.Name = "lblchildamount"
        Me.lblchildamount.Size = New System.Drawing.Size(195, 15)
        Me.lblchildamount.TabIndex = 9
        Me.lblchildamount.Text = "please enter the amount of children"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(320, 24)
        Me.MenuStrip1.TabIndex = 10
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CloseToolStripMenuItem, Me.ClearToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(320, 302)
        Me.Controls.Add(Me.lblchildamount)
        Me.Controls.Add(Me.lbladultamount)
        Me.Controls.Add(Me.lblchildprice)
        Me.Controls.Add(Me.txtchildprice)
        Me.Controls.Add(Me.txtadultamount)
        Me.Controls.Add(Me.txtchildamount)
        Me.Controls.Add(Me.txtadultprice)
        Me.Controls.Add(Me.lbladultprice)
        Me.Controls.Add(Me.btnGo)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Theater Program"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnGo As Button
    Friend WithEvents lbladultprice As Label
    Friend WithEvents txtadultprice As TextBox
    Friend WithEvents txtchildamount As TextBox
    Friend WithEvents txtadultamount As TextBox
    Friend WithEvents txtchildprice As TextBox
    Friend WithEvents lblchildprice As Label
    Friend WithEvents lbladultamount As Label
    Friend WithEvents lblchildamount As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
End Class
