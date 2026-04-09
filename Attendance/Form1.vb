Imports System.Data.SqlClient
Public Class Form1
    Private Sub login_form_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'this action occurs when "Login form" is Activated not loaded But activated
        txtpass.Text = ""
        txtuser.Text = ""
        txtuser.Focus()
    End Sub
    'this action occurs when "Login form" is loaded
  
    'this action occurs when "Login" button is clicked
    Private Sub btnlogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnlogin.Click
        Connection()
        If txtuser.Text = "" Or txtpass.Text = "" Then
            MsgBox("Please enter username and password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            txtuser.Focus()
            Exit Sub
        End If
        Dim Dr As SqlDataReader
        Sql = "select * from users where Username = '" & txtuser.Text & "' and Password = '" & txtpass.Text & "'"
        sqlcmd = New SqlCommand(sql, sqlcon)
        Dr = sqlcmd.ExecuteReader()
        If Dr.Read = True Then
            type = Dr.Item(7)
            If type = "User" Then
                ' Main.NewUserToolStripMenuItem.Enabled = False
                Names = Dr.Item(1)
                Passwords = Dr.Item(3)
                types = Dr.Item(7)
                users = Dr.Item(2)
                Me.Hide()
                Main.Show()
                'Alumni_Information_System.ToolStripLabel2.Text = "System name :  " & Alumni_Information_System.Text
                'Main.ToolStripLabel11.Text = "Current User Name :  " & users
                'Main.ToolStripLabel12.Text = "Current User Type :  " & types
                'Main.ToolStripLabel13.Text = "You Logged at : " & Now
                x = users
                Tsignature = users
                Dr.Close()
            Else
                type = "Administrator"
                ' Main.NewUserToolStripMenuItem.Enabled = True
                Names = Dr.Item(1)
                Passwords = Dr.Item(3)
                types = Dr.Item(7)
                users = Dr.Item(2)
                Me.Hide()
                Main.Show()
                'Alumni_Information_System.ToolStripLabel2.Text = "System name :  " & Alumni_Information_System.Text
                'Main.ToolStripLabel11.Text = "Current User Name :  " & users
                'Main.ToolStripLabel12.Text = "Current User Type :  " & types
                'Main.ToolStripLabel13.Text = "You Logged at : " & Now
                x = users
                'Tsignature = users
                Dr.Close()
            End If
        Else
            MsgBox("Invalid user name or password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
            txtuser.SelectAll()
            txtuser.Focus()
            Dr.Close()
        End If
        Dr.Close()

    End Sub
    'this action occurs when "I forget password" link is clicked
    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Forget_password.Show()
        Me.Hide()
    End Sub
    'this action valiates the Numeric inside the "user name" text box  
    Private Sub txtuser_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtuser.KeyPress
        If e.KeyChar <> Chr(8) Then
            If InStr("ABCDEFGHIJKLMNOPQRSTUVWXYZ ", e.KeyChar, CompareMethod.Text) = 0 Then
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Connection()
        Me.Refresh()
        txtuser.Focus()
    End Sub
End Class
