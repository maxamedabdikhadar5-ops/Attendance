Imports System.Data.SqlClient
Module AIS_module
    Public mImageFile As Image
    Public mImageFilePath As String
    Public img As Byte()
    Public x As String
    Public Tsignature As String
    Public Rows, Password, ID As Integer
    Public type, Check1 As String
    Public Names As String = ""
    Public Passwords As String = ""
    Public users As String = ""
    Public types As String = ""
    Public returnID As String, theFIELD As String, theTable As String
    Public myForm As Form
    Public isSearching As Boolean = False
    Public sql As String
    Public sqlcon As SqlConnection
    Public sqlcmd As SqlCommand
    Public sqldr As SqlDataReader
    Public sqlda As SqlDataAdapter
    Public ds As New DataSet
    Public Dates As String = Date.Now.ToString("MM/dd/yyyy")
    Public DSERVER As String
    Public numb As Integer
    Public Function Connection() As SqlConnection
        Try
            'sqlcon = New SqlConnection("Network library= DBMSSOCN; data source= 192.168.0.1,1433; initial catalog =SDB;UID=sa;PWD=a;")
            'sqlcon = New SqlConnection("data source=" & DSERVER & ";initial catalog =SDB;UID=sa;PWD=a;")
            sqlcon = New SqlConnection("data source=(local);initial catalog =TMS;integrated Security=true")
            'sqlcon = New SqlConnection("data source=" & DSERVER & ";initial catalog =SchoolDB;UID=sa;PWD=a;")
            ''sqlcon = New SqlConnection("data source=(local);initial catalog =SDB;integrated Security=true")
            sqlcon.Open()
        Catch ex As Exception
            MsgBox("Please Configration Database")
        End Try
        Return sqlcon
    End Function
    Function ReadData(ByVal SQL As String, ByVal ParamArray myarr() As Object) As Boolean
        Try
            Dim counts As Integer = 0
            Dim dr As SqlDataReader
            Dim cmd As SqlCommand
            Dim t As Integer = 0
            Connection()
            cmd = New SqlCommand(SQL, sqlcon)
            dr = cmd.ExecuteReader
            If dr.Read = True Then
                For counts = 0 To UBound(myarr)
                    myarr(counts).Text = IIf(dr.Item(counts) Is System.DBNull.Value, "", dr.Item(counts))
                Next
                t = 1
            End If
            dr.Close()
            If t = 1 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
        End Try
    End Function
    Public Function GenerateID(ByVal MyField As String, ByVal MyTable As String) As String
        'Using Connection()
        Connection()
        Dim sql As String, TheReturn As String
        Dim ID As Integer = 0
        sql = "Select " & MyField & " from " & MyTable & " Order by " & MyField & " Asc"
        sqlcmd = New SqlCommand(sql, sqlcon)
        sqldr = sqlcmd.ExecuteReader
        Do While (sqldr.Read = True)
            ID = sqldr.Item(0)
        Loop
        ID = Val(ID) + 1
        TheReturn = ID
        sqldr.Close()
        Return TheReturn
        'End Using
    End Function
    Public Function checName(ByVal table As String, ByVal field1 As String, ByVal field2 As String, ByVal textbox1 As TextBox, ByVal textbox2 As Control) As Boolean
        Connection()
        'dr.Close()
        sqlcmd = New SqlCommand("Select * from " & table & " where " & field1 & " = '" & textbox1.Text.Replace("'", "''") & "' and " & field2 & " = '" & textbox2.Text & "'", sqlcon)
        sqldr = sqlcmd.ExecuteReader
        If sqldr.Read = True Then
            checName = True
        End If
        sqldr.Close()
    End Function
    Public Function Rep(ByVal table As String, ByVal field1 As String, ByVal field2 As String, ByVal textbox1 As TextBox, ByVal textbox2 As Control) As Boolean
        Connection()
        'dr.Close()
        sqlcmd = New SqlCommand("Select * from " & table & " where " & field1 & " = '" & textbox1.Text.Replace("'", "''") & "' and " & field2 & " = '" & textbox2.Text & "'", sqlcon)
        sqldr = sqlcmd.ExecuteReader
        If sqldr.Read = True Then
            Rep = True
        End If
    End Function
    Public Function checsingalfield(ByVal table As String, ByVal field1 As String, ByVal textbox1 As TextBox) As Boolean
        Connection()
        'dr.Close()
        sqlcmd = New SqlCommand("Select * from " & table & " where " & field1 & " = '" & textbox1.Text.Replace("'", "''") & "'", sqlcon)
        sqldr = sqlcmd.ExecuteReader
        If sqldr.Read = True Then
            checsingalfield = True
        End If
    End Function
    Public Function GroupToWords(ByVal num As Integer) As String
        Static one_to_nineteen() As String = {"Zero ", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen"}
        Static multiples_of_ten() As String = {"twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety "}
        ' If the number is 0, return an empty string.

        If num = 0 Then Return ""

        'Handle the hundreds digit.
        Dim digit As Integer
        Dim result As String = ""
        result = ""
        If num > 999 Then
            digit = num \ 1000
            num = num Mod 1000
            result = one_to_nineteen(digit) & "-thousand "
        End If
        If num > 99 Then
            digit = num \ 100
            num = num Mod 100
            result &= " " & one_to_nineteen(digit) & "-hundred"
        End If

        ' If num = 0, we have hundreds only.
        If num = 0 Then Return result.Trim()

        ' See if the rest is less than 20.
        If num < 20 Then
            ' Look up the correct name.
            result &= " " & one_to_nineteen(num)
        Else
            ' Handle the tens digit.
            digit = num \ 10
            num = num Mod 10
            result &= " " & multiples_of_ten(digit - 2)

            ' Handle the final digit.
            If num > 0 Then
                result &= " " & one_to_nineteen(num)
            End If
        End If
        result &= " "
        Return result.Trim()
    End Function
End Module

