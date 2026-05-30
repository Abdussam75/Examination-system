Imports CrystalDecisions.CrystalReports.Engine

Public Class Frm_Enrollement_Renew1
    Dim Obj As New Enrollement_Renew_Class
    Dim Obj11 As New Sudent_Subject_Class
    Dim Std_status_old As String

    Dim Frm As New Form

    Private Sub Frm_Enrollement_Renew1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        FillList(Cmb_Enrol_No11, ".Enrol_no", ".Enrol_no", "where Std_Status=0")
        FillList2(Cmb_Std_Arabic_Name1, ".Std_Arabic_Name", ".Enrol_no", "where Std_Status=0")


        FillList(Cmb_Unit_Code, ".Unit_Arabic_Name", ".Unit_Code")



        Obj.Fill_Enrollement_Renew(Lvw, Cmb_Enrol_No11.Text)
        Cmb_Semst_No1.SelectedIndex = 0
        Cmb_Std_status.SelectedIndex = 0


    End Sub



    Private Sub Btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Edit.Click
        'تعديل



        Dim Ask As MsgBoxResult
        Ask = MessageBox.Show("هــل تريــد بالتأكيــــــد تـعديل هـــذا السجل؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
        If Ask = MsgBoxResult.No Then Exit Sub

        With Obj

            .Enrol_no = Cmb_Enrol_No11.Text
            .Semst_No = Cmb_Semst_No1.SelectedIndex
            .Season_Std = Txt_Season_Std.Text.Trim
            .Std_status = Cmb_Std_status.SelectedItem
            .Remark = Txt_Remark.Text.Trim
            .Unit_Code = Cmb_Unit_Code.SelectedValue
            .Semster_acull = Cmb_Semst_No_acull.SelectedIndex
            .Std_Years = Txt_Std_Years.Text.Trim

            If .Update() = False Then
                MessageBox.Show("لــم تتم عمــلية التعـــديــل بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If .Std_status = "ايقاف قيد" Then
                If Sudent_Subject_Class.Find1(CStr(" where Enrol_no = " & Cmb_Enrol_No11.SelectedValue & " and  Subj_No = (select subj_No from TB_Subject where Subj_Name like  'ايقاف قيد' and semstr_no = '" & Cmb_Semst_No1.SelectedIndex & "') and  Semst_No = " & Cmb_Semst_No1.SelectedIndex)) Is Nothing Then

                    Dim SQL As String = "INSERT INTO TB_Student_Subject(Enrol_no,Semst_No,Subj_No,Grad_absnt,Mid_Exam_Tot,Mid_Exam_Prac,Final_Tot,Final_Prac,Exercises,Adtv_Grad,Season_Std,Std_status,Warning,Remark,Grad_Letter) VALUES ( '" & Cmb_Enrol_No11.SelectedValue & "', '" & Cmb_Semst_No1.SelectedIndex & "', (select subj_No from TB_Subject where Subj_Name like  'ايقاف قيد' and semstr_no = '" & Cmb_Semst_No1.SelectedIndex & "' ),0,0,0,0,0,0,0,0,0,0,0,0 )"
                    Dim cmd As New SqlClient.SqlCommand(SQL, Cn)


                    cmd.ExecuteNonQuery()
                End If
            ElseIf .Std_status = "مستمر" And Std_status_old = "ايقاف قيد" Then
                Dim SQL As String = "DELETE FROM [HIEA666].[dbo].[TB_Student_Subject]    WHERE Enrol_no='" & Cmb_Enrol_No11.SelectedValue & "'  and Semst_No= '" & Cmb_Semst_No1.SelectedIndex & "'"


                Dim cmd As New SqlClient.SqlCommand(SQL, Cn)


                cmd.ExecuteNonQuery()


            End If



            MessageBox.Show(" تمت عمــلية التعـــديــل بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Information)
            .Fill_Enrollement_Renew(Lvw, Cmb_Enrol_No11.Text)
        End With
        Dim RptDocument As New ReportDocument


        Dim user As String = "training"
        Dim pwd As String = "training"



        RptDocument.Load("D:\Examenation_Sys2016\Examenation_Sys2016\Renew_Enroll.rpt ")

        RptDocument.Refresh()

        RptDocument.SetDatabaseLogon(user, pwd)

        RptDocument.SetParameterValue("Enrol_No", Cmb_Enrol_No11.SelectedValue)
        RptDocument.SetParameterValue("Semst_No", Cmb_Semst_No1.SelectedIndex)


        'Cn.ConnectionString = "Data Source=abdusslam-PC;Initial Catalog=HIEA666;User ID=training;password=training;Integrated Security=false"




        CrystalReportViewer1.ReportSource = RptDocument
    End Sub




    Sub SelectedItem()


        '"Retrive Date into Text boxes from DB "
        Dim obj_Std As New Enrollement_Renew_Class
        Dim obj_Std1 As New Enrollement_Renew_Class

        '****************************************



        Cmb_Enrol_No11.Text = obj_Std.Enrol_no
        '   FillList(Cmb_Std_Arabic_Name, ".Std_Arabic_Name", ".Enrol_no", " where Enrol_no= " & Cmb_Enrol_No11.Text)

        Dim filter1 As String = " where Enrol_No = " & Cmb_Enrol_No11.Text.Trim

        obj_Std1 = Enrollement_Renew_Class.Find4(filter1)




        Dim filter As String = " where Enrol_No = " & Cmb_Enrol_No11.Text

        If Enrollement_Renew_Class.Find(filter) Is Nothing Then
            '   MessageBox.Show("لا يوجد قيد جديد ", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '   Cmb_Semst_No1.SelectedIndex = 0
            Cmb_Semst_No1.SelectedIndex = obj_Std1.Semst_No + 1
            Cmb_Std_status.SelectedItem = 0

            Txt_Season_Std.Text = 0
            Txt_Remark.Text = 0
            Cmb_Unit_Code.SelectedValue = 0

            Std_status_old = 0

            Txt_Std_Years.Text = 0
            Exit Sub


        End If
        obj_Std = Enrollement_Renew_Class.Find(filter)
        Cmb_Semst_No1.SelectedIndex = obj_Std.Semst_No
         Cmb_Std_status.SelectedItem = obj_Std.Std_status

        Txt_Season_Std.Text = obj_Std.Season_Std
        Txt_Remark.Text = obj_Std.Remark
        Cmb_Unit_Code.SelectedValue = obj_Std.Unit_Code
        Cmb_Semst_No_acull.SelectedIndex = obj_Std.Semster_acull

        Std_status_old = 0

        Txt_Std_Years.Text = obj_Std.Std_Years






    End Sub


    Private Sub Btn_Back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Back.Click
        Me.Dispose()

    End Sub

    Private Sub Btn_Clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Clear.Click
        ClearItems(Me)
    End Sub





    


    Private Sub Btn_Add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Add.Click

        'اضافة

        If Not Enrollement_Renew_Class.Find2(" where Enrol_No = " & Cmb_Enrol_No11.Text.Trim & " and semst_no = " & Cmb_Semst_No1.SelectedIndex) Is Nothing Then
            MessageBox.Show("السجل مدخل سابقاً ", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Enrollement_Renew_Class.Find(" where Enrol_No = " & Cmb_Enrol_No11.Text.Trim) Is Nothing Then
            MessageBox.Show("السجل مدخل سابقاً ", "", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        Dim Ask As MsgBoxResult
        Ask = MessageBox.Show("هــل تريــد بالتأكيــــــد اضافة هـــذا السجل؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
        If Ask = MsgBoxResult.No Then Exit Sub

        With Obj


            .Enrol_no = Cmb_Enrol_No11.Text
            .Semst_No = Cmb_Semst_No1.SelectedIndex
            .Season_Std = Txt_Season_Std.Text.Trim
            .Std_status = Cmb_Std_status.SelectedItem
            .Remark = Txt_Remark.Text.Trim
            .Unit_Code = Cmb_Unit_Code.SelectedValue
            .Semster_acull = Cmb_Semst_No_acull.SelectedIndex
            .Std_Years = Txt_Std_Years.Text.Trim

            If .Add() = False Then
                MessageBox.Show("لــم تتم عمــلية الاضافة بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If .Std_status = "ايقاف قيد" Then

                Dim SQL As String = "INSERT INTO TB_Student_Subject(Enrol_no,Semst_No,Subj_No,Grad_absnt,Mid_Exam_Tot,Mid_Exam_Prac,Final_Tot,Final_Prac,Exercises,Adtv_Grad,Season_Std,Std_status,Warning,Remark,Grad_Letter) VALUES ( '" & Cmb_Enrol_No11.SelectedValue & "', '" & Cmb_Semst_No1.SelectedIndex & "', (select subj_No from TB_Subject where Subj_Name like  'ايقاف قيد' and semstr_no = '" & Cmb_Semst_No1.SelectedIndex & "' ),0,0,0,0,0,0,0,0,0,0,0,0 )"
                Dim cmd As New SqlClient.SqlCommand(SQL, Cn)


                cmd.ExecuteNonQuery()
            End If



            MessageBox.Show(" تمت عمــلية الاضافة بنجـــاح ", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Information)
            .Fill_Enrollement_Renew(Lvw, Cmb_Enrol_No11.Text)
        End With
        Dim RptDocument As New ReportDocument


        Dim user As String = "training"
        Dim pwd As String = "training"



        RptDocument.Load("D:\Examenation_Sys2016\Examenation_Sys2016\Renew_Enroll.rpt ")

        RptDocument.Refresh()

        RptDocument.SetDatabaseLogon(user, pwd)

        RptDocument.SetParameterValue("Enrol_No", Cmb_Enrol_No11.SelectedValue)
        RptDocument.SetParameterValue("Semst_No", Cmb_Semst_No1.SelectedIndex)


        'Cn.ConnectionString = "Data Source=abdusslam-PC;Initial Catalog=HIEA666;User ID=training;password=training;Integrated Security=false"




        CrystalReportViewer1.ReportSource = RptDocument
    End Sub

    Private Sub Cmb_Std_Arabic_Name1_GotFocus(sender As Object, e As System.EventArgs) Handles Cmb_Std_Arabic_Name1.GotFocus
        ClearItems(Me)
    End Sub


    Private Sub Cmb_Std_Arabic_Name1_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmb_Std_Arabic_Name1.SelectionChangeCommitted
        FillList(Cmb_Enrol_No11, ".Enrol_no", ".Enrol_no", " where Enrol_no = " & Cmb_Std_Arabic_Name1.SelectedValue)
        Obj.Fill_Enrollement_Renew(Lvw, Cmb_Enrol_No11.Text)

        SelectedItem()
    End Sub



    Private Sub Cmb_Year_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Year.SelectedIndexChanged

    End Sub

    Private Sub Cmb_Year_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmb_Year.SelectionChangeCommitted
        Txt_Season_Std.Text = Cmb_Season.SelectedItem + Cmb_Year.SelectedItem

    End Sub

    Private Sub Cmb_Season_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb_Season.SelectedIndexChanged

    End Sub

    Private Sub Cmb_Season_SelectionChangeCommitted(ByVal sender As Object, ByVal e As System.EventArgs) Handles Cmb_Season.SelectionChangeCommitted
        Txt_Season_Std.Text = Cmb_Season.SelectedItem + Cmb_Year.SelectedItem

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub Cmb_Semst_No1_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles Cmb_Semst_No1.SelectedIndexChanged

    End Sub

    Private Sub Cmb_Semst_No1_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles Cmb_Semst_No1.SelectionChangeCommitted

        '  Dim filtter As String

        '   filtter = "  where dbo.TB_Student_Subject.Enrol_no =196192018  and dbo.TB_Student_Subject.Semst_No>=1 and   (ROUND(dbo.TB_Student_Subject.Grad_absnt, 0) +  ROUND(dbo.TB_Student_Subject.Mid_Exam_Tot, 0) + ROUND(dbo.TB_Student_Subject.Mid_Exam_Prac, 0)   + ROUND(dbo.TB_Student_Subject.Exercises, 0) + ROUND(dbo.TB_Student_Subject.Adtv_Grad, 0) + ROUND(dbo.TB_Student_Subject.Final_Tot, 0)  + ROUND(dbo.TB_Student_Subject.Final_Prac, 0))<50"


        ' If Obj.Find_Sem_Acull(filtter) Is Nothing Then
        '  MessageBox.Show(" !هــذه النتيجة  غير موجودة", "تنبيــه", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '  Exit Sub

        '   End If



        '  Lvw.Focus()
        '  SelectedItem()
    End Sub

    Private Sub Cmb_Std_Arabic_Name1_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles Cmb_Std_Arabic_Name1.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim RptDocument As New ReportDocument


        Dim user As String = "training"
        Dim pwd As String = "training"



        RptDocument.Load("D:\Examenation_Sys2016\Examenation_Sys2016\Renew_Enroll.rpt ")

        RptDocument.Refresh()

        RptDocument.SetDatabaseLogon(user, pwd)

        RptDocument.SetParameterValue("Enrol_No", Cmb_Enrol_No11.SelectedValue)
        RptDocument.SetParameterValue("Semst_No", Cmb_Semst_No1.SelectedIndex)


        'Cn.ConnectionString = "Data Source=abdusslam-PC;Initial Catalog=HIEA666;User ID=training;password=training;Integrated Security=false"




        CrystalReportViewer1.ReportSource = RptDocument
    End Sub

    Private Sub Label6_Click(sender As System.Object, e As System.EventArgs) Handles Label6.Click

    End Sub

    Private Sub Cmb_Unit_Code_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles Cmb_Unit_Code.SelectedIndexChanged

    End Sub

    Private Sub Cmb_Unit_Code_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles Cmb_Unit_Code.SelectionChangeCommitted
     

        Obj11.Fill_Subjects_tree(TreeView1, "  WHERE Subj_Unit_Division like '%" & Cmb_Unit_Code.Text & "%' and  Subj_Name <> 'ايقاف قيد' and  start_teaching <=" & Cmb_Enrol_No11.SelectedValue & "   and Subj_Status =0 and  Subj_No   not IN   (SELECT    dbo.TB_Student_Subject_arch.Subj_No    FROM         dbo.TB_Student_Subject_arch              where  dbo.TB_Student_Subject_arch.Enrol_No = " & Cmb_Std_Arabic_Name1.SelectedValue & "  and  (ROUND(dbo.TB_Student_Subject_arch.Grad_absnt, 0) + ROUND(dbo.TB_Student_Subject_arch.Mid_Exam_Tot, 0) + ROUND(dbo.TB_Student_Subject_arch.Mid_Exam_Prac, 0)   + ROUND(dbo.TB_Student_Subject_arch.Exercises, 0) + ROUND(dbo.TB_Student_Subject_arch.Adtv_Grad, 0) + ROUND(dbo.TB_Student_Subject_arch.Final_Tot, 0)  + ROUND(dbo.TB_Student_Subject_arch.Final_Prac, 0))>=50  )")

    End Sub

    Private Sub Txt_Season_Std_TextChanged(sender As System.Object, e As System.EventArgs) Handles Txt_Season_Std.TextChanged

    End Sub
End Class