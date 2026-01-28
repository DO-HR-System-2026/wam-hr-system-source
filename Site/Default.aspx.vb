Imports OfficeWebUI
Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports Resources

Partial Class _Default
    Inherits MainPage
    Dim MenuHandler As Venus.Shared.Web.NavigationHandler

#Region "Define Constructors"
    Public ReadOnly Property MainManager() As Manager
        Get
            Return Me.Manager1
        End Get
    End Property
    Public ReadOnly Property MainRibbon() As OfficeRibbon
        Get
            Return Me.OfficeRibbon1
        End Get
    End Property
#End Region

    Protected Sub Default_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Manager1.AddInitScript("OfficeWebUI.Ribbon.ToggleOffRibbon();")
        If Context.User.Identity.Name.ToString() <> "" Then
            Dim _Sys_User As New Clssys_Users(New Page)
            _Sys_User.Find("ID = " & Convert.ToInt64(Context.User.Identity.Name.ToString()))
            Dim WelString As String = ""
            WelString = WelString & "<b>"
            WelString = WelString & IIf(ProfileCls.CurrentLanguage() = "Ar", "مرحبا بك </b> المستخدم الحالى : ", "Welcome </b> The Current User Is : ")

            Dim sysusers As New Clssys_Users(Me)
            sysusers.Find("ID = " & _Sys_User.ID)
            If Convert.ToInt32(sysusers.RelEmployee) > 0 Then
                Dim str As String = "select dbo.fn_GetEmpName(Code," & IIf(ProfileCls.CurrentLanguage() = "Ar", "1", "0") & ") AS FullName from hrs_Employees where ID = '" & sysusers.RelEmployee & "'"
                Dim clshrs As New Clshrs_Employees(Me)
                Dim dsEmployee As New Data.DataSet
                dsEmployee = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(clshrs.ConnectionString, Data.CommandType.Text, str)

                WelString = WelString & dsEmployee.Tables(0).Rows(0)(0).ToString()
            Else
                WelString = WelString & IIf(ProfileCls.CurrentLanguage() = "Ar", _Sys_User.ArbName, _Sys_User.EngName)
            End If
            WelString = WelString & "<br/>" & IIf(ProfileCls.CurrentLanguage() = "Ar", ProfileCls.RetCompany.ArbName, ProfileCls.RetCompany.EngName)
            Me.OfficeRibbon1.ExtraText = WelString
        End If
        Me.OfficeRibbon1.ApplicationMenuText = IIf(ProfileCls.CurrentLanguage() = "Ar", "الملف الشخصى والتنبيهات", "Personnel File & Notifications")
        Me.OfficeRibbon1.ApplicationMenuType = ApplicationMenuType.Backstage
        Me.RibbonContext1.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)

        Me.RibbonTab101.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Me.RibbonTab101.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "شريط المهام", "Task Bar")
        Me.RibbonGroup2.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Me.RibbonGroup2.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "لغة واجهة الاستخدام", "Interface Language")
        Me.RibbonGroup1.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Me.RibbonGroup1.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "نمط عرض الواجهة", "Interface Layout")
        Me.RibbonGroup3.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Me.RibbonGroup5.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Me.RibbonGroup5.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "تنسيق واجهة الاستخدام", "Interface Theme")

        Me.RibbonGroup4.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.LTR, DocumentDirection.RTL)

        LargeItem1.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        LargeItem2.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)

        LargeItem1.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "خروج", "Signout")
        LargeItem2.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "إخفاء<br/>شريط الأدوات", "Hide<br/>Ribbon")
        LargeItem5.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "واجهة<br/>مطوية", "Collapsed<br/>Layout")
        LargeItem6.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "واجهة<br/>ممدودة", "Expanded<br/>Layout")

        LargeItem5.ImageUrl = IIf(ProfileCls.CurrentLanguage() = "Ar", "Common/Images/HomeTB/expand.png", "Common/Images/HomeTB/collapse.png")
        LargeItem6.ImageUrl = IIf(ProfileCls.CurrentLanguage() = "Ar", "Common/Images/HomeTB/collapse.png", "Common/Images/HomeTB/expand.png")


        MediumItem1.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "واجهة إستخدام عربى", "Arabic Interface")
        MediumItem2.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "واجهة إستخدام إنجليزى", "English Interface")
        MediumItem3.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "تنسيق أزرق", "Blue Theme")
        MediumItem4.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "تنسيق فضى", "Silver Theme")

        Label2.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "الألة الحاسبة", "Calculator")
        Label3.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "محول التواريخ", "Dates Converter")

        Dim _WSArea As New Workspace.Area
        Dim _WSSection As New Workspace.Section
        Dim _WSItem As New Workspace.Item

        Dim Cls_DataAcessLayer As New ClsDataAcessLayer(Page)
        Dim ClsModules As New Clssys_Modules(Page)
        Dim ObjNavigationHandler = New Venus.Shared.Web.NavigationHandler(Cls_DataAcessLayer.ConnectionString)

        Dim DsModules As New Data.DataSet
        Dim ObjDataRow As Data.DataRow

        DsModules = ClsModules.GetAvilableModules(Cls_DataAcessLayer.DataBaseUserRelatedID, Cls_DataAcessLayer.GroupID)
        If DsModules.Tables(0).Rows.Count > 0 Then
            For Each ObjDataRow In DsModules.Tables(0).Rows
                _WSArea = New Workspace.Area
                _WSArea.ID = ObjDataRow("ID")
                _WSArea.Text = ObjDataRow(ObjNavigationHandler.SetLanguage(Me, "EngName/ArbName"))
                _WSArea.ImageUrl = "Common/Images/Modules/" & ObjDataRow("Code") & ".png"
                _WSArea.SortColor = Drawing.Color.Beige
                OfficeWorkspace1.LAreas.Add(_WSArea)

                _WSSection = New Workspace.Section
                _WSSection.Text = _WSArea.Text
                _WSSection.SortColor = Drawing.Color.Beige

                _WSArea.Sections.Add(_WSSection)

                MenuHandler = New Venus.Shared.Web.NavigationHandler(Cls_DataAcessLayer.ConnectionString)

                _WSItem = New Workspace.Item
                _WSItem.ID = _WSArea.ID
                If ObjDataRow("Code") <> "Rep" Then
                    _WSItem.TV = MenuHandler.LoadMenu(Me, ObjDataRow("ID"), Cls_DataAcessLayer.DataBaseUserRelatedID, Cls_DataAcessLayer.GroupID, False)
                Else
                    _WSItem.TV = MenuHandler.LoadMenu(Me, ObjDataRow("ID"), Cls_DataAcessLayer.DataBaseUserRelatedID, Cls_DataAcessLayer.GroupID, True)
                    _WSItem.TV = MenuHandler.LoadMenu(Me, ObjDataRow("ID"), Cls_DataAcessLayer.DataBaseUserRelatedID, Cls_DataAcessLayer.GroupID, True)
                End If

                _WSSection.Items.Add(_WSItem)
            Next

            Dim tb1 As New Infragistics.Web.UI.LayoutControls.ContentTabItem
            tb1.ContentUrl = "Pages/General/Dashboard.aspx"
            tb1.Text = IIf(ProfileCls.CurrentLanguage() = "Ar", "لوح المعلومات", "Dashboard")
            WebTab1.Tabs.Add(tb1)
        Else
            Manager1.AddInitScript("OfficeWebUI.Ribbon.ToggleOnBackstage(0);")
            Manager1.AddInitScript("OfficeWebUI.Workspace.LPanelHide();")
            Me.OfficeRibbon1.LockToBackstage = True
        End If

        'Add Notifications
        Dim jScript As String = ""
        If ProfileCls.CurrentLanguage() = "Ar" Then
            jScript = jScript & " <script>function generate(type, text) {var n = noty({text: text,type: type,dismissQueue: false,layout: 'topLeft',closeWith: ['click'],theme: 'relax',maxVisible: 100,animation: {open: 'animated bounceInLeft',close: 'animated bounceOutLeft',easing: 'swing',speed: 500}});console.log('html: ' + n.options.id);}"
            jScript = jScript & " function generateLogo() {"
            jScript = jScript & " generate('information', '<div> <i class=""fa fa-check text-success""></i> <div class=""activity"">Venus Web Hr System</br><a href=""http://www.dataocean.info/"" target=""_blank""><img src=""CompanyLogo.png"" style=""border-style: none"" /></a></br></br></div></div>');"
            jScript = jScript & " }"
        Else
            jScript = jScript & " <script>function generate(type, text) {var n = noty({text: text,type: type,dismissQueue: false,layout: 'topRight',closeWith: ['click'],theme: 'relax',maxVisible: 100,animation: {open: 'animated bounceInRight',close: 'animated bounceOutRight',easing: 'swing',speed: 500}});console.log('html: ' + n.options.id);}"
            jScript = jScript & " function generateLogo() {"
            jScript = jScript & " generate('information', '<div> <i class=""fa fa-check text-success""></i> <div class=""activity"">Venus Web Hr System</br><a href=""http://www.dataocean.info/"" target=""_blank""><img src=""CompanyLogo.png"" style=""border-style: none"" /></a></br></br></div></div>');"
            jScript = jScript & " }"
        End If
        jScript = jScript & " $(document).ready(function () {setTimeout(function () {generateLogo();}, 4000);});</script>"
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "Registered Script", jScript, False)
    End Sub
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Timer1_Tick(Nothing, Nothing)
        End If
    End Sub
    Protected Sub Default_PreInit(sender As Object, e As System.EventArgs) Handles Me.PreInit
        Manager1.DirectionMode = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
        Manager1.UITheme = IIf(ProfileCls.CurrentTheme().Contains("Blue") = True, OfficeWebUI.Theme.Office2010Blue, OfficeWebUI.Theme.Office2010Silver)
        OfficeRibbon1.ApplicationMenuDirection = IIf(ProfileCls.CurrentLanguage() = "Ar", DocumentDirection.RTL, DocumentDirection.LTR)
    End Sub
    Protected Sub Timer1_Tick(sender As Object, e As System.EventArgs) Handles Timer1.Tick
        Dim pws As New PoliciesWs
        If ProfileCls.CurrentLanguage = "Ar" Then
            MyMovingText.Attributes("direction") = "Right"
        Else
            MyMovingText.Attributes("direction") = "Left"
        End If
        Dim DT As Data.DataTable = pws.RetAnnounces()
        Label1.Text = ""
        For i As Integer = 0 To DT.Rows.Count - 1
            If Label1.Text <> "" Then
                Label1.Text += "&nbsp;&nbsp;<img src=""Common/Images/NewsImage.png"" >&nbsp;&nbsp;"
            End If
            Label1.Text += DT.Rows(i)(0)
        Next

        'Add Notifications
        Dim jScript As String = ""
        If ProfileCls.CurrentLanguage() = "Ar" Then
            jScript = jScript & " <script>function generateQueue(type, text) {var n = noty({text: text,type: type,dismissQueue: true,layout: 'topLeft',closeWith: ['click'],theme: 'relax',maxVisible: 100,animation: {open: 'animated bounceInLeft',close: 'animated bounceOutLeft',easing: 'swing',speed: 500}});console.log('html: ' + n.options.id);}"

            jScript = jScript & " function generateNotify() {"
            Dim ObjClsDocumentDetails As New Clssys_DocumentsInformations(Me.Page)
            DT = New System.Data.DataTable
            Dim clsForms As New ClsSys_Forms(Page)
            If clsForms.Find("Code='frmExpiredDocuments'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim doctype As New Clssys_DocumentsTypes(Me)
                    doctype.Find("RegComputerID > 0")
                    Dim DTdoctype As New System.Data.DataTable
                    DTdoctype = doctype.DataSet.Tables(0)
                    Dim strCntDoc As String = "0"
                    ' Rabie 15 - 10 - 2024

                    'For doc As Integer = 0 To DTdoctype.Rows.Count - 1
                    '    DT = ObjClsDocumentDetails.GetExpireDocuments("", "", "", DateTime.Now.AddYears(-50), DateTime.Now.AddDays(DTdoctype.Rows(doc)("RegComputerID")), 0, DTdoctype.Rows(doc)("Code")).Tables(0)
                    '    strCntDoc = Convert.ToInt32(strCntDoc) + DT.Rows.Count
                    'Next
                    If Convert.ToInt32(strCntDoc) > 0 Then
                        jScript = jScript & " generateQueue('error', '<div style=""text-align:right;""> <font size=""1""> تذكر أن هناك عدد " & strCntDoc & " تنبيه للوثائق المنتهية </br><a href=""#"" onclick=""javascript:parent.OpenTargetTab(4);"">للإطلاع عليها إضغط هنا</a></font></div>');"
                    End If
                End If
            End If
            If clsForms.Find("Code='frmProjectsExtra'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim clsprojects As New Clshrs_Projects(Me, "hrs_Projects")
                    If clsprojects.Find("isnull(IsLocked,0) = 1 and isnull(IsStoped,0) = 0 and EndDate >= dateadd(Day,30,getdate())") Then
                        jScript = jScript & " generateQueue('information', '<div style=""text-align:right;""> <font size=""1""> تذكر أن هناك عدد " & clsprojects.DataSet.Tables(0).Rows.Count & " عقود مشاريع قاربت على الانتهاء </br><a href=""#"" onclick=""javascript:parent.ShowReportProjectReportArb();"">للإطلاع عليها إضغط هنا</a></font></div>');"
                    End If
                End If
            End If
            If clsForms.Find("Code='frmEmployeesItems'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim ClsEmployeesItems As New Clshrs_EmployeesItems(Me)
                    If ClsEmployeesItems.Find("canceldate is null and isnull(IsConfirmed,0) = 0") Then
                        jScript = jScript & " generateQueue('information', '<div style=""text-align:right;""> <font size=""1""> تذكر أن هناك عدد " & ClsEmployeesItems.DataSet.Tables(0).Rows.Count & " تنقلات عهد موظفين غير معتمدة </br>للإطلاع عليها من نموذج عهد الموظفين</font></div>');"
                    End If
                End If
            End If
            Dim _Dwf_DocumentWorkFow As New ClsDwf_DocumentWorkFow(Me.Page)
            _Dwf_DocumentWorkFow.Find("PeopleID = " & ProfileCls.RetRefPeople() & " and Status = 0")
            DT = _Dwf_DocumentWorkFow.DataSet.Tables(0)
            Dim strCntWFAlert As String = "0"
            For i As Integer = 0 To DT.Rows.Count - 1
                _Dwf_DocumentWorkFow = New ClsDwf_DocumentWorkFow(Me.Page)
                _Dwf_DocumentWorkFow.Find("ID = " & DT.Rows(i)("ID"))
                Dim _sys_Forms As New ClsSys_Forms(Me.Page)
                _sys_Forms.Find("Code = 'Cus_" & _Dwf_DocumentWorkFow.DocumentID & "'")
                _sys_Forms.Code = "Cus_" & _Dwf_DocumentWorkFow.DocumentID
                Dim DT01 As System.Data.DataTable = _sys_Forms.DataSet.Tables(0)
                If DT.Rows.Count > 0 Then
                    strCntWFAlert = Convert.ToInt32(strCntWFAlert) + 1
                End If
            Next
            If Convert.ToInt32(strCntWFAlert) > 0 Then
                jScript = jScript & " generateQueue('error', '<div style=""text-align:right;""> <font size=""1""> تذكر أن هناك عدد " & strCntWFAlert & " تنبيه لمستندات فى نظام الدورات المستندية </br><a href=""#"" onclick=""javascript:parent.OpenTargetTab(2);"">للإطلاع عليها إضغط هنا</a></font></div>');"
            End If
            jScript = jScript & " }"
        Else
            jScript = jScript & " <script>function generateQueue(type, text) {var n = noty({text: text,type: type,dismissQueue: true,layout: 'topRight',closeWith: ['click'],theme: 'relax',maxVisible: 100,animation: {open: 'animated bounceInRight',close: 'animated bounceOutRight',easing: 'swing',speed: 500}});console.log('html: ' + n.options.id);}"

            jScript = jScript & " function generateNotify() {"
            Dim ObjClsDocumentDetails As New Clssys_DocumentsInformations(Me.Page)
            DT = New System.Data.DataTable
            Dim clsForms As New ClsSys_Forms(Page)
            If clsForms.Find("Code='frmExpiredDocuments'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim doctype As New Clssys_DocumentsTypes(Me)
                    doctype.Find("RegComputerID > 0")
                    Dim DTdoctype As New System.Data.DataTable
                    DTdoctype = doctype.DataSet.Tables(0)
                    Dim strCntDoc As String = "0"

                    'Rabie 15-10-2024

                    'For doc As Integer = 0 To DTdoctype.Rows.Count - 1

                    '    DT = ObjClsDocumentDetails.GetExpireDocuments("", "", "", DateTime.Now.AddYears(-50), DateTime.Now.AddDays(DTdoctype.Rows(doc)("RegComputerID")), 0, DTdoctype.Rows(doc)("Code")).Tables(0)
                    '    strCntDoc = Convert.ToInt32(strCntDoc) + DT.Rows.Count
                    'Next
                    If Convert.ToInt32(strCntDoc) > 0 Then
                        jScript = jScript & " generateQueue('error', '<div style=""text-align:left;""> <font size=""1"">Remember There Is " & strCntDoc & " Expired Documents Alert</br><a href=""#"" onclick=""javascript:parent.OpenTargetTab(4);"">To Display Click Here</a></font></div>');"
                    End If
                End If
            End If
            If clsForms.Find("Code='frmProjectsExtra'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim clsprojects As New Clshrs_Projects(Me, "hrs_Projects")
                    If clsprojects.Find("isnull(IsLocked,0) = 1 and isnull(IsStoped,0) = 0 and EndDate >= dateadd(Day,30,getdate())") Then
                        jScript = jScript & " generateQueue('information', '<div style=""text-align:left;""> <font size=""1"">Remember There Is " & clsprojects.DataSet.Tables(0).Rows.Count & " Nearly Expired Projects </br><a href=""#"" onclick=""javascript:parent.ShowReportProjectReportEng();"">To Display Click Here</a></font></div>');"
                    End If
                End If
            End If
            If clsForms.Find("Code='frmEmployeesItems'") Then
                Dim clsFormsPermissions As New ClsSys_FormsPermissions(Page)
                clsFormsPermissions.Find("FormID=" & clsForms.ID & " And UserID=" & clsForms.DataBaseUserRelatedID)
                If clsFormsPermissions.AllowView Then
                    Dim ClsEmployeesItems As New Clshrs_EmployeesItems(Me)
                    If ClsEmployeesItems.Find("canceldate is null and isnull(IsConfirmed,0) = 0") Then
                        jScript = jScript & " generateQueue('information', '<div style=""text-align:left;""> <font size=""1"">Remember There Is " & ClsEmployeesItems.DataSet.Tables(0).Rows.Count & " Un Confirmed Custody Transfeers </br><a href=""#"">To Display Visit Employees Custody Form</a></font></div>');"
                    End If
                End If
            End If
            Dim _Dwf_DocumentWorkFow As New ClsDwf_DocumentWorkFow(Me.Page)
            _Dwf_DocumentWorkFow.Find("PeopleID = " & ProfileCls.RetRefPeople() & " and Status = 0")
            DT = _Dwf_DocumentWorkFow.DataSet.Tables(0)
            Dim strCntWFAlert As String = "0"
            For i As Integer = 0 To DT.Rows.Count - 1
                _Dwf_DocumentWorkFow = New ClsDwf_DocumentWorkFow(Me.Page)
                _Dwf_DocumentWorkFow.Find("ID = " & DT.Rows(i)("ID"))
                Dim _sys_Forms As New ClsSys_Forms(Me.Page)
                _sys_Forms.Find("Code = 'Cus_" & _Dwf_DocumentWorkFow.DocumentID & "'")
                _sys_Forms.Code = "Cus_" & _Dwf_DocumentWorkFow.DocumentID
                Dim DT01 As System.Data.DataTable = _sys_Forms.DataSet.Tables(0)
                If DT.Rows.Count > 0 Then
                    strCntWFAlert = Convert.ToInt32(strCntWFAlert) + 1
                End If
            Next
            If Convert.ToInt32(strCntWFAlert) > 0 Then
                jScript = jScript & " generateQueue('error', '<div style=""text-align:left;""> <font size=""1"">Remember There Is " & strCntWFAlert & " Document From work flow</br><a href=""#"" onclick=""javascript:parent.OpenTargetTab(2);"">To Display Click Here</a></font></div>');"
            End If
            jScript = jScript & " }"
        End If
        jScript = jScript & " $(document).ready(function () {setTimeout(function () {generateNotify();}, 11000);});</script>"
        ScriptManager.RegisterStartupScript(UpdatePanel2, UpdatePanel2.GetType(), "Registered Script", jScript, False)
    End Sub
    Protected Sub MediumItem1_Click()
        Dim _Sys_User As New Clssys_Users(New Page)
        If _Sys_User.Find("ID = " & ProfileCls.RetUserID()) Then
            _Sys_User.InterfaceLang = "Ar"
            _Sys_User.InterfaceStyle = Page.Theme.Substring(0, Page.Theme.LastIndexOf("_")) & "_" & "Ar"
            _Sys_User.Update("ID = " & ProfileCls.RetUserID())
            ProfileCls.LoadProfile(_Sys_User.ID)
        Else
            HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey) = Convert.ToString("Ar")
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Page.Theme.Substring(0, Page.Theme.LastIndexOf("_")) & "_" & "Ar"
        End If

        Dim Cookie As New HttpCookie("LoginCookies")
        Cookie.Values(MetaData.SessionCurrentLanguageKey) = HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        Cookie.Values(MetaData.SessionCurrentThemeKey) = HttpContext.Current.Session(MetaData.SessionCurrentThemeKey).ToString()
        Cookie.Expires = DateTime.Now.AddYears(1)
        Response.Cookies.Add(Cookie)

        ' Old System Modifi
        Dim ObjWebHandler As New Venus.Shared.Web.WebHandler
        Dim CurLanguage As String = IIf(ProfileCls.CurrentLanguage() = "Ar", "ar-EG", "en-US")
        ObjWebHandler.SetCookies(Page, "Lang", CurLanguage, True)
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Response.Redirect(Request.Url.ToString())
    End Sub
    Protected Sub MediumItem2_Click()
        Dim _Sys_User As New Clssys_Users(New Page)
        If _Sys_User.Find("ID = " & ProfileCls.RetUserID()) Then
            _Sys_User.InterfaceLang = "En"
            _Sys_User.InterfaceStyle = Page.Theme.Substring(0, Page.Theme.LastIndexOf("_")) & "_" & "En"
            _Sys_User.Update("ID = " & ProfileCls.RetUserID())
            ProfileCls.LoadProfile(_Sys_User.ID)
        Else
            HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey) = Convert.ToString("En")
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Page.Theme.Substring(0, Page.Theme.LastIndexOf("_")) & "_" & "En"
        End If

        Dim Cookie As New HttpCookie("LoginCookies")
        Cookie.Values(MetaData.SessionCurrentLanguageKey) = HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        Cookie.Values(MetaData.SessionCurrentThemeKey) = HttpContext.Current.Session(MetaData.SessionCurrentThemeKey).ToString()
        Cookie.Expires = DateTime.Now.AddYears(1)
        Response.Cookies.Add(Cookie)

        ' Old System Modifi
        Dim ObjWebHandler As New Venus.Shared.Web.WebHandler
        Dim CurLanguage As String = IIf(ProfileCls.CurrentLanguage() = "Ar", "ar-EG", "en-US")
        ObjWebHandler.SetCookies(Page, "Lang", CurLanguage, True)
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Response.Redirect(Request.Url.ToString())
    End Sub
    Protected Sub MediumItem3_Click()
        Dim _Sys_User As New Clssys_Users(New Page)
        If _Sys_User.Find("ID = " & ProfileCls.RetUserID()) Then
            _Sys_User.InterfaceStyle = Convert.ToString("Blue") & "_" & _Sys_User.InterfaceLang
            _Sys_User.Update("ID = " & ProfileCls.RetUserID())
            ProfileCls.LoadProfile(_Sys_User.ID)
        Else
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Convert.ToString("Blue") & "_" & HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        End If

        Dim Cookie As New HttpCookie("LoginCookies")
        Cookie.Values(MetaData.SessionCurrentLanguageKey) = HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        Cookie.Values(MetaData.SessionCurrentThemeKey) = HttpContext.Current.Session(MetaData.SessionCurrentThemeKey).ToString()
        Cookie.Expires = DateTime.Now.AddYears(1)
        Response.Cookies.Add(Cookie)

        Response.Redirect(Request.Url.ToString())
    End Sub
    Protected Sub MediumItem4_Click()
        Dim _Sys_User As New Clssys_Users(New Page)
        If _Sys_User.Find("ID = " & ProfileCls.RetUserID()) Then
            _Sys_User.InterfaceStyle = Convert.ToString("Silver") & "_" & _Sys_User.InterfaceLang
            _Sys_User.Update("ID = " & ProfileCls.RetUserID())
            ProfileCls.LoadProfile(_Sys_User.ID)
        Else
            HttpContext.Current.Session(MetaData.SessionCurrentThemeKey) = Convert.ToString("Silver") & "_" & HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        End If

        Dim Cookie As New HttpCookie("LoginCookies")
        Cookie.Values(MetaData.SessionCurrentLanguageKey) = HttpContext.Current.Session(MetaData.SessionCurrentLanguageKey).ToString()
        Cookie.Values(MetaData.SessionCurrentThemeKey) = HttpContext.Current.Session(MetaData.SessionCurrentThemeKey).ToString()
        Cookie.Expires = DateTime.Now.AddYears(1)
        Response.Cookies.Add(Cookie)

        Response.Redirect(Request.Url.ToString())
    End Sub
    Private Function SetDate(gData As Object, hDate As Object) As Date
        Try
            If gData <> "  /  /    " Then
                If ClsDataAcessLayer.IsGreg(gData) Then
                    Return ClsDataAcessLayer.FormatGreg(gData, "dd/MM/yyyy")
                Else
                    Return ClsDataAcessLayer.HijriToGreg(gData, "dd/MM/yyyy")
                End If
            ElseIf hDate <> "  /  /    " Then
                If ClsDataAcessLayer.IsHijri(hDate) Then
                    Return ClsDataAcessLayer.HijriToGreg(hDate, "dd/MM/yyyy")
                Else
                    Return ClsDataAcessLayer.FormatGreg(hDate, "dd/MM/yyyy")
                End If
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Protected Sub Button2_Click(sender As Object, e As System.EventArgs) Handles Button2.Click
        txtHDate.Value = ClsDataAcessLayer.GregToHijri(SetDate(txtGDate.Text, "  /  /    "), "ddMMyyyy")
    End Sub

    Protected Sub Button3_Click(sender As Object, e As System.EventArgs) Handles Button3.Click
        txtGDate.Value = ClsDataAcessLayer.HijriToGreg(SetDate("  /  /    ", txtHDate.Text), "ddMMyyyy")
    End Sub

End Class
