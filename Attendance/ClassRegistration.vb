Imports System.Data.SqlClient
Public Class ClassRegistration
    Private Sub ClassRegistration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FillData()
        DataGridView1.Columns(1).Width = 350
        id()
    End Sub
    Sub FillData()
        Try
            Connection()
            'sqldr.Close()
            sql = "select * from Class "
            Dim sqlda As SqlDataAdapter
            Dim Ds As New DataSet
            sqlda = New SqlDataAdapter(sql, sqlcon)
            sqlda.Fill(Ds, "Datebase")
            DataGridView1.DataSource = Ds.Tables("Datebase")
            sqlda.Dispose()
            Ds.Dispose()
        Catch ex As Exception
        End Try
    End Sub
    Sub id()
        txtid.Text = GenerateID("ID", "Class")
    End Sub
    Private Sub Btnsave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btnsave.Click
        If TxtClass.Text = "" Then
            MsgBox("Please fill the requrired fields", MsgBoxStyle.Information, "Class Registration")
            Exit Sub
        End If
        If checsingalfield("Class ", "Class", TxtClass) = True Then
            MsgBox("CLASS: '" & TxtClass.Text & "' is Already Exsist", MsgBoxStyle.Information)
            TxtClass.Text = ""
            id()
            Exit Sub
        End If
        Connection()
        sql = "Insert into class values(" & txtid.Text & ",'" & TxtClass.Text.Replace("'", "''") & "')"
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox("   Date has been Successfully", MsgBoxStyle.Information)
        TxtClass.Text = ""
        id()
        FillData()
        TxtClass.Focus()
        DataGridView1.Columns(1).Width = 350
    End Sub
    Private Sub BtnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnUpdate.Click
        If TxtClass.Text = "" Then
            MsgBox("Please fill the requrired fields", MsgBoxStyle.Information, "Class Registration")
            Exit Sub
        End If
        Connection()
        sql = "Update class set class='" & TxtClass.Text.Replace("'", "''") & "' where ID =" & txtid.Text & ""
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox(" Data Update  Sucssesfully", MsgBoxStyle.Information)
        FillData()
        id()
        TxtClass.Text = ""
        TxtClass.Text = ""
        TxtClass.Focus()
        DataGridView1.Columns(1).Width = 350
    End Sub
    Private Sub BtnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDelete.Click
        If TxtClass.Text = "" Then
            MsgBox("Please fill the requrired fields", MsgBoxStyle.Information, "Class Registration")
            Exit Sub
        End If
        If MsgBox(" Are you sure to delete ?    ", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim sys = " Delete from class where ID =" & txtid.Text & ""
            sqlcmd = New SqlCommand(sys, sqlcon)
            sqlcmd.ExecuteNonQuery()
            MsgBox("Deletion Succesfully....")
            FillData()
            id()
            TxtClass.Focus()
            TxtClass.Text = ""
            DataGridView1.Columns(1).Width = 350
        End If
    End Sub
    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim a As String
        If DataGridView1.CurrentRow.Cells(0).Value.ToString <> "" Then
            a = DataGridView1.CurrentRow.Cells(0).Value
            Connection()
            sql = "select * from Class where ID=" & a & ""
            sqlcmd = New SqlCommand(sql, sqlcon)
            sqldr = sqlcmd.ExecuteReader
            If sqldr.Read = True Then
                txtid.Text = sqldr.Item(0)
                TxtClass.Text = sqldr.Item(1)
            End If
            Txtsearch.Text = ""
            DataGridView1.Columns(1).Width = 350
        End If
        sqldr.Close()
    End Sub
    Private Sub Txtsearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txtsearch.TextChanged
        If IsNumeric(Txtsearch.Text) = True Then
            MsgBox("Not allowed number", MsgBoxStyle.Information)
            Txtsearch.Text = ""
            Exit Sub
        End If
        Connection()
        sql = "select * from Class  where Class like'" & Trim(Txtsearch.Text.Replace("'", "''")) & "%'"
        ds.Clear()
        sqlda = New SqlDataAdapter(sql, sqlcon)
        sqlda.Fill(ds, "Siman")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "Siman"
        DataGridView1.Columns(1).Width = 350
    End Sub
End Class