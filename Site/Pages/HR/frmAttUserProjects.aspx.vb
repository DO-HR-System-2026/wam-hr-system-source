Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports System.Data

Partial Class frmAttUserProjects
    Inherits MainPage
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                Dim clsProjects As New Clshrs_Projects(Me, "hrs_Projects")
                Dim clsUsers As New Clssys_Users(Me)
                Dim ClsNavHandler As New Venus.Shared.Web.NavigationHandler(clsProjects.ConnectionString)
                clsUsers.GetDropDownList(ddlSupervisor, True, "")
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Function GetData(ByVal Supervisor As Integer) As Boolean
        Try
            Dim ClsProjectLocationDtls As New Clshrs_ProjectLocationDetails(Me)
            Dim Str As String = "select ID,EngName,ArbName,(select COUNT(ID) from Att_UserProjects where CancelDate is null and UserID = " & Supervisor & " and ProjectID = hrs_Projects.ID) AS EntryStatus " & _
                                " from hrs_Projects where CancelDate is null"
            Dim Ds As DataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsProjectLocationDtls.ConnectionString, System.Data.CommandType.Text, Str)
            uwgLocationPositions.DataSource = Ds.Tables(0)
            uwgLocationPositions.DataBind()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Protected Sub btnPrint_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnPrint.Click
        Venus.Shared.Web.ClientSideActions.PrintWindow(Me)
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnSave.Click
        Dim clsProjects As New Clshrs_Projects(Me, "hrs_Projects")
        Dim ClsNavHandler As New Venus.Shared.Web.NavigationHandler(clsProjects.ConnectionString)
        Try
            If ddlSupervisor.SelectedValue > 0 Then
                Dim UpdCommand As String = ""
                For Each DGRow As Infragistics.WebUI.UltraWebGrid.UltraGridRow In uwgLocationPositions.Rows
                    If DGRow.Cells(3).Value = 1 Then
                        UpdCommand = " update Att_UserProjects set CancelDate = getdate() where ProjectID = '" & DGRow.Cells(0).Value & "'"
                        Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteNonQuery(clsProjects.ConnectionString, Data.CommandType.Text, UpdCommand)

                        Dim InsString As String = "insert into Att_UserProjects (ProjectID,UserID,RegUserID,RegDate) values (" & DGRow.Cells(0).Value & "," & ddlSupervisor.SelectedValue & "," & clsProjects.DataBaseUserRelatedID & ",getdate())"
                        Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteNonQuery(clsProjects.ConnectionString, Data.CommandType.Text, InsString)
                    End If
                Next
                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ClsNavHandler.SetLanguage(Page, "Save Complete Successfully/تم الحفظ بنجاح"))
                GetData(ddlSupervisor.SelectedValue)
            End If
        Catch ex As Exception
            Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ClsNavHandler.SetLanguage(Page, "Save Failled/فشل الحفظ"))
        End Try
    End Sub
    Protected Sub ddlSubLocation_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlSupervisor.SelectedIndexChanged
        Dim clsProjects As New Clshrs_Projects(Me, "hrs_Projects")
        GetData(ddlSupervisor.SelectedValue)
    End Sub
End Class
