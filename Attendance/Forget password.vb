Imports System.Data.SqlClient
Public Class Forget_password
    Private Sub Forget_password_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        clearforgetpass()
    End Sub
    Private Sub Forget_password_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'this action occurs when "forget password" form is loaded
        clearforgetpass()
        txtuser.Focus()
        thegroup(False)
    End Sub
    'this procedure is a creteria used to control the appearance of "groupbox" on "forget password form"
    Sub thegroup(ByVal farayare As Boolean)
        GroupBox3.Visible = farayare
        GroupBox3.Enabled = farayare
        lbl6.Visible = farayare
        lbl6.Enabled = farayare
        lbl7.Visible = farayare
        lbl7.Enabled = farayare
        lbl8.Visible = farayare
        lbl8.Enabled = farayare
    End Sub
    'this action call the clear procedure when "Clear" button is clicked
    Private Sub btnclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclear.Click
        clearforgetpass()
    End Sub
    'this action occurs when "Reset" button is cicked
    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Try
            Connection()
            If txtuser.Text = "" Then
                MsgBox("Please Enter Your User Name", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtuser.SelectAll()
                txtuser.Focus()
                Exit Sub
            ElseIf comboquestion.Text = "" Then
                MsgBox("Please Enter Your Secret Question", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                comboquestion.SelectAll()
                comboquestion.Focus()
                Exit Sub
            ElseIf txtanswer.Text = "" Then
                MsgBox("Please Enter Your Secret Answer", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtanswer.SelectAll()
                txtanswer.Focus()
                Exit Sub
            End If
            Dim sql As String
            Dim Dr As SqlDataReader
            sql = "select * from users where Username='" & txtuser.Text & "' and [S.Question]='" & comboquestion.Text & "' and [S.Answer]='" & txtanswer.Text & "'"
            sqlcmd = New SqlCommand(sql, sqlcon)
            Dr = sqlcmd.ExecuteReader
            If Dr.Read = True Then
                thegroup(True)
                lbl6.Text = Dr.Item(2)
                lbl7.Text = Dr.Item(3)
                lbl8.Text = Dr.Item(7)
            Else
                MsgBox(" Your Information is not Matched please check it Again !!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                clearforgetpass()
                txtuser.Focus()
            End If
            Dr.Close()
        Catch ex As Exception

        End Try

    End Sub
    'this action occurs when "Close" button is clicked
    Private Sub btnclose_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        If MsgBox("Do you want to Close", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Me.Close()
        End If
    End Sub
    'this action occurs when "Close/Login" button is clicked
    Private Sub btncloselogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btncloselogin.Click
        Me.Hide()
        Form1.Show()
        Form1.txtuser.Focus()
        Form1.txtuser.Text = lbl6.Text
        Form1.txtpass.Text = lbl7.Text
    End Sub
    ' this procedure makes clear all controls on the "forget password" form    
    Sub clearforgetpass()
        txtuser.Text = ""
        txtanswer.Text = ""
        comboquestion.Text = ""
        GroupBox3.Visible = False
    End Sub
    Private Sub txtuser_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtuser.KeyPress
        If e.KeyChar <> Chr(8) Then
            If InStr("ABCDEFGHIJKLMNOPQRSTUVWXYZ ", e.KeyChar, CompareMethod.Text) = 0 Then
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub comboquestion_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles comboquestion.KeyPress
        e.Handled = True
    End Sub
    Private Sub comboanswer_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        e.Handled = True
    End Sub

    Private Sub txtanswer_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtanswer.KeyPress
        If e.KeyChar <> Chr(8) Then
            If InStr("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", e.KeyChar, CompareMethod.Text) = 0 Then
                e.Handled = True
            End If
        End If
    End Sub
End Class