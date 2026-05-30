
Imports CrystalDecisions.CrystalReports.Engine

Public Class Frm_renewable_report

    Private Sub Frm_renewable_report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim RptDocument As New ReportDocument


        Dim user As String = "training"
        Dim pwd As String = "training"
        Dim Season_Std = Cmb_Season.SelectedItem + Cmb_Year.SelectedItem



        RptDocument.Load("D:\Examenation_Sys2016\Examenation_Sys2016\Renewable_Rep.rpt ")

        RptDocument.Refresh()

        RptDocument.SetDatabaseLogon(user, pwd)

        RptDocument.SetParameterValue("Std_status", ComboBox1.SelectedItem)

        RptDocument.SetParameterValue("Season_std", Season_Std)





        CrystalReportViewer1.ReportSource = RptDocument
    End Sub
End Class