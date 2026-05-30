Public Class Employee_Master_Class
#Region "Private Member"

    Private _Emp_Num As Integer
    Private _Emp_Arabic_FirstName As String
    Private _Emp_Arabic_SecondName As String
    Private _Emp_Arabic_ThirdName As String
    Private _Emp_Arabic_FamilyName As String
    Private _Emp_Mother_name As String
    Private _Emp_English_Fn As String
    Private _Emp_English_SN As String
    Private _Emp_English_TN As String
    Private _Emp_English_FamilyName As String
    Private _Emp_Gender As Integer
    Private _Emp_Dateofbirth As Date
    Private _Emp_Picture As String
    Private _Nat_code As Integer
    Private _Religion_Code As Integer
    Private _Mars_Code As String
    Private _Liv_Place_Code As Integer
    Private _Gen_Dept_Code As Integer
    Private _Dept_Code As Integer
    Private _Div_Code As Integer
    Private _Sec_Code As Integer
    Private _Unit_Code As Integer
    Private _SubUnit_Code As Integer
    Private _Emp_Job As Integer
    Private _WorkP_Code As Integer
    Private _Contract_Code As Integer
    Private _Basic_Salary As Decimal
    Private _Branch_Bank_Code As Integer
    Private _Account_No As String
    Private _Blood_Group_Code As Integer
    Private _Personal_Social_Con As Boolean
    Private _Medical_Ensurance As Boolean
    Private _Area_Allowance_Value As Integer
    Private _Hire_date As Date
    Private _Hire_Action_Date As Date
    Private _Emp_status_code As Integer
    Private _Salary_status_code As Integer
    Private _Id_Syswork As Integer
    Private _INAS_Number As String
    Private _Passport_Num As String
    Private _Passport_Issue_Date As Date
    Private _Passport_Expiry_Date As Date
    Private _Passport_Isuue_City As Integer
    Private _Family_Booklet_Number As String
    Private _Identity_Card_Number As String
    Private _Identity_Card_Issue_Date As Date
    Private _Identity_Card_Issue_City As Integer
    Private _Birth_Place_Code As Integer
    Private _Mil_Status_code As Integer
    Private _National_Number As String
    Private _Employee_Faction_code As Integer
    Private _Family_Member_Status_Code As Integer
    Private _Num_Of_Employment As String
    Private _Emp_Shoe_Size As Integer
    Private _Emp_Coat_Size As Integer
    Private _Emp_Overall_Size As Integer
    Private _Emp_Drive_Licence As Boolean
    Private _Emp_canteen_Licence As Boolean
    Private _Emp_Industrial_Zone_Licence As Boolean
    Private _Email_Address As String
    Private _Emp_Home_Phone As String
    Private _Emp_mobile_Phone As String



#End Region



#Region "Properties Members"

    Property Emp_Num() As Integer
        Get
            Return _Emp_Num
        End Get
        Set(ByVal value As Integer)
            _Emp_Num = value
        End Set
    End Property

    Property Emp_Arabic_FirstName() As String
        Get
            Return _Emp_Arabic_FirstName
        End Get
        Set(ByVal value As String)
            _Emp_Arabic_FirstName = value
        End Set
    End Property
    Property Emp_Arabic_SecondName() As String
        Get
            Return _Emp_Arabic_SecondName
        End Get
        Set(ByVal value As String)
            _Emp_Arabic_SecondName = value
        End Set
    End Property

    Property Emp_Arabic_ThirdName() As String
        Get
            Return _Emp_Arabic_ThirdName
        End Get
        Set(ByVal value As String)
            _Emp_Arabic_ThirdName = value
        End Set
    End Property

    Property Emp_Arabic_FamilyName() As String
        Get
            Return _Emp_Arabic_FamilyName
        End Get
        Set(ByVal value As String)
            _Emp_Arabic_FamilyName = value
        End Set
    End Property

    Property Emp_mother_name() As String
        Get
            Return _Emp_Mother_name
        End Get
        Set(ByVal value As String)
            _Emp_Mother_name = value
        End Set
    End Property

    Property Emp_English_Fn() As String
        Get
            Return _Emp_English_Fn
        End Get
        Set(ByVal value As String)
            _Emp_English_Fn = value
        End Set
    End Property

    Property Emp_English_SN() As String
        Get
            Return _Emp_English_SN
        End Get
        Set(ByVal value As String)
            _Emp_English_SN = value
        End Set
    End Property
    Property Emp_English_TN() As String
        Get
            Return _Emp_English_TN
        End Get
        Set(ByVal value As String)
            _Emp_English_TN = value
        End Set
    End Property
    Property Emp_English_FamilyName() As String
        Get
            Return _Emp_English_FamilyName
        End Get
        Set(ByVal value As String)
            _Emp_English_FamilyName = value
        End Set
    End Property
    Property Emp_Gender() As Integer
        Get
            Return _Emp_Gender
        End Get
        Set(ByVal value As Integer)
            _Emp_Gender = value
        End Set
    End Property
    Property Emp_Dateofbirth() As Date
        Get
            Return _Emp_Dateofbirth
        End Get
        Set(ByVal value As Date)
            _Emp_Dateofbirth = value
        End Set
    End Property

    Property Emp_Picture() As String
        Get
            Return _Emp_Picture
        End Get
        Set(ByVal value As String)
            _Emp_Picture = value
        End Set
    End Property
    Property Nat_code() As Integer
        Get
            Return _Nat_code
        End Get
        Set(ByVal value As Integer)
            _Nat_code = value
        End Set
    End Property

    Property Religion_Code() As Integer
        Get
            Return _Religion_Code
        End Get
        Set(ByVal value As Integer)
            _Religion_Code = value
        End Set
    End Property
    Property Mars_Code() As Integer
        Get
            Return _Mars_Code
        End Get
        Set(ByVal value As Integer)
            _Mars_Code = value
        End Set
    End Property

    Property Liv_Place_Code() As Integer
        Get
            Return _Liv_Place_Code
        End Get
        Set(ByVal value As Integer)
            _Liv_Place_Code = value
        End Set
    End Property

    Property Gen_Dept_Code() As Integer
        Get
            Return _Gen_Dept_Code
        End Get
        Set(ByVal value As Integer)
            _Gen_Dept_Code = value
        End Set
    End Property

    Property Dept_Code() As Integer
        Get
            Return _Dept_Code
        End Get
        Set(ByVal value As Integer)
            _Dept_Code = value
        End Set
    End Property
    Property Div_Code() As Integer
        Get
            Return _Div_Code
        End Get
        Set(ByVal value As Integer)
            _Div_Code = value
        End Set
    End Property
    Property Sec_Code() As Integer
        Get
            Return _Sec_Code
        End Get
        Set(ByVal value As Integer)
            _Sec_Code = value
        End Set
    End Property
    Property Unit_Code() As Integer
        Get
            Return _Unit_Code
        End Get
        Set(ByVal value As Integer)
            _Unit_Code = value
        End Set
    End Property
    Property SubUnit_Code() As Integer
        Get
            Return _SubUnit_Code
        End Get
        Set(ByVal value As Integer)
            _SubUnit_Code = value
        End Set
    End Property
    Property Emp_Job() As Integer
        Get
            Return _Emp_Job
        End Get
        Set(ByVal value As Integer)
            _Emp_Job = value
        End Set
    End Property
    Property WorkP_Code() As Integer
        Get
            Return _WorkP_Code
        End Get
        Set(ByVal value As Integer)
            _WorkP_Code = value
        End Set
    End Property
    Property Contract_Code() As Integer
        Get
            Return _Contract_Code
        End Get
        Set(ByVal value As Integer)
            _Contract_Code = value
        End Set
    End Property
    Property Basic_Salary() As Decimal
        Get
            Return _Basic_Salary
        End Get
        Set(ByVal value As Decimal)
            _Basic_Salary = value
        End Set
    End Property
    Property Branch_Bank_Code() As String
        Get
            Return _Branch_Bank_Code
        End Get
        Set(ByVal value As String)
            _Branch_Bank_Code = value
        End Set
    End Property
    Property Account_No() As String
        Get
            Return _Account_No
        End Get
        Set(ByVal value As String)
            _Account_No = value
        End Set
    End Property
    Property Blood_Group_Code() As Integer
        Get
            Return _Blood_Group_Code
        End Get
        Set(ByVal value As Integer)
            _Blood_Group_Code = value
        End Set
    End Property
    Property Personal_Social_Con() As Boolean
        Get
            Return _Personal_Social_Con
        End Get
        Set(ByVal value As Boolean)
            _Personal_Social_Con = value
        End Set
    End Property
    Property Medical_Ensurance() As Boolean
        Get
            Return _Medical_Ensurance
        End Get
        Set(ByVal value As Boolean)
            _Medical_Ensurance = value
        End Set
    End Property
    Property Area_Allowance_Value() As Integer
        Get
            Return _Area_Allowance_Value
        End Get
        Set(ByVal value As Integer)
            _Area_Allowance_Value = value
        End Set
    End Property
    Property Hire_Date() As Date
        Get
            Return _Hire_date
        End Get
        Set(ByVal value As Date)
            _Hire_date = value
        End Set
    End Property
    Property Hire_Action_Date() As Date
        Get
            Return _Hire_Action_Date
        End Get
        Set(ByVal value As Date)
            _Hire_Action_Date = value
        End Set
    End Property
    Property Emp_status_code() As Integer
        Get
            Return _Emp_status_code
        End Get
        Set(ByVal value As Integer)
            _Emp_status_code = value
        End Set
    End Property
    Property Salary_status_code() As Integer
        Get
            Return _Salary_status_code
        End Get
        Set(ByVal value As Integer)
            _Salary_status_code = value
        End Set
    End Property
    Property Id_Syswork() As Integer
        Get
            Return _Id_Syswork
        End Get
        Set(ByVal value As Integer)
            _Id_Syswork = value
        End Set
    End Property
    Property INAS_Number() As String
        Get
            Return _INAS_Number
        End Get
        Set(ByVal value As String)
            _INAS_Number = value
        End Set
    End Property
    Property Passport_Num() As String
        Get
            Return _Passport_Num
        End Get
        Set(ByVal value As String)
            _Passport_Num = value
        End Set
    End Property
    Property Passport_Issue_Date() As Date
        Get
            Return _Passport_Issue_Date
        End Get
        Set(ByVal value As Date)
            _Passport_Issue_Date = value
        End Set
    End Property
    Property Passport_Expiry_Date() As Date
        Get
            Return _Passport_Expiry_Date
        End Get
        Set(ByVal value As Date)
            _Passport_Expiry_Date = value
        End Set
    End Property
    Property Passport_Isuue_City() As Integer
        Get
            Return _Passport_Isuue_City
        End Get
        Set(ByVal value As Integer)
            _Passport_Isuue_City = value
        End Set
    End Property
    Property Family_Booklet_Number() As String
        Get
            Return _Family_Booklet_Number
        End Get
        Set(ByVal value As String)
            _Family_Booklet_Number = value
        End Set
    End Property


    Property Identity_Card_Number() As String
        Get
            Return _Identity_Card_Number
        End Get
        Set(ByVal value As String)
            _Identity_Card_Number = value
        End Set
    End Property
    Property Identity_Card_Issue_Date() As Date
        Get
            Return _Identity_Card_Issue_Date
        End Get
        Set(ByVal value As Date)
            _Identity_Card_Issue_Date = value
        End Set
    End Property

    Property Identity_Card_Issue_City() As Integer
        Get
            Return _Identity_Card_Issue_City
        End Get
        Set(ByVal value As Integer)
            _Identity_Card_Issue_City = value
        End Set
    End Property
    Property Birth_Place_Code() As Integer
        Get
            Return _Birth_Place_Code
        End Get
        Set(ByVal value As Integer)
            _Birth_Place_Code = value
        End Set
    End Property

    Property Mil_Status_code() As Integer
        Get
            Return _Mil_Status_code
        End Get
        Set(ByVal value As Integer)
            _Mil_Status_code = value
        End Set
    End Property

    Property National_Number() As String
        Get
            Return _National_Number
        End Get
        Set(ByVal value As String)
            _National_Number = value
        End Set
    End Property
    Property Employee_Faction_code() As Integer
        Get
            Return _Employee_Faction_code
        End Get
        Set(ByVal value As Integer)
            _Employee_Faction_code = value
        End Set
    End Property

    Property Family_Member_Status_Code() As Integer
        Get
            Return _Family_Member_Status_Code
        End Get
        Set(ByVal value As Integer)
            _Family_Member_Status_Code = value
        End Set
    End Property

    Property Num_Of_Employment() As String
        Get
            Return _Num_Of_Employment
        End Get
        Set(ByVal value As String)
            _Num_Of_Employment = value
        End Set
    End Property

    Property Emp_Shoe_Size() As Integer
        Get
            Return _Emp_Shoe_Size
        End Get
        Set(ByVal value As Integer)
            _Emp_Shoe_Size = value
        End Set
    End Property

    Property Emp_Coat_Size() As Integer
        Get
            Return _Emp_Coat_Size
        End Get
        Set(ByVal value As Integer)
            _Emp_Coat_Size = value
        End Set
    End Property
    Property Emp_Overall_Size() As Integer
        Get
            Return _Emp_Overall_Size
        End Get
        Set(ByVal value As Integer)
            _Emp_Overall_Size = value
        End Set
    End Property
    Property Emp_Drive_Licence() As Boolean
        Get
            Return _Emp_Drive_Licence
        End Get
        Set(ByVal value As Boolean)
            _Emp_Drive_Licence = value
        End Set
    End Property
    Property Emp_canteen_Licence() As Boolean
        Get
            Return _Emp_canteen_Licence
        End Get
        Set(ByVal value As Boolean)
            _Emp_canteen_Licence = value
        End Set
    End Property
    Property Emp_Industrial_Zone_Licence() As Boolean
        Get
            Return _Emp_Industrial_Zone_Licence
        End Get
        Set(ByVal value As Boolean)
            _Emp_Industrial_Zone_Licence = value
        End Set
    End Property

    Property Email_Address() As String
        Get
            Return _Email_Address
        End Get
        Set(ByVal value As String)
            _Email_Address = value
        End Set
    End Property

    Property Emp_Home_Phone() As String
        Get
            Return _Emp_Home_Phone
        End Get
        Set(ByVal value As String)
            _Emp_Home_Phone = value
        End Set
    End Property

    Property Emp_Mobile_Phone() As String
        Get
            Return _Emp_mobile_Phone
        End Get
        Set(ByVal value As String)
            _Emp_mobile_Phone = value
        End Set
    End Property



#End Region

#Region "Methods Memebers"
    Public Function Add() As Boolean
        Return Save("ST_Insert_Employee_Master", True)
    End Function

    Public Function Update() As Boolean
        Return Save("ST_Update_Employee_Master", False)
    End Function

    Public Function Delete() As Boolean
        Dim cmd As New SqlClient.SqlCommand("ST_Delete_Employee_Master", Cn)
        cmd.Parameters.AddWithValue("@Emp_Num", Me.Emp_Num)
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
        cmd.Parameters.AddWithValue("@Emp_Num", Me.Emp_Num)
        cmd.Parameters.AddWithValue("@Emp_Arabic_FirstName", Me.Emp_Arabic_FirstName)
        cmd.Parameters.AddWithValue("@Emp_Arabic_SecondName", Me.Emp_Arabic_SecondName)
        cmd.Parameters.AddWithValue("@Emp_Arabic_ThirdName", Me.Emp_Arabic_ThirdName)
        cmd.Parameters.AddWithValue("@Emp_Arabic_FamilyName", Me.Emp_Arabic_FamilyName)
        cmd.Parameters.AddWithValue("@Emp_Mother_name", Me.Emp_mother_name)
        cmd.Parameters.AddWithValue("@Emp_English_Fn", Me.Emp_English_Fn)
        cmd.Parameters.AddWithValue("@Emp_English_SN", Me.Emp_English_SN)
        cmd.Parameters.AddWithValue("@Emp_English_TN", Me.Emp_English_TN)
        cmd.Parameters.AddWithValue("@Emp_English_FamilyName", Me.Emp_English_FamilyName)
        cmd.Parameters.AddWithValue("@Emp_Gender", Me.Emp_Gender)
        cmd.Parameters.AddWithValue("@Emp_Dateofbirth", Me.Emp_Dateofbirth)
        cmd.Parameters.AddWithValue("@Emp_Picture", Me.Emp_Picture)
        cmd.Parameters.AddWithValue("@Nat_code", Me.Nat_code)
        cmd.Parameters.AddWithValue("@Religion_Code", Me.Religion_Code)
        cmd.Parameters.AddWithValue("@Mars_Code", Me.Mars_Code)
        cmd.Parameters.AddWithValue("@Liv_Place_Code", Me.Liv_Place_Code)
        cmd.Parameters.AddWithValue("@Gen_Dept_Code", Me.Gen_Dept_Code)
        cmd.Parameters.AddWithValue("@Dept_Code", Me.Dept_Code)
        cmd.Parameters.AddWithValue("@Div_Code", Me.Div_Code)
        cmd.Parameters.AddWithValue("@Sec_Code", Me.Sec_Code)
        cmd.Parameters.AddWithValue("@Unit_Code", Me.Unit_Code)
        cmd.Parameters.AddWithValue("@SubUnit_Code", Me.SubUnit_Code)
        cmd.Parameters.AddWithValue("@Job_Code", Me.Emp_Job)
        cmd.Parameters.AddWithValue("@WorkP_Code", Me.WorkP_Code)
        cmd.Parameters.AddWithValue("@Contract_Code", Me.Contract_Code)
        cmd.Parameters.AddWithValue("@Basic_Salary", Me.Basic_Salary)
        cmd.Parameters.AddWithValue("@Branch_Bank_Code", Me.Branch_Bank_Code)
        cmd.Parameters.AddWithValue("@Account_No", Me.Account_No)
        cmd.Parameters.AddWithValue("@Blood_Group_Code", Me.Blood_Group_Code)
        cmd.Parameters.AddWithValue("@Personal_Social_Con", Me.Personal_Social_Con)
        cmd.Parameters.AddWithValue("@Medical_Ensurance", Me.Medical_Ensurance)
        cmd.Parameters.AddWithValue("@Hire_Date", Me.Hire_Date)
        cmd.Parameters.AddWithValue("@Hire_Action_Date", Me.Hire_Action_Date)
        cmd.Parameters.AddWithValue("@Emp_Status_code", Me.Emp_status_code)
        cmd.Parameters.AddWithValue("@Salary_status_code", Me.Salary_status_code)
        cmd.Parameters.AddWithValue("@Id_Syswork", Me.Id_Syswork)
        cmd.Parameters.AddWithValue("@INAS_Number", Me.INAS_Number)
        cmd.Parameters.AddWithValue("@Passport_Num", Me.Passport_Num)
        cmd.Parameters.AddWithValue("@Passport_Issue_Date", Me.Passport_Issue_Date)
        cmd.Parameters.AddWithValue("@Passport_Expiry_Date", Me.Passport_Expiry_Date)
        cmd.Parameters.AddWithValue("@Passport_Isuue_City", Me.Passport_Isuue_City)
        cmd.Parameters.AddWithValue("@Identity_Card_Number", Me.Identity_Card_Number)
        cmd.Parameters.AddWithValue("@Family_Booklet_Number", Me.Family_Booklet_Number)
        cmd.Parameters.AddWithValue("@Identity_Card_Issue_Date", Me.Identity_Card_Issue_Date)
        cmd.Parameters.AddWithValue("@Identity_Card_Issue_City", Me.Identity_Card_Issue_City)
        cmd.Parameters.AddWithValue("@Birth_Place_Code", Me.Birth_Place_Code)
        cmd.Parameters.AddWithValue("@Mil_Status_code", Me.Mil_Status_code)
        cmd.Parameters.AddWithValue("@National_Number", Me.National_Number)
        cmd.Parameters.AddWithValue("@Employee_Faction_code", Me.Employee_Faction_code)
        cmd.Parameters.AddWithValue("@Family_Member_Status_Code", Me.Family_Member_Status_Code)
        cmd.Parameters.AddWithValue("@Num_Of_Employment", Me.Num_Of_Employment)
        cmd.Parameters.AddWithValue("@Emp_Shoe_Size", Me.Emp_Shoe_Size)
        cmd.Parameters.AddWithValue("@Emp_Coat_Size", Me.Emp_Coat_Size)
        cmd.Parameters.AddWithValue("@Emp_Overall_Size", Me.Emp_Overall_Size)
        cmd.Parameters.AddWithValue("@Emp_Drive_Licence", Me.Emp_Drive_Licence)
        cmd.Parameters.AddWithValue("@Emp_canteen_Licence", Me.Emp_canteen_Licence)
        cmd.Parameters.AddWithValue("@Emp_Industrial_Zone_Licence", Me.Emp_Industrial_Zone_Licence)
        cmd.Parameters.AddWithValue("@Email_Address", Me.Email_Address)
        cmd.Parameters.AddWithValue("@Emp_Home_Phone", Me.Emp_Home_Phone)
        cmd.Parameters.AddWithValue("@Emp_Mobile_Phone", Me.Emp_Mobile_Phone)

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

    Public Shared Function Employees(Optional ByVal Filter As String = "") As List(Of Employee_Master_Class)
        Dim Arr As New List(Of Employee_Master_Class)
        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Employee_Master", Cn)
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

    Public Shared Function Find(Optional ByVal Filter As String = "") As Employee_Master_Class
        Dim Obj As New Employee_Master_Class

        Dim adp As New SqlClient.SqlDataAdapter("ST_Get_Employee_Master", Cn)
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

    Public Shared Function FillObject(ByVal dr As DataRow) As Employee_Master_Class
        Dim Obj As New Employee_Master_Class


        Obj.Emp_Num = dr("Emp_Num")
        Obj.Emp_Arabic_FirstName = dr("Emp_Arabic_FirstName")
        Obj.Emp_Arabic_SecondName = dr("Emp_Arabic_SecondName")
        Obj.Emp_Arabic_ThirdName = dr("Emp_Arabic_ThirdName")
        Obj.Emp_Arabic_FamilyName = dr("Emp_Arabic_FamilyName")
        Obj.Emp_mother_name = dr("Emp_Mother_name")
        Obj.Emp_English_Fn = dr("Emp_English_Fn")
        Obj.Emp_English_SN = dr("Emp_English_SN")
        Obj.Emp_English_TN = dr("Emp_English_TN")
        Obj.Emp_English_FamilyName = dr("Emp_English_FamilyName")
        Obj.Emp_Gender = dr("Emp_Gender")
        Obj.Emp_Dateofbirth = dr("Emp_Dateofbirth")
        Obj.Emp_Picture = dr("Emp_Picture")
        Obj.Nat_code = dr("Nat_code")
        Obj.Religion_Code = dr("Religion_Code")
        Obj.Mars_Code = dr("Mars_Code")
        Obj.Liv_Place_Code = dr("Liv_Place_Code")
        Obj.Gen_Dept_Code = dr("Gen_Dept_Code")
        Obj.Dept_Code = dr("Dept_Code")
        Obj.Div_Code = dr("Div_Code")
        Obj.Sec_Code = dr("Sec_Code")
        Obj.Unit_Code = dr("Unit_Code")
        Obj.SubUnit_Code = dr("SubUnit_Code")
        Obj.Emp_Job = dr("Job_Code")
        Obj.WorkP_Code = dr("WorkP_Code")
        Obj.Contract_Code = dr("Contract_Code")
        Obj.Basic_Salary = dr("Basic_Salary")
        Obj.Branch_Bank_Code = dr("Branch_Bank_Code")
        Obj.Account_No = dr("Account_No")
        Obj.Blood_Group_Code = dr("Blood_Group_Code")
        Obj.Personal_Social_Con = dr("Personal_Social_Con")
        Obj.Medical_Ensurance = dr("Medical_Ensurance")
        Obj.Hire_Date = dr("Hire_Date")
        Obj.Hire_Action_Date = dr("Hire_Action_Date")
        Obj.Emp_status_code = dr("Emp_status_code")
        Obj.Salary_status_code = dr("Salary_status_code")
        Obj.Id_Syswork = dr("Id_Syswork")
        Obj.INAS_Number = dr("INAS_Number")
        Obj.Passport_Num = dr("Passport_Num")
        Obj.Passport_Issue_Date = dr("Passport_Issue_Date")
        Obj.Passport_Expiry_Date = dr("Passport_Expiry_Date")
        Obj.Passport_Isuue_City = dr("Passport_Isuue_City")
        Obj.Family_Booklet_Number = dr("Family_Booklet_Number")
        Obj.Identity_Card_Number = dr("Identity_Card_Number")
        Obj.Identity_Card_Issue_Date = dr("Identity_Card_Issue_Date")
        Obj.Identity_Card_Issue_City = dr("Identity_Card_Issue_City")
        Obj.Birth_Place_Code = dr("Birth_Place_Code")
        Obj.Mil_Status_code = dr("Mil_Status_code")
        Obj.National_Number = dr("National_Number")
        Obj.Employee_Faction_code = dr("Employee_Faction_code")
        Obj.Family_Member_Status_Code = dr("Family_Member_Status_Code")
        Obj.Num_Of_Employment = dr("Num_Of_Employment")
        Obj.Emp_Shoe_Size = dr("Emp_Shoe_Size")
        Obj.Emp_Coat_Size = dr("Emp_Coat_Size")
        Obj.Emp_Overall_Size = dr("Emp_Overall_Size")
        Obj.Emp_Drive_Licence = dr("Emp_Drive_Licence")
        Obj.Emp_canteen_Licence = dr("Emp_canteen_Licence")
        Obj.Emp_Industrial_Zone_Licence = dr("Emp_Industrial_Zone_Licence")
        Obj.Email_Address = dr("Email_Address")
        Obj.Emp_Home_Phone = dr("Emp_Home_Phone")
        Obj.Emp_Mobile_Phone = dr("Emp_Mobile_Phone")

        Return Obj


    End Function
    Sub Fill_Employee(ByRef Lvw As ListView)
        Dim Arr As New List(Of Employee_Master_Class)
        Arr = Employee_Master_Class.Employees
        If Arr Is Nothing Then
            Exit Sub
        End If
        Lvw.Items.Clear()
        For i As Integer = 0 To Arr.Count - 1
            Dim Item As New ListViewItem
            Item.Text = Arr(i).Emp_Num
            Item.Tag = (Arr(i).Emp_Num)
            Item.SubItems.Add(Arr(i).Emp_Arabic_FirstName + " " + Arr(i).Emp_Arabic_SecondName + " " + Arr(i).Emp_Arabic_ThirdName + " " + Arr(i).Emp_Arabic_FamilyName)
            Lvw.Items.Add(Item)
        Next
    End Sub
#End Region

End Class
