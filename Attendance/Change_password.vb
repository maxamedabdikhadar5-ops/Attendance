Imports System.Data.SqlClient
Public Class Change_password
    Public F As String
    'this is all diclations need in this "change password" form
    Private Sub Change_password_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        clearchangepass()
    End Sub
    Private Sub Change_password_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'this action occurs when "change password" form is loaded
        clearchangepass()
    End Sub
    'this procedure makes clear all control on the "change password" form
    Sub clearchangepass()
        txtold.Text = ""
        txtnew.Text = ""
        txtretype.Text = ""
    End Sub
    Sub fillusername()
        Try
            Using Connection()
                'ComboBox2.Items.Clear()
                sql = "select username from users where Password='" & txtold.Text & "'"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                If sqldr.Read Then
                    F = sqldr.Item("username")
                End If
                sqldr.Close()
            End Using
        Catch ex As Exception

        End Try
        
    End Sub
    'this action occurs when "change" button is clicked
    Private Sub btnchange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnchange.Click
        ''---------------------------------------------------------------------------------------------------------
        Try
            Connection()
            If txtold.Text = "" Then
                MsgBox("Please enter old password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtold.SelectAll()
                txtold.Focus()
                Exit Sub
            End If
            '---------------------------------------------------------------------------------------------------------
            If txtnew.Text = "" Then
                MsgBox("Please enter new password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtnew.SelectAll()
                txtnew.Focus()
                Exit Sub
            End If
            '---------------------------------------------------------------------------------------------------------
            If txtretype.Text = "" Then
                MsgBox("Please enter confirm password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtretype.SelectAll()
                txtretype.Focus()
                Exit Sub
            End If
            '---------------------------------------------------------------------------------------------------------
            If Not txtnew.Text = txtretype.Text Then
                MsgBox("Mismatch password", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                txtretype.Focus()
                txtretype.SelectAll()
                Exit Sub
            End If
            '-------------------------------------------------------------------------------------------------------------------
            'Dim Dr As SqlDataReader
            'Dim sql As String
            'sql = "select * from users where Username='" & users & "' and Password='" & txtold.Text & "'"
            'sqlcmd = New SqlCommand(sql, sqlcon)
            'Dr = sqlcmd.ExecuteReader()
            'If Dr.Read = True Then
            '    Dr.Close()
            fillusername()
            If F <> "" Then
                Connection()
                sql = "update users set Password='" & txtnew.Text & "',ConfirmPassword='" & txtretype.Text & "' where Username='" & F & "' and Password='" & txtold.Text & "'"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqlcmd.ExecuteNonQuery()
                MsgBox("YOUR DATA UPDATED SUCCESSFULLY")

            Else
                MsgBox("This password does not exist", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Exit Sub
            End If
        Catch ex As Exception

        End Try
        
    End Sub
    'this action occurs when "Clear" button is clicked
    Private Sub btnclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclear.Click
        clearchangepass()
    End Sub
    'this action occurs when "Close" button is clicked
    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Hide()
    End Sub
End Class