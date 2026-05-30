Public Class Enrollement_Renew_Class

#Region "Private Member"

    Private _Enrol_no As Integer
    Private _Subj_Name As String

    Private _Semst_No As Integer

    Private _Season_Std As String
    Private _Std_status As String
    Private _Remark As String
    Private _Unit_Code As String
    Private _Semster_acull As Integer
    Private _Std_Years As String


#End Region
#Region "Properties Members"
    Property Enrol_no() As Integer
        Get
            Return _Enrol_no
        End Get
        Set(ByVal value As Integer)
            _Enrol_no = value
        End Set
    End Property

    Property Semst_No() As Integer
        Get
            Return _Semst_No
        End Get
        Set(ByVal value As Integer)
            _Semst_No = value
        End Set
    End Property
    Property Semster_acull() As Integer
        Get
            Return _Semster_acull
        End Get
        Set(ByVal value As Integer)
            _Semster_acull = value
        End Set
    End Property


    Property Season_Std() As String
        Get
            Return _Season_Std
        End Get
        Set(ByVal value As String)
            _Season_Std = value
        End Set
    End Property
    Property Std_Years() As String
        Get
            Return _Std_Years
        End Get
        Set(ByVal value As String)
            _Std_Years = value
        End Set
    End Property

    Property Std_status() As String
        Get
            Return _Std_status
        End Get
        Set(ByVal value As String)
            _Std_status = value
        End Set
    End Property

    
    Property Remark() As String
        Get
            Return _Remark
        End Get
        Set(ByVal value As String)
            _Remark = value
        End Set
    End Property

    Property Unit_Code() As String
        Get
            Return _Unit_Code
        End Get
        Set(ByVal value As String)
            _Unit_Code = value
        End Set
    End Property



#End Region

#Region "Methods Memebers"
    Public Function Add() As Boolean
        Return Save("ST_Insert_Enrollement_Renew", True)
    End Function

    Public Function Update() As Boolean
        Return Save("ST_Update_Enrollement_Renew", False)
    End Function

    Public Function Delete() As Boolean
        Dim cmd As New SqlClient.SqlCommand("ST_Delete_Enrollement_Renew", Cn)
        cmd.Parameters.AddWithValue("@Enrol_no ", Me.Enrol_no)
        cmd.Parameters.AddWithValue("@Semst_No ", Me.Semst_No)
        cmd.CommandType = CommandType.StoredProcedure
        Try
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As SqlClient.SqlException
            MsgBox(ex.Message)
            Return False
        Finally
            cmd.Dispose()
        End Try
    End Function

    Private Function Save(ByVal Sql As String, ByVal IsNew As Boolean) As Boolean
        Dim cmd As New SqlClient.SqlCommand(Sql, Cn)
        cmd.CommandType = CommandType.StoredProcedure

        cmd.Parameters.AddWithValue("@Enrol_no", Me.Enrol_no)
        cmd.Parameters.AddWithValue("@Semst_No", Me.Semst_No)
        cmd.Parameters.AddWithValue("@Season_Std", Me.Season_Std)
        cmd.Parameters.AddWithValue("@Std_status", Me.Std_status)
        cmd.Parameters.AddWithValue("@Remark", Me.Remark)
        cmd.Parameters.AddWithValue("@Unit_Code", Me.Unit_Code)
        cmd.Parameters.AddWithValue("@Semster_acull", Me.Semster_acull)
        cmd.Parameters.AddWithValue("@Std_Years", Me.Std_Years)

        Try
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As SqlClient.SqlException
            MsgBox(ex.Message)
            Return False
        Finally
            cmd.Dispose()
        End Try
    End Function

    Public Function Enrollement_Renew(Optional ByVal Filter As String = "") As List(Of Enrollement_Renew_Class)
        Dim Arr As New List(Of Enrollement_Renew_Class)
        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim ds As New DataSet
        Try
            adp.Fill(ds)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Arr.Add(FillObject(ds.Tables(0).Rows(i)))
            Next
            Return Arr
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            ds.Dispose()
        End Try
        Return Arr
    End Function

    Public Shared Function Enrollement_Renew1(Optional ByVal Filter As String = "") As List(Of Enrollement_Renew_Class)
        Dim Arr As New List(Of Enrollement_Renew_Class)
        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim ds As New DataSet
        Try
            adp.Fill(ds)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Arr.Add(FillObject(ds.Tables(0).Rows(i)))
            Next
            Return Arr
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            ds.Dispose()
        End Try
        Return Arr
    End Function
    Public Shared Function Print_All_Semst(Optional ByVal Filter As String = "") As List(Of Enrollement_Renew_Class)
        Dim Arr As New List(Of Enrollement_Renew_Class)
        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew_arch", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim ds As New DataSet
        Try
            adp.Fill(ds)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Arr.Add(FillObject(ds.Tables(0).Rows(i)))
            Next
            Return Arr
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            ds.Dispose()
        End Try
        Return Arr
    End Function
    Public Shared Function Find(Optional ByVal Filter As String = "") As Enrollement_Renew_Class
        Dim Obj As New Enrollement_Renew_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function
    Public Shared Function Find2(Optional ByVal Filter As String = "") As Enrollement_Renew_Class
        Dim Obj As New Enrollement_Renew_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew_arch", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function
    Public Shared Function Find4(Optional ByVal Filter As String = "") As Enrollement_Renew_Class
        Dim Obj As New Enrollement_Renew_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_V_Enrollement_Renew_arch", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject11(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function


    Public Shared Function FillObject(ByVal dr As DataRow) As Enrollement_Renew_Class
        Dim Obj As New Enrollement_Renew_Class

        With Obj

            .Enrol_no = dr("Enrol_no")
            .Semst_No = dr("Semst_No")
            .Season_Std = dr("Season_Std")
            .Std_status = dr("Std_status")
            .Remark = dr("Remark")
            .Unit_Code = dr("Unit_Code")
            .Semster_acull = dr("Semster_acull")
            .Std_Years = dr("Std_Years")

        End With

        Return Obj

    End Function

    Public Shared Function Students(Optional ByVal Filter As String = "") As List(Of Enrollement_Renew_Class)
        Dim Arr As New List(Of Enrollement_Renew_Class)
        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Enrollement_Renew", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim ds As New DataSet
        Try
            adp.Fill(ds)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Arr.Add(FillObject(ds.Tables(0).Rows(i)))
            Next
            Return Arr
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        Finally
            adp.Dispose()
            ds.Dispose()
        End Try
        Return Arr
    End Function



    Sub Fill_Students(ByRef Lvw As ListView, ByVal Fillter As String)
        Dim Sql As String = "Select * From V_Students_Master " & Fillter
        Dim ds As DataSet = GetDS(Sql, "V_Students_Master")
        Lvw.Items.Clear()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

            Dim Item As New ListViewItem
            Item.Text = i + 1
            Item.Tag = ds.Tables(0).Rows(i)("Enrol_no")
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Enrol_no"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Std_Arabic_Name"))

            Lvw.Items.Add(Item)
        Next
        ds.Dispose()
    End Sub
   
   
    Sub Fill_Student_Subjects_list2(ByRef Lvws2 As ListView, ByVal Fillter As String, ByVal Fillter1 As String)
        Dim Sql As String = "Select * From V_Student_Subject where  Semst_no = " & Fillter & "and Enrol_no=" & Fillter1
        Dim ds As DataSet = GetDS(Sql, "V_Student_Subject")
        Lvws2.Items.Clear()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

            Dim Item As New ListViewItem
            Item.Text = i + 1

            Lvws2.Items.Add(ds.Tables(0).Rows(i)("Subj_Name"))
        Next
        ds.Dispose()
    End Sub



    
#End Region

    Sub Fill_Enrollement_Renew(ByVal Lvw As ListView, ByVal Fillter As String)
        Dim Sql As String = "Select * From V_Enrollement_Renew11   where Enrol_No =" & Fillter
        Dim ds As DataSet = GetDS(Sql, "V_Enrollement_Renew11")
        Lvw.Items.Clear()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

            Dim Item As New ListViewItem
            Item.Text = i + 1
            Item.Tag = ds.Tables(0).Rows(i)("Enrol_no")
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Enrol_no"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Semst_Name"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Std_status"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Season_Std"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Remark"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Unit_Arabic_Name"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Semster_acull"))


            Lvw.Items.Add(Item)
        Next
        ds.Dispose()
    End Sub
    Sub Fill_Enrollement_Renew_students(ByVal Lvw As ListView, ByVal Fillter As String)
        Dim Sql As String = "Select * From V_Enrollement_Renew  " & Fillter
        Dim ds As DataSet = GetDS(Sql, "V_Enrollement_Renew")
        Lvw.Items.Clear()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

            Dim Item As New ListViewItem
            Item.Text = i + 1
            Item.Tag = ds.Tables(0).Rows(i)("Enrol_no")
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Enrol_no"))
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Std_Arabic_Name"))



            Lvw.Items.Add(Item)
        Next
        ds.Dispose()
    End Sub
    Sub Fill_Semsters(ByVal Lvw As ListView, ByVal Fillter As String)
        Dim Sql As String = "Select * From V_Enrollement_Renew11   where Enrol_No =" & Fillter & " order by semst_no"
        Dim ds As DataSet = GetDS(Sql, "V_Enrollement_Renew11")
        Lvw.Items.Clear()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

            Dim Item As New ListViewItem
            Item.Text = i + 1
            Item.Tag = ds.Tables(0).Rows(i)("semst_no")
            Item.SubItems.Add(ds.Tables(0).Rows(i)("Semst_Name"))
            

            Lvw.Items.Add(Item)
        Next
        ds.Dispose()
    End Sub
    Public Function Find1(Optional ByVal Filter As String = "") As Sudent_Subject_Class
        Dim Obj As New Sudent_Subject_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Student_Subject", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject1(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function
    Public Function Find_Sem_Acull(Optional ByVal Filter As String = "") As Enrollement_Renew_Class
        Dim Obj As New Sudent_Subject_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Semster_Acull", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject_Sem_Acull(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function
    Public Function Find3(Optional ByVal Filter As String = "") As Sudent_Subject_Class
        Dim Obj As New Sudent_Subject_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_V_Student_Subject", Cn)
        adp.SelectCommand.CommandType = CommandType.StoredProcedure
        adp.SelectCommand.Parameters.AddWithValue("@Filter", Filter)
        Dim dt As New DataTable
        Try
            adp.Fill(dt)
            If dt.Rows.Count = 0 Then
                Return Nothing
            Else
                Return FillObject1(dt.Rows(0))
            End If
        Catch ex As SqlClient.SqlException
            Return Nothing
        Finally
            adp.Dispose()
            dt.Dispose()
        End Try
    End Function




    Public Shared Function FillObject1(ByVal dr As DataRow) As Sudent_Subject_Class
        Dim Obj As New Sudent_Subject_Class

        With Obj

            .Enrol_no = dr("Enrol_no")
            .Semst_No = dr("Semst_No")

        End With

        Return Obj

    End Function

    Public Shared Function FillObject11(ByVal dr As DataRow) As Enrollement_Renew_Class
        Dim Obj As New Enrollement_Renew_Class

        With Obj
            If dr("Semst_No") Is DBNull.Value Then

                .Semst_No = -1

            Else
                .Semst_No = dr("Semst_No")
            End If

        End With

        Return Obj

    End Function


    Public Shared Function FillObject_Sem_Acull(ByVal dr As DataRow) As Enrollement_Renew_Class
        Dim Obj2 As New Enrollement_Renew_Class

        With Obj2

            .Semster_acull = dr("Expr1")

        End With

        Return Obj2

    End Function


End Class




