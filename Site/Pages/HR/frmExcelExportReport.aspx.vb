Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports OfficeOpenXml
Imports Venus.Application.SystemFiles.HumanResource
Imports Venus.Application.SystemFiles.System
Imports Venus.Shared

Partial Class frmExcelExportReport
    Inherits MainPage
#Region "Public Decleration"
    Private ObjClssys_Groups As Clssys_Groups
    Private clsMainOtherFields As clsSys_MainOtherFields
    Private ClsEmployees As Clshrs_Employees
    Private _Sys_Report As Clssys_Reports
#End Region

#Region "Protected Sub"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'ObjClssys_Groups = New Clssys_Groups(Me)
        Dim SearchID As Integer = 0
        Try

            If Not IsPostBack Then
                'Page.Session.Add("ConnectionString", ObjClssys_Groups.ConnectionString)
                'ObjClssys_Groups.AddOnChangeEventToControls("frmExcelExportReport", Page, UltraWebTab1)

                '================================= Exit & Navigation Notification [ End ]
                _Sys_Report = New Clssys_Reports(Me)
                _Sys_Report.GetDropDownList(Me.ddlReport, True, "ReportGroupID = 20")

                Dim ClsProjects As New Clshrs_Projects(Me, "hrs_Projects")
                ClsProjects.GetDropDownList(ddlProject, True, "CancelDate is null and EndDate > GetDate() ")

                Dim ClsPosition As New Clshrs_Positions(Me.Page)
                ClsPosition.GetDropDownList(ddlPosition, True)


                Dim clspacementshift As New Clshrs_ProjectPlacementPlanning(Me.Page)


                ClsEmployees = New Clshrs_Employees(Page)

                Dim Item As Global.System.Web.UI.WebControls.ListItem
                Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)



                Dim csSearchID As Integer
                Dim clsSysMainOtherFields As New clsSys_MainOtherFields(Page)
                Dim ClsObjects As New Clssys_Objects(Page)
                Dim ClsSearchs As New Clssys_Searchs(Page)
                Dim clsSearchsColumns = New Clssys_SearchsColumns(Page)
                ClientScript.RegisterClientScriptBlock(ClientScript.GetType, "Load", "<script language = ""javascript"">IntializeDataChanged()</script>")
                ClsObjects.Find(" Code='" & ClsEmployees.Table.Trim & "'")
                ClsSearchs.Find(" ObjectID=" & ClsObjects.ID)
                csSearchID = ClsSearchs.ID

                Dim day As Integer = DateTime.Now.Day - 1
                txtFromDate.Text = DateTime.Now.AddDays(-day).ToString("yyyy/MM/dd")
                TxtToDate.Text = DateTime.Now.ToString("yyyy/MM/dd")


            End If


            If Not IsPostBack Then UltraWebTab1.SelectedTab = 0

        Catch ex As Exception
            Dim mErrorHandler As New Venus.Shared.ErrorsHandler()
            Page.Session.Add("ErrorValue", ex)
            mErrorHandler.RecordExceptions_DataBase("", ex, Err.Number, ObjClssys_Groups.RegUserID, Venus.Shared.ErrorsHandler.eRecordingType.System_DataBase)
            Page.Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub

    'Protected Sub ddlReport_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlReport.SelectedIndexChanged
    '    ClsEmployees = New Clshrs_Employees(Page)

    '    Dim Item As Global.System.Web.UI.WebControls.ListItem
    '    Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)
    '    Item = New Global.System.Web.UI.WebControls.ListItem
    '    Item.Text = ObjNavigationHandler.SetLanguage(Page, "[Select Your Choice]/ [ إختر أحد الإختيارات ]")
    '    Item.Value = 0
    '    ddllocation.Items.Add(Item)
    '    ddlPlacementPlan.Items.Add(Item)
    '    ddlPlacementPlan.Items.Add(Item)
    'End Sub
    Protected Sub ddlProject_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlProject.SelectedIndexChanged
        If ddlProject.SelectedValue > 0 Then
            ddllocation.Items.Clear()

            Dim sql As String = "SELECT   Max(L.ID) AS ID,  L.LocationDescription FROM hrs_ProjectLocations L INNER JOIN hrs_ProjectChanges C ON L.ProjectChangeID = C.ID WHERE C.ProjectID = " & ddlProject.SelectedValue & " GROUP BY L.LocationDescription"
            ClsEmployees = New Clshrs_Employees(Page)
            Dim ObjDataset As New DataSet
            ObjDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployees.ConnectionString, CommandType.Text, sql)
            Dim Item As Global.System.Web.UI.WebControls.ListItem
            Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)

            Item = New Global.System.Web.UI.WebControls.ListItem
            Item.Text = ObjNavigationHandler.SetLanguage(Page, "[Select Your Choice]/ [ إختر أحد الإختيارات ]")
            Item.Value = 0
            ddllocation.Items.Add(Item)
            If ObjDataset.Tables(0).Rows.Count > 0 Then
                For Each ObjDataRow In ObjDataset.Tables(0).Rows
                    Item = New Global.System.Web.UI.WebControls.ListItem
                    Item.Text = ObjDataRow("LocationDescription")

                    Item.Value = ObjDataRow("ID")
                    ddllocation.Items.Add(Item)
                Next
            End If
        End If
    End Sub

    Protected Sub ddlLocation_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddllocation.SelectedIndexChanged
        If ddllocation.SelectedValue > 0 Then
            ddlPlacementPlan.Items.Clear()

            Dim LocationNamestr As String = "select "

            Dim sql As String = "select distinct( hrs_AttendanceTable.ID),hrs_AttendanceTable.ArbName from hrs_AttendanceTable join hrs_AttendanceTableShifts on hrs_AttendanceTable.id=   hrs_AttendanceTableShifts.AttendanceTableID join hrs_ProjectLocationShifts on hrs_AttendanceTableShifts.ID=  hrs_ProjectLocationShifts.AttendanceTableShiftID join hrs_ProjectLocationDetails on hrs_ProjectLocationDetails.ID=hrs_ProjectLocationShifts.LocationDetailID join hrs_ProjectLocations on hrs_ProjectLocationDetails.LocationID=hrs_ProjectLocations.ID where hrs_ProjectLocations.ID=" & ddllocation.SelectedValue & ""
            ClsEmployees = New Clshrs_Employees(Page)
            Dim ObjDataset As New DataSet
            ObjDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployees.ConnectionString, CommandType.Text, sql)
            Dim Item As Global.System.Web.UI.WebControls.ListItem
            Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)

            Item = New Global.System.Web.UI.WebControls.ListItem
            Item.Text = ObjNavigationHandler.SetLanguage(Page, "[Select Your Choice]/ [ إختر أحد الإختيارات ]")
            Item.Value = 0
            ddlPlacementPlan.Items.Add(Item)
            If ObjDataset.Tables(0).Rows.Count > 0 Then
                For Each ObjDataRow In ObjDataset.Tables(0).Rows
                    Item = New Global.System.Web.UI.WebControls.ListItem
                    Item.Text = ObjDataRow("ArbName")

                    Item.Value = ObjDataRow("ID")
                    ddlPlacementPlan.Items.Add(Item)
                Next
            End If
        End If
    End Sub

    Protected Sub ddlPlacementPlan_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlPlacementPlan.SelectedIndexChanged
        If ddlPlacementPlan.SelectedValue > 0 Then
            ddlshifts.Items.Clear()
            Dim sql As String = "select * from hrs_AttendanceTableShifts where AttendanceTableID =" & ddlPlacementPlan.SelectedValue & ""
            ClsEmployees = New Clshrs_Employees(Page)
            Dim ObjDataset As New DataSet
            ObjDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployees.ConnectionString, CommandType.Text, sql)
            Dim Item As Global.System.Web.UI.WebControls.ListItem
            Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)

            Item = New Global.System.Web.UI.WebControls.ListItem
            Item.Text = ObjNavigationHandler.SetLanguage(Page, "[Select Your Choice]/ [ إختر أحد الإختيارات ]")
            Item.Value = 0
            ddlshifts.Items.Add(Item)
            If ObjDataset.Tables(0).Rows.Count > 0 Then
                For Each ObjDataRow In ObjDataset.Tables(0).Rows
                    Item = New Global.System.Web.UI.WebControls.ListItem
                    Item.Text = ObjDataRow("ArbName")

                    Item.Value = ObjDataRow("ID")
                    ddlshifts.Items.Add(Item)
                Next
            End If
        End If
    End Sub

#End Region

#Region "Private Functions"

    Protected Sub btnHR_Command(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.CommandEventArgs) Handles btnHR.Command
        'Dim clsUpdate As ClsSys_UpdateDB
        'clsUpdate = New ClsSys_UpdateDB(Me)
        _Sys_Report = New Clssys_Reports(Me)
        Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(_Sys_Report.ConnectionString)
        If ddlReport.SelectedValue < 1 Then
            Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, "Please..Select Report/برجاء اختيار التقرير"))
            Return
        End If
        If _Sys_Report.Find("ID = " & ddlReport.SelectedValue) Then
            Dim sql As String = _Sys_Report.DataSource

            Dim ProjectID As Integer = Nothing
            If Not String.IsNullOrEmpty(ddlProject.SelectedValue) Then
                If ddlProject.SelectedValue > 0 Then
                    ProjectID = ddlProject.SelectedValue
                End If
            End If
            Dim PositionID As Integer = Nothing

            If Not String.IsNullOrEmpty(ddlPosition.SelectedValue) Then
                If ddlPosition.SelectedValue > 0 Then
                    PositionID = ddlPosition.SelectedValue
                End If
            End If
            Dim LocationID As Integer = Nothing

            If Not String.IsNullOrEmpty(ddllocation.SelectedValue) Then
                If ddllocation.SelectedValue > 0 Then
                    LocationID = ddllocation.SelectedValue
                End If
            End If
            Dim placementplan As Integer = Nothing

            If Not String.IsNullOrEmpty(ddlPlacementPlan.SelectedValue) Then
                If ddlPlacementPlan.SelectedValue > 0 Then
                    placementplan = ddlPlacementPlan.SelectedValue
                End If
            End If

            Dim ShiftID As Integer = Nothing

            If Not String.IsNullOrEmpty(ddlshifts.SelectedValue) Then
                If ddlshifts.SelectedValue > 0 Then
                    ShiftID = ddlshifts.SelectedValue
                End If
            End If

            Dim FromDate As Date = Nothing
            If txtFromDate.Text <> "" Then
                FromDate = Convert.ToDateTime(txtFromDate.Text).Date
            End If
            Dim ToDate As Date = Nothing
            If TxtToDate.Text <> "" Then
                ToDate = Convert.ToDateTime(TxtToDate.Text).Date
            End If




            Dim Objparameter(6) As SqlClient.SqlParameter
            Objparameter(0) = New SqlClient.SqlParameter("@ProjectID", ProjectID)
            Objparameter(1) = New SqlClient.SqlParameter("@PositionID", PositionID)
            Objparameter(2) = New SqlClient.SqlParameter("@Location", LocationID)
            Objparameter(3) = New SqlClient.SqlParameter("@PlacementPlan", placementplan)
            Objparameter(4) = New SqlClient.SqlParameter("@Shift", ShiftID)
            Objparameter(5) = New SqlClient.SqlParameter("@FromDate", FromDate)
            Objparameter(6) = New SqlClient.SqlParameter("@ToDate", ToDate)

            Dim ObjDataset As New DataSet
            ObjDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(_Sys_Report.ConnectionString, CommandType.StoredProcedure, sql, Objparameter)

            CreateExcelFile(ObjDataset.Tables(0), ddlReport.SelectedItem.Text)
        End If


    End Sub


    Public Sub CreateExcelFile(ByVal dt As DataTable, ByVal sheetName As String)
        ' Enable EPPlus to use non-commercial license
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial

        ' Create a new Excel package
        Using package As New ExcelPackage()
            ' Add a new worksheet
            Dim worksheet As ExcelWorksheet = package.Workbook.Worksheets.Add(sheetName)

            ' Add DataTable content to the worksheet
            Dim startRow As Integer = 1
            Dim startCol As Integer = 1

            ' Add column headers
            For col As Integer = 0 To dt.Columns.Count - 1
                worksheet.Cells(startRow, startCol + col).Value = dt.Columns(col).ColumnName
                worksheet.Cells(startRow, startCol + col).Style.Font.Bold = True
            Next

            ' Add rows
            For row As Integer = 0 To dt.Rows.Count - 1
                For col As Integer = 0 To dt.Columns.Count - 1
                    worksheet.Cells(startRow + row + 1, startCol + col).Value = dt.Rows(row)(col)
                Next
            Next

            ' Auto-fit columns for better readability
            worksheet.Cells(worksheet.Dimension.Address).AutoFitColumns()

            ' Save the Excel package to a MemoryStream
            Using memoryStream As New MemoryStream()
                package.SaveAs(memoryStream)
                memoryStream.Seek(0, SeekOrigin.Begin)

                ' Write the Excel file to a temporary file
                Dim tempFilePath As String = Path.GetTempFileName() & ".xlsx"
                File.WriteAllBytes(tempFilePath, memoryStream.ToArray())

                ' Open the Excel file
                Process.Start("explorer.exe", tempFilePath)


                Dim bytes As Byte() = memoryStream.ToArray()

                memoryStream.Close()

                Response.Clear()
                    Response.ContentType = "application/force-download"
                Response.AddHeader("content-disposition", "attachment;    filename=" & ddlReport.SelectedItem.Text & "-" & DateTime.Now.ToString("ddMMyyyyHHmmss") & ".xls")
                Response.BinaryWrite(bytes)
                    Response.End()

            End Using
        End Using
    End Sub

#End Region
End Class
