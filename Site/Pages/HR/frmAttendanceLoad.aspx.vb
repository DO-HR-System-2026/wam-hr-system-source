Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Imports System.IO
Imports System.Data.OleDb


Partial Class Interfaces_frmAttendanceLoad
    Inherits System.Web.UI.Page

#Region "Public Decleration"
    Dim mErrorHandler As Venus.Shared.ErrorsHandler
    Dim clsMainOtherFields As clsSys_MainOtherFields
    Dim AttendanceTransactions As ClsAtt_AttendTransactions
    Dim ClsEmployee As Clshrs_Employees
    Dim ClsContracts As Clshrs_Contracts
    Dim ClsEmployeeClasses As Clshrs_EmployeeClasses
    Dim ClsEmployeesClassesCalenderSet As Clshrs_EmployeesClassesCalenderSet
    Dim ClsEmployeesClassesCalender As Clshrs_EmployeesClassCalander
#End Region

#Region "Protected Sub"

    Protected Overrides Sub InitializeCulture()
        Dim WebHandler As New Venus.Shared.Web.WebHandler
        Dim StrLanguage As String = String.Empty
        WebHandler.GetCookies(Page, "Lang", StrLanguage)
        Dim _culture As String = StrLanguage
        If (_culture <> "Auto") Then
            Dim ci As New System.Globalization.CultureInfo(_culture)
            Dim StrDateFormat As String = System.Configuration.ConfigurationManager.AppSettings("DATEFORMAT")
            Dim myDateTimePatterns() As String = {StrDateFormat, StrDateFormat}
            Dim DateTimeFormat As New System.Globalization.DateTimeFormatInfo
            DateTimeFormat = ci.DateTimeFormat
            DateTimeFormat.SetAllDateTimePatterns(myDateTimePatterns, "d"c)
            System.Threading.Thread.CurrentThread.CurrentCulture = ci
            System.Threading.Thread.CurrentThread.CurrentUICulture = ci
        End If
        MyBase.InitializeCulture()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim clsProjects As New Clshrs_Projects(Page, "hrs_Projects")
        Dim ClsWebHandler As New Venus.Shared.Web.WebHandler
        Dim ClsNavigationHandler As New Venus.Shared.Web.NavigationHandler(clsProjects.ConnectionString)
        If Not IsPostBack Then
            clsProjects.GetDropDownList(DropDownList2, True)
            DropDownList3.SelectedValue = DateTime.Now.Year
        End If
    End Sub

#End Region

    Private Function CheckTime(ByVal mTime As String) As Date
        If mTime.Length = 0 Then
            Return Nothing
        Else
            Return Convert.ToDateTime(mTime).ToString("HH:mm")
        End If
    End Function
    Private Function RetDayNumber(ByVal TrnsDate As DateTime) As Integer
        Dim DayNumber As Integer = 0
        Dim Dayidx As Integer = TrnsDate.DayOfWeek
        If Dayidx = 0 Then
            DayNumber = 1
        ElseIf Dayidx = 1 Then
            DayNumber = 2
        ElseIf Dayidx = 2 Then
            DayNumber = 3
        ElseIf Dayidx = 3 Then
            DayNumber = 4
        ElseIf Dayidx = 4 Then
            DayNumber = 5
        ElseIf Dayidx = 5 Then
            DayNumber = 6
        ElseIf Dayidx = 6 Then
            DayNumber = 7
        End If
        Return DayNumber
    End Function
    Enum FileType
        Excel = 0
        Majed_CSV = 1
        NMK_Excel = 2
        Elkhiriji_Excel = 3
        Carlo = 4
        ExcelTotal = 5
    End Enum
    Private Const BaseDate As DateTime = #1/1/1900#
    Private Const BaseDays As Integer = 36525
    Public Function ToFileDateTime(ByVal value As DateTime) As Integer
        Dim ts As TimeSpan = value.Date.Subtract(BaseDate)
        Return CInt(ts.TotalDays) + BaseDays
    End Function
    Public Function FromFileDateTime(ByVal days As Integer) As DateTime
        Return BaseDate.AddDays(days)
    End Function
    Private Function LoadAttendFile(ByVal Type As FileType) As Boolean
        Dim clsDAL As New ClsDataAcessLayer(Page)
        Dim objNav As New Venus.Shared.Web.NavigationHandler(clsDAL.ConnectionString)
        Dim ingr = 1
        Try
            Dim AttendanceTransactions As New ClsAtt_AttendTransactions(Page)
            ClsEmployee = New Clshrs_Employees(Page)
            ClsContracts = New Clshrs_Contracts(Page)
            ClsEmployeeClasses = New Clshrs_EmployeeClasses(Page)
            Dim clsProject As New Clshrs_Projects(Page, "hrs_Projects")
            Dim strFileName As String = FileUpload1.FileName
            Dim fileExt As String
            Dim dwlPath As String = Request.PhysicalApplicationPath & "AttendFolder"
            Dim strFinalPath As String = String.Empty
            If strFileName.Trim <> String.Empty Then
                fileExt = System.IO.Path.GetExtension(strFileName).ToLower()
                If (fileExt.ToLower = ".xls" Or fileExt.ToLower = ".xlsx" Or fileExt.ToLower = ".txt" Or fileExt.ToLower = ".csv") Then
                    If Not Directory.Exists(dwlPath) Then Directory.CreateDirectory(dwlPath)
                    Dim DisFile As String = DateTime.Now.ToString("ddMMyyyyHHmmss") & "_" & strFileName
                    FileUpload1.SaveAs(dwlPath & "\" & DisFile)
                    strFinalPath = dwlPath & "\" & DisFile
                    Dim dsResult As New Data.DataSet
                    If Type = FileType.Excel Or Type = FileType.NMK_Excel Or Type = FileType.Elkhiriji_Excel Or Type = FileType.Carlo Or FileType.ExcelTotal Then
                        Dim oledbConn As New OleDbConnection()
                        If fileExt = ".xls" Then
                            oledbConn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & strFinalPath & ";Extended Properties=""Excel 8.0;HDR=Yes;IMEX=1"""
                        ElseIf fileExt = ".xlsx" Then
                            oledbConn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & strFinalPath & ";Extended Properties=""Excel 12.0;HDR=Yes;IMEX=1"""
                        End If
                        oledbConn.Open()
                        Dim cmd As New OleDbCommand()
                        cmd.CommandType = System.Data.CommandType.Text
                        Dim oleda As New OleDbDataAdapter()
                        Dim dt As Data.DataTable = oledbConn.GetOleDbSchemaTable(System.Data.OleDb.OleDbSchemaGuid.Tables, Nothing)
                        Dim workSheetName As String = DirectCast(dt.Rows(0)("TABLE_NAME"), String)
                        cmd.Connection = oledbConn
                        cmd.CommandType = Data.CommandType.Text
                        cmd.CommandText = "SELECT * FROM [Sheet1$]"
                        oleda = New OleDbDataAdapter(cmd)
                        oleda.Fill(dsResult)
                        oledbConn.Close()
                    End If
                    Select Case Type
                        Case FileType.Excel
                            dsResult.Tables(0).Columns(0).ColumnName = "ID"
                            For Each Row As Data.DataRow In dsResult.Tables(0).Rows
                                Try
                                    ingr = ingr + 1
                                    'Dim Date AS String = 
                                    Dim Datestr As String = Row("DATE")
                                    Dim commandString = ""
                                    If ClsDataAcessLayer.IsHijri(Row("DATE")) Then
                                        Datestr = ClsDataAcessLayer.HijriToGreg(Row("DATE"), "dd/MM/yyyy")
                                        commandString = "select CONVERT(VARCHAR(10),'" & Datestr & "'),"
                                    ElseIf ClsDataAcessLayer.IsGreg(Row("DATE")) Then
                                        Datestr = Row("DATE")
                                        commandString = "select CONVERT(VARCHAR(10),'" & Datestr & "'),"
                                    End If
                                    Dim chcint As Integer
                                    If Convert.ToString(Row("IN")) <> "" And Convert.ToString(Row("IN")) <> "0" Then
                                        commandString = commandString & "CONVERT(VARCHAR(5), cast(CAST(cast(cast('" & Convert.ToDateTime(Convert.ToString(IIf(Integer.TryParse(Row("IN"), chcint), Row("IN") & ":00", Row("IN"))).Replace("’", " AM ").Replace("„", " PM ").Replace(".", ":")).ToString("HH:mm") & "' as datetime) as time) AS smalldatetime) as time)),"
                                    Else
                                        commandString = commandString & "CONVERT(VARCHAR(5), cast(CAST(cast(cast(0 as datetime) as time) AS smalldatetime) as time)),"
                                    End If

                                    If Convert.ToString(Row("OUT")) <> "" And Convert.ToString(Row("OUT")) <> "0" Then
                                        commandString = commandString & "CONVERT(VARCHAR(5), cast(CAST(cast(cast('" & Convert.ToDateTime(Convert.ToString(IIf(Integer.TryParse(Row("OUT"), chcint), Row("OUT") & ":00", Row("OUT"))).Replace("’", " AM ").Replace("„", " PM ").Replace(".", ":")).ToString("HH:mm") & "' as datetime) as time) AS smalldatetime) as time))"
                                    Else
                                        commandString = commandString & "CONVERT(VARCHAR(5), cast(CAST(cast(cast(0 as datetime) as time) AS smalldatetime) as time))"
                                    End If

                                    Dim ConverSrc As Data.DataSet = Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteDataset(ClsEmployee.ConnectionString, System.Data.CommandType.Text, commandString)
                                    ClsEmployee = New Clshrs_Employees(Page)
                                    If GetEmployee(Row("ID").ToString, ClsEmployee) Then
                                        Dim ProjID As String = "0"
                                        If ClsEmployee.ID <> 0 Then
                                            If DropDownList2.SelectedValue = 0 Then
                                                Try
                                                    ProjID = Row("Project").ToString()
                                                    clsProject.Find(" Code='" & ProjID & "'")
                                                    ProjID = clsProject.ID
                                                Catch ex As Exception
                                                    ProjID = ClsEmployeeClasses.DefaultProjectID
                                                End Try
                                                If ProjID = "0" Then
                                                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, _
                                                    objNav.SetLanguage(Page, "Select Project/«Œ — «·„‘—Ê⁄"))
                                                    Return False
                                                End If
                                            Else
                                                ProjID = DropDownList2.SelectedValue
                                            End If
                                            AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                            AttendanceTransactions.TrnsDatetime = CDate(ConverSrc.Tables(0).Rows(0)(0))
                                            AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                            AttendanceTransactions.ProjectID = ProjID
                                            If Convert.ToString(Row("IN")) <> "" Then
                                                AttendanceTransactions.TimeIn = ConverSrc.Tables(0).Rows(0)(1)
                                            End If
                                            If Convert.ToString(Row("OUT")) <> "" Then
                                                AttendanceTransactions.TimeOut = ConverSrc.Tables(0).Rows(0)(2)
                                            End If
                                            AttendanceTransactions.TotalHours = 0
                                            If Convert.ToString(Row("IN")) <> "" And Convert.ToString(Row("OUT")) <> "" Then
                                                If (Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(2)) < Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(1))) Then
                                                    AttendanceTransactions.TotalHours = (Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(2)).AddDays(1) - Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(1))).TotalHours
                                                Else
                                                    AttendanceTransactions.TotalHours = (Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(2)) - Convert.ToDateTime(ConverSrc.Tables(0).Rows(0)(1))).TotalHours
                                                End If
                                            End If
                                            Dim Isstatus = 0
                                            For Each col As Data.DataColumn In dsResult.Tables(0).Columns
                                                If col.ColumnName = "STATUS" Then
                                                    Isstatus = IIf(Convert.ToString(Row("STATUS")) = "", -1, Row("STATUS"))
                                                End If
                                            Next
                                            AttendanceTransactions.Status = Isstatus
                                            AttendanceTransactions.Src = 1
                                            AttendanceTransactions.RegDate = DateTime.Now
                                            AttendanceTransactions.RegUserID = ClsEmployee.DataBaseUserRelatedID
                                            Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                            If AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)") Then
                                                AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                            Else
                                                AttendanceTransactions.Save()
                                            End If
                                        End If
                                    End If
                                Catch ex As Exception
                                    Continue For
                                End Try
                            Next
                        Case FileType.NMK_Excel
                            dsResult.Tables(0).Columns(0).ColumnName = "EmpNo"
                            dsResult.Tables(0).Columns(2).ColumnName = "TrnsDate"
                            dsResult.Tables(0).Columns(3).ColumnName = "FrstIn"
                            dsResult.Tables(0).Columns(4).ColumnName = "FrstOut"
                            dsResult.Tables(0).Columns(5).ColumnName = "ScndIn"
                            dsResult.Tables(0).Columns(6).ColumnName = "ScndOut"
                            dsResult.Tables(0).Columns(7).ColumnName = "ThrdIn"
                            dsResult.Tables(0).Columns(8).ColumnName = "ThrdOut"

                            For Each Row As Data.DataRow In dsResult.Tables(0).Rows
                                Try
                                    ClsEmployee = New Clshrs_Employees(Page)
                                    If Row("EmpNo").ToString = "" Then
                                        Exit For
                                    End If
                                    If GetEmployee(Row("EmpNo").ToString, ClsEmployee) Then
                                        Dim ProjID As String = "0"
                                        If ClsEmployee.ID <> 0 Then
                                            If DropDownList2.SelectedValue = 0 Then
                                                Try
                                                    ProjID = Row("Project").ToString()
                                                    clsProject.Find(" Code='" & ProjID & "'")
                                                    ProjID = clsProject.ID
                                                Catch ex As Exception
                                                    ProjID = ClsEmployeeClasses.DefaultProjectID
                                                End Try
                                                If ProjID = "0" Then
                                                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, _
                                                    objNav.SetLanguage(Page, "Select Project/«Œ — «·„‘—Ê⁄"))
                                                    Return False
                                                End If
                                            Else
                                                ProjID = DropDownList2.SelectedValue
                                            End If
                                            If ClsEmployee.ID = 202 Then
                                                Dim strdfgfg As String = ""
                                            End If
                                            If Row("FrstIn").ToString() <> "" Then
                                                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                                AttendanceTransactions.TrnsDatetime = CDate(Row("TrnsDate") & " " & Row("FrstIn"))
                                                AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                                AttendanceTransactions.ProjectID = 1073
                                                Dim Dtstin As DateTime = CDate(Row("TrnsDate") & " " & Row("FrstIn"))
                                                AttendanceTransactions.TimeIn = Dtstin.ToString("HH:mm")
                                                If Row("FrstOut").ToString() <> "" Then
                                                    Dim Dtstout As DateTime = CDate(Row("TrnsDate") & " " & Row("FrstOut"))
                                                    AttendanceTransactions.TimeOut = Dtstout.ToString("HH:mm")
                                                    If Dtstout < Dtstin Then
                                                        AttendanceTransactions.TotalHours = (Dtstout.AddDays(1) - Dtstin).TotalHours
                                                    Else
                                                        AttendanceTransactions.TotalHours = (Dtstout - Dtstin).TotalHours
                                                    End If
                                                End If

                                                AttendanceTransactions.Status = -1
                                                ClsEmployeesClassesCalenderSet = New Clshrs_EmployeesClassesCalenderSet(Page)
                                                ClsEmployeesClassesCalender = New Clshrs_EmployeesClassCalander(Page)
                                                If ClsEmployeesClassesCalender.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and CONVERT(date,FromTime,103) = CONVERT(date,'" & AttendanceTransactions.TrnsDatetime.ToString("dd/MM/yyyy") & "',103)") Then
                                                    If ClsEmployeesClassesCalender.nonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If
                                                If (ClsEmployeesClassesCalenderSet.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and DayNumber = " & RetDayNumber(AttendanceTransactions.TrnsDatetime)) = True) Then
                                                    If ClsEmployeesClassesCalenderSet.NonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If

                                                AttendanceTransactions.Src = 1
                                                AttendanceTransactions.RegDate = DateTime.Now
                                                AttendanceTransactions.RegUserID = ClsEmployee.DataBaseUserRelatedID
                                                Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                                If AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)") Then
                                                    AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                                Else
                                                    AttendanceTransactions.Save()
                                                End If
                                            End If
                                            If Row("ScndIn").ToString() <> "" Then
                                                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                                AttendanceTransactions.TrnsDatetime = CDate(Row("TrnsDate") & " " & Row("ScndIn"))
                                                AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                                AttendanceTransactions.ProjectID = 1074

                                                Dim Dtsndin As DateTime = CDate(Row("TrnsDate") & " " & Row("ScndIn"))
                                                AttendanceTransactions.TimeIn = Dtsndin.ToString("HH:mm")
                                                AttendanceTransactions.TotalHours = 0
                                                If Row("ScndOut").ToString() <> "" Then
                                                    Dim Dtsndout As DateTime = CDate(Row("TrnsDate") & " " & Row("ScndOut"))
                                                    AttendanceTransactions.TimeOut = Dtsndout.ToString("HH:mm")
                                                    If Dtsndout < Dtsndin Then
                                                        AttendanceTransactions.TotalHours = (Dtsndout.AddDays(1) - Dtsndin).TotalHours
                                                    Else
                                                        AttendanceTransactions.TotalHours = (Dtsndout - Dtsndin).TotalHours
                                                    End If
                                                End If

                                                AttendanceTransactions.Status = -1
                                                ClsEmployeesClassesCalenderSet = New Clshrs_EmployeesClassesCalenderSet(Page)
                                                ClsEmployeesClassesCalender = New Clshrs_EmployeesClassCalander(Page)
                                                If ClsEmployeesClassesCalender.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and CONVERT(date,FromTime,103) = CONVERT(date,'" & AttendanceTransactions.TrnsDatetime.ToString("dd/MM/yyyy") & "',103)") Then
                                                    If ClsEmployeesClassesCalender.nonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If
                                                If (ClsEmployeesClassesCalenderSet.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and DayNumber = " & RetDayNumber(AttendanceTransactions.TrnsDatetime)) = True) Then
                                                    If ClsEmployeesClassesCalenderSet.NonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If

                                                AttendanceTransactions.Src = 1
                                                AttendanceTransactions.RegDate = DateTime.Now
                                                AttendanceTransactions.RegUserID = ClsEmployee.DataBaseUserRelatedID
                                                Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                                If AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)") Then
                                                    AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                                Else
                                                    AttendanceTransactions.Save()
                                                End If
                                            End If
                                            If Row("ThrdIn").ToString() <> "" Then
                                                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                                AttendanceTransactions.TrnsDatetime = CDate(Row("TrnsDate") & " " & Row("ThrdIn"))
                                                AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                                AttendanceTransactions.ProjectID = 1075

                                                Dim Dtsndin As DateTime = CDate(Row("TrnsDate") & " " & Row("ThrdIn"))
                                                AttendanceTransactions.TimeIn = Dtsndin.ToString("HH:mm")
                                                AttendanceTransactions.TotalHours = 0
                                                If Row("ThrdOut").ToString() <> "" Then
                                                    Dim Dtsndout As DateTime = CDate(Row("TrnsDate") & " " & Row("ThrdOut"))
                                                    AttendanceTransactions.TimeOut = Dtsndout.ToString("HH:mm")
                                                    If Dtsndout < Dtsndin Then
                                                        AttendanceTransactions.TotalHours = (Dtsndout.AddDays(1) - Dtsndin).TotalHours
                                                    Else
                                                        AttendanceTransactions.TotalHours = (Dtsndout - Dtsndin).TotalHours
                                                    End If
                                                End If

                                                AttendanceTransactions.Status = -1
                                                ClsEmployeesClassesCalenderSet = New Clshrs_EmployeesClassesCalenderSet(Page)
                                                ClsEmployeesClassesCalender = New Clshrs_EmployeesClassCalander(Page)
                                                If ClsEmployeesClassesCalender.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and CONVERT(date,FromTime,103) = CONVERT(date,'" & AttendanceTransactions.TrnsDatetime.ToString("dd/MM/yyyy") & "',103)") Then
                                                    If ClsEmployeesClassesCalender.nonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If
                                                If (ClsEmployeesClassesCalenderSet.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and DayNumber = " & RetDayNumber(AttendanceTransactions.TrnsDatetime)) = True) Then
                                                    If ClsEmployeesClassesCalenderSet.NonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If

                                                AttendanceTransactions.Src = 1
                                                AttendanceTransactions.RegDate = DateTime.Now
                                                AttendanceTransactions.RegUserID = ClsEmployee.DataBaseUserRelatedID
                                                Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                                If AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)") Then
                                                    AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                                Else
                                                    AttendanceTransactions.Save()
                                                End If
                                            End If
                                        End If
                                    End If
                                Catch ex As Exception
                                    Continue For
                                End Try
                            Next
                        Case FileType.Majed_CSV

                            Dim dsExcelSheet As New Data.DataSet
                            dsExcelSheet = LoadExcelSheet(strFinalPath, Companies.Majed)

                            Dim mTrnsDate As String
                            Dim mEmpMachineCode As String
                            Dim mTime As String = ""
                            Dim mTimeIn As String = ""
                            Dim mTimeOut As String = ""
                            Dim mDirection As String
                            Dim mDirectionIN As Boolean
                            Dim mDirectionOUT As Boolean
                            Dim CountTrnsDate As Integer
                            Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                            CountTrnsDate = dsExcelSheet.Tables("TrnsDate").Rows.Count - 1
                            For Idate As Integer = 0 To CountTrnsDate
                                mTrnsDate = dsExcelSheet.Tables("TrnsDate").Rows(Idate).Item("TrnsDate")

                                For Iemp As Integer = 0 To dsExcelSheet.Tables("EmpMachineCode").Select("TrnsDate='" & mTrnsDate & "'", "EmpMachineCode").Length - 1
                                    mEmpMachineCode = dsExcelSheet.Tables("EmpMachineCode").Select("TrnsDate='" & mTrnsDate & "'", "EmpMachineCode")(Iemp).Item("EmpMachineCode")

                                    If ClsEmployee.Find("MachineCode='" & mEmpMachineCode & "'") Then
                                        AttendanceTransactionsFind.Delete("EmployeeID = " & ClsEmployee.ID & " and ProjectID = " & DropDownList2.SelectedValue & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & mTrnsDate & "',103)")
                                    End If
                                    mDirectionIN = False
                                    mDirectionOUT = True
                                    mTimeIn = ""
                                    mTimeOut = ""
                                    For Itime As Integer = 0 To dsExcelSheet.Tables("Time").Select("EmpMachineCode='" & mEmpMachineCode & "' And TrnsDate='" & mTrnsDate & "'").Length - 1
                                        With dsExcelSheet.Tables("Time").Select("EmpMachineCode='" & mEmpMachineCode & "' And TrnsDate='" & mTrnsDate & "'")(Itime)
                                            mDirection = .Item("Direction").ToString.Replace("""", "")
                                            mTime = .Item("Time")
                                            If mDirection = "in" And mDirectionOUT Then
                                                mTimeIn = mTime
                                                mDirectionIN = True
                                                mDirectionOUT = False
                                            End If
                                            If mDirection = "out" And mDirectionIN Then
                                                mTimeOut = mTime
                                                SaveAttendance(mEmpMachineCode, mTrnsDate, mTimeIn, mTimeOut, 0)
                                                mDirectionIN = False
                                                mDirectionOUT = True

                                            End If
                                        End With
                                    Next
                                    If mDirectionIN Then
                                        mTimeOut = "16:00:00"
                                        SaveAttendance(mEmpMachineCode, mTrnsDate, mTimeIn, mTimeOut, 0)
                                        mDirectionIN = False
                                        mDirectionOUT = True
                                    End If
                                Next
                            Next
                            '-------------------------------------------------------------------------------------------------------------------------------------------
                        Case FileType.Elkhiriji_Excel
                            For Each Row As Data.DataRow In dsResult.Tables(0).Rows
                                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                If GetEmployee(Row("Number").ToString, ClsEmployee) Then
                                    Dim ProjID As String = "0"
                                    If ClsEmployee.ID <> 0 Then
                                        If DropDownList2.SelectedValue = 0 Then
                                            Try
                                                ProjID = Row("Project").ToString()
                                                clsProject.Find(" Code='" & ProjID & "'")
                                                ProjID = clsProject.ID
                                            Catch ex As Exception
                                                ProjID = ClsEmployeeClasses.DefaultProjectID
                                            End Try
                                            If ProjID = "0" Then
                                                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, _
                                                objNav.SetLanguage(Page, "Select Project/«Œ — «·„‘—Ê⁄"))
                                                Return False
                                            End If
                                        Else
                                            ProjID = DropDownList2.SelectedValue
                                        End If
                                        AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                        AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                        AttendanceTransactions.ProjectID = ProjID
                                        For Each Col As Data.DataColumn In Row.Table.Columns
                                            If Col.ColumnName.Contains("/") Then
                                                Dim Strarray As String() = Col.ColumnName.Split("/")
                                                Dim TrnsDate As New DateTime(Convert.ToInt32(DropDownList3.SelectedValue), Convert.ToInt32(Strarray(0)), Convert.ToInt32(Strarray(1)), 0, 0, 0, 0)
                                                AttendanceTransactions.TrnsDatetime = TrnsDate
                                                If Row(Col).ToString() = "0" Or Row(Col).ToString() = "" Then
                                                    AttendanceTransactions.TotalHours = 0
                                                Else
                                                    AttendanceTransactions.TotalHours = Row(Col)
                                                End If
                                                AttendanceTransactions.TimeIn = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm")
                                                AttendanceTransactions.TimeOut = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).AddHours(AttendanceTransactions.TotalHours).ToString("HH:mm")
                                                AttendanceTransactions.Status = -1
                                                ClsEmployeesClassesCalenderSet = New Clshrs_EmployeesClassesCalenderSet(Page)
                                                ClsEmployeesClassesCalender = New Clshrs_EmployeesClassCalander(Page)
                                                If ClsEmployeesClassesCalender.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and CONVERT(date,FromTime,103) = CONVERT(date,'" & TrnsDate.ToString("dd/MM/yyyy") & "',103)") Then
                                                    If ClsEmployeesClassesCalender.nonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If
                                                If (ClsEmployeesClassesCalenderSet.Find("EmployeeClassID = " & ClsEmployeeClasses.ID & " and DayNumber = " & RetDayNumber(TrnsDate)) = True) Then
                                                    If ClsEmployeesClassesCalenderSet.NonWorkingTime Then
                                                        AttendanceTransactions.Status = 1
                                                    End If
                                                End If
                                                If String.IsNullOrEmpty(Convert.ToString(Row(Col))) And AttendanceTransactions.Status <> 1 Then
                                                    Continue For
                                                End If
                                                AttendanceTransactions.Src = 1
                                                AttendanceTransactions.RegDate = DateTime.Now
                                                AttendanceTransactions.RegUserID = ClsEmployee.DataBaseUserRelatedID
                                                Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                                AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)")
                                                If AttendanceTransactionsFind.ID <> 0 Then
                                                    AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                                Else
                                                    AttendanceTransactions.Save()
                                                End If
                                            End If
                                        Next
                                    End If
                                End If
                            Next
                        Case FileType.Carlo
                            dsResult.Tables(0).Columns("f2").ColumnName = "Name"
                            dsResult.Tables(0).Columns("f4").ColumnName = "Project"
                            dsResult.Tables(0).Columns("f3").ColumnName = "Code"

                            dsResult.Tables(0).Columns("f7").ColumnName = "1"
                            dsResult.Tables(0).Columns("f8").ColumnName = "2"
                            dsResult.Tables(0).Columns("f9").ColumnName = "3"
                            dsResult.Tables(0).Columns("f10").ColumnName = "4"
                            dsResult.Tables(0).Columns("f11").ColumnName = "5"
                            dsResult.Tables(0).Columns("f12").ColumnName = "6"
                            dsResult.Tables(0).Columns("f13").ColumnName = "7"
                            dsResult.Tables(0).Columns("f14").ColumnName = "8"
                            dsResult.Tables(0).Columns("f15").ColumnName = "9"
                            dsResult.Tables(0).Columns("f16").ColumnName = "10"

                            dsResult.Tables(0).Columns("f17").ColumnName = "11"
                            dsResult.Tables(0).Columns("f18").ColumnName = "12"
                            dsResult.Tables(0).Columns("f19").ColumnName = "13"
                            dsResult.Tables(0).Columns("f20").ColumnName = "14"
                            dsResult.Tables(0).Columns("f21").ColumnName = "15"
                            dsResult.Tables(0).Columns("f22").ColumnName = "16"
                            dsResult.Tables(0).Columns("f23").ColumnName = "17"
                            dsResult.Tables(0).Columns("f24").ColumnName = "18"
                            dsResult.Tables(0).Columns("f25").ColumnName = "19"
                            dsResult.Tables(0).Columns("f26").ColumnName = "20"
                            dsResult.Tables(0).Columns("f27").ColumnName = "21"
                            dsResult.Tables(0).Columns("f28").ColumnName = "22"
                            dsResult.Tables(0).Columns("f29").ColumnName = "23"
                            dsResult.Tables(0).Columns("f30").ColumnName = "24"
                            dsResult.Tables(0).Columns("f31").ColumnName = "25"
                            dsResult.Tables(0).Columns("f32").ColumnName = "26"
                            dsResult.Tables(0).Columns("f33").ColumnName = "27"

                            dsResult.Tables(0).Columns("f34").ColumnName = "28"
                            dsResult.Tables(0).Columns("f35").ColumnName = "29"
                            dsResult.Tables(0).Columns("f36").ColumnName = "30"
                            dsResult.Tables(0).Columns("f37").ColumnName = "31"

                            dsResult.Tables(0).Rows.RemoveAt(0)
                            dsResult.Tables(0).Rows.RemoveAt(0)
                            dsResult.Tables(0).Rows.RemoveAt(0)

                            If CheckCodeName(dsResult) = False Then
                                Return False
                            End If
                            For Each Row As Data.DataRow In dsResult.Tables(0).Rows
                                AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                ClsEmployee.Find("MachineCode = '" & Row("Code") & "'")
                                Dim ProjID As String = "0"
                                If ClsEmployee.ID <> 0 Then
                                    Try
                                        ProjID = Row("Project").ToString()
                                        clsProject.Find(" Code='" & ProjID & "'")
                                        ProjID = clsProject.ID
                                    Catch ex As Exception
                                        ProjID = "0"
                                    End Try
                                    If DropDownList2.SelectedValue = 0 Then
                                        Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, _
                                            objNav.SetLanguage(Page, "Select Project/«Œ — «·„‘—Ê⁄"))
                                        Return False
                                    End If
                                    ProjID = IIf(ProjID = "0", DropDownList2.SelectedValue, ProjID)
                                    AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                    ClsContracts.Find("ID = " & ClsContracts.GetLastContractID(ClsEmployee.ID))
                                    ClsEmployeeClasses.Find("ID = " & ClsContracts.EmployeeClassID)
                                    AttendanceTransactions.ProjectID = ProjID
                                    Dim Numberss() As String = {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31"}
                                    Dim LastEnteredDate As Date = Nothing
                                    For Each Col As Data.DataColumn In Row.Table.Columns
                                        If (Array.IndexOf(Numberss, Col.ColumnName) >= 0) Then
                                            Dim Strarray As String = Col.ColumnName
                                            Dim TrnsDate As DateTime
                                            Dim RowIndex As Integer = dsResult.Tables(0).Rows.IndexOf(Row)
                                            Dim OvDataRow As Data.DataRow = dsResult.Tables(0).Rows(RowIndex + 1)
                                            Try
                                                TrnsDate = New DateTime(Convert.ToInt32(DropDownList3.SelectedValue), Convert.ToInt32(DropDownListM.SelectedValue), Convert.ToInt32(Col.ColumnName), 0, 0, 0, 0)
                                                AttendanceTransactions.TrnsDatetime = TrnsDate
                                                AttendanceTransactions.TotalHours = 0
                                                AttendanceTransactions.Status = -1
                                                If Row(Col).ToString().ToLower() = "p" Or Row(Col).ToString().ToLower() = "f" Or Row(Col).ToString().ToLower() = "s" Or Row(Col).ToString() = "8" Or Row(Col).ToString() = "10" Or Row(Col).ToString().ToLower() = "t" Or Row(Col).ToString().ToLower() = "h" Then
                                                    AttendanceTransactions.Overtime = 0
                                                    LastEnteredDate = TrnsDate
                                                    AttendanceTransactions.Status = -1
                                                    If Row(Col).ToString().ToLower() = "f" Then
                                                        AttendanceTransactions.Status = 1
                                                        If OvDataRow(Col).ToString() <> "" And IsNumeric(OvDataRow(Col)) Then
                                                            Dim OV As Decimal = Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactions.TotalHours = OV
                                                            AttendanceTransactions.Overtime = OV
                                                        End If
                                                    Else
                                                        AttendanceTransactions.TotalHours = (Convert.ToDateTime(ClsEmployeeClasses.DefultEndTime) - Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime)).TotalHours
                                                        If OvDataRow(Col).ToString() <> "" And IsNumeric(OvDataRow(Col)) Then
                                                            Dim OV As Decimal = Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactions.TotalHours = AttendanceTransactions.TotalHours + OV
                                                            AttendanceTransactions.Overtime = OV
                                                        End If
                                                    End If
                                                End If
                                            Catch ex As Exception
                                                If OvDataRow(Col).ToString() <> "" And IsNumeric(OvDataRow(Col)) Then
                                                    If Convert.ToDecimal(OvDataRow(Col)) > 0 Then
                                                        Dim AttendanceTransactionsFind1 = New ClsAtt_AttendTransactions(Page)
                                                        AttendanceTransactionsFind1.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & LastEnteredDate & "',103)")
                                                        If AttendanceTransactionsFind1.ID <> 0 Then
                                                            AttendanceTransactionsFind1.TotalHours = AttendanceTransactionsFind1.TotalHours + Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactionsFind1.Overtime = AttendanceTransactionsFind1.Overtime + Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactionsFind1.Update("ID =" & AttendanceTransactionsFind1.ID)
                                                        End If
                                                    End If
                                                End If
                                                Continue For
                                            End Try

                                            If AttendanceTransactions.TotalHours = 0 Then
                                                If OvDataRow(Col).ToString() <> "" And IsNumeric(OvDataRow(Col)) Then
                                                    If Convert.ToDecimal(OvDataRow(Col)) > 0 Then
                                                        Dim AttendanceTransactionsFind1 = New ClsAtt_AttendTransactions(Page)
                                                        AttendanceTransactionsFind1.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & LastEnteredDate & "',103)")
                                                        If AttendanceTransactionsFind1.ID <> 0 Then
                                                            AttendanceTransactionsFind1.TotalHours = AttendanceTransactionsFind1.TotalHours + Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactionsFind1.Overtime = AttendanceTransactionsFind1.Overtime + Convert.ToDecimal(OvDataRow(Col))
                                                            AttendanceTransactionsFind1.Update("ID =" & AttendanceTransactionsFind1.ID)
                                                        End If
                                                    End If
                                                End If
                                            End If
                                            If Row(Col).ToString().ToLower() = "" Then
                                                Continue For
                                            End If
                                            If LastEnteredDate = Nothing Then
                                                Continue For
                                            End If
                                            AttendanceTransactions.TimeIn = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm")
                                            AttendanceTransactions.TimeOut = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).AddHours(AttendanceTransactions.TotalHours).ToString("HH:mm")
                                            AttendanceTransactions.TrnsType = 0
                                            AttendanceTransactions.Src = 1
                                            Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                            AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)")
                                            If AttendanceTransactionsFind.ID <> 0 Then
                                                AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                            Else
                                                AttendanceTransactions.Save()
                                            End If
                                        End If
                                    Next
                                End If
                            Next
                            Try
                                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Operation Done/‰Ã«Õ «·⁄„·Ì…"))
                            Catch ex As Exception
                                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Operation Failled/›‘· «·⁄„·Ì…"))
                            End Try
                        Case FileType.ExcelTotal
                            Get_FromToDate(New Date(DropDownList3.SelectedValue, DropDownListM.SelectedValue, 1))

                            dsResult.Tables(0).Columns(1).ColumnName = "Name"
                            dsResult.Tables(0).Columns(2).ColumnName = "Delay"
                            dsResult.Tables(0).Columns(3).ColumnName = "OT"
                            dsResult.Tables(0).Columns(0).ColumnName = "Code"

                            dsResult.Tables(0).Columns(4).ColumnName = "Unpaid"
                            dsResult.Tables(0).Columns(5).ColumnName = "Paid"
                            dsResult.Tables(0).Columns(6).ColumnName = "Sick"
                            dsResult.Tables(0).Columns(7).ColumnName = "ExcuseAbsent"
                            dsResult.Tables(0).Columns(8).ColumnName = "Absent"
                            dsResult.Tables(0).Columns(9).ColumnName = "WDays"
                            dsResult.Tables(0).Columns(10).ColumnName = "Total"
                            dsResult.Tables(0).Columns(11).ColumnName = "Project"
                            dsResult.Tables(0).Columns(12).ColumnName = "StartFrom"
                            If CheckEmpCode(dsResult) = False Then
                                Return False
                            End If
                            For Each Row As Data.DataRow In dsResult.Tables(0).Rows
                                ClsEmployee.Find("MachineCode = '" & Row("Code") & "'")
                                Dim ProjID As String = "0"
                                If ClsEmployee.ID <> 0 Then
                                    Try
                                        ProjID = Row("Project").ToString()
                                        clsProject.Find(" Code='" & ProjID & "'")
                                        ProjID = clsProject.ID
                                    Catch ex As Exception
                                        ProjID = "0"
                                    End Try
                                    If DropDownList2.SelectedValue = 0 Then
                                        Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, _
                                            objNav.SetLanguage(Page, "Select Project/«Œ — «·„‘—Ê⁄"))
                                        Return False
                                    End If
                                    ProjID = IIf(ProjID = "0", DropDownList2.SelectedValue, ProjID)
                                    
                                    ClsContracts.Find("ID = " & ClsContracts.GetLastContractID(ClsEmployee.ID))
                                    ClsEmployeeClasses.Find("ID = " & ClsContracts.EmployeeClassID)

                                    Dim cndpVacations As Integer = Row(5)
                                    Dim cndupVacations As Integer = Row(4)
                                    Dim cndSVacations As Integer = Row(6)
                                    Dim cndAbVacations As Integer = Row(7) + Row(8)
                                    Dim cndwdays As Integer = Row(9)

                                    Dim Delays As Decimal = Row(2)
                                    Dim TOT As Decimal = Row(3)

                                    Dim Datestr As String = Row("StartFrom")
                                    Dim commandString = ""
                                    If ClsDataAcessLayer.IsHijri(Row("StartFrom")) Then
                                        Datestr = ClsDataAcessLayer.HijriToGreg(Row("StartFrom"), "dd/MM/yyyy")
                                    ElseIf ClsDataAcessLayer.IsGreg(Row("StartFrom")) Then
                                        Datestr = Row("StartFrom")
                                    End If
                                    Dim basedate As Date = Convert.ToDateTime(Datestr)
                                    Dim strscript As String = ""
                                    While basedate < Convert.ToDateTime(Datestr).AddDays(Row("Total"))
                                        AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
                                        AttendanceTransactions.EmployeeID = ClsEmployee.ID
                                        AttendanceTransactions.ProjectID = ProjID

                                        If ClsContracts.StartDate > basedate Then
                                            basedate = basedate.AddDays(1)
                                            Continue While
                                        End If
                                        If ClsContracts.EndDate <> Nothing And ClsContracts.EndDate < basedate Then
                                            basedate = basedate.AddDays(1)
                                            Continue While
                                        End If
                                        AttendanceTransactions.TrnsDatetime = basedate
                                        AttendanceTransactions.TotalHours = 0
                                        AttendanceTransactions.Status = -1
                                        Dim hrsemployeevacations As New Clshrs_EmployeesVacations(Me.Page)
                                        Dim hrsvacationstypes As New Clshrs_VacationsTypes(Me.Page)

                                        If cndpVacations > 0 Then
                                            If hrsvacationstypes.Find("IsPaid = 0 and isnull(IsSickVacation,0) = 0") Then
                                                If hrsemployeevacations.Find("EmployeeID = " & ClsEmployee.ID & " and VacationTypeID = " & hrsvacationstypes.ID & " and ActualStartDate = '" & basedate.ToString("dd/MM/yyyy") & "'") Then
                                                    cndpVacations = cndpVacations - 1
                                                Else
                                                    strscript &= Environment.NewLine & "insert into hrs_EmployeesVacations (EmployeeID,VacationTypeID,ExpectedStartDate,ExpectedEndDate,ActualStartDate,ActualEndDate,TotalDays,RemainingDays,ConsumDays,Remarks) VALUES (" & ClsEmployee.ID & "," & hrsvacationstypes.ID & ",'" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "','" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "',1,0,0,'Auto')"
                                                    cndpVacations = cndpVacations - 1
                                                End If
                                            Else
                                                cndpVacations = cndpVacations - 1
                                            End If
                                        ElseIf cndupVacations > 0 Then
                                            If hrsvacationstypes.Find("IsPaid = -1") Then
                                                If hrsemployeevacations.Find("EmployeeID = " & ClsEmployee.ID & " and VacationTypeID = " & hrsvacationstypes.ID & " and ActualStartDate = '" & basedate.ToString("dd/MM/yyyy") & "'") Then
                                                    cndupVacations = cndupVacations - 1
                                                Else
                                                    strscript &= Environment.NewLine & "insert into hrs_EmployeesVacations (EmployeeID,VacationTypeID,ExpectedStartDate,ExpectedEndDate,ActualStartDate,ActualEndDate,TotalDays,RemainingDays,ConsumDays,Remarks) VALUES (" & ClsEmployee.ID & "," & hrsvacationstypes.ID & ",'" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "','" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "',1,0,0,'Auto')"
                                                    cndupVacations = cndupVacations - 1
                                                End If
                                            Else
                                                cndupVacations = cndupVacations - 1
                                            End If
                                        ElseIf cndSVacations > 0 Then
                                            If hrsvacationstypes.Find("isnull(IsSickVacation,0) = 1") Then
                                                If hrsemployeevacations.Find("EmployeeID = " & ClsEmployee.ID & " and VacationTypeID = " & hrsvacationstypes.ID & " and ActualStartDate = '" & basedate.ToString("dd/MM/yyyy") & "'") Then
                                                    cndSVacations = cndSVacations - 1
                                                Else
                                                    strscript &= Environment.NewLine & "insert into hrs_EmployeesVacations (EmployeeID,VacationTypeID,ExpectedStartDate,ExpectedEndDate,ActualStartDate,ActualEndDate,TotalDays,RemainingDays,ConsumDays,Remarks) VALUES (" & ClsEmployee.ID & "," & hrsvacationstypes.ID & ",'" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "','" & basedate.ToString("yyyy-MM-dd") & "','" & basedate.AddDays(1).ToString("yyyy-MM-dd") & "',1,0,0,'Auto')"
                                                    cndSVacations = cndSVacations - 1
                                                End If
                                            Else
                                                cndSVacations = cndSVacations - 1
                                            End If
                                        ElseIf cndAbVacations > 0 Then
                                            cndAbVacations = cndAbVacations - 1
                                        ElseIf cndwdays > 0 Then
                                            AttendanceTransactions.TotalHours = ClsEmployeeClasses.WorkHoursPerDay
                                            If Delays > 0 Then
                                                AttendanceTransactions.TotalLate = Delays / 60
                                                Delays = 0
                                            End If
                                            If TOT > 0 Then
                                                AttendanceTransactions.Overtime = TOT / 60
                                                TOT = 0
                                            End If
                                            cndwdays = cndwdays - 1
                                        End If
                                        AttendanceTransactions.TimeIn = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).ToString("HH:mm")
                                        AttendanceTransactions.TimeOut = Convert.ToDateTime(ClsEmployeeClasses.DefultStartTime).AddHours(AttendanceTransactions.TotalHours).ToString("HH:mm")
                                        AttendanceTransactions.TrnsType = 0
                                        AttendanceTransactions.Src = 1
                                        Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
                                        AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)")
                                        If AttendanceTransactionsFind.ID <> 0 Then
                                            AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
                                        Else
                                            AttendanceTransactions.Save()
                                        End If
                                        basedate = basedate.AddDays(1)
                                    End While
                                    If strscript <> "" Then
                                        Microsoft.ApplicationBlocks.Data.SqlHelper.ExecuteNonQuery(AttendanceTransactions.ConnectionString, System.Data.CommandType.Text, strscript)
                                    End If
                                End If
                            Next
                            Try
                                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Operation Done/‰Ã«Õ «·⁄„·Ì…"))
                            Catch ex As Exception
                                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Operation Failled/›‘· «·⁄„·Ì…"))
                            End Try
                    End Select
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Operation Done/‰Ã«Õ «·⁄„·Ì…"))
                    lblProgress.Text = objNav.SetLanguage(Page, "Operation Done/‰Ã«Õ «·⁄„·Ì…")
                Else
                    lblProgress.Text = ""
                    Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "File Format Error/«„ œ«œ «·„·› €Ì— ’ÕÌÕ"))
                End If
            Else
                lblProgress.Text = ""
                Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, objNav.SetLanguage(Page, "Select File/«Œ — „·›"))
            End If
        Catch ex As Exception
            If ingr = 1 Then
                lblProgress.Text = objNav.SetLanguage(Page, "Operation Failled/›‘· «·⁄„·Ì…")
            Else
                lblProgress.Text = objNav.SetLanguage(Page, "Operation Failled Line No :/›‘· «·⁄„·Ì… ”ÿ— —ﬁ„ :") & ingr.ToString()
            End If
            Venus.Shared.Web.ClientSideActions.MsgBoxBasic(Page, ex.Message)
        End Try
    End Function
    Enum Companies
        Majed
    End Enum
    Private FromDate As DateTime
    Private ToDate As DateTime
    Private FiscFromDate As DateTime
    Private FiscToDate As DateTime
    Private clsCompanies As Clssys_Companies
    Private clsBranch As Clssys_Branches
    Private ClsFisicalPeriods As Clssys_FiscalYearsPeriods
    Private IntFisicalPeriod As Integer
    Private Function Get_FromToDate(ByVal Basedate As Date) As Boolean
        Try
            ClsFisicalPeriods = New Clssys_FiscalYearsPeriods(Me.Page)
            ClsFisicalPeriods.GetFisicalperiodInfo(Basedate, IntFisicalPeriod, FromDate, ToDate)
            clsCompanies = New Clssys_Companies(Me.Page)
            clsCompanies.Find("ID = " & ClsFisicalPeriods.MainCompanyID)
            FiscFromDate = ClsFisicalPeriods.FromDate
            FiscToDate = ClsFisicalPeriods.ToDate

            If clsCompanies.PrepareDay > 0 Then
                If clsCompanies.IsHigry = True Then
                    Dim strarr As String() = ClsFisicalPeriods.HFromDate.Split("/")
                    Dim FrmHDate As String = clsCompanies.PrepareDay & "/" & IIf(strarr(1) = "01", "12", strarr(1) - 1) & "/" & IIf(strarr(1) = "01", strarr(2) - 1, strarr(2))
                    ClsDataAcessLayer.HijriToGreg(FrmHDate, "dd/MM/yyyy")
                    FromDate = ClsDataAcessLayer.FormatGreg(ClsDataAcessLayer.HijriToGreg(FrmHDate, "dd/MM/yyyy"), "dd/MM/yyyy")

                    Dim strarr1 As String() = FrmHDate.Split("/")
                    Dim ToHDate As String = clsCompanies.PrepareDay - 1 & "/" & IIf(strarr1(1) = "12", "01", strarr1(1) + 1) & "/" & IIf(strarr1(1) = "12", strarr1(2) + 1, strarr1(2))
                    ToDate = ClsDataAcessLayer.FormatGreg(ClsDataAcessLayer.HijriToGreg(ToHDate, "dd/MM/yyyy"), "dd/MM/yyyy")
                Else
                    FromDate = New DateTime(IIf(FromDate.Month = 1, FromDate.Year - 1, FromDate.Year), FromDate.AddMonths(-1).Month, clsCompanies.PrepareDay)
                    ToDate = FromDate.AddMonths(1).AddDays(-1)
                End If
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function CheckEmpCode(ByVal ds As System.Data.DataSet) As Boolean
        Dim strerrors As String = ""
        Dim ms As New MemoryStream()
        Dim tw As New StreamWriter(ms)

        Dim HASERRORS As Integer = 0
        Dim clsProject As New Clshrs_Projects(Page, "hrs_Projects")
        For Each Row As Data.DataRow In ds.Tables(0).Rows
            If Row("Code").ToString().Trim() <> "" Then
                ClsEmployee.Find("code = " & Row("Code"))
                If ClsEmployee.ID = 0 Then
                    tw.WriteLine("Employee Code " & Row("Code") & " dosen't exist")
                    HASERRORS = HASERRORS + 1
                End If
            End If
        Next
        tw.Flush()
        Dim bytes As Byte() = ms.ToArray()
        ms.Close()
        If HASERRORS > 0 Then
            Response.Clear()
            Response.ContentType = "application/force-download"
            Response.AddHeader("content-disposition", "attachment;    filename=ERRORSLOGFILE" & DateTime.Now.ToString("ddMMyyyyHHmmss") & ".txt")
            Response.BinaryWrite(bytes)
            Response.End()
            Return False
        End If
        Return True
    End Function
    Public Function CheckCodeName(ByVal ds As System.Data.DataSet) As Boolean
        Dim strerrors As String = ""
        Dim ms As New MemoryStream()
        Dim tw As New StreamWriter(ms)

        Dim HASERRORS As Integer = 0
        Dim clsProject As New Clshrs_Projects(Page, "hrs_Projects")
        For Each Row As Data.DataRow In ds.Tables(0).Rows
            If Row("Code").ToString().Trim() <> "" Then
                ClsEmployee.Find("code = " & Row("Code"))
                If ClsEmployee.ID = 0 Then
                    tw.WriteLine("Employee Code " & Row("Code") & " dosen't exist")
                    HASERRORS = HASERRORS + 1
                End If
                'If ClsEmployee.EngName.ToLower().Trim() <> Row("Name").ToString().ToLower().Trim() Then
                '    tw.WriteLine("For Employee Code " & Row("Code") & ", The employee name " & Row("Name") & " doesn't matches")
                '    HASERRORS = HASERRORS + 1
                'End If
                If Not clsProject.Find(" Code='" & Row("Project").ToString() & "'") Then
                    tw.WriteLine("For Employee Code " & Row("Code") & ", The Project Code " & Row("Project") & " doesn't Exist")
                    HASERRORS = HASERRORS + 1
                End If
            End If
        Next
        tw.Flush()
        Dim bytes As Byte() = ms.ToArray()
        ms.Close()
        If HASERRORS > 0 Then
            Response.Clear()
            Response.ContentType = "application/force-download"
            Response.AddHeader("content-disposition", "attachment;    filename=ERRORSLOGFILE" & DateTime.Now.ToString("ddMMyyyyHHmmss") & ".txt")
            Response.BinaryWrite(bytes)
            Response.End()
            Return False
        End If
        Return True
    End Function
    Private Function LoadExcelSheet(ByVal strFinalPath As String, ByVal Comp As Companies) As Data.DataSet
        Try
            Dim mStreamReader As New IO.StreamReader(strFinalPath)
            Dim mLine As Object '= mStreamReader.ReadLine
            Dim ds As New Data.DataSet
            Dim mCell() As String
            Dim mTime As String = ""
            Dim mEmpMachineCode As String = ""
            Dim mSplit As Char
            ds.Tables.Add("TrnsDate").Columns.Add("TrnsDate")
            ds.Tables.Add("EmpMachineCode")
            ds.Tables("EmpMachineCode").Columns.Add("EmpMachineCode")
            ds.Tables("EmpMachineCode").Columns.Add("TrnsDate")
            ds.Tables.Add("Time")
            ds.Tables("Time").Columns.Add("Time")
            ds.Tables("Time").Columns.Add("Direction")
            ds.Tables("Time").Columns.Add("EmpMachineCode")
            ds.Tables("Time").Columns.Add("TrnsDate")
            Select Case Comp
                Case Companies.Majed
                    Dim mDate() As String
                    Dim mDirection As String = ""
                    mSplit = ";"
                    Do
                        Try
                            mLine = mStreamReader.ReadLine

                            If IsNothing(mLine) Then
                                Exit Do
                            End If
                            mCell = mLine.Split(mSplit)
                            If Not mCell(3).Contains("Reachable") Then
                                mDate = mCell(0).Split(" ")(0).Split("/")
                                Dim TrnsDate As New DateTime(CInt(mDate(2)), CInt(mDate(1)), CInt(mDate(0)), 0, 0, 0, 0)
                                If ds.Tables("TrnsDate").Select("TrnsDate='" & CStr(TrnsDate) & "'").Length = 0 Then
                                    ds.Tables("TrnsDate").Rows.Add(CStr(TrnsDate))
                                End If
                                mEmpMachineCode = mCell(3).Split(" ")(1)
                                If ds.Tables("EmpMachineCode").Select("EmpMachineCode='" & mEmpMachineCode & "' And TrnsDate='" & CStr(TrnsDate) & "'").Length = 0 Then
                                    ds.Tables("EmpMachineCode").Rows.Add(mEmpMachineCode, CStr(TrnsDate))
                                End If
                                mTime = mCell(0).Split(" ")(1)
                                mDirection = mCell(mCell.Length - 1).Split(" ")(mCell(mCell.Length - 1).Split(" ").Length - 1).Replace("direction:", "")

                                ds.Tables("Time").Rows.Add(mTime, mDirection, mEmpMachineCode, CStr(TrnsDate))
                            End If
                        Catch ex As Exception
                        End Try
                    Loop
            End Select
            Return ds
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Private Sub SaveAttendance(ByVal mEmpMachineCode As String, ByVal mTrnsDate As String, ByVal mTimeIn As String, ByVal mTimeOut As String, ByVal ProjectID As Integer)
        If mEmpMachineCode.Length = 0 Then Return
        If mTrnsDate.Length = 0 Then Return
        If mTimeIn.Length = 0 Then Return

        If mTimeOut.Length = 0 Then
            GetEmployee(mEmpMachineCode, ClsEmployee)
            mTimeOut = CDate(ClsEmployeeClasses.DefultEndTime).ToString("HH:mm")
        End If

        If ClsEmployee.ID = 0 Then
            GetEmployee(mEmpMachineCode, ClsEmployee)
        End If
        If ClsEmployee.ID > 0 Then
            AttendanceTransactions = New ClsAtt_AttendTransactions(Page)
            AttendanceTransactions.TrnsDatetime = mTrnsDate
            AttendanceTransactions.EmployeeID = ClsEmployee.ID

            If ProjectID > 0 Then
                AttendanceTransactions.ProjectID = ProjectID
            Else
                If DropDownList2.SelectedValue > 0 Then
                    AttendanceTransactions.ProjectID = DropDownList2.SelectedValue
                Else
                    AttendanceTransactions.ProjectID = ClsEmployeeClasses.DefaultProjectID
                End If
            End If

            AttendanceTransactions.TotalHours = DateDiff(DateInterval.Minute, CDate(mTrnsDate & " " & mTimeIn), CDate(mTrnsDate & " " & mTimeOut)) / 60
            AttendanceTransactions.TimeIn = Convert.ToDateTime(mTimeIn).ToString("HH:mm")
            AttendanceTransactions.TimeOut = Convert.ToDateTime(mTimeOut).ToString("HH:mm")
            AttendanceTransactions.TrnsType = 0
            Dim AttendanceTransactionsFind = New ClsAtt_AttendTransactions(Page)
            If AttendanceTransactionsFind.Find("EmployeeID = " & AttendanceTransactions.EmployeeID & " and ProjectID = " & AttendanceTransactions.ProjectID & " and Convert(Datetime,TrnsDatetime,103) = Convert(Datetime,'" & AttendanceTransactions.TrnsDatetime & "',103)") Then
                AttendanceTransactions.Update("ID =" & AttendanceTransactionsFind.ID)
            Else
                AttendanceTransactions.Save()
            End If
        End If
    End Sub
    Public Function IsTime(sTime As String, RetTime As String) As Boolean
        If Left(Trim(sTime), 1) Like "#" Then
            If IsDate(sTime.Replace(".", ":")) Then
                RetTime = sTime.Replace(".", ":")
                IsTime = True
            Else
                RetTime = DateTime.Now.ToString("dd/MM/yyyy") & " " & sTime.Replace(".", ":") & ":00"
                IsTime = IsDate(DateTime.Now.ToString("dd/MM/yyyy") & " " & sTime.Replace(".", ":") & ":00")
            End If
        End If
    End Function
    Private Function GetEmployee(ByVal mEmpMachineCode As String, ByRef clsEmp As Clshrs_Employees) As Boolean
        Try
            ClsContracts = New Clshrs_Contracts(Page)
            ClsEmployeeClasses = New Clshrs_EmployeeClasses(Page)
            clsEmp.Find("convert(int,dbo.fnRemoveNonNumericCharacters(MachineCode)) = '" & Convert.ToInt32(mEmpMachineCode) & "'")
            If clsEmp.ID <> 0 Then
                ClsContracts.Find("ID = " & ClsContracts.GetLastContractID(clsEmp.ID))
                ClsEmployeeClasses.Find("ID = " & ClsContracts.EmployeeClassID)
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Protected Sub ImageButton_Print_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton.Click
        Try
            Dim clsDAL As New ClsDataAcessLayer(Page)
            Dim objNav As New Venus.Shared.Web.NavigationHandler(clsDAL.ConnectionString)
            lblProgress.Text = objNav.SetLanguage(Page, "Loading.../Ã«—Ì «· Õ„Ì·...")
        Catch ex As Exception
            lblProgress.Text = "Loading..."
        End Try
        LoadAttendFile(ddlFileExtension.SelectedValue)
    End Sub
End Class
