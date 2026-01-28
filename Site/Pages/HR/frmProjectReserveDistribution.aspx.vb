Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports System.Data

Partial Class frmProjectReserveDistribution
    Inherits MainPage
#Region "Public Decleration"
    Private ClsProjectReserveDistribution As Clshrs_ProjectReserveDistribution
    Private clsMainOtherFields As clsSys_MainOtherFields
    Private mErrorHandler As New Venus.Shared.ErrorsHandler
#End Region

#Region "Protected Sub"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim StrMode As String = Request.QueryString.Item("Mode")
        Dim IntId As Integer = Request.QueryString.Item("ID")
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        Dim clsLocations As New Clssys_Locations(Page)
        Dim clsprojects As New Clshrs_Projects(Me, "hrs_Projects")
        Dim clsCities As New Clssys_Cities(Page)
        Dim ClsObjects As New Clssys_Objects(Page)
        Dim ClsSearchs As New Clssys_Searchs(Page)
        Dim SearchID As Integer = 0
        Try
            Dim clsSearchsColumns As New Clssys_SearchsColumns(Page)
            If ClsObjects.Find(" Code='" & ClsProjectReserveDistribution.Table.Trim & "'") Then
                If ClsSearchs.Find(" ObjectID='" & ClsObjects.ID & "'") Then
                    SearchID = ClsSearchs.ID
                    Dim IntDimension As Integer = 510
                    Dim UrlString = "'frmModalSearchScreen.aspx?TargetControl=" & txtCode.ID & "&SearchID=" & SearchID & "&'," & IntDimension & ",720,false,'" & txtCode.ClientID & "'"
                    btnSearchCode.ClientSideEvents.Click = "OpenModal1(" & UrlString & ")"
                End If
            End If
            '===================================== Exit & Navigation Notification [Start]
            If Not IsPostBack Then
                Page.Session.Add("ConnectionString", ClsProjectReserveDistribution.ConnectionString)
                ClsProjectReserveDistribution.AddOnChangeEventToControls("frmProjectReserveDistribution", Page, UltraWebTab1)
                '================================= Exit & Navigation Notification [ End ]
                clsprojects.GetDropDownList(ddlProject, True, "CancelDate is null and EndDate > GetDate() ")
                'clsLocations.GetDropDownList(ddlLocations, True)
                'Dim ClsAttendTemplate As New ClsAtt_AttendTemplate(Me)
                'ClsAttendTemplate.GetDropDownList(ddlshifttemplate, True)
                'clsCities.GetDropDownList(DdlCities, False)

                Dim MaxAppIDStr As String = "SELECT ISNULL(MAX(Code), 0) + 1 FROM hrs_ProjectReserveDistribution"
                Dim MaxAppointCode As Object = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteScalar(clsLocations.ConnectionString, Data.CommandType.Text, MaxAppIDStr)

                txtCode.Text = If(IsDBNull(MaxAppointCode), "1", MaxAppointCode.ToString())
            End If
            '================================== Add DateUpdateSchedules [Start]
            Dim IntrecordID As Integer
            If (txtCode.Text <> "") Then
                ClsProjectReserveDistribution.Find(" Code='" & txtCode.Text & "'")
                IntrecordID = ClsProjectReserveDistribution.ID
                If (IntrecordID > 0) Then
                    SetScreenInformation("E")
                Else
                    SetScreenInformation("N")
                End If
            Else
                SetScreenInformation("N")
            End If
            CreateOtherFields(IntrecordID)
            If Not IsPostBack Then UltraWebTab1.SelectedTab = 0

        Catch ex As Exception
            Dim mErrorHandler As New Venus.Shared.ErrorsHandler()
            Page.Session.Add("ErrorValue", ex)
            'mErrorHandler.RecordExceptions_DataBase("", ex, Err.Number, ClsProjectReserveDistribution.RegUserID, Venus.Shared.ErrorsHandler.eRecordingType.System_DataBase)
            Page.Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub
    Protected Sub ImageButton_Command(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.CommandEventArgs) Handles ImageButton_Save.Command, ImageButton_SaveN.Command, LinkButton_SaveN.Command, ImageButton_New.Command, ImageButton_Print.Command, ImageButton_Properties.Command, LinkButton_Properties.Command, ImageButton_Remarks.Command, LinkButton_Remarks.Command, ImageButton_Last.Command, ImageButton_Next.Command, ImageButton_Back.Command, ImageButton_First.Command, ImageButton_Delete.Command
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        Dim StrMode As String = Request.QueryString("mode")
        Dim IntId As Integer = Request.QueryString("ID")
        Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsProjectReserveDistribution.ConnectionString)
        Select Case e.CommandArgument
            Case "SaveNew"
                If txtDate.Text = "" Or txtDate.Text = "  /  /    " Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Enter Date /يجب إدخال التاريخ  "))
                    Exit Sub
                End If
                If txtNumber.Text = "" Or txtNumber.Text = "0" Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Enter Number /يجب إدخال العدد  "))
                    Exit Sub
                End If
                If ddlLocations.SelectedIndex <= 0 Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Select Location /يجب إختيار الموقع "))
                    Exit Sub
                End If
                If ddlshifts.SelectedIndex <= 0 Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Select Shift /يجب إختيار الوردية "))
                    Exit Sub
                End If
                SavePart()
                AfterOperation()
                Clear()
            Case "Save"
                If txtDate.Text = "" Or txtDate.Text = "  /  /    " Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Enter Date /يجب إدخال التاريخ  "))
                    Exit Sub
                End If
                If txtNumber.Text = "" Or txtNumber.Text = "0" Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Enter Number /يجب إدخال العدد  "))
                    Exit Sub
                End If
                If ddlLocations.SelectedIndex <= 0 Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Select Location /يجب إختيار الموقع "))
                    Exit Sub
                End If
                If ddlshifts.SelectedIndex <= 0 Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Please Select Shift /يجب إختيار الوردية "))
                    Exit Sub
                End If
                If SavePart() Then
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, "Save Done/تم الحفظ"))
                End If
            Case "New"
                AfterOperation()
                Clear()
            Case "Delete"
                ClsProjectReserveDistribution.Delete("Code='" & txtCode.Text & "'")
                AfterOperation()
                Clear()
            Case "Property"
                If ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'") Then
                    Venus.Shared.Web.ClientSideActions.OpenWindowAdv(Page, "frmPropertyScreen.aspx?ID=" & ClsProjectReserveDistribution.ID & "&TableName=" & ClsProjectReserveDistribution.Table, 477, 313, False, Venus.Shared.Web.ClientSideActions.WINDOW_TARGET._Blank, "Property", False)
                End If
            Case "Remarks"
                If ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'") Then
                    Venus.Shared.Web.ClientSideActions.OpenWindowAdv(Page, "frmRemarks.aspx?ID=" & ClsProjectReserveDistribution.ID & "&TableName=" & ClsProjectReserveDistribution.Table, 410, 210, False, Venus.Shared.Web.ClientSideActions.WINDOW_TARGET._Blank, "Remarks", False)
                End If

            Case "Print"
                Venus.Shared.Web.ClientSideActions.PrintWindow(Me)
            Case "Other Fields"

            Case "Exit"

            Case "First"
                ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                ClsProjectReserveDistribution.FirstRecord()
                GetValues(ClsProjectReserveDistribution)
            Case "Previous"
                ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                If Not ClsProjectReserveDistribution.previousRecord() Then
                    ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " This is the first page /هذه أول صفحة"))

                End If
                GetValues(ClsProjectReserveDistribution)
            Case "Next"
                ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                If Not ClsProjectReserveDistribution.NextRecord() Then
                    ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " This is the last page /هذه أخر صفحة"))

                End If
                GetValues(ClsProjectReserveDistribution)
            Case "Last"
                ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
                ClsProjectReserveDistribution.LastRecord()
                GetValues(ClsProjectReserveDistribution)
        End Select
    End Sub
    Protected Sub txtCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCode.TextChanged
        CheckCode()
    End Sub
    Protected Sub ddlProject_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlProject.SelectedIndexChanged
        If ddlProject.SelectedValue > 0 Then
            ddlLocations.Items.Clear()

            Dim sql As String = "SELECT   Max(L.ID) AS ID,  L.LocationDescription FROM hrs_ProjectLocations L INNER JOIN hrs_ProjectChanges C ON L.ProjectChangeID = C.ID WHERE C.ProjectID = " & ddlProject.SelectedValue & " GROUP BY L.LocationDescription"
            Dim ClsEmployees = New Clshrs_Employees(Page)
            Dim ObjDataset As New DataSet
            ObjDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployees.ConnectionString, CommandType.Text, sql)
            Dim Item As Global.System.Web.UI.WebControls.ListItem
            Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)

            Item = New Global.System.Web.UI.WebControls.ListItem
            Item.Text = ObjNavigationHandler.SetLanguage(Page, "[Select Your Choice]/ [ إختر أحد الإختيارات ]")
            Item.Value = 0
            ddlLocations.Items.Add(Item)
            If ObjDataset.Tables(0).Rows.Count > 0 Then
                For Each ObjDataRow In ObjDataset.Tables(0).Rows
                    Item = New Global.System.Web.UI.WebControls.ListItem
                    Item.Text = ObjDataRow("LocationDescription")

                    Item.Value = ObjDataRow("ID")
                    ddlLocations.Items.Add(Item)
                Next
            End If
        End If
    End Sub
    Protected Sub ddlLocation_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlLocations.SelectedIndexChanged
        If ddlLocations.SelectedValue > 0 Then
            ddlPlacementPlan.Items.Clear()
            Dim sql As String = "select distinct( hrs_AttendanceTable.ID),hrs_AttendanceTable.ArbName from hrs_AttendanceTable join hrs_AttendanceTableShifts on hrs_AttendanceTable.id=   hrs_AttendanceTableShifts.AttendanceTableID join hrs_ProjectLocationShifts on hrs_AttendanceTableShifts.ID=  hrs_ProjectLocationShifts.AttendanceTableShiftID join hrs_ProjectLocationDetails on hrs_ProjectLocationDetails.ID=hrs_ProjectLocationShifts.LocationDetailID join hrs_ProjectLocations on hrs_ProjectLocationDetails.LocationID=hrs_ProjectLocations.ID where hrs_ProjectLocations.ID=" & ddlLocations.SelectedValue & ""
            Dim ClsEmployees = New Clshrs_Employees(Page)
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
            Dim ClsEmployees = New Clshrs_Employees(Page)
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
    Private Function SavePart() As Boolean
        Dim StrMode As String = Request.QueryString.Item("Mode")
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Page)

        Try
            ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")

            If ClsProjectReserveDistribution.ID > 0 Then
                If Not AssignValue(ClsProjectReserveDistribution) Then
                    Exit Function
                End If
                ClsProjectReserveDistribution.Update("Code='" & txtCode.Text & "'")

            Else
                If Not AssignValue(ClsProjectReserveDistribution) Then
                    Exit Function
                End If
                ClsProjectReserveDistribution.Save()

            End If

            ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")

            clsMainOtherFields.CollectDataAndSave(value.Text, ClsProjectReserveDistribution.Table, ClsProjectReserveDistribution.ID)
            value.Text = ""
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function AssignValue(ByRef ClsProjectReserveDistribution As Clshrs_ProjectReserveDistribution) As Boolean
        Try
            With ClsProjectReserveDistribution
                .Code = txtCode.Text
                .TrxDate = CDate(txtDate.Text)
                .ProjectId = ddlProject.SelectedValue
                .LocationId = ddlLocations.SelectedValue
                .AttendShiftID = ddlshifts.SelectedValue
                .AttendTemplateID = ddlPlacementPlan.SelectedValue
                .ReserveNumber = CInt(txtNumber.Text)
                '.EngName = txtEngName.Text
                '.ArbName = txtArbName.Text
                '.ArbName4S = txtArbName.Text
                '.CityID = DdlCities.SelectedValue
                '.BranchID = DdlBranches.SelectedValue
            End With

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function GetValues(ByVal ClsProjectReserveDistribution As Clshrs_ProjectReserveDistribution) As Boolean
        Dim ClsCities As New Clssys_Cities(Page)
        Dim ClsBranches As New Clssys_Branches(Page)
        Dim ClsUser As New Clssys_Users(Page)
        Dim ClsCountries As New Clssys_Countries(Page)
        Dim StrMode As String = Request.QueryString.Item("Mode")
        Dim IntId As Integer = Request.QueryString.Item("ID")
        Try
            SetToolBarDefaults()
            With ClsProjectReserveDistribution
                txtCode.Text = .Code
                txtDate.Text = .TrxDate
                ddlProject.SelectedValue = .ProjectId
                ddlProject_SelectedIndexChanged(Nothing, Nothing)
                ddlLocations.SelectedValue = .LocationId
                ddlLocation_SelectedIndexChanged(Nothing, Nothing)
                ddlPlacementPlan.SelectedValue = .AttendTemplateID
                ddlPlacementPlan_SelectedIndexChanged(Nothing, Nothing)
                ddlshifts.SelectedValue = .AttendShiftID


                txtNumber.Text = .ReserveNumber




                'txtEngName.Text = .EngName
                'txtArbName.Text = .ArbName

                Dim item As New System.Web.UI.WebControls.ListItem()
                Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(.ConnectionString)
                'DdlBranches.Items.Clear()
                'DdlCities.Items.Clear()
                'ClsBranches.Find(" ID= " & IIf(IsNothing(.BranchID), 0, .BranchID))
                'ClsCities.Find(" ID= " & IIf(IsNothing(.CityID), 0, .CityID))
                'ClsBranches.GetDropDownList(DdlBranches, True)
                'ClsCities.GetDropDownList(DdlCities, False)



                If ClsUser.EngName = Nothing Then
                    lblRegUserValue.Text = ""
                Else
                    lblRegUserValue.Text = ClsUser.EngName
                End If
                'If Convert.ToDateTime(.RegDate).Date = Nothing Then
                lblRegDateValue.Text = ""
                'Else
                '    lblRegDateValue.Text = Convert.ToDateTime(.RegDate).Date
                'End If
                If .CancelDate = Nothing Then
                    lblCancelDateValue.Text = ""
                Else
                    lblCancelDateValue.Text = Convert.ToDateTime(.CancelDate).Date
                End If
                If Not .CancelDate = Nothing Then
                    ImageButton_Delete.Enabled = False
                Else
                    ImageButton_Delete.Enabled = True
                End If


                If (.ID > 0) Then
                    StrMode = "E"
                Else
                    StrMode = "N"
                End If
                SetToolBarPermission(Me, .ConnectionString, .DataBaseUserRelatedID, .GroupID, StrMode)
                SetToolBarRecordPermission(Me, .ConnectionString, .DataBaseUserRelatedID, .GroupID, .Table, .ID)
                If Not .CancelDate = Nothing Then
                    ImageButton_Delete.Enabled = False
                End If
                If Page.IsPostBack Then
                    CreateOtherFields(.ID)
                End If
            End With
            Return True
        Catch ex As Exception
        End Try
    End Function
    Public Function SetToolBarPermission(ByVal pgSender As System.Web.UI.Page, ByVal ConnectionString As String, ByVal UserID As Integer, ByVal GroupID As Integer, ByVal Mode As String) As Boolean
        Dim StrCommandStored As String
        Dim StrFormName As String
        Dim ObjDataSet As New Data.DataSet
        Try
            StrFormName = pgSender.Form.ID
            StrCommandStored = "hrs_GetFormsPermissions"
            ObjDataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ConnectionString, StrCommandStored, UserID, GroupID, StrFormName)
            If Venus.Shared.DataHandler.CheckValidDataObject(ObjDataSet) Then
                With ObjDataSet.Tables(0).Rows(0)
                    ImageButton_Delete.Enabled = .Item("AllowDelete")
                    ImageButton_Print.Enabled = .Item("AllowPrint")
                    Select Case Mode
                        Case "N", "R"
                            ImageButton_Save.Enabled = .Item("AllowAdd")
                            ImageButton_SaveN.Enabled = .Item("AllowAdd")
                            LinkButton_SaveN.Enabled = .Item("AllowAdd")
                        Case "E"
                            ImageButton_Save.Enabled = .Item("AllowEdit")
                            ImageButton_SaveN.Enabled = .Item("AllowEdit")
                            LinkButton_SaveN.Enabled = .Item("AllowAdd")
                    End Select
                End With
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function SetToolBarRecordPermission(ByVal pgSender As System.Web.UI.Page, ByVal ConnectionString As String, ByVal UserID As Integer, ByVal GroupID As Integer, ByVal StrTableName As String, ByVal RecordID As Integer) As Boolean
        Dim StrCommandStored As String
        Dim StrFormName As String
        Dim ObjDataSet As New Data.DataSet
        Dim ObjDataHandler As New Venus.Shared.DataHandler
        Try
            StrFormName = pgSender.Form.ID
            StrCommandStored = "hrs_GetRecordsPermissions"
            ObjDataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ConnectionString, StrCommandStored, UserID, GroupID, Replace(StrTableName, " ", ""), RecordID)
            If Venus.Shared.DataHandler.CheckValidDataObject(ObjDataSet) Then
                With ObjDataSet.Tables(0).Rows(0)

                    If ImageButton_Save.Enabled = True And .Item("CanEdit") = True Then
                        ImageButton_Save.Enabled = Not .Item("CanEdit")
                        ImageButton_SaveN.Enabled = Not .Item("CanEdit")
                        LinkButton_SaveN.Enabled = Not .Item("CanEdit")
                    End If

                    If ImageButton_Delete.Enabled = True And .Item("CanDelete") = True Then
                        ImageButton_Delete.Enabled = Not .Item("CanDelete")
                    End If

                    If ImageButton_Print.Enabled = True And .Item("CanPrint") = True Then
                        ImageButton_Print.Enabled = Not .Item("CanPrint")
                    End If
                End With
            End If

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Function SetToolbarSetting(ByVal ptrType As String, ByVal ClsClass As Object, ByVal intID As Integer) As Boolean
        Try
            Select Case ptrType
                Case "N", "R"
                    txtCode.Text = String.Empty
                    ImageButton_First.Visible = False
                    ImageButton_Back.Visible = False
                    ImageButton_Next.Visible = False
                    ImageButton_Last.Visible = False
                    ImageButton_Delete.Enabled = False
                    ImageButton_Properties.Visible = False
                    LinkButton_Properties.Visible = False
                    ImageButton_Remarks.Visible = False
                    LinkButton_Remarks.Visible = False

                Case "D"
                    ClsProjectReserveDistribution.Find("ID=" & intID)
                    GetValues(ClsProjectReserveDistribution)
                    txtCode.ReadOnly = True
                    ImageButton_Save.Visible = False
                    ImageButton_SaveN.Visible = False
                    LinkButton_SaveN.Visible = False
                Case "E"
                    ClsProjectReserveDistribution.Find("ID=" & intID)
                    GetValues(ClsProjectReserveDistribution)
                    txtCode.ReadOnly = True
                    ImageButton_Delete.Enabled = False
            End Select
        Catch ex As Exception
        End Try
    End Function
    Private Function SetScreenInformation(ByVal StrMode As String) As Boolean
        Dim SearchColumns As New Clssys_SearchsColumns(Page)
        Try
            With ClsProjectReserveDistribution
                Venus.Shared.Web.ClientSideActions.SetPageControlFocus(Me, .ConnectionString, "UltraWebTab1")
                Venus.Shared.Web.ClientSideActions.SetPageCompulsory(Me, .ConnectionString, DIV)
                Venus.Shared.Web.ClientSideActions.SetPageControlSecurity(Me, .ConnectionString, .DataBaseUserRelatedID, .GroupID)
                If StrMode = "N" Then
                    SetToolBarPermission(Me, .ConnectionString, .DataBaseUserRelatedID, .GroupID, StrMode)
                    ImageButton_Delete.Enabled = False
                End If
            End With
        Catch ex As Exception
        End Try
    End Function
    Private Function Setsetting(ByVal IntId As Integer) As Boolean
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        If IntId > 0 Then
            ClsProjectReserveDistribution.Find("ID=" & IntId)
            GetValues(ClsProjectReserveDistribution)
        End If
        Dim clsSearchsColumns As New Clssys_SearchsColumns(Page)
    End Function
    Private Function CheckCode() As Boolean
        Dim StrMode As String
        Dim IntId As Integer = Request.QueryString.Item("ID")
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        Dim ClsCountries As New Clssys_Countries(Page)
        Try
            ClsProjectReserveDistribution.Find("Code='" & txtCode.Text & "'")
            IntId = ClsProjectReserveDistribution.ID
            'txtEngName.Focus()
            If ClsProjectReserveDistribution.ID > 0 Then
                GetValues(ClsProjectReserveDistribution)
                StrMode = "E"
            Else
                If ClsProjectReserveDistribution.CheckRecordExistance(" Code='" & txtCode.Text & "'") Then
                    txtCode.Text = ""
                    txtCode.Focus()
                End If

                Clear()
                ImageButton_Delete.Enabled = False
                StrMode = "N"
                CreateOtherFields(0)
            End If
            SetToolBarDefaults()
            SetToolBarPermission(Me, ClsProjectReserveDistribution.ConnectionString, ClsProjectReserveDistribution.DataBaseUserRelatedID, ClsProjectReserveDistribution.GroupID, StrMode)
            SetToolBarRecordPermission(Me, ClsProjectReserveDistribution.ConnectionString, ClsProjectReserveDistribution.DataBaseUserRelatedID, ClsProjectReserveDistribution.GroupID, ClsProjectReserveDistribution.Table, IntId)
            If Not lblCancelDateValue.Text = "" Or IntId = 0 Then
                ImageButton_Delete.Enabled = False
            End If
        Catch ex As Exception
        End Try
    End Function
    Private Function SetToolBarDefaults() As Boolean
        ImageButton_Save.Enabled = True
        ImageButton_SaveN.Enabled = True
        LinkButton_SaveN.Enabled = True
        ImageButton_Delete.Enabled = True
        ImageButton_Print.Enabled = True
    End Function
    Private Function AfterOperation() As Boolean
        ClsProjectReserveDistribution.Clear()
        GetValues(ClsProjectReserveDistribution)
        ImageButton_Delete.Enabled = False
        Venus.Shared.Web.ClientSideActions.SetFocus(Page, txtCode, True)
        ClientScript.RegisterClientScriptBlock(ClientScript.GetType, "Load", "<script language=""javascript"">DoRefreshBack();</script>")
        If Page.IsPostBack Then
            UltraWebTab1.SelectedTabIndex = 0
        End If
        'Clear()
    End Function
    Private Function Clear() As Boolean
        'txtEngName.Text = String.Empty
        'txtArbName.Text = String.Empty
        'DdlBranches.SelectedIndex = 0
        'DdlCities.SelectedIndex = 0
        txtDate.Text = DateTime.Now.Date
        ddlProject.SelectedIndex = 0
        ddlLocations.SelectedIndex = 0
        ddlshifts.SelectedIndex = 0
        ddlPlacementPlan.SelectedIndex = -1
        txtNumber.Text = 0

        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        Dim MaxAppIDStr As String = "SELECT ISNULL(MAX(Code), 0) + 1 FROM hrs_ProjectReserveDistribution"
        Dim MaxAppointCode As Object = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteScalar(ClsProjectReserveDistribution.ConnectionString, Data.CommandType.Text, MaxAppIDStr)

        txtCode.Text = If(IsDBNull(MaxAppointCode), "1", MaxAppointCode.ToString())

        ImageButton_Delete.Enabled = False
        lblRegDateValue.Text = ""
        lblRegDateValue.Text = ""
        lblCancelDateValue.Text = ""
    End Function
    Private Sub LoadDataUpdateSchedules(ByVal formName As String)
        Dim controlName As String = String.Empty
        ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me.Page)
        ClsProjectReserveDistribution.Find(" code = '" & txtCode.Text & "'")
        Dim recordID As Integer = ClsProjectReserveDistribution.ID
        If (recordID > 0) Then
            Dim clsForms As New ClsSys_Forms(Page)
            clsForms.Find(" code = REPLACE('" & formName & "',' ','')")
            Dim clsFormsControls As New Clssys_FormsControls(Page)
            clsFormsControls.Find(" FormID=" & clsForms.ID)
            Dim tab As Data.DataTable = clsFormsControls.DataSet.Tables(0).Copy()
            For Each row As Data.DataRow In tab.Rows
                clsFormsControls.Find(" FormID=" & clsForms.ID & " And Name='" & row("Name") & "'")
                Dim sys_Fields As New Clssys_Fields(Page)
                sys_Fields.Find(" ID=" & clsFormsControls.FieldID)
                If (sys_Fields.FieldName.Trim() = "Code" Or sys_Fields.FieldName.Trim() = "Number" Or sys_Fields.FieldName.Trim() = "ID") Then
                    Continue For
                End If
                Dim currCtrl As Control = Me.FindControl(row("Name"))
                Dim bIsArabic As Boolean = IIf(IsDBNull(row("IsArabic")), False, row("IsArabic"))
                If (bIsArabic Or row("Name").ToString.ToLower.IndexOf("arb") > -1) And (TypeOf (currCtrl) Is TextBox) Then
                    CType(currCtrl, TextBox).Attributes.Add("onKeyPress", "LoadDataUpdateSchedulesForArabicText(e,'" & formName & "','" & row("Name") & "'," & recordID & ")")
                ElseIf (TypeOf (currCtrl) Is TextBox) Then
                    CType(currCtrl, TextBox).Attributes.Add("onKeyPress", "LoadDataUpdateSchedules(e,'" & formName & "','" & row("Name") & "'," & recordID & ")")
                ElseIf (TypeOf (currCtrl) Is Infragistics.WebUI.WebSchedule.WebDateChooser) Then
                    CType(currCtrl, Infragistics.WebUI.WebSchedule.WebDateChooser).Attributes.Add("onKeyPress", "LoadDataUpdateSchedules(e,'" & formName & "','" & row("Name") & "'," & recordID & ")")
                End If
            Next
        End If
    End Sub
    Private Function CreateOtherFields(ByVal IntRecordID As Integer)
        Dim dsOtherFields As New Data.DataSet
        Dim clsSysObjects As New Clssys_Objects(Me.Page)
        Dim clsOtherFieldsData As New clsSys_OtherFieldsData(Me.Page)
        clsMainOtherFields = New clsSys_MainOtherFields(Me.Page)
        If clsMainOtherFields.CheckOtherFieldsButton(Me.Page, ClsProjectReserveDistribution.Table) = True Then
            Dim StrTablename As String
            ClsProjectReserveDistribution = New Clshrs_ProjectReserveDistribution(Me)
            StrTablename = ClsProjectReserveDistribution.Table
            clsSysObjects.Find(" Code = REPLACE('" & StrTablename & "',' ' ,'')")
            Dim objDS As New Data.DataSet
            clsOtherFieldsData.Find(" sys_OtherFieldsData.RecordID = " & IntRecordID & " And Sys_OtherFields.ObjectID = " & clsSysObjects.ID & " And sys_OtherFields.CancelDate is Null ")
            objDS = clsOtherFieldsData.DataSet
            name.Text = ""
            realname.Text = ""
            If objDS.Tables(0).Rows.Count > 0 Then
                clsMainOtherFields.CreateOtherFieldsTabs(clsSysObjects.ID, dsOtherFields, UltraWebTab1, Me.name, Me.realname, "U", objDS, "Interfaces_frmRegions")
            Else
                clsMainOtherFields.CreateOtherFieldsTabs(clsSysObjects.ID, dsOtherFields, UltraWebTab1, Me.name, Me.realname, "A", objDS, "Interfaces_frmRegions")
            End If
        End If
    End Function

#End Region
End Class
