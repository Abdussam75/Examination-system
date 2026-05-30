Imports System.IO


Public Class Frm_Employee_Master
    Dim Obj_Employee_Master As New Employee_Master_Class


#Region "Text Controles  "



    Private Sub Txt_Emp_Num_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Num.GotFocus
        Txt_Emp_Num.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Emp_Num_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_Num.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_Name_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        e.Handled = StringName(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_Num_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Num.LostFocus
        Txt_Emp_Num.BackColor = Color.White
    End Sub

    Private Sub Txt_Basic_Salary_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Basic_Salary.KeyPress
        e.Handled = Number2(e.KeyChar)
    End Sub

    Private Sub Txt_Contract_Code_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Contract_Code.GotFocus
        Txt_Contract_Code.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Contract_Code_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Contract_Code.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_Arabic_FamilyName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Arabic_FamilyName.GotFocus
        Txt_Emp_Arabic_FamilyName.BackColor = Color.LightYellow
        Arabic_keyboard()

    End Sub

    Private Sub Txt_Emp_Arabic_FamilyName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_Arabic_FamilyName.KeyPress
        e.Handled = Arabic_String(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_Arabic_FirstName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_Arabic_FirstName.KeyPress
        e.Handled = Arabic_String(e.KeyChar)
    End Sub

    Private Sub txt_Emp_Arabic_SecondName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_Emp_Arabic_SecondName.KeyPress
        e.Handled = Arabic_String(e.KeyChar)
    End Sub

    Private Sub txt_Emp_Arabic_ThirdName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_Emp_Arabic_ThirdName.KeyPress
        e.Handled = Arabic_String(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_English_FamilyName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_English_FamilyName.KeyPress
        e.Handled = English_String(e.KeyChar)
    End Sub

    Private Sub txt_Emp_English_Fn_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_Emp_English_Fn.KeyPress
        e.Handled = English_String(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_English_SN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_English_SN.KeyPress
        e.Handled = English_String(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_English_TN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_English_TN.KeyPress
        e.Handled = English_String(e.KeyChar)
    End Sub

    Private Sub Txt_Emp_Mother_name_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Emp_Mother_name.KeyPress
        e.Handled = Arabic_String(e.KeyChar)
    End Sub

    Private Sub Txt_Identity_Card_Number_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Identity_Card_Number.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_INAS_Number_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_INAS_Number.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_National_Number_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_National_Number.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_Passport_num_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Passport_num.KeyPress
        e.Handled = Number(e.KeyChar)
    End Sub

    Private Sub Txt_Account_No_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Account_No.GotFocus
        Txt_Account_No.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Account_No_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Account_No.LostFocus
        Txt_Account_No.BackColor = Color.White
    End Sub

    Private Sub Txt_Basic_Salary_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Basic_Salary.LostFocus
        Txt_Basic_Salary.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Basic_Salary_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Basic_Salary.GotFocus
        Txt_Basic_Salary.BackColor = Color.White
    End Sub

    Private Sub Txt_Contract_Code_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Contract_Code.LostFocus
        Txt_Contract_Code.BackColor = Color.White
    End Sub

    Private Sub Txt_Email_Address_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Email_Address.GotFocus
        Txt_Email_Address.BackColor = Color.LightYellow
        English_keyboard()

    End Sub

    Private Sub Txt_Email_Address_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Email_Address.LostFocus
        Txt_Email_Address.BackColor = Color.White
    End Sub

    Private Sub Txt_Emp_Arabic_FamilyName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Arabic_FamilyName.LostFocus
        Txt_Emp_Arabic_FamilyName.BackColor = Color.White
    End Sub

    Private Sub Txt_Emp_Arabic_FirstName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Arabic_FirstName.GotFocus
        Txt_Emp_Arabic_FirstName.BackColor = Color.LightYellow
        Arabic_keyboard()

    End Sub

    Private Sub Txt_Emp_Arabic_FirstName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Arabic_FirstName.LostFocus
        Txt_Emp_Arabic_FirstName.BackColor = Color.White
    End Sub

    Private Sub txt_Emp_Arabic_SecondName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_Arabic_SecondName.GotFocus
        txt_Emp_Arabic_SecondName.BackColor = Color.LightYellow
        Arabic_keyboard()
    End Sub

    Private Sub txt_Emp_Arabic_SecondName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_Arabic_SecondName.LostFocus
        txt_Emp_Arabic_SecondName.BackColor = Color.White
    End Sub
    Private Sub txt_Emp_Arabic_ThirdName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_Arabic_ThirdName.GotFocus
        txt_Emp_Arabic_ThirdName.BackColor = Color.LightYellow
        Arabic_keyboard()
    End Sub

    Private Sub txt_Emp_Arabic_ThirdName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_Arabic_ThirdName.LostFocus
        txt_Emp_Arabic_ThirdName.BackColor = Color.White
    End Sub
    Private Sub Txt_Emp_English_FamilyName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_FamilyName.GotFocus
        Txt_Emp_English_FamilyName.BackColor = Color.LightYellow
        English_keyboard()

    End Sub

    Private Sub Txt_Emp_English_FamilyName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_FamilyName.LostFocus
        Txt_Emp_English_FamilyName.BackColor = Color.White
    End Sub
    Private Sub txt_Emp_English_Fn_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_English_Fn.GotFocus
        txt_Emp_English_Fn.BackColor = Color.LightYellow
        English_keyboard()

    End Sub

    Private Sub txt_Emp_English_Fn_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Emp_English_Fn.LostFocus
        txt_Emp_English_Fn.BackColor = Color.White
    End Sub

    Private Sub Txt_Emp_English_SN_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_SN.GotFocus
        Txt_Emp_English_SN.BackColor = Color.LightYellow
        English_keyboard()

    End Sub
    Private Sub Txt_Emp_English_SN_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_SN.LostFocus
        Txt_Emp_English_SN.BackColor = Color.White
    End Sub

    Private Sub Txt_Emp_English_TN_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_TN.LostFocus
        Txt_Emp_English_TN.BackColor = Color.White

    End Sub

    Private Sub Txt_Emp_English_TN_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_English_TN.GotFocus
        Txt_Emp_English_TN.BackColor = Color.LightYellow
        English_keyboard()


    End Sub

    Private Sub Txt_Emp_home_phone_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_home_phone.GotFocus
        Txt_Emp_home_phone.BackColor = Color.LightYellow

    End Sub

    Private Sub Txt_Emp_home_phone_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_home_phone.LostFocus
        Txt_Emp_home_phone.BackColor = Color.White

    End Sub
    Private Sub Txt_Emp_Mother_name_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Mother_name.GotFocus
        Txt_Emp_Mother_name.BackColor = Color.LightYellow
        Arabic_keyboard()


    End Sub

    Private Sub Txt_Emp_Mother_name_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Mother_name.LostFocus
        Txt_Emp_Mother_name.BackColor = Color.White

    End Sub

    Private Sub Txt_Emp_Mobile_Phone_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Mobile_Phone.GotFocus
        Txt_Emp_Mobile_Phone.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Emp_Mobile_Phone_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Emp_Mobile_Phone.LostFocus
        Txt_Emp_Mobile_Phone.BackColor = Color.White
    End Sub

    Private Sub Txt_Family_Booklet_Number_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Family_Booklet_Number.GotFocus
        Txt_Family_Booklet_Number.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Family_Booklet_Number_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Family_Booklet_Number.LostFocus
        Txt_Family_Booklet_Number.BackColor = Color.White
    End Sub

    Private Sub Txt_Identity_Card_Number_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Identity_Card_Number.LostFocus
        Txt_Identity_Card_Number.BackColor = Color.White
    End Sub
    Private Sub Txt_Identity_Card_Number_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Identity_Card_Number.GotFocus
        Txt_Identity_Card_Number.BackColor = Color.LightYellow
    End Sub
    Private Sub Txt_INAS_Number_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_INAS_Number.GotFocus
        Txt_INAS_Number.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_INAS_Number_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_INAS_Number.LostFocus
        Txt_INAS_Number.BackColor = Color.White
    End Sub
    Private Sub Txt_National_Number_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_National_Number.GotFocus
        Txt_National_Number.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_National_Number_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_National_Number.LostFocus
        Txt_National_Number.BackColor = Color.White
    End Sub

    Private Sub Txt_Num_Of_Employment_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Num_Of_Employment.GotFocus
        Txt_Num_Of_Employment.BackColor = Color.LightYellow
    End Sub

    Private Sub Txt_Num_Of_Employment_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Num_Of_Employment.LostFocus
        Txt_Num_Of_Employment.BackColor = Color.White
    End Sub
    Private Sub Txt_Passport_num_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Passport_num.GotFocus
        Txt_Passport_num.BackColor = Color.White
    End Sub

    Private Sub Txt_Passport_num_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Txt_Passport_num.LostFocus
        Txt_Passport_num.BackColor = Color.White
    End Sub

#End Region

#Region "Text Valdiation  "

    Sub Text_Valedation(ByRef flag As Boolean)

        Try



            If Val(Txt_Emp_Num.Text) = 0 Then
                MessageBox.Show("يجــــــــب إدخـــــــال رقم الموظف.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_Num.Focus()
                flag = True
                Exit Sub
            End If


            If Trim(Txt_Emp_Arabic_FirstName.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال الإسم الأول للموظف.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_Arabic_FirstName.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(txt_Emp_Arabic_SecondName.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال اسم الاب للموظف.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txt_Emp_Arabic_SecondName.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(txt_Emp_Arabic_ThirdName.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال اسم الجــد للموظف.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txt_Emp_Arabic_ThirdName.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(Txt_Emp_Arabic_FamilyName.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال إسم العائلة.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_Arabic_FamilyName.Focus()
                flag = True
                Exit Sub
            End If


            If Trim(txt_Emp_English_Fn.Text) = String.Empty Then
                MessageBox.Show("  يجــــــــب إدخـــــــال الاسم الأول للموظف بالانجليزي.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txt_Emp_English_Fn.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(Txt_Emp_English_SN.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال اسم الاب  للموظف بالانجليزي", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_English_SN.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(Txt_Emp_English_TN.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال اسم الجد للموظف بالانجليزي.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_English_TN.Focus()
                flag = True
                Exit Sub
            End If
            If Trim(Txt_Emp_English_FamilyName.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال إسم العائلة بالانجليزي", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_English_FamilyName.Focus()
                flag = True
                Exit Sub
            End If

            If Trim(Txt_Emp_Mother_name.Text) = String.Empty Then
                MessageBox.Show("يجــــــــب إدخـــــــال إسم الام ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Emp_Mother_name.Focus()
                flag = True
                Exit Sub
            End If


            If Trim(Txt_Identity_Card_Number.Text) = String.Empty Then
                MessageBox.Show("يجــــب إدخـــال رقم البطاقة الشخصية.", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Identity_Card_Number.Focus()
                flag = True
                Exit Sub
            End If

            If Trim(Txt_Contract_Code.Text) = String.Empty Then
                MessageBox.Show("يجــــــب إدخـــــال رقم العقد .", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Contract_Code.Focus()
                flag = True
                Exit Sub
            End If

            If Trim(Txt_Num_Of_Employment.Text) = String.Empty Then
                MessageBox.Show("يجــــب إدخـــال رقم قرار التعيين", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Num_Of_Employment.Focus()
                flag = True
                Exit Sub
            End If

            If Trim(Txt_Basic_Salary.Text) = String.Empty Then
                MessageBox.Show("يجــــب إدخـــال المرتب الاساسي  ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Txt_Basic_Salary.Focus()
                flag = True
                Exit Sub
            End If

        Catch ex As Exception
            MessageBox.Show("ادخال البيانات غير صحيح ", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

#End Region

#Region "Move to Tab pages"

    Private Sub Btn_Next_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Next_1.Click
        Employee_TabControl.SelectedIndex = 1
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back_1.Click
        Employee_TabControl.SelectedIndex = 0
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Next_2.Click
        Employee_TabControl.SelectedIndex = 2
    End Sub

    Private Sub Button16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back_5.Click
        Employee_TabControl.SelectedIndex = 4
    End Sub

    Private Sub Button17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_First.Click
        Employee_TabControl.SelectedIndex = 0
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back_2.Click
        Employee_TabControl.SelectedIndex = 1
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Next_3.Click
        Employee_TabControl.SelectedIndex = 3
    End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back_3.Click
        Employee_TabControl.SelectedIndex = 2
    End Sub

    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Next_4.Click
        Employee_TabControl.SelectedIndex = 4
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back_4.Click
        Employee_TabControl.SelectedIndex = 3
    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Next_5.Click
        Employee_TabControl.SelectedIndex = 5
    End Sub

#End Region

#Region "Combobox Fill"


   
    Private Sub Cmb_Gen_Dept_Code_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Gen_Dept_Code.SelectionChangeCommitted
        FillList(Cmb_Dept_Code, ".Dept_Arabic_Name", ".Dept_Code", " where Gen_Dept_Code= " & Cmb_Gen_Dept_Code.SelectedValue)
    End Sub

    Private Sub Cmb_Dept_Code_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Dept_Code.SelectionChangeCommitted
        FillList(Cmb_Div_Code, ".Div_Arabic_Name", ".div_Code", " where Dept_Code= " & Cmb_Dept_Code.SelectedValue)
    End Sub

    Private Sub Cmb_Div_Code_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Div_Code.SelectionChangeCommitted
        FillList(Cmb_Sec_Code, ".Sec_Arabic_Name", ".sec_Code", " where Div_Code= " & Cmb_Div_Code.SelectedValue)
    End Sub

    Private Sub Cmb_Sec_Code_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Sec_Code.SelectionChangeCommitted
        FillList(Cmb_Unit_Code, ".Unit_Arabic_Name", ".Unit_Code", " where Sec_Code= " & Cmb_Sec_Code.SelectedValue)
    End Sub

    Private Sub Cmb_Unit_Code_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Unit_Code.SelectionChangeCommitted
        FillList(Cmb_SubUnit_Code, ".Subunit_Arabic_Name", ".SubUnit_Code", " where unit_Code= " & Cmb_Unit_Code.SelectedValue)
    End Sub
#End Region




    Private Sub Frm_Employee_Master_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Obj_Employee_Master.Fill_Employee(Lvw_Employee)

        FillList(Cmb_Emp_Job, ".Job_Ar_Description", ".Job_Code")
        FillList(Cmb_Family_Status, ".Member_Status_Arabic_Desc", ".Family_Member_Status_Code")
        FillList(Cmb_Religion_Code, ".Religion_Arabic_Desc", ".Religion_Code")
        FillList(Cmb_Gen_Dept_Code, ".Gen_Dept_Arabic_Name", ".Gen_Dept_Code")
        FillList(Cmb_Dept_Code, ".Dept_Arabic_Name", ".Dept_Code")
        FillList(Cmb_Div_Code, ".Div_Arabic_Name", ".Div_Code")
        FillList(Cmb_Sec_Code, ".Sec_Arabic_Name", ".Sec_Code")
        FillList(Cmb_Unit_Code, ".Unit_Arabic_Name", ".Unit_Code")
        FillList(Cmb_SubUnit_Code, ".Subunit_Arabic_Name", ".SubUnit_Code")
        FillList(Cmb_Emp_Gender, ".Gender_Arabic_Desc", ".Emp_Gende")
        FillList(Cmb_Religion_Code, ".Religion_Arabic_Desc", ".Religion_Code")
        FillList(Cmb_Mars_Code, ".Mars_Arabic_Name", ".Mars_Code")
        FillList(Cmb_Liv_Place_Code, ".Liv_City_Ara_Description", ".Liv_City_Code")
        FillList(Cmb_Nationality, ".Arabic_Nat_Male", ".Nat_Code")
        FillList(Cmb_Blood_Group_Code, ".Blood_Group", ".Blood_Group_Code")
        FillList(Cmb_WorkP_Code, ".WorkP_Arabic_Name", ".WorkP_Code")
        FillList(Cmb_Branch, ".Bank_Branch_Ara_Name", ".Bank_Branch_Code")
        FillList(Cmb_Passport_Isuue_City, ".Liv_City_Ara_Description", ".Liv_City_Code")
        FillList(Cmb_Identity_Card_Issue_City, ".Liv_City_Ara_Description", ".Liv_City_Code")
        FillList(Cmb_Birth_Place_Code, ".Liv_City_Ara_Description", ".Liv_City_Code")
        FillList(Cmb_Id_Syswork, ".Sys_Work_Desc", ".ID")
        FillList(Cmb_Mil_Status_code, ".Mil_Status_Ar_Desc", ".Mil_Status_code")
        FillList(Cmb_Employee_Faction, ".Employee_Faction_Ara_Desc", ".Employee_Faction_Code")
        FillList(Cmb_Emp_Status_Code, ".Status_Ar_Desc", ".Status_code")
        FillList(Cmb_Salary_Status_Code, ".salary_Ar_status_Desc", ".Salary_status_code")
        FillList(Cmb_Area_Allwance, ".Allo_Amount", ".Allo_Code")
        FillList(Cmb_Shoe_Size, ".Euro_Size", ".ID_Shoe")
        FillList(Cmb_Cloth_Size, ".Size_AR_Desc", ".ID_Size")
        FillList(Cmb_Overall_Size, ".Size_AR_Desc", ".ID_Size")



    End Sub
    


    Private Sub Lvw_Employee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lvw_Employee.Click


        '"Retrive Date into Text boxes from DB "
        Dim obj_Emp As New Employee_Master_Class

        '****************************************
        FillList(Cmb_Gen_Dept_Code, ".Gen_Dept_Arabic_Name", ".Gen_Dept_Code")
        FillList(Cmb_Dept_Code, ".Dept_Arabic_Name", ".Dept_Code")
        FillList(Cmb_Div_Code, ".Div_Arabic_Name", ".Div_Code")
        FillList(Cmb_Sec_Code, ".Sec_Arabic_Name", ".Sec_Code")
        FillList(Cmb_Unit_Code, ".Unit_Arabic_Name", ".Unit_Code")
        FillList(Cmb_SubUnit_Code, ".Subunit_Arabic_Name", ".SubUnit_Code")
        '**************************************************************************

        If Lvw_Employee.Items.Count = 0 Then Exit Sub
        If Lvw_Employee.FocusedItem Is Nothing Then Exit Sub

        Btn_Delete.Enabled = True
        Btn_Edit.Enabled = True
        Txt_Emp_Num.Enabled = False


        Dim filter As String = " where Emp_Num = " & Lvw_Employee.FocusedItem.Tag
        obj_Emp = Employee_Master_Class.Find(filter)

        Txt_Emp_Num.Text = obj_Emp.Emp_Num
        Txt_Emp_Arabic_FirstName.Text = obj_Emp.Emp_Num
        Txt_Emp_Arabic_FirstName.Text = obj_Emp.Emp_Arabic_FirstName
        txt_Emp_Arabic_SecondName.Text = obj_Emp.Emp_Arabic_SecondName
        txt_Emp_Arabic_ThirdName.Text = obj_Emp.Emp_Arabic_ThirdName
        Txt_Emp_Arabic_FamilyName.Text = obj_Emp.Emp_Arabic_FamilyName
        txt_Emp_English_Fn.Text = obj_Emp.Emp_English_Fn
        Txt_Emp_English_SN.Text = obj_Emp.Emp_English_SN
        Txt_Emp_English_TN.Text = obj_Emp.Emp_English_TN
        Txt_Emp_English_FamilyName.Text = obj_Emp.Emp_English_FamilyName
        Txt_Emp_Mother_name.Text = obj_Emp.Emp_mother_name
        Dtp_Emp_Dateofbirth.Text = obj_Emp.Emp_Dateofbirth

        ' Tip 1
        'If System.IO.File.Exists(obj_Emp.Emp_Picture) Then
        '    Emp_Picture.ImageLocation = obj_Emp.Emp_Picture
        'Else

        '    Emp_Picture.Image = Emp_Picture.InitialImage
        'End If

        ' Tip2

        If System.IO.File.Exists(obj_Emp.Emp_Picture) Then
            Emp_Picture.ImageLocation = obj_Emp.Emp_Picture

        ElseIf obj_Emp.Emp_Gender = 1 Then
            ' Male 
            Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("Emp_Man_Pic"), Image)

        Else
            'Female
            Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("Emp_Women_pic"), Image)
        End If



        Cmb_Religion_Code.SelectedValue = obj_Emp.Religion_Code
        Cmb_Mars_Code.SelectedValue = obj_Emp.Mars_Code
        Cmb_Birth_Place_Code.SelectedValue = obj_Emp.Liv_Place_Code
        Cmb_Emp_Gender.SelectedValue = obj_Emp.Emp_Gender
        Cmb_Family_Status.SelectedValue = obj_Emp.Family_Member_Status_Code
        Cmb_Blood_Group_Code.SelectedValue = obj_Emp.Blood_Group_Code
        Cmb_Liv_Place_Code.SelectedValue = obj_Emp.Liv_Place_Code
        Txt_Passport_num.Text = obj_Emp.Passport_Num
        Dtp_Passport_Issue_Date.Text = obj_Emp.Passport_Issue_Date
        Dtp_Passport_Expiry_Date.Text = obj_Emp.Passport_Expiry_Date
        Cmb_Passport_Isuue_City.SelectedValue = obj_Emp.Liv_Place_Code
        Txt_INAS_Number.Text = obj_Emp.INAS_Number
        Txt_Family_Booklet_Number.Text = obj_Emp.Family_Booklet_Number
        Txt_Emp_Mobile_Phone.Text = obj_Emp.Emp_Mobile_Phone
        Txt_Identity_Card_Number.Text = obj_Emp.Identity_Card_Number
        Dtp_Identity_Card_Issue_Date.Text = obj_Emp.Identity_Card_Issue_Date
        Cmb_Identity_Card_Issue_City.SelectedValue = obj_Emp.Identity_Card_Issue_City
        Txt_National_Number.Text = obj_Emp.National_Number
        Txt_Emp_home_phone.Text = obj_Emp.Emp_Home_Phone
        Txt_Email_Address.Text = obj_Emp.Email_Address
        Txt_Contract_Code.Text = obj_Emp.Contract_Code
        Dtp_Hire_Date.Text = obj_Emp.Hire_Date
        Dtp_Emp_Hire_Act_Date.Text = obj_Emp.Hire_Action_Date
        Txt_Num_Of_Employment.Text = obj_Emp.Num_Of_Employment
        Cmb_Emp_Job.SelectedValue = obj_Emp.Emp_Job
        Cmb_Employee_Faction.SelectedValue = obj_Emp.Employee_Faction_code
        Cmb_Id_Syswork.SelectedValue = obj_Emp.Id_Syswork
        Cmb_WorkP_Code.SelectedValue = obj_Emp.Liv_Place_Code
        Cmb_Area_Allwance.SelectedValue = obj_Emp.Area_Allowance_Value
        Cmb_Emp_Status_Code.SelectedValue = obj_Emp.Emp_status_code
        Cmb_Salary_Status_Code.SelectedValue = obj_Emp.Salary_status_code
        Cmb_Mil_Status_code.SelectedValue = obj_Emp.Mil_Status_code
        Cmb_Gen_Dept_Code.SelectedValue = obj_Emp.Gen_Dept_Code
        Cmb_Dept_Code.SelectedValue = obj_Emp.Dept_Code
        Cmb_Div_Code.SelectedValue = obj_Emp.Div_Code
        Cmb_Sec_Code.SelectedValue = obj_Emp.Sec_Code
        Cmb_Unit_Code.SelectedValue = obj_Emp.Unit_Code
        Cmb_SubUnit_Code.SelectedValue = obj_Emp.SubUnit_Code
        Txt_Account_No.Text = obj_Emp.Account_No
        Cmb_Shoe_Size.SelectedValue = obj_Emp.Emp_Shoe_Size
        Cmb_Cloth_Size.SelectedValue = obj_Emp.Emp_Coat_Size
        Cmb_Overall_Size.SelectedValue = obj_Emp.Emp_Overall_Size
        Txt_Basic_Salary.Text = obj_Emp.Basic_Salary

    End Sub


    Private Sub Btn_Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Add.Click
        ' اضافة

        '******************************************
        Dim flag_Exit As Boolean = False
        Text_Valedation(flag_Exit)
        If flag_Exit = True Then Exit Sub

        '******************************************

        If Not Employee_Master_Class.Find(" where emp_num = " & Txt_Emp_Num.Text.Trim) Is Nothing Then
            MessageBox.Show("السجل مدخل سابقاً ", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim Ask As DialogResult
        Ask = MessageBox.Show("هـــل تريـــــد تـأكيد عملية الاضافــة؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
        If Ask = MsgBoxResult.No Then Exit Sub



        'البيانات الشخصية
        Obj_Employee_Master.Emp_Num = Txt_Emp_Num.Text.Trim
        Obj_Employee_Master.Emp_Arabic_FirstName = Txt_Emp_Arabic_FirstName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_SecondName = txt_Emp_Arabic_SecondName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_ThirdName = txt_Emp_Arabic_ThirdName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_FamilyName = Txt_Emp_Arabic_FamilyName.Text.Trim
        Obj_Employee_Master.Emp_mother_name = Txt_Emp_Mother_name.Text.Trim
        Obj_Employee_Master.Emp_English_Fn = txt_Emp_English_Fn.Text.Trim
        Obj_Employee_Master.Emp_English_SN = Txt_Emp_English_SN.Text.Trim
        Obj_Employee_Master.Emp_English_TN = Txt_Emp_English_TN.Text.Trim
        Obj_Employee_Master.Emp_English_FamilyName = Txt_Emp_English_FamilyName.Text.Trim
        Obj_Employee_Master.Emp_Gender = Cmb_Emp_Gender.SelectedValue
        Obj_Employee_Master.Emp_Dateofbirth = Format(Dtp_Emp_Dateofbirth.Value, "yyyy/MM/dd")

        If System.IO.File.Exists(Obj_Employee_Master.Emp_Picture) Then
            Obj_Employee_Master.Emp_Picture = Emp_Picture.ImageLocation
        ElseIf Obj_Employee_Master.Emp_Gender = 1 Then
            ' Male 
            Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("Emp_Man_Pic"), Image)
            Obj_Employee_Master.Emp_Picture = ""
        Else
            'Female
            Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("Emp_Women_pic"), Image)
            Obj_Employee_Master.Emp_Picture = ""
        End If

        Obj_Employee_Master.Nat_code = Cmb_Nationality.SelectedValue
        Obj_Employee_Master.Religion_Code = Cmb_Religion_Code.SelectedValue
        Obj_Employee_Master.Mars_Code = Cmb_Mars_Code.SelectedValue
        Obj_Employee_Master.Liv_Place_Code = Cmb_Liv_Place_Code.SelectedValue
        Obj_Employee_Master.Blood_Group_Code = Cmb_Blood_Group_Code.SelectedValue


        'البيانات التعريفية

        Obj_Employee_Master.Identity_Card_Number = Txt_Identity_Card_Number.Text.Trim
        Obj_Employee_Master.Identity_Card_Issue_Date = Format(Dtp_Identity_Card_Issue_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Identity_Card_Issue_City = Cmb_Identity_Card_Issue_City.SelectedValue
        Obj_Employee_Master.Birth_Place_Code = Cmb_Birth_Place_Code.SelectedValue
        Obj_Employee_Master.National_Number = Txt_National_Number.Text.Trim
        Obj_Employee_Master.Passport_Num = Txt_Passport_num.Text.Trim
        Obj_Employee_Master.Passport_Issue_Date = Format(Dtp_Passport_Issue_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Passport_Expiry_Date = Format(Dtp_Passport_Expiry_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Passport_Isuue_City = Cmb_Passport_Isuue_City.SelectedValue
        Obj_Employee_Master.Family_Member_Status_Code = Cmb_Family_Status.SelectedValue
        Obj_Employee_Master.Family_Booklet_Number = Txt_Family_Booklet_Number.Text.Trim

        'البيانات الوظيفيةوالمصرفية

        Obj_Employee_Master.Account_No = Txt_Account_No.Text.Trim
        Obj_Employee_Master.Branch_Bank_Code = Cmb_Branch.SelectedValue
        Obj_Employee_Master.Contract_Code = Txt_Contract_Code.Text.Trim
        Obj_Employee_Master.Emp_Job = Cmb_Emp_Job.SelectedValue
        Obj_Employee_Master.WorkP_Code = Cmb_WorkP_Code.SelectedValue
        Obj_Employee_Master.Id_Syswork = Cmb_Id_Syswork.SelectedValue
        Obj_Employee_Master.Mil_Status_code = Cmb_Mil_Status_code.SelectedValue
        Obj_Employee_Master.Employee_Faction_code = Cmb_Employee_Faction.SelectedValue
        Obj_Employee_Master.Num_Of_Employment = Val(Txt_Num_Of_Employment.Text.Trim)
        Obj_Employee_Master.Hire_Date = Format(Dtp_Emp_Hire_Act_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Hire_Action_Date = Format(Dtp_Hire_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Basic_Salary = Val(Txt_Basic_Salary.Text.Trim)
        Obj_Employee_Master.Emp_status_code = Cmb_Emp_Status_Code.SelectedValue
        Obj_Employee_Master.Salary_status_code = Cmb_Salary_Status_Code.SelectedValue

        'البيانات الادارية
        Obj_Employee_Master.Gen_Dept_Code = Cmb_Gen_Dept_Code.SelectedValue
        Obj_Employee_Master.Dept_Code = Cmb_Dept_Code.SelectedValue
        Obj_Employee_Master.Div_Code = Cmb_Div_Code.SelectedValue
        Obj_Employee_Master.Sec_Code = Cmb_Sec_Code.SelectedValue
        Obj_Employee_Master.Unit_Code = Cmb_Unit_Code.SelectedValue
        Obj_Employee_Master.SubUnit_Code = Cmb_SubUnit_Code.SelectedValue

        'بيانات الاتصال
        Obj_Employee_Master.Email_Address = Txt_Email_Address.Text.Trim
        Obj_Employee_Master.Emp_Home_Phone = Txt_Emp_home_phone.Text.Trim
        Obj_Employee_Master.Emp_Mobile_Phone = Txt_Emp_Mobile_Phone.Text.Trim

        ' اخرى وحالة الموظف

        Obj_Employee_Master.Personal_Social_Con = Chk_Personal_Social_Con.Checked 'التضامن الاجتماعي
        Obj_Employee_Master.Medical_Ensurance = Chk_Medical_Ensurance.Checked
        Obj_Employee_Master.INAS_Number = Txt_INAS_Number.Text.Trim  ' رقم الضمان الاجتماعي
        Obj_Employee_Master.Emp_Shoe_Size = Cmb_Shoe_Size.SelectedValue
        Obj_Employee_Master.Emp_Coat_Size = Cmb_Cloth_Size.SelectedValue
        Obj_Employee_Master.Emp_Overall_Size = Cmb_Overall_Size.SelectedValue



        If Obj_Employee_Master.Add() = False Then

            MessageBox.Show("لم تتم عملية الإضـــافة بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Obj_Employee_Master.Fill_Employee(Lvw_Employee)

        MsgBox("تمــــت عمـــلـيـة الإضــــافة بنــجــــاح")


        Btn_Delete.Enabled = False
        Btn_Edit.Enabled = False

        ClearItems(Me)

    End Sub


    Private Sub Btn_Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Delete.Click
        ' حذف


        Dim Ask As DialogResult
        Ask = MessageBox.Show("هـــل تريـــــد بالتأكيــــــد حــــذف هـــــذا السجل؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)

        If Ask = Windows.Forms.DialogResult.No Then Exit Sub

        Obj_Employee_Master.Emp_Num = Lvw_Employee.FocusedItem.Tag


        If Obj_Employee_Master.Delete() = False Then
            MessageBox.Show("لــم تتم عمــلية الحــــــذف بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        MessageBox.Show(" تمت عملية الحــذف بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Btn_Delete.Enabled = False
        Btn_Edit.Enabled = False
        Txt_Emp_Num.Enabled = True



        Obj_Employee_Master.Fill_Employee(Lvw_Employee)

        ClearItems(Me)


    End Sub

    Private Sub Btn_Clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Clear.Click
        ClearItems(Me)
        Btn_Delete.Enabled = False
        Btn_Edit.Enabled = False
        Txt_Emp_Num.Enabled = True
        Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("engineer-icon"), Image)
    End Sub


    Private Sub Btn_Back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back.Click
        Me.Dispose()
    End Sub

    Private Sub Btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Edit.Click
        ' تعديل

        '******************************************
        Dim flag_Exit As Boolean = False
        Text_Valedation(flag_Exit)
        If flag_Exit = True Then Exit Sub

        '******************************************

        'البيانات الشخصية
        Obj_Employee_Master.Emp_Num = Lvw_Employee.FocusedItem.Tag
        Obj_Employee_Master.Emp_Arabic_FirstName = Txt_Emp_Arabic_FirstName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_SecondName = txt_Emp_Arabic_SecondName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_ThirdName = txt_Emp_Arabic_ThirdName.Text.Trim
        Obj_Employee_Master.Emp_Arabic_FamilyName = Txt_Emp_Arabic_FamilyName.Text.Trim
        Obj_Employee_Master.Emp_mother_name = Txt_Emp_Mother_name.Text.Trim
        Obj_Employee_Master.Emp_English_Fn = txt_Emp_English_Fn.Text.Trim
        Obj_Employee_Master.Emp_English_SN = Txt_Emp_English_SN.Text.Trim
        Obj_Employee_Master.Emp_English_TN = Txt_Emp_English_TN.Text.Trim
        Obj_Employee_Master.Emp_English_FamilyName = Txt_Emp_English_FamilyName.Text.Trim
        Obj_Employee_Master.Emp_Gender = Cmb_Emp_Gender.SelectedValue
        Obj_Employee_Master.Emp_Dateofbirth = Format(Dtp_Emp_Dateofbirth.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Emp_Picture = Emp_Picture.ImageLocation
        Obj_Employee_Master.Nat_code = Cmb_Nationality.SelectedValue
        Obj_Employee_Master.Religion_Code = Cmb_Religion_Code.SelectedValue
        Obj_Employee_Master.Mars_Code = Cmb_Mars_Code.SelectedValue
        Obj_Employee_Master.Liv_Place_Code = Cmb_Liv_Place_Code.SelectedValue
        Obj_Employee_Master.Blood_Group_Code = Cmb_Blood_Group_Code.SelectedValue


        'البيانات التعريفية

        Obj_Employee_Master.Identity_Card_Number = Txt_Identity_Card_Number.Text.Trim
        Obj_Employee_Master.Identity_Card_Issue_Date = Format(Dtp_Identity_Card_Issue_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Identity_Card_Issue_City = Cmb_Identity_Card_Issue_City.SelectedValue
        Obj_Employee_Master.Birth_Place_Code = Cmb_Birth_Place_Code.SelectedValue
        Obj_Employee_Master.National_Number = Txt_National_Number.Text.Trim
        Obj_Employee_Master.Passport_Num = Txt_Passport_num.Text.Trim
        Obj_Employee_Master.Passport_Issue_Date = Format(Dtp_Passport_Issue_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Passport_Expiry_Date = Format(Dtp_Passport_Expiry_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Passport_Isuue_City = Cmb_Passport_Isuue_City.SelectedValue
        Obj_Employee_Master.Family_Member_Status_Code = Cmb_Family_Status.SelectedValue
        Obj_Employee_Master.Family_Booklet_Number = Txt_Family_Booklet_Number.Text.Trim

        'البيانات الوظيفيةوالمصرفية

        Obj_Employee_Master.Account_No = Txt_Account_No.Text.Trim
        Obj_Employee_Master.Branch_Bank_Code = Cmb_Branch.SelectedValue
        Obj_Employee_Master.Contract_Code = Txt_Contract_Code.Text.Trim
        Obj_Employee_Master.Emp_Job = Cmb_Emp_Job.SelectedValue
        Obj_Employee_Master.WorkP_Code = Cmb_WorkP_Code.SelectedValue
        Obj_Employee_Master.Id_Syswork = Cmb_Id_Syswork.SelectedValue
        Obj_Employee_Master.Mil_Status_code = Cmb_Mil_Status_code.SelectedValue
        Obj_Employee_Master.Employee_Faction_code = Cmb_Employee_Faction.SelectedValue
        Obj_Employee_Master.Num_Of_Employment = Val(Txt_Num_Of_Employment.Text.Trim)
        Obj_Employee_Master.Hire_Date = Format(Dtp_Emp_Hire_Act_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Hire_Action_Date = Format(Dtp_Hire_Date.Value, "yyyy/MM/dd")
        Obj_Employee_Master.Basic_Salary = Val(Txt_Basic_Salary.Text.Trim)
        Obj_Employee_Master.Emp_status_code = Cmb_Emp_Status_Code.SelectedValue
        Obj_Employee_Master.Salary_status_code = Cmb_Salary_Status_Code.SelectedValue

        'البيانات الادارية
        Obj_Employee_Master.Gen_Dept_Code = Cmb_Gen_Dept_Code.SelectedValue
        Obj_Employee_Master.Dept_Code = Cmb_Dept_Code.SelectedValue
        Obj_Employee_Master.Div_Code = Cmb_Div_Code.SelectedValue
        Obj_Employee_Master.Sec_Code = Cmb_Sec_Code.SelectedValue
        Obj_Employee_Master.Unit_Code = Cmb_Unit_Code.SelectedValue
        Obj_Employee_Master.SubUnit_Code = Cmb_SubUnit_Code.SelectedValue

        'بيانات الاتصال
        Obj_Employee_Master.Email_Address = Txt_Email_Address.Text.Trim
        Obj_Employee_Master.Emp_Home_Phone = Txt_Emp_home_phone.Text.Trim
        Obj_Employee_Master.Emp_Mobile_Phone = Txt_Emp_Mobile_Phone.Text.Trim

        ' اخرى وحالة الموظف

        Obj_Employee_Master.Personal_Social_Con = Chk_Personal_Social_Con.Checked 'التضامن الاجتماعي
        Obj_Employee_Master.Medical_Ensurance = Chk_Medical_Ensurance.Checked
        Obj_Employee_Master.INAS_Number = Txt_INAS_Number.Text.Trim  ' رقم الضمان الاجتماعي
        Obj_Employee_Master.Emp_Shoe_Size = Cmb_Shoe_Size.SelectedValue
        Obj_Employee_Master.Emp_Coat_Size = Cmb_Cloth_Size.SelectedValue
        Obj_Employee_Master.Emp_Overall_Size = Cmb_Overall_Size.SelectedValue

        Dim Ask As DialogResult
        Ask = MessageBox.Show("هـــل تريـــــد بالتـأكيد تعديل هذا السجل ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
        If Ask = MsgBoxResult.No Then Exit Sub

        If Obj_Employee_Master.Update() = False Then

            MessageBox.Show("لم تتم عملية التعديل بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Obj_Employee_Master.Fill_Employee(Lvw_Employee)
        ClearItems(Me)

        MessageBox.Show(" تمت عمليةالتعديل بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Btn_Delete.Enabled = False
        Btn_Edit.Enabled = False
        Txt_Emp_Num.Enabled = True
    End Sub

    Private Sub Btn_Open_file_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Open_file.Click
        OFD_Emp_Pic.InitialDirectory = "C:\Users\Administrator\Desktop\VB Starter\Version_Test\SOC\All\Test_Project\Emp_Pictures"
        OFD_Emp_Pic.Filter = "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.PNG;*.JPG;*.GIF|All files (*.*)|*.*"
        If OFD_Emp_Pic.ShowDialog = DialogResult.OK Then

            Emp_Picture.ImageLocation = OFD_Emp_Pic.FileName


        End If

        ' How to Read picture from Resource file in your project
        'Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("mal_u"), Image)
    End Sub

    Private Sub Btn_Delete_pic_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Delete_pic.Click
        ' Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("engineer-icon.png"), Image)
        'Emp_Picture.ImageLocation = Path.GetFullPath(My.Resources.ResourceManager.BaseName)

        ' Dim myResourceManager As Resources.ResourceManager
        ' myResourceManager = Resources.ResourceManager.CreateFileBasedResourceManager("myResources", "C:\Temp\AppName", System.Type.GetType("Image"))

        ' Dim resourcePath As String
        ' resourcePath = My.Resources.ResourceManager.BaseName

        ' path of Resources
        '  Emp_Picture.Image = CType(My.Resources.ResourceManager.GetObject("engineer-icon"), Image)
        ' Emp_Picture.ImageLocation = Path.GetFullPath(My.Resources.ResourceManager.BaseName) + "\engineer-icon.png"

        Emp_Picture.ImageLocation = ""
    End Sub




    Private Sub Btn_Find_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Find.Click

        If Trim(Txt_Emp_Num.Text) = String.Empty Then
            MessageBox.Show("يجـــــب إدخــــال رقم الموظف للبحـــث", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Txt_Emp_Num.Focus()
            Exit Sub
        End If

        If Employee_Master_Class.Find(" where Emp_Num = " & Txt_Emp_Num.Text.Trim) Is Nothing Then
            MessageBox.Show("هـــــــذا الموظــــــــف غير موجود في السجلات", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Lvw_Employee.Focus()

        Lvw_Employee.Items.Item(GetItemIndex(Txt_Emp_Num.Text.Trim, Lvw_Employee, 1)).Selected = True
        Lvw_Employee.Items.Item(GetItemIndex(Txt_Emp_Num.Text.Trim.Trim, Lvw_Employee, 1)).Focused = True


        Btn_Delete.Enabled = True
        Btn_Edit.Enabled = True
    End Sub

    Private Sub Employee_TabControl_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Employee_TabControl.SelectedIndexChanged

    End Sub

    Private Sub Cmb_Gen_Dept_Code_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Gen_Dept_Code.SelectedIndexChanged

    End Sub

    Private Sub Btn_Gen_Dept_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Gen_Dept.Click

    End Sub

    Private Sub Cmb_Mil_Status_code_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Mil_Status_code.SelectedIndexChanged

    End Sub
End Class