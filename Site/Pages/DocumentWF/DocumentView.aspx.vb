Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource

Partial Class DocumentView
    Inherits MainPage
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            If Page.Request.QueryString("DocumentID") <> Nothing Then
                Dim _Dwf_Document As New ClsDwf_Documents(Me.Page)
                _Dwf_Document.Find("ID = " & Page.Request.QueryString("DocumentID"))
                If _Dwf_Document.ApplyWorkFlow = True Then
                    TBHEADER.Visible = False
                    TBHEADERWF.Visible = True
                    HiddenField_WFStage.Value = "1"
                    If Page.Request.QueryString("Stage") <> Nothing And Page.Request.QueryString("TrnsID") <> Nothing And Page.Request.QueryString("WF") <> Nothing Then
                        HiddenField_WFStage.Value = HiddenField_WFStage.Value & ";" & Page.Request.QueryString("Stage") & ";" & Page.Request.QueryString("TrnsID") & ";" & Page.Request.QueryString("WF")
                    End If
                    TBHEADERWF.Style("background-image") = IIf(ProfileCls.CurrentTheme().Contains("Blue") = True, "url('../../Common/Images/BlueHeader.png');", "url('../../Common/Images/SilverHeader.png');")
                Else
                    TBHEADERWF.Visible = False
                    TBHEADER.Visible = True
                    HiddenField_WFStage.Value = "0"
                    TBHEADER.Style("background-image") = IIf(ProfileCls.CurrentTheme().Contains("Blue") = True, "url('../../Common/Images/BlueHeader.png');", "url('../../Common/Images/SilverHeader.png');")
                End If
                HiddenField_Lang.Value = IIf(ProfileCls.CurrentLanguage() = "Ar", "Ar", "En")
            End If
            Dim _Clshrs_Positions As New Clshrs_Positions(Page)
            Dim StrCommand As String = "select ID,isnull((isnull(ArbName,'') + ' ' + isnull(FamilyArbName,'') + ' ' + isnull(FatherArbName,'') + ' ' + isnull(GrandArbName,'')) , (isnull(EngName,'') + ' ' + isnull(FamilyEngName,'') + ' ' + isnull(FatherEngName,'') + ' ' + isnull(GrandEngName,''))) AS ArbName ," & _
                                       "isnull((isnull(EngName,'') + ' ' + isnull(FamilyEngName,'') + ' ' + isnull(FatherEngName,'') + ' ' + isnull(GrandEngName,'')),(isnull(ArbName,'') + ' ' + isnull(FamilyArbName,'') + ' ' + isnull(FatherArbName,'') + ' ' + isnull(GrandArbName,''))) AS EngName " & _
                                       "from hrs_Employees where CancelDate is null and ExcludeDate is null"
            Dim EmployeeDataset As New Data.DataSet
            EmployeeDataset = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(_Clshrs_Positions.ConnectionString, System.Data.CommandType.Text, StrCommand)
            RetDropDownList(Me.DropDownList_Employee, EmployeeDataset.Tables(0), "ID", IIf(ProfileCls.CurrentLanguage() = "Ar", "ArbName", "EngName")).DataBind()
            RetDropDownList(Me.DropDownList_PeopleNotify, EmployeeDataset.Tables(0), "ID", IIf(ProfileCls.CurrentLanguage() = "Ar", "ArbName", "EngName")).DataBind()
            For i As Integer = 0 To EmployeeDataset.Tables(0).Rows.Count - 1
                Try
                    UWG_Peoples.DisplayLayout.Bands(0).Columns(0).ValueList.ValueListItems.Add(EmployeeDataset.Tables(0).Rows(i)("ID"), EmployeeDataset.Tables(0).Rows(i)(IIf(ProfileCls.CurrentLanguage() = "Ar", "ArbName", "EngName")))
                    UWG_PeoplrNotify.DisplayLayout.Bands(0).Columns(0).ValueList.ValueListItems.Add(EmployeeDataset.Tables(0).Rows(i)("ID"), EmployeeDataset.Tables(0).Rows(i)(IIf(ProfileCls.CurrentLanguage() = "Ar", "ArbName", "EngName")))
                Catch ex As Exception
                    Continue For
                End Try
            Next
            Dim _Syscompany As New Clssys_Companies(Me.Page)
            _Syscompany = ProfileCls.RetCompany()
            If _Syscompany.IsHigry = True Then
                HiddenField_Cal.Value = "1"
            Else
                HiddenField_Cal.Value = "0"
            End If
        End If
    End Sub
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim s As String = ""
        If Request.QueryString.Count > 5 Then
            TBHEADERWF.Visible = False
            TBHEADER.Visible = False
            HiddenField1.Value = 0
        Else
            HiddenField1.Value = 1
        End If
    End Sub
    Public Shared Function RetDropDownList(ByRef DDL As DropDownList, ByRef DT As System.Data.DataTable, ByVal valueMember As String, ByVal DisMember As String) As DropDownList
        DDL.DataSource = DT
        DDL.DataValueField = valueMember
        DDL.DataTextField = DisMember
        Return (DDL)
    End Function
End Class
