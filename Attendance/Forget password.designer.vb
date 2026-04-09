<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Forget_password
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Forget_password))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnclose = New System.Windows.Forms.Button
        Me.btncloselogin = New System.Windows.Forms.Button
        Me.btnreset = New System.Windows.Forms.Button
        Me.btnclear = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtanswer = New System.Windows.Forms.TextBox
        Me.comboquestion = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lbl2 = New System.Windows.Forms.Label
        Me.txtuser = New System.Windows.Forms.TextBox
        Me.lbl1 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.lbl8 = New System.Windows.Forms.Label
        Me.lbl7 = New System.Windows.Forms.Label
        Me.lbl6 = New System.Windows.Forms.Label
        Me.lbl5 = New System.Windows.Forms.Label
        Me.lbl4 = New System.Windows.Forms.Label
        Me.lbl3 = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnclose)
        Me.GroupBox1.Controls.Add(Me.btncloselogin)
        Me.GroupBox1.Controls.Add(Me.btnreset)
        Me.GroupBox1.Controls.Add(Me.btnclear)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 132)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(431, 67)
        Me.GroupBox1.TabIndex = 22
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Transactions"
        '
        'btnclose
        '
        Me.btnclose.Location = New System.Drawing.Point(210, 19)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(90, 40)
        Me.btnclose.TabIndex = 5
        Me.btnclose.Text = "&CLOSE"
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'btncloselogin
        '
        Me.btncloselogin.Location = New System.Drawing.Point(310, 19)
        Me.btncloselogin.Name = "btncloselogin"
        Me.btncloselogin.Size = New System.Drawing.Size(115, 40)
        Me.btncloselogin.TabIndex = 6
        Me.btncloselogin.Text = "&CLOSE/LOGIN"
        Me.btncloselogin.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.Location = New System.Drawing.Point(12, 19)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(90, 40)
        Me.btnreset.TabIndex = 3
        Me.btnreset.Text = "&RESET "
        Me.btnreset.UseVisualStyleBackColor = True
        '
        'btnclear
        '
        Me.btnclear.Location = New System.Drawing.Point(112, 19)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(90, 40)
        Me.btnclear.TabIndex = 4
        Me.btnclear.Text = "&CLEAR"
        Me.btnclear.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtanswer)
        Me.GroupBox2.Controls.Add(Me.comboquestion)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.lbl2)
        Me.GroupBox2.Controls.Add(Me.txtuser)
        Me.GroupBox2.Controls.Add(Me.lbl1)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(431, 114)
        Me.GroupBox2.TabIndex = 21
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Forget password"
        '
        'txtanswer
        '
        Me.txtanswer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtanswer.Location = New System.Drawing.Point(151, 86)
        Me.txtanswer.Name = "txtanswer"
        Me.txtanswer.Size = New System.Drawing.Size(199, 22)
        Me.txtanswer.TabIndex = 2
        '
        'comboquestion
        '
        Me.comboquestion.FormattingEnabled = True
        Me.comboquestion.Items.AddRange(New Object() {"What is your favorate color ?", "What is your favorate water ?", "What is your favorate fruits ?", "What is your favorate capital ?"})
        Me.comboquestion.Location = New System.Drawing.Point(151, 55)
        Me.comboquestion.Name = "comboquestion"
        Me.comboquestion.Size = New System.Drawing.Size(199, 24)
        Me.comboquestion.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(48, 87)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Secret Answer"
        '
        'lbl2
        '
        Me.lbl2.AutoSize = True
        Me.lbl2.ForeColor = System.Drawing.Color.White
        Me.lbl2.Location = New System.Drawing.Point(39, 59)
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Size = New System.Drawing.Size(103, 16)
        Me.lbl2.TabIndex = 6
        Me.lbl2.Text = "Secret Question"
        '
        'txtuser
        '
        Me.txtuser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtuser.Location = New System.Drawing.Point(151, 27)
        Me.txtuser.Name = "txtuser"
        Me.txtuser.Size = New System.Drawing.Size(199, 22)
        Me.txtuser.TabIndex = 0
        '
        'lbl1
        '
        Me.lbl1.AutoSize = True
        Me.lbl1.ForeColor = System.Drawing.Color.White
        Me.lbl1.Location = New System.Drawing.Point(63, 32)
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Size = New System.Drawing.Size(74, 16)
        Me.lbl1.TabIndex = 4
        Me.lbl1.Text = "User name"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lbl8)
        Me.GroupBox3.Controls.Add(Me.lbl7)
        Me.GroupBox3.Controls.Add(Me.lbl6)
        Me.GroupBox3.Controls.Add(Me.lbl5)
        Me.GroupBox3.Controls.Add(Me.lbl4)
        Me.GroupBox3.Controls.Add(Me.lbl3)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 199)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(431, 89)
        Me.GroupBox3.TabIndex = 22
        Me.GroupBox3.TabStop = False
        '
        'lbl8
        '
        Me.lbl8.AutoSize = True
        Me.lbl8.ForeColor = System.Drawing.Color.White
        Me.lbl8.Location = New System.Drawing.Point(142, 67)
        Me.lbl8.Name = "lbl8"
        Me.lbl8.Size = New System.Drawing.Size(0, 13)
        Me.lbl8.TabIndex = 9
        '
        'lbl7
        '
        Me.lbl7.AutoSize = True
        Me.lbl7.ForeColor = System.Drawing.Color.White
        Me.lbl7.Location = New System.Drawing.Point(142, 40)
        Me.lbl7.Name = "lbl7"
        Me.lbl7.Size = New System.Drawing.Size(0, 13)
        Me.lbl7.TabIndex = 8
        '
        'lbl6
        '
        Me.lbl6.AutoSize = True
        Me.lbl6.ForeColor = System.Drawing.Color.White
        Me.lbl6.Location = New System.Drawing.Point(142, 16)
        Me.lbl6.Name = "lbl6"
        Me.lbl6.Size = New System.Drawing.Size(0, 13)
        Me.lbl6.TabIndex = 7
        '
        'lbl5
        '
        Me.lbl5.AutoSize = True
        Me.lbl5.ForeColor = System.Drawing.Color.White
        Me.lbl5.Location = New System.Drawing.Point(14, 69)
        Me.lbl5.Name = "lbl5"
        Me.lbl5.Size = New System.Drawing.Size(121, 13)
        Me.lbl5.TabIndex = 6
        Me.lbl5.Text = "YOUR USER TYPE IS :"
        '
        'lbl4
        '
        Me.lbl4.AutoSize = True
        Me.lbl4.ForeColor = System.Drawing.Color.White
        Me.lbl4.Location = New System.Drawing.Point(14, 42)
        Me.lbl4.Name = "lbl4"
        Me.lbl4.Size = New System.Drawing.Size(123, 13)
        Me.lbl4.TabIndex = 5
        Me.lbl4.Text = "YOUR PASSWORD IS :"
        '
        'lbl3
        '
        Me.lbl3.AutoSize = True
        Me.lbl3.ForeColor = System.Drawing.Color.White
        Me.lbl3.Location = New System.Drawing.Point(47, 15)
        Me.lbl3.Name = "lbl3"
        Me.lbl3.Size = New System.Drawing.Size(90, 13)
        Me.lbl3.TabIndex = 4
        Me.lbl3.Text = "YOUR USER IS :"
        '
        'Forget_password
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSlateGray
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(469, 311)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Forget_password"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Forget Password"
        Me.TopMost = True
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btncloselogin As System.Windows.Forms.Button
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnclear As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lbl2 As System.Windows.Forms.Label
    Friend WithEvents txtuser As System.Windows.Forms.TextBox
    Friend WithEvents lbl1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lbl4 As System.Windows.Forms.Label
    Friend WithEvents lbl3 As System.Windows.Forms.Label
    Friend WithEvents lbl8 As System.Windows.Forms.Label
    Friend WithEvents lbl7 As System.Windows.Forms.Label
    Friend WithEvents lbl6 As System.Windows.Forms.Label
    Friend WithEvents lbl5 As System.Windows.Forms.Label
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents comboquestion As System.Windows.Forms.ComboBox
    Friend WithEvents txtanswer As System.Windows.Forms.TextBox
End Class
