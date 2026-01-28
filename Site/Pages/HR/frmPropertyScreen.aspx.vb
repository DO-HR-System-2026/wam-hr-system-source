Imports Venus.Application.SystemFiles.System
Imports Venus.Application.SystemFiles.HumanResource
Partial Class frmPropertyScreen
    Inherits MainPage

    Const CIntialTable = 0

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim IntRecordID As Integer = Request.QueryString.Item("ID")
        Dim StrTableName As String = Request.QueryString.Item("TableName")
        Dim ClsRecord As New Clssys_RecordProperties(Page, StrTableName)
        Dim ClsUser As New Clssys_Users(Page)
        Dim ClsObjects As New Clssys_Objects(Page)
        If Not IsPostBack Then
            ClsRecord.GetRecordProperties(IntRecordID, StrTableName)
            lblRegistrationDate.Text = Convert.ToDateTime(ClsRecord.RegDate).ToShortDateString

            If ClsRecord.CancelDate = Nothing Then
                lblRecordCancelDate.Text = ""
                WebDateChooser1.Value = ""
                WebDateChooser1.Enabled = False
                CheckBox1.Checked = False
            Else
                lblRecordCancelDate.Text = ClsRecord.CancelDate
                WebDateChooser1.Value = ClsRecord.CancelDate
                CheckBox1.Checked = True
            End If

            lblRecordId.Text = ClsRecord.ID
            If Not ClsRecord.RegUserID Is Nothing Then
                ClsUser.Find(" ID= " & ClsRecord.RegUserID)
                lblRegestreduser.Text = ClsUser.EngName
            End If
        End If

        'CheckBox1.Attributes.Add("onclick", "checkRecordCancelDate();")
        ClsObjects.Find("Code='" & Replace(StrTableName, " ", "") & "'")

        UwgPropertyPage.DataSource = ClsRecord.GetRecordHistory(IntRecordID, ClsObjects.ID, "", StrTableName)
        UwgPropertyPage.DataBind()

    End Sub

    Protected Sub btnAddField_Click(ByVal sender As Object, ByVal e As Infragistics.WebUI.WebDataInput.ButtonEventArgs) Handles btnAddField.Click
        Dim IntRecordID As Integer = Request.QueryString.Item("ID")
        Dim StrTableName As String = Request.QueryString.Item("TableName")

        Dim ClsRecord As New Clssys_RecordProperties(Page, StrTableName)
        If CheckBox1.Checked = True Then
            If IsNothing(WebDateChooser1.Value) Then
                If ClsRecord.SetRecordPropertiesCancelDate(IntRecordID, Convert.ToDateTime(DateTime.Now), StrTableName) Then
                    lblRecordCancelDate.Text = Convert.ToDateTime(DateTime.Now)
                End If
            Else
                If WebDateChooser1.Value.ToString = "" Then
                    WebDateChooser1.Value = Convert.ToDateTime(DateTime.Now)
                End If
                If ClsRecord.SetRecordPropertiesCancelDate(IntRecordID, Convert.ToDateTime(WebDateChooser1.Value), StrTableName) Then
                    lblRecordCancelDate.Text = Convert.ToDateTime(WebDateChooser1.Value)
                End If
            End If
        Else
            ClsRecord.SetRecordPropertiesCancelDate(IntRecordID, Nothing, StrTableName)
            lblRecordCancelDate.Text = ""
        End If
        Venus.Shared.Web.ClientSideActions.ClosePage(Page)
    End Sub
End Class
