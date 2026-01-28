Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports System.Data

Partial Class frmAttProjectEmployees
    Inherits MainPage
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try
            Dim ClsEmployee As New Clshrs_Employees(Page)
            Dim ClsObjects As New Clssys_Objects(Page)
            Dim clsSearchsColumns As New Clssys_SearchsColumns(Page)
            Dim ClsSearchs As New Clssys_Searchs(Page)
            If ClsObjects.Find(" Code='" & ClsEmployee.Table.Trim & "'") Then
                If ClsSearchs.Find(" ObjectID='" & ClsObjects.ID & "'") Then
                    Dim IntDimension As Integer = 510
                    Dim UrlString = "'frmModalSearchScreen.aspx?TargetControl=" & txtCode.ID & "&SearchID=" & ClsSearchs.ID & "&'," & IntDimension & ",720,false,'" & txtCode.ClientID & "'"
                    btnSearchCode.ClientSideEvents.Click = "OpenModal1(" & UrlString & ")"
                End If
            End If

            If Not IsPostBack Then
                txtTrnsDate.Value = DateTime.Now.ToString("ddMMyyyy")
                Dim ClsProjects As New Clshrs_Projects(Me, "hrs_Projects")
                ClsProjects.GetDropDownList(ddlProject, True, "CancelDate is null")
                Dim ClsNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployee.ConnectionString)

                If ClsNavigationHandler.SetLanguage(Me, "EN/Ar") = "Ar" Then
                    Dim mLeft As New System.Web.UI.WebControls.Unit(96, UnitType.Percentage)
                    UltraWebTree_Others.Padding.Left = mLeft
                    UltraWebTree_Projects.Padding.Left = mLeft
                End If
                GetData()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Function GetData() As Boolean
        Try
            Dim ClsEmployee As New Clshrs_Employees(Page)
            Dim ClsNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployee.ConnectionString)
            Dim strCommand As String
            UltraWebTree_Others.Nodes.Clear()
            UltraWebTree_Projects.Nodes.Clear()
            If ddlProject.SelectedValue > 0 Then
                Dim ClsProjects As New Clshrs_Projects(Me, "hrs_Projects")
                Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployee.ConnectionString)
                ClsProjects.Find("CancelDate is null and ID in (select ProjectID from Att_ProjectEmployees where " & IIf(txtCode.Text <> "", "EmployeeID = (select ID from hrs_employees where Code = '" & txtCode.Text & "') and ", "") & " FromDate <=  '" & txtTrnsDate.Text & "' and (ToDate is null or ToDate >= '" & txtTrnsDate.Text & "'))")
                For i As Integer = 0 To ClsProjects.DataSet.Tables(0).Rows.Count - 1
                    If ddlProject.SelectedValue = ClsProjects.DataSet.Tables(0).Rows(i)("ID") Then
                        Dim ObjTreeNode As New Infragistics.WebUI.UltraWebNavigator.Node
                        ObjTreeNode.Text = ClsProjects.DataSet.Tables(0).Rows(i)((ObjNavigationHandler.SetLanguage(Me, "EngName/ArbName")))
                        If (ObjTreeNode.Text.Trim = String.Empty) Then
                            ObjTreeNode.Text = ClsProjects.DataSet.Tables(0).Rows(i)((ObjNavigationHandler.SetLanguage(Me, "ArbName/EngName")))
                        End If
                        ObjTreeNode.Tag = ClsProjects.DataSet.Tables(0).Rows(i)("ID")
                        strCommand = "Set DateFormat DMY; Select * from (select ID,Code,Code + ' ' + dbo.fn_GetEmpName(Code," & ClsNavigationHandler.SetLanguage(Page, "0/1") & ") AS EmployeeName,isnull((select ProjectID from Att_ProjectEmployees where EmployeeID = hrs_Employees.ID and FromDate <=  '" & txtTrnsDate.Text & "' and (ToDate is null or ToDate >= '" & txtTrnsDate.Text & "')),1073) AS CProject from hrs_Employees Inner Join (Select EmployeeID From hrs_Contracts Where CancelDate Is Null And ID = (Select Top 1 Cont.ID  From hrs_Contracts Cont Where cont.StartDate <= '" & txtTrnsDate.Text & "' and IsNull(cont.EndDate, '30/12/2070') >= '" & txtTrnsDate.Text & "' and Cont.EmployeeID = hrs_Contracts.EmployeeID And cont.CancelDate Is Null Order by IsNull(Cont.EndDate,'30/12/2070') Desc) ) Contracts On hrs_Employees.ID = Contracts.EmployeeID) A where A.CProject = " & ClsProjects.DataSet.Tables(0).Rows(i)("ID") & " order by A.Code"
                        Dim Ds As DataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployee.ConnectionString, System.Data.CommandType.Text, strCommand)
                        Dim DT As Data.DataTable = Ds.Tables(0)
                        For Each rw As Data.DataRow In DT.Rows
                            Dim ObjTreeNodeSub As New Infragistics.WebUI.UltraWebNavigator.Node
                            ObjTreeNodeSub.Text = rw("EmployeeName")
                            ObjTreeNodeSub.Tag = rw("ID")
                            ObjTreeNode.Nodes.Add(ObjTreeNodeSub)
                        Next
                        UltraWebTree_Projects.Nodes.Add(ObjTreeNode)
                    Else
                        Dim ObjTreeNode As New Infragistics.WebUI.UltraWebNavigator.Node
                        ObjTreeNode.Text = ClsProjects.DataSet.Tables(0).Rows(i)((ObjNavigationHandler.SetLanguage(Me, "EngName/ArbName")))
                        If (ObjTreeNode.Text.Trim = String.Empty) Then
                            ObjTreeNode.Text = ClsProjects.DataSet.Tables(0).Rows(i)((ObjNavigationHandler.SetLanguage(Me, "ArbName/EngName")))
                        End If
                        ObjTreeNode.Tag = ClsProjects.DataSet.Tables(0).Rows(i)("ID")

                        strCommand = "Set DateFormat DMY; Select * from (select ID,Code,Code + ' ' + dbo.fn_GetEmpName(Code," & ClsNavigationHandler.SetLanguage(Page, "0/1") & ") AS EmployeeName,isnull((select ProjectID from Att_ProjectEmployees where EmployeeID = hrs_Employees.ID and FromDate <=  '" & txtTrnsDate.Text & "' and (ToDate is null or ToDate >= '" & txtTrnsDate.Text & "')),1073) AS CProject from hrs_Employees Inner Join (Select EmployeeID From hrs_Contracts Where CancelDate Is Null And ID = (Select Top 1 Cont.ID  From hrs_Contracts Cont Where cont.StartDate <= '" & txtTrnsDate.Text & "' and IsNull(cont.EndDate, '30/12/2070') >= '" & txtTrnsDate.Text & "' and Cont.EmployeeID = hrs_Contracts.EmployeeID And cont.CancelDate Is Null Order by IsNull(Cont.EndDate,'30/12/2070') Desc)) Contracts On hrs_Employees.ID = Contracts.EmployeeID) A where " & IIf(txtCode.Text <> "", "A.Code = '" & txtCode.Text & "' and ", "") & " A.CProject = " & ClsProjects.DataSet.Tables(0).Rows(i)("ID") & " order by A.Code"
                        Dim Ds As DataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployee.ConnectionString, System.Data.CommandType.Text, strCommand)
                        Dim DT As Data.DataTable = Ds.Tables(0)
                        For Each rw As Data.DataRow In DT.Rows
                            Dim ObjTreeNodeSub As New Infragistics.WebUI.UltraWebNavigator.Node
                            ObjTreeNodeSub.Text = rw("EmployeeName")
                            ObjTreeNodeSub.Tag = rw("ID")
                            ObjTreeNode.Nodes.Add(ObjTreeNodeSub)
                        Next
                        UltraWebTree_Others.Nodes.Add(ObjTreeNode)
                    End If
                Next i
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Protected Sub btnPrint_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnPrint.Click
        Venus.Shared.Web.ClientSideActions.PrintWindow(Me)
    End Sub

    Protected Sub Button1_Click(sender As Object, e As System.EventArgs) Handles Button1.Click
        Try
            Dim ClsEmployee As New Clshrs_Employees(Page)
            Dim str As String = "Set DateFormat DMY; "
            For Each ObjTreeNode As Infragistics.WebUI.UltraWebNavigator.Node In UltraWebTree_Others.Nodes
                For Each ObjTreeNodesub As Infragistics.WebUI.UltraWebNavigator.Node In ObjTreeNode.Nodes
                    If ObjTreeNodesub.Checked = True Then
                        str &= " update Att_ProjectEmployees set ToDate = '" & Convert.ToDateTime(txtTrnsDate.Text).AddDays(-1).ToString("dd/MM/yyyy") & "' where Todate is null and EmployeeID = " & ObjTreeNodesub.Tag & ";"
                        str &= " INSERT INTO Att_ProjectEmployees (EmployeeID,ProjectID,FromDate,RegDate,RegUserID) VALUES (" & ObjTreeNodesub.Tag & "," & ddlProject.SelectedValue & ",'" & txtTrnsDate.Text & "',getdate()," & ClsEmployee.DataBaseUserRelatedID & ") ;"
                        str &= " delete from Att_AttendTransactions where EmployeeID = " & ObjTreeNodesub.Tag & " and TrnsDatetime > '" & Convert.ToDateTime(txtTrnsDate.Text).AddDays(-1).ToString("dd/MM/yyyy") & "';"
                    End If
                Next
            Next
            Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteNonQuery(ClsEmployee.ConnectionString, Data.CommandType.Text, str)
        Catch ex As Exception
        End Try
        GetData()
    End Sub

    Protected Sub ddlProject_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlProject.SelectedIndexChanged
        GetData()
    End Sub

    Protected Sub txtTrnsDate_ValueChange(sender As Object, e As Infragistics.WebUI.WebDataInput.ValueChangeEventArgs) Handles txtTrnsDate.ValueChange
        GetData()
    End Sub

    Protected Sub txtCode_TextChanged(sender As Object, e As System.EventArgs) Handles txtCode.TextChanged
        GetData()
    End Sub
End Class
