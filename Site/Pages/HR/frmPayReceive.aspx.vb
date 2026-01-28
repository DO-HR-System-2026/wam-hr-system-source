Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource

Partial Class frmPayReceive
    Inherits MainPage

#Region "Public Decleration"

    Private ClsEmployeesPayability As Clshrs_EmployeesPayability

#End Region

#Region "Protected Sub"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ObjDataHandler As New Venus.Shared.DataHandler
        Dim StrMode As String = Request.QueryString.Item("Mode")
        Dim IntId As Integer = Request.QueryString.Item("ID")
        Dim StrSerial As String = String.Empty
        ClsEmployeesPayability = New Clshrs_EmployeesPayability(Me.Page)
        If Not IsPostBack Then
            Dim clsMainCountry As New Clssys_Countries(Page)
            Dim clsMainCurrency As New ClsSys_Currencies(Page)
            clsMainCountry.Find(" IsMainCountries = 1 ")
            If clsMainCountry.ID > 0 Then
                clsMainCurrency.Find(" ID=" & clsMainCountry.CurrencyID)
                If Not IsNothing(clsMainCurrency.NoDecimalPlaces) Then
                    uwgBenetitTemplet.Columns(2).Format = clsMainCurrency.GetFormatOfDecimalPlaces(uwgBenetitTemplet.Columns(2).Format, clsMainCurrency.NoDecimalPlaces)
                    uwgBenetitTemplet.Columns(3).Format = clsMainCurrency.GetFormatOfDecimalPlaces(uwgBenetitTemplet.Columns(3).Format, clsMainCurrency.NoDecimalPlaces)
                    uwgBenetitTemplet.Columns(4).Format = clsMainCurrency.GetFormatOfDecimalPlaces(uwgBenetitTemplet.Columns(4).Format, clsMainCurrency.NoDecimalPlaces)
                    txtSettlementAmont.MinDecimalPlaces = clsMainCurrency.NoDecimalPlaces
                    lblTransVal.MinDecimalPlaces = clsMainCurrency.NoDecimalPlaces
                End If
            End If

            ClsEmployeesPayability.Find("ID=" & IntId)
            GetValues(ClsEmployeesPayability)
        End If
        txtSettlementAmont.Attributes.Add("onBlur", "CloseSettlementAmont();")
        Venus.Shared.Web.ClientSideActions.SetFocus(Page, txtSettlementAmont)
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnSave.Click
        Try

            ClsEmployeesPayability = New Clshrs_EmployeesPayability(Page)
            Dim ObjNavigationHandler As New Venus.Shared.Web.NavigationHandler(ClsEmployeesPayability.ConnectionString)
            Dim ClsEmployeesPayabilitySattelment As New Clshrs_EmployeesPayabilitySchedulesSettlement(Page)
            ClsEmployeesPayabilitySattelment.mGrid = uwgBenetitTemplet
            ClsEmployeesPayabilitySattelment.SaveSatellment()
            'SetReturnback()
            Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ObjNavigationHandler.SetLanguage(Page, " Save Done /تم الحفظ"))

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub btnDelete_Click(sender As Object, e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnDelete.Click
        Venus.Shared.Web.ClientSideActions.ClosePage(Page)
    End Sub
    Protected Sub uwgBenetitTemplet_InitializeRow(ByVal sender As Object, ByVal e As Infragistics.WebUI.UltraWebGrid.RowEventArgs) Handles uwgBenetitTemplet.InitializeRow
        '-------------------------------0257 MODIFIED-----------------------------------------
        Dim clsCompanies As New Clssys_Companies(Page)
        clsCompanies.Find("ID = " & clsCompanies.MainCompanyID)
        Dim ClsGHCalender As New Clssys_GHCalendar(Page)
        '-------------------------------=============-----------------------------------------
        Dim startDate As Date = e.Row.Cells(1).Value

        '-------------------------------0257 MODIFIED-----------------------------------------
        Dim mDataHandler As New Venus.Shared.DataHandler
        If clsCompanies.IsHigry Then
            startDate = mDataHandler.DataValue_In(ClsGHCalender.GetRelativeDate(startDate, ClsGHCalender.DateType.Hijri, ClsGHCalender.Directions.Output), System.Data.SqlDbType.DateTime)
        Else
            startDate = mDataHandler.DataValue_In(ClsGHCalender.GetRelativeDate(startDate, ClsGHCalender.DateType.Gregorian, ClsGHCalender.Directions.Output), System.Data.SqlDbType.DateTime)
        End If
        '-------------------------------=============-----------------------------------------
        e.Row.Cells(1).Value = startDate

    End Sub
    Protected Sub WebImageButton_Up_Click(ByVal sender As Object, ByVal e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles WebImageButton_Up.Click
        ShiftLoans(-1)
    End Sub
    Protected Sub WebImageButton_Down_Click(ByVal sender As Object, ByVal e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles WebImageButton_Down.Click
        ShiftLoans(1)
    End Sub
#End Region

#Region "Private Function"
    Public Function GetValues(ByRef ClsEmployeesPayability As Clshrs_EmployeesPayability) As Boolean
        Dim ClsTransactionTypes As New Clshrs_TransactionsTypes(Page)
        Dim ClsEmployee As New Clshrs_Employees(Page)
        Dim ClsNationality As New ClsBasicFiles(Page, "sys_Nationalities")
        Dim ClsEmploueesPayabilitySchedules As New Clshrs_EmployeesPayabilitySchedules(Page)
        Try
            With ClsEmployeesPayability
                If ClsEmployee.Find("ID=" & IIf(.EmployeeID Is Nothing, 0, .EmployeeID)) Then
                    lblDescEnglishName.Text = ClsEmployee.Name
                    lblDescEmployeeCode.Text = ClsEmployee.Code
                End If
                lblDescLoanCode.Text = .Number
                lblDescTransD.Text = .TransactionDate
                lblTransVal.Text = .GetTransactionAmount(.ID) - .GetSettlementsAmount(.ID)
                txtSettlementAmont.Text = .GetInstalmentAmountNotPaid(.ID)
                If ClsEmploueesPayabilitySchedules.FindPayments("EmployeePayabilityId=" & IIf(.ID Is Nothing, 0, .ID) & " and hrs_EmployeesPayabilitiesSchedules.dueAmount - IsNull((Select Sum(Amount) From hrs_EmployeesPayabilitiesSchedulesSettlement Where hrs_EmployeesPayabilitiesSchedulesSettlement.EmployeePayabilityScheduleID=hrs_EmployeesPayabilitiesSchedules.id),0) > 0") Then
                    uwgBenetitTemplet.DataSource = ClsEmploueesPayabilitySchedules.DataSet.Tables(0)
                    uwgBenetitTemplet.DataBind()
                End If
            End With
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub ShiftLoans(ByVal Add As Integer)
        Dim ClsEmploueesPayabilitySchedules As New Clshrs_EmployeesPayabilitySchedules(Page)
        Dim IntId As Integer = Request.QueryString.Item("ID")
        ClsEmployeesPayability.Find("ID=" & IntId)
        ClsEmploueesPayabilitySchedules.FindPayments("EmployeePayabilityId=" & IIf(ClsEmployeesPayability.ID Is Nothing, 0, ClsEmployeesPayability.ID) & " and hrs_EmployeesPayabilitiesSchedules.dueAmount - IsNull((Select Sum(Amount) From hrs_EmployeesPayabilitiesSchedulesSettlement Where hrs_EmployeesPayabilitiesSchedulesSettlement.EmployeePayabilityScheduleID=hrs_EmployeesPayabilitiesSchedules.id),0) > 0")
        Dim Dt1 As Data.DataTable = ClsEmploueesPayabilitySchedules.DataSet.Tables(0)
        For i As Integer = 0 To Dt1.Rows.Count - 1
            ClsEmploueesPayabilitySchedules.Find("ID = " & Dt1.Rows(i)("ID").ToString())
            ClsEmploueesPayabilitySchedules.DueDate = Convert.ToDateTime(ClsEmploueesPayabilitySchedules.DueDate).AddMonths(Add)
            ClsEmploueesPayabilitySchedules.Update("ID = " & Dt1.Rows(i)("ID").ToString())
        Next i
        uwgBenetitTemplet.DataSource = Nothing
        uwgBenetitTemplet.DataBind()
        GetValues(ClsEmployeesPayability)
    End Sub
#End Region


End Class
