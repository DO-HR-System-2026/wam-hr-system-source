Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports System.Data

Partial Class frmAttendanceEntry
    Inherits MainPage

#Region "Protected Sub"

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim ClsEmployee As New Clshrs_Employees(Page)
        Dim ClsUser As New Clssys_Users(Me)
        Dim ClsWebHandler As New Venus.Shared.Web.WebHandler
        Dim ClsNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployee.ConnectionString)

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
            If ClsEmployee.Find("ID = " & ProfileCls.RetRefPeople()) Then
                lblDesc.Text = ClsEmployee.FullName
            Else
                ClsUser.Find("ID = " & ClsEmployee.DataBaseUserRelatedID)
                If ClsNavigationHandler.SetLanguage(Page, "0/1") = "0" Then
                    lblDesc.Text = ClsUser.EngName
                Else
                    lblDesc.Text = ClsUser.ArbName
                End If
            End If
            txtDate.Value = DateTime.Now.ToString("ddMMyyyy")

            Dim ClsProjects As New Clshrs_Projects(Me, "hrs_Projects")
            ClsProjects.GetDropDownList(ddlProject, True, "CancelDate is null and ID in (select ProjectID from Att_UserProjects where CancelDate is null and UserID = " & ClsProjects.DataBaseUserRelatedID & ")")
        End If
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnFind.Click
        GetData()
    End Sub
    Private Function Confirm() As Boolean
        Dim AttendanceTransactions As New ClsAtt_AttendTransactions(Page)
        For Each row As Infragistics.WebUI.UltraWebGrid.UltraGridRow In UwgSearchEmployees.Rows
            If row.Cells.FromKey("Marked").Value = 1 Then
                Dim ClsContracts As New Clshrs_Contracts(Page)
                Dim ClsEmployeeClasses As New Clshrs_EmployeeClasses(Page)
                ClsContracts.Find("ID = " & ClsContracts.GetLastContractID(row.Cells.FromKey("ID").Text))
                ClsEmployeeClasses.Find("ID = " & ClsContracts.EmployeeClassID)

                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                AttendanceTransactions.TrnsDatetime = CDate(txtDate.Text)
                AttendanceTransactions.EmployeeID = row.Cells.FromKey("ID").Text
                AttendanceTransactions.ProjectID = ddlProject.SelectedValue

                If row.Cells.FromKey("Attend").Value = 1 Then

                    AttendanceTransactions.TimeIn = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm")
                    AttendanceTransactions.TimeOut = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).AddHours(AttendanceTransactions.TotalHours).ToString("HH:mm")

                    AttendanceTransactions.TimeIn = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm")
                    AttendanceTransactions.TimeOut = Convert.ToDateTime(ClsEmployeeClasses.DefultEndTime).ToString("HH:mm")
                    AttendanceTransactions.Status = -1

                    Dim dttimefrom As DateTime = Convert.ToDateTime(Date.Now.ToString("dd/MM/yyyy") & " " & Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm"))
                    Dim dttimeout As DateTime = Convert.ToDateTime(Date.Now.ToString("dd/MM/yyyy") & " " & Convert.ToDateTime(ClsEmployeeClasses.DefultEndTime).ToString("HH:mm"))
                    If dttimefrom > dttimeout Then
                        dttimeout = dttimeout.AddDays(1)
                    End If
                    AttendanceTransactions.TotalHours = (dttimeout - dttimefrom).TotalHours
                End If
                If row.Cells.FromKey("Absent").Value = 1 Then
                    AttendanceTransactions.Status = 0
                    AttendanceTransactions.TotalHours = 0
                End If
                If row.Cells.FromKey("DayOff").Value = 1 Then
                    AttendanceTransactions.Status = 1
                Else

                End If

                AttendanceTransactions.Overtime = row.Cells.FromKey("Overtime").Value
                AttendanceTransactions.TotalLate = row.Cells.FromKey("Delay").Value
                AttendanceTransactions.Src = 3
                AttendanceTransactions.RegDate = DateTime.Now
                AttendanceTransactions.RegUserID = AttendanceTransactions.DataBaseUserRelatedID
                Dim AttendanceTransactions1 As New ClsAtt_AttendTransactions(Page)

                If AttendanceTransactions1.Find("EmployeeID = " & row.Cells.FromKey("ID").Text & " and Src = 3 and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "'") Then
                    AttendanceTransactions.Update("ID =" & AttendanceTransactions1.ID)
                Else
                    AttendanceTransactions.Save()
                End If
            Else
                Dim AttendanceTransactions1 As New ClsAtt_AttendTransactions(Page)
                If AttendanceTransactions1.Find("EmployeeID = " & row.Cells.FromKey("ID").Text & " and Src = 3 and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "'") Then
                    AttendanceTransactions.Delete("ID =" & AttendanceTransactions1.ID)
                End If
            End If
        Next
    End Function
    Protected Sub Button_Click(sender As Object, e As System.EventArgs) Handles LinkButton_Prepare.Command, ImageButton_Prepare.Command
        Try
            Select Case DirectCast(e, System.Web.UI.WebControls.CommandEventArgs).CommandArgument
                Case "Prepare"
                    Dim AttendanceTransactions As New ClsAtt_AttendTransactions(Page)
                    Dim objNav As New Venus.Shared.Web.NavigationHandler(AttendanceTransactions.ConnectionString)
                    Confirm()
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Update Done!/تم التحديث"))
                    GetData()
            End Select
        Catch ex As Exception
        End Try
    End Sub

#End Region

#Region "Private Function"

    Private Function GetData() As Boolean
        Try
            UwgSearchEmployees.Rows.Clear()
            Dim ClsEmployee As New Clshrs_Employees(Page)
            Dim ClsNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployee.ConnectionString)
            Dim strCommand As String = "Set DateFormat DMY; Select hrs_Employees.ID, hrs_Employees.Code, dbo.fn_GetEmpName(hrs_Employees.Code," & ClsNavigationHandler.SetLanguage(Page, "0/1") & ") AS EmployeeName" & _
                                       ",isnull((select count(ID) from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "'),0) AS Marked" & _
                                       ",isnull((select count(ID) from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "' and TimeIn is null and TimeOut is null and Status = 0),0) AS Absent" & _
                                       ",isnull((select count(ID) from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "' and TimeIn is not null and TimeOut is not null),0) AS Attend" & _
                                       ",isnull((select count(ID) from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "' and TimeIn is null and TimeOut is null and Status = 1),0) AS DayOff" & _
                                       ",isnull((select TotalLate from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "' and TimeIn is not null and TimeOut is not null),0) AS Delay" & _
                                       ",isnull((select Overtime from Att_AttendTransactions where EmployeeID = hrs_Employees.ID and convert(nvarchar(10),TrnsDatetime,103) = '" & txtDate.Text & "'),0) AS Overtime " & _
                                       "From hrs_Employees inner join Att_ProjectEmployees on hrs_Employees.ID = Att_ProjectEmployees.EmployeeID where isnull(hrs_Employees.RegComputerID,0) = 0 and FromDate <=  '" & txtDate.Text & "' and (ToDate is null or ToDate >= '" & txtDate.Text & "') and Att_ProjectEmployees.CancelDate is null and Att_ProjectEmployees.ProjectID = " & ddlProject.SelectedValue & IIf(txtCode.Text <> "", " and hrs_Employees.Code like '%" & txtCode.Text & "%'", "") & " order by hrs_Employees.Code"
            Dim dsEmployee As New Data.DataSet

            dsEmployee = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployee.ConnectionString, Data.CommandType.Text, strCommand)
            UwgSearchEmployees.DataSource = dsEmployee.Tables(0)
            UwgSearchEmployees.DataBind()

            For Each DGRow As Infragistics.WebUI.UltraWebGrid.UltraGridRow In UwgSearchEmployees.Rows
                If DGRow.Cells.FromKey("Marked").Value = 1 Then
                    DGRow.Style.BackColor = Drawing.Color.LightBlue
                Else
                    DGRow.Cells.FromKey("Attend").Value = 1
                    DGRow.Cells.FromKey("Marked").Value = 1
                End If

                Dim clsEmployeevacations As New Clshrs_EmployeesVacations(Me)
                Dim AttAttendancePreparationProjects As New ClsAtt_AttendancePreparationProjects(Me)
                If AttAttendancePreparationProjects.Find("TrnsID in (select ID from Att_AttendancePreparationDetails where EmployeeID = " & DGRow.Cells.FromKey("ID").Value & " and convert(nvarchar(10),GAttendDate,103) = Convert(varchar,'" & txtDate.Text & "' ,103))") Or clsEmployeevacations.FindEmployeeVacations(" hrs_EmployeesVacations.EmployeeID=" & DGRow.Cells.FromKey("ID").Value & " And Convert(smalldatetime,Convert(varchar,ActualStartDate ,103)) <= Convert(smalldatetime,Convert(varchar,'" & txtDate.Text & "' ,103))	And	(ActualEndDate Is Null Or  Convert(smalldatetime,Convert(varchar,ActualEndDate ,103)) > Convert(smalldatetime,Convert(varchar,'" & txtDate.Text & "',103)))") Then
                    DGRow.Cells.FromKey("Attend").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                    DGRow.Cells.FromKey("Absent").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                    DGRow.Cells.FromKey("DayOff").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                    DGRow.Cells.FromKey("Delay").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                    DGRow.Cells.FromKey("Overtime").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                    DGRow.Cells.FromKey("Marked").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                End If
            Next
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function RetDayNumber(ByVal TrnsDate As DateTime) As Integer
        Dim DayNumber As Integer = 0
        Dim Dayidx As Integer = TrnsDate.DayOfWeek
        If Dayidx = 0 Then
            DayNumber = 2
        ElseIf Dayidx = 1 Then
            DayNumber = 3
        ElseIf Dayidx = 2 Then
            DayNumber = 4
        ElseIf Dayidx = 3 Then
            DayNumber = 5
        ElseIf Dayidx = 4 Then
            DayNumber = 6
        ElseIf Dayidx = 5 Then
            DayNumber = 7
        ElseIf Dayidx = 6 Then
            DayNumber = 1
        End If
        Return DayNumber
    End Function

#End Region

    Protected Sub ddlProject_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlProject.SelectedIndexChanged
        GetData()
    End Sub
    Protected Sub UwgSearchEmployees_UpdateCell(sender As Object, e As Infragistics.WebUI.UltraWebGrid.CellEventArgs) Handles UwgSearchEmployees.UpdateCell
        If e.Cell.Row.Cells.FromKey("Absent").Value = 1 Then
            e.Cell.Row.Cells.FromKey("Attend").Value = 0
            e.Cell.Row.Cells.FromKey("Delay").Value = 0
            e.Cell.Row.Cells.FromKey("Overtime").Value = 0
            e.Cell.Row.Cells.FromKey("Marked").Value = 1
        ElseIf e.Cell.Row.Cells.FromKey("Attend").Value = 1 Then
            e.Cell.Row.Cells.FromKey("Absent").Value = 0
            e.Cell.Row.Cells.FromKey("Marked").Value = 1
        End If
        If e.Cell.Row.Cells.FromKey("Attend").Value = 0 Then
            e.Cell.Row.Cells.FromKey("Delay").Value = 0
            e.Cell.Row.Cells.FromKey("Overtime").Value = 0
        End If
    End Sub
    Protected Sub txtDate_ValueChange(sender As Object, e As Infragistics.WebUI.WebDataInput.ValueChangeEventArgs) Handles txtDate.ValueChange
        GetData()
    End Sub

    Protected Sub ImageButton1_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        GetData()
    End Sub
End Class
