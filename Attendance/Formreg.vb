Imports System.Data.SqlClient
Public Class Formreg
    Sub FillData2()
        Try
            Connection()
            'sqldr.Close()
            sql = "select * from Students "
            Dim sqlda As SqlDataAdapter
            Dim Ds As New DataSet
            sqlda = New SqlDataAdapter(sql, sqlcon)
            sqlda.Fill(Ds, "Datebase")
            DataGridView1.DataSource = Ds.Tables("Datebase")
            sqlda.Dispose()
            Ds.Dispose()
            DataGridView1.Columns(1).Width = 350
            DataGridView1.Columns(2).Width = 250
        Catch ex As Exception
        End Try
    End Sub
    Sub fillname()
        Try
            Using Connection()
                cmbsearch.Items.Clear()
                sql = "select Name from Students order by Name asc"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                Do While sqldr.Read
                    cmbsearch.Items.Add(sqldr.GetValue(0))
                Loop
                sqldr.Close()
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Sub id()
        StdID.Text = GenerateID("ID", "Students")
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        id()
        FillData2()
        fillname()
        fillname1()
    End Sub
    Sub clear()
        StdName.Text = ""
        StdMother.Text = ""
        POB.Text = ""
        cmbday.Text = ""
        cmbmonth.Text = ""
        cmbyear.Text = ""
        StdRef.Text = ""
        StdClass.Text = ""
        StdSchool.Text = ""
        StdTel.Text = ""
        Gender.Text = ""
    End Sub
    Sub fillname1()
        Try
            Using Connection()
                stdclass.Items.Clear()
                sql = "select Class from Class order by Class asc"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                Do While sqldr.Read
                    stdclass.Items.Add(sqldr.GetValue(0))
                Loop
                sqldr.Close()
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If StdName.Text = "" Or StdMother.Text = "" Or StdClass.Text = "" Or StdSchool.Text = "" Or cmbday.Text = "" Or POB.Text = "" Or Gender.Text = "" Or cmbmonth.Text = "" Or cmbyear.Text = "" Or StdTel.Text = "" Or StdRef.Text = "" Or StdClass.Text = "" Then
            MsgBox("Please Fill the blank spaces", MsgBoxStyle.Information)
            Exit Sub
        End If
        Connection()
        sql = "INSERT INTO students VALUES(" & StdID.Text & ",'" & StdName.Text.Replace("'", "''") & "','" & StdMother.Text.Replace("'", "''") & "','" & POB.Text & "','" & cmbmonth.Text & "','" & cmbday.Text & "','" & cmbyear.Text & "','" & Gender.Text & "','" & StdRef.Text.Replace("'", "''") & "','" & StdTel.Text & "','" & StdSchool.Text & "','" & StdClass.Text & "','" & StdDate.Text & "')"
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox("INSERT SUCCESSFUL", MsgBoxStyle.Information, "Attendance Entry")
        FillData2()
        id()
        clear()
    End Sub

    Private Sub cmbsearch_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbsearch.SelectedIndexChanged
        Try
            Using Connection()
                sql = "select * from Students where Name='" & cmbsearch.Text.Replace("'", "''") & "'"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                If sqldr.Read = True Then
                    StdID.Text = sqldr.Item(0)
                    StdName.Text = sqldr.Item(1)
                    StdMother.Text = sqldr.Item(2)
                    POB.Text = sqldr.Item(3)
                    cmbmonth.Text = sqldr.Item(4)
                    cmbday.Text = sqldr.Item(5)
                    cmbyear.Text = sqldr.Item(6)
                    Gender.Text = sqldr.Item("Gender")
                    StdRef.Text = sqldr.Item(8)
                    StdTel.Text = sqldr.Item(9)
                    StdSchool.Text = sqldr.Item(10)
                    StdClass.Text = sqldr.Item(11)
                    StdDate.Text = sqldr.Item(12)
                    sqldr.Close()
                End If
            End Using
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If StdName.Text = "" Or StdMother.Text = "" Or StdClass.Text = "" Or StdSchool.Text = "" Or cmbday.Text = "" Or POB.Text = "" Or Gender.Text = "" Or cmbmonth.Text = "" Or cmbyear.Text = "" Or StdTel.Text = "" Or StdRef.Text = "" Or StdClass.Text = "" Then
            MsgBox("Please Fill the blank spaces", MsgBoxStyle.Information)
            Exit Sub
        End If
        Connection()
        sql = "UPDATE students SET Name='" & StdName.Text.Replace("'", "''") & "', Mother='" & StdMother.Text.Replace("'", "''") & "', POB='" & POB.Text & "', month='" & cmbmonth.Text & "', Day=" & cmbday.Text & ", Year=" & cmbyear.Text & ", Gender='" & Gender.Text & "', REF='" & StdRef.Text.Replace("'", "''") & "', Tel='" & StdTel.Text & "', School='" & StdSchool.Text & "', Class='" & StdClass.Text & "', Date='" & StdDate.Text & "' where ID=" & StdID.Text & ""
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox("UPDATE SUCCESSFUL", MsgBoxStyle.Information, "Atendance Entry")
        FillData2()
        fillname()
        id()
        clear()
    End Sub
    Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
        clear()
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If StdName.Text = "" Or StdMother.Text = "" Or StdClass.Text = "" Or StdSchool.Text = "" Or cmbday.Text = "" Or POB.Text = "" Or Gender.Text = "" Or cmbmonth.Text = "" Or cmbyear.Text = "" Or StdTel.Text = "" Or StdRef.Text = "" Or StdClass.Text = "" Then
            MsgBox("Please Fill the blank spaces", MsgBoxStyle.Information)
            Exit Sub
        End If
        Try
            Connection()
            If MsgBox(" Are you sure to delete ?    ", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Dim sys = " Delete from Students where ID =" & StdID.Text & ""
                sqlcmd = New SqlCommand(sys, sqlcon)
                sqlcmd.ExecuteNonQuery()
                MsgBox("Deletion Succesfully....")
                FillData2()
                fillname()
                clear()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
