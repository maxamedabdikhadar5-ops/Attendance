Imports System.Data.SqlClient
Public Class Atten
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
    Sub fillname1()
        Try
            Using Connection()
                ComboBox1.Items.Clear()
                sql = "select Name from Atten order by Name asc"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                Do While sqldr.Read

                    ComboBox1.Items.Add(sqldr.GetValue(0))
                Loop
                sqldr.Close()
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Sub FillData2()
        Try
            Connection()
            'sqldr.Close()
            sql = "select ID, Name, Class, Absent, Commment, data from Atten "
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
    Sub clear()
        StdID.Text = ""
        StdName.Text = ""
        StdClass.Text = ""
        CheckBox1.CheckState = CheckState.Unchecked
        StdMother.Text = ""
    End Sub
    Private Sub Atten_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        fillname()
        FillData2()
        fillname1()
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
                    StdMother.Text = sqldr.Item("class")
                    sqldr.Close()
                End If
            End Using
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If StdName.Text = "" Or StdMother.Text = "" Or StdID.Text = "" Then
            MsgBox("Please fill the blank spaces", MsgBoxStyle.Information, "Attendance Entry")
            Exit Sub
        End If
        If CheckBox1.CheckState = CheckState.Unchecked Then
            MsgBox("Please Select Checkbox", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim a As String = "Enddate"
        Connection()
        sql = "INSERT INTO Atten VALUES(" & StdID.Text & ",'" & StdName.Text.Replace("'", "''") & "','" & StdMother.Text & "','" & CheckBox1.Text & "','" & StdClass.Text.Replace("'", "''") & "','" & StdDate.Text & "','" & a & "')"
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox("INSERT SUCCESSFUL", MsgBoxStyle.Information, "Attendance Entry")
        FillData2()
        fillname1()
        clear()
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Try
            Using Connection()
                sql = "select * from Atten where Name='" & ComboBox1.Text.Replace("'", "''") & "'"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                If sqldr.Read = True Then
                    StdID.Text = sqldr.Item(0)
                    StdName.Text = sqldr.Item(1)
                    StdMother.Text = sqldr.Item("class")
                    CheckBox1.Text = sqldr.Item("Absent")
                    StdClass.Text = sqldr.Item("Commment")
                    sqldr.Close()
                End If
            End Using
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
        clear()
    End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If StdName.Text = "" Or StdMother.Text = "" Or StdID.Text = "" Then
            MsgBox("Please fill the blank spaces", MsgBoxStyle.Information, "Attendance Entry")
            Exit Sub
        End If
        If CheckBox1.CheckState = CheckState.Unchecked Then
            MsgBox("Please Select Checkbox", MsgBoxStyle.Information)
            Exit Sub
        End If
        Connection()
        sql = "UPDATE Atten Set Name='" & StdName.Text.Replace("'", "''") & "', Class='" & StdMother.Text & "', Absent='" & CheckBox1.Text & "', Commment='" & StdClass.Text & "', Data='" & StdDate.Text & "' where ID=" & StdID.Text & ""
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqlcmd.ExecuteNonQuery()
        MsgBox("UPDATE SUCCESSFUL", MsgBoxStyle.Information, "Attendance Entry")
        FillData2()
        fillname()
        fillname1()
        clear()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If StdName.Text = "" Or StdMother.Text = "" Or StdID.Text = "" Then
            MsgBox("Please fill the blank spaces", MsgBoxStyle.Information, "Attendance Entry")
            Exit Sub
        End If
        If CheckBox1.CheckState = CheckState.Unchecked Then
            MsgBox("Please Select Checkbox", MsgBoxStyle.Information)
            Exit Sub
        End If
        Try
            Connection()
            If MsgBox(" Are you sure to delete ?    ", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Dim sys = " Delete from Atten where ID =" & StdID.Text & ""
                sqlcmd = New SqlCommand(sys, sqlcon)
                sqlcmd.ExecuteNonQuery()
                MsgBox("Deletion Succesfully....")
                FillData2()
                fillname()
                fillname1()
                clear()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub
End Class