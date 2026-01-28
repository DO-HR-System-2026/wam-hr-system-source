Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource

Partial Class frmEmployeesContractsVacations
    Inherits MainPage

    Private clsContracts As Clshrs_Contracts
    Private ClsEmployees As Clshrs_Employees

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim IntEmpID As Integer = Request.QueryString.Item("EmpID")
        Dim IntContID As Integer = Request.QueryString.Item("ContID")
        ClsEmployees = New Clshrs_Employees(Page)
        Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployees.ConnectionString)

        ClsEmployees.Find("ID =" & IntEmpID)
        lblDescEmployeeCode.Text = ClsEmployees.Code
        lblDescEnglishName.Text = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteScalar(ClsEmployees.ConnectionString, Data.CommandType.Text, "Select dbo.fn_GetEmpName('" & ClsEmployees.Code & "'," & ObjNavigationHandler.SetLanguage(Page, "0/1") & ")")

        hdnLang.Value = ObjNavigationHandler.SetLanguage(Page, "0/1")

        If Not IsPostBack Then
            Dim IntValidContract As Integer
            Dim blnFound As Boolean = False
            clsContracts = New Clshrs_Contracts(Me.Page)

            clsContracts.Find(" Employeeid =" & IntEmpID)
            uwgContracts.DataSource = ClsContracts.DataSet.Tables(0).DefaultView
            uwgContracts.DataBind()
            For i As Integer = 0 To uwgContracts.Rows.Count - 1
                If i < uwgContracts.Rows.Count - 1 Then
                    uwgContracts.Rows(i).Cells.FromKey("EndDate").AllowEditing = Infragistics.WebUI.UltraWebGrid.AllowEditing.No
                End If
            Next i

            IntValidContract = ClsContracts.ContractValidatoinId(IntEmpID, Date.Now)
            For Each row As Infragistics.WebUI.UltraWebGrid.UltraGridRow In uwgContracts.Rows
                If (row.Cells(0).Value = IntValidContract) Then
                    row.Activate()
                    row.Activated = True
                    row.Selected = True
                    txtActivatedRowIndex.Value = row.Index
                    blnFound = True

                    Dim ClsEmployeeClasses As New Clshrs_EmployeeClasses(Page)
                    Dim ObjDs As New Data.DataSet

                    uwgVacationTypes.DataSource = ClsEmployeeClasses.GetAllVacationTypes()
                    uwgVacationTypes.DataBind()
                    If clsContracts.GetContractVacation(clsContracts.ID, Nothing, 1, ObjDs) Then
                        uwgVacationDetails.DataSource = ObjDs.Tables(0).DefaultView
                        uwgVacationDetails.DataBind()
                    Else
                        uwgVacationDetails.DataSource = ClsEmployeeClasses.GetEmployeeClassVacations(clsContracts.EmployeeClassID)
                        uwgVacationDetails.DataBind()
                    End If
                    uwgVacationTypes.DisplayLayout.ActiveRow = uwgVacationTypes.Rows(0)
                    uwgVacationTypes.Rows(0).Selected = True
                    hdnVacationTypeID.Value = uwgVacationTypes.Rows(0).Cells.FromKey("VacationTypeID").Value
                    HideDetailsRows(uwgVacationTypes.Rows(0).Cells.FromKey("VacationTypeID").Value)
                    Exit For
                End If

            Next
        End If
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnSave.Click
        Dim IntContID As Integer = Request.QueryString.Item("ContID")
        clsContracts = New Clshrs_Contracts(Me.Page)
        Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(clsContracts.ConnectionString)
        clsContracts.SetContractVacation(IntContID, uwgVacationDetails)
        For Each row As Infragistics.WebUI.UltraWebGrid.UltraGridRow In uwgContracts.Rows
            clsContracts = New Clshrs_Contracts(Me.Page)
            clsContracts.Find("ID = " & row.Cells.FromKey("ID").Value)
            If row.Cells.FromKey("EndDate").Text <> "" And clsContracts.StartDate > SetDate(row.Cells.FromKey("EndDate").Value, row.Cells.FromKey("EndDate").Value) Then
                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Me.Page, "Data Can't be saved ,  Invalid Contract Dates ! Check Entered Dates ! ")
                Exit Sub
            End If
            clsContracts.EndDate = SetDate(row.Cells.FromKey("EndDate").Value, row.Cells.FromKey("EndDate").Value)
            clsContracts.Update("ID = " & row.Cells.FromKey("ID").Value)
        Next
        Venus.Shared.Web.ClientSideActions.ClosePage(Page, ObjNavigationHandler.SetLanguage(Page, "Save Complete Successfully / تم الحفظ بنجاح"))
    End Sub
    Private Function SetDate(gData As Object, hDate As Object) As Date
        Try

            If Convert.ToString(gData) <> "" Then
                If ClsDataAcessLayer.IsGreg(gData) Then
                    Return ClsDataAcessLayer.FormatGreg(gData, "dd/MM/yyyy")
                Else
                    Return ClsDataAcessLayer.HijriToGreg(gData, "dd/MM/yyyy")
                End If
            ElseIf Convert.ToString(hDate) <> "" Then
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
    Protected Sub btnGetVacationDefault_Click(ByVal sender As Object, ByVal e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnGetVacationDefault.Click
        Dim IntContID As Integer = Request.QueryString.Item("ContID")
        Dim ClsEmployeeClasses As New Clshrs_EmployeeClasses(Page)

        clsContracts = New Clshrs_Contracts(Me.Page)
        clsContracts.Find(" ID = " & IntContID)

        uwgVacationDetails.DataSource = Nothing
        uwgVacationDetails.DataBind()
        uwgVacationDetails.DataSource = ClsEmployeeClasses.GetEmployeeClassAnnualVacations(clsContracts.EmployeeClassID)
        uwgVacationDetails.DataBind()
    End Sub
    Private Sub HideDetailsRows(ByVal intVacationTypeID As Integer)
        For Each row As Infragistics.WebUI.UltraWebGrid.UltraGridRow In uwgVacationDetails.Rows
            If row.Cells.FromKey("VacationTypeID").Value = intVacationTypeID Then
                row.Hidden = False
            Else
                row.Hidden = True
            End If
        Next
    End Sub
    Private Sub CreateEmptyRows(ByVal intNoOfrows As Integer)
        For i As Integer = 0 To intNoOfrows
            uwgVacationDetails.Rows.Add(New Infragistics.WebUI.UltraWebGrid.UltraGridRow())
        Next
    End Sub

End Class
