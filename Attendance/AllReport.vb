Imports System.Data.SqlClient
Public Class AllReport
    Dim hambe As New ClassReport
    Dim wehliye As New individualreport
    Dim xasan As New ClassAttendance
    Private Sub AllReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Using Connection()
                'ds.Clear()
                sql = "select * from Students order by Name asc"
                sqlda = New SqlDataAdapter(sql, sqlcon)
                sqlda.Fill(ds, "x")
                hambe.SetDataSource(ds.Tables("x"))
                CrystalReportViewer1.ReportSource = hambe
            End Using
        Catch ex As Exception

        End Try
        fillname()
        fillname1()
    End Sub
    Sub ins()
        Connection()
        Try
            sql = "Update atten set enddate='" & endd.Text & "'"
            sqlcmd = New SqlCommand(sql, sqlcon)
            sqlcmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("Error accurred while loading data please re-open window or re-enter record", MsgBoxStyle.Critical)
            Exit Sub
        End Try
       
    End Sub
    Sub fillname()
        Try
            Using Connection()
                cmbatten.Items.Clear()
                sql = "select Class from Class order by Class asc"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                Do While sqldr.Read
                    cmbatten.Items.Add(sqldr.GetValue(0))
                    cmbclass.Items.Add(sqldr.GetValue(0))
                Loop
                sqldr.Close()
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Sub fillname1()
        Try
            Using Connection()
                cmbname.Items.Clear()
                sql = "select Name from Students order by Name asc"
                sqlcmd = New SqlCommand(sql, sqlcon)
                sqldr = sqlcmd.ExecuteReader
                Do While sqldr.Read
                    cmbname.Items.Add(sqldr.GetValue(0))
                    ComboBox1.Items.Add(sqldr.GetValue(0))
                Loop
                sqldr.Close()
            End Using
        Catch ex As Exception
        End Try
    End Sub


    Private Sub CrystalReportViewer1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CrystalReportViewer1.Load

    End Sub

    Private Sub cmbatten_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbatten.SelectedIndexChanged
        Try
            Using Connection()
                ds.Clear()
                sql = "select * from Students where Class='" & cmbatten.Text & "'"
                sqlda = New SqlDataAdapter(sql, sqlcon)
                sqlda.Fill(ds, "xx")
                hambe.SetDataSource(ds.Tables("xx"))
                CrystalReportViewer1.ReportSource = hambe
                ds.Clear()
            End Using
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Connection()
        ins()
        'Try
        Using Connection()
            ds.Clear()
            sql = "select * from atten where Name='" & cmbname.Text & "' and data between  '" & startd.Text & "' and '" & endd.Text & "'"
            sqlda = New SqlDataAdapter(sql, sqlcon)
            sqlda.Fill(ds, "xxs")
            wehliye.SetDataSource(ds.Tables("xxs"))
            CrystalReportViewer1.ReportSource = wehliye
            ds.Clear()
        End Using
        'Catch ex As Exception

        'End Try

    End Sub

    Private Sub cmbname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbname.SelectedIndexChanged

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Connection()
        ins()
        'Try
        Using Connection()
            ds.Clear()
            sql = "select * from atten where Class='" & cmbclass.Text & "' and data between  '" & StartDate.Text & "' and '" & EndDate.Text & "'"
            sqlda = New SqlDataAdapter(sql, sqlcon)
            sqlda.Fill(ds, "xxsa")
            xasan.SetDataSource(ds.Tables("xxsa"))
            CrystalReportViewer1.ReportSource = xasan
            'ds.Clear()
        End Using
        'Catch ex As Exception

        'End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Using Connection()
            ds.Clear()
            sql = "select * from atten where Name='" & ComboBox1.Text & "'"
            sqlda = New SqlDataAdapter(sql, sqlcon)
            sqlda.Fill(ds, "xsa")
            xasan.SetDataSource(ds.Tables("xsa"))
            CrystalReportViewer1.ReportSource = xasan
            ds.Clear()
        End Using
        'Catch ex As Exception

        'End Try
    End Sub

End Class