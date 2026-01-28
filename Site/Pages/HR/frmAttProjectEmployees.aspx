<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAttProjectEmployees.aspx.vb"
    Inherits="frmAttProjectEmployees" Culture="auto" UICulture="auto" %>

<%@ Register Assembly="Infragistics35.WebUI.UltraWebTab.v11.1, Version=11.1.20111.1006, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.UltraWebTab" TagPrefix="igtab" %>
<%@ Register Assembly="Infragistics35.WebUI.WebDataInput.v11.1, Version=11.1.20111.1006, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebGrid.v11.1, Version=11.1.20111.1006, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.UltraWebGrid" TagPrefix="igtbl" %>
<%@ Register TagPrefix="igmisc" Namespace="Infragistics.WebUI.Misc" Assembly="Infragistics35.WebUI.Misc.v11.1, Version=11.1.20111.1006, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebNavigator.v11.1, Version=11.1.20111.1006, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.UltraWebNavigator" TagPrefix="ignav" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>* Venus Payroll * ~ frmAttProjectEmployees</title>
    <script src="Scripts/App_JScript.js" type="text/javascript"></script>
    <script src="Scripts/App_JScript_M.js" type="text/javascript"></script>
    <script src="Scripts/App_OtherFields_JScript.js" type="text/javascript"></script>
    <script src="Scripts/App_Search_JScript.js" type="text/javascript"></script>
    <script src="Scripts/App_JScript_PayRoll.js" type="text/javascript"></script>
    <script src="../../Common/Script/JQuery/jquery-1.6.2.js" type="text/javascript"></script>
    <script src="../../Common/Script/JQuery/jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        // flag to add listener for resize events
        var _onloadFlag = true;
        function adjustHeight() {
            var myHeight = 0;
            if (typeof (window.innerWidth) == 'number') {
                myHeight = window.innerHeight;
            } else if (document.documentElement && (document.documentElement.clientWidth || document.documentElement.clientHeight)) {
                myHeight = document.documentElement.clientHeight;
            } else if (document.body && (document.body.clientWidth || document.body.clientHeight)) {
                myHeight = document.body.clientHeight;
            }
            var tab = igtab_getTabById('UltraWebTab1');
            // <td> which is used as content pane
            var cp = document.getElementById(tab.ID + '_cp');
            // <table> of tab
            var table = tab.element;
            // <div> container of tab
            var container = table.parentNode;
            // height available for tab
            var height = container.clientHeight;
            height = (myHeight - 85);
            if (!height) return;
            // difference between heights of tab and content pane
            var heightShift = tab._myHeightShift;
            // 4 - is adjustment for top/bottom borders of tab
            if (!heightShift)
                heightShift = tab._myHeightShift = (table.offsetHeight - cp.offsetHeight + 4);
            // calculate height for content pane (can be improved for different browsers)
            height -= heightShift;
            if (height < 0) return;
            // set height of content pane to make height of tab to fit with container
            if (table.offsetHeight < (myHeight - 85)) {
                cp.style.height = height + 'px';
            }
            if (!_onloadFlag)
                return;
            _onloadFlag = false;
            // process onresize events
            ig_shared.addEventListener(window, 'resize', adjustHeight);
        }
        var ODialoge;
        var OSender;
        function OpenModal1(pageurl, height, width, CheckID, SenderCtrl) {
            if (CheckID == false) {
                var page = pageurl;
                var $dialog = $('<div></div>')
              .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
              .dialog({
                  autoOpen: false,
                  modal: true,
                  height: height,
                  width: width
              });
                ODialoge = $dialog;
                OSender = SenderCtrl;
                $dialog.dialog('open');
            }
        }
        function CloseIt(retvalue) {
            if (retvalue != "") {
                var Sender = window.document.getElementById(OSender);
                Sender.value = retvalue;
                Sender.focus();
            }
            var $dialog = ODialoge;
            $dialog.dialog('close');
        }
    </script>
    <script type="text/javascript" id="igClientScript">
        function UltraWebTree1_NodeChecked(treeId, nodeId, bChecked) {
            var selectedNode = igtree_getNodeById(nodeId);
            var childNodes = selectedNode.getChildNodes();
            if (bChecked) {
                for (n in childNodes) {
                    childNodes[n].setChecked(true);
                }
            }
            else {
                for (n in childNodes) {
                    childNodes[n].setChecked(false);
                }
            }
        }
    </script>
    <style type="text/css">
        .style1
        {
            width: 100%;
            height: 15px;
        }
    </style>
</head>
<body style="height: 100%; margin: 0; padding: 0;" onload='adjustHeight()'>
    <form id="frmAttProjectEmployees" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div style="display: none">
    </div>
    <div class="Div_MasterContainer" runat="server" id="DIV">
        <table align="center" style="width: 100%;">
            <tr>
                <td class="Details">
                    <table style="width: 100%; vertical-align: top" cellspacing="0">
                        <tr>
                            <td style="height: 18px">
                                <table style="width: 100%; height: 18px; vertical-align: top; border-bottom: 1px solid silver">
                                    <tr>
                                        <td style="width: 5px">
                                        </td>
                                        <td style="width: 40px; text-align: center;">
                                            <igtxt:WebImageButton ID="btnSave" runat="server" Height="18px" Overflow="NoWordWrap"
                                                Style="cursor: pointer;" UseBrowserDefaults="False" Width="24px">
                                                <Alignments TextImage="ImageBottom" />
                                                <Appearance>
                                                    <Image Url="~/Common/Images/ToolBox/Hr_ToolBox/SaveN.png" />
                                                </Appearance>
                                            </igtxt:WebImageButton>
                                        </td>
                                        <td style="width: 5px">
                                            <asp:Label ID="Label7" runat="server" Text="|"></asp:Label>
                                        </td>
                                        <td style="width: 40px; text-align: center;">
                                            <igtxt:WebImageButton ID="btnPrint" runat="server" Height="18px" Overflow="NoWordWrap"
                                                Style="cursor: pointer;" UseBrowserDefaults="False" Width="24px">
                                                <Alignments TextImage="ImageBottom" />
                                                <Appearance>
                                                    <Image Url="~/Common/Images/ToolBox/Hr_ToolBox/Print.png" />
                                                </Appearance>
                                            </igtxt:WebImageButton>
                                        </td>
                                        <td style="width: 5px">
                                        </td>
                                        <td style="width: 40px; text-align: center;">
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                </table>
                                <table style="width: 100%; height: 42px; vertical-align: top">
                                    <tr>
                                        <td style="width: 32px; vertical-align: top">
                                            <asp:Image ID="Image_Logo" runat="server" ImageAlign="Middle" ImageUrl="~/Common/Images/ToolBox/Hr_ToolBox/edit.png" />
                                        </td>
                                        <td style="width: 50%; vertical-align: middle">
                                            <asp:Label ID="Label_Header" runat="server">تنقلات الموظفين بين المشاريع</asp:Label>
                                        </td>
                                        <td style="width: 50%; vertical-align: middle">
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <igtab:UltraWebTab ID="UltraWebTab1" runat="server" EnableAppStyling="True" SkinID="Default">
                        <Tabs>
                            <igtab:Tab Text="عام">
                                <ContentTemplate>
                                    <div>
                                        <table style="width: 100%; vertical-align: top" cellspacing="0">
                                            <tr>
                                                <td style="width: 100%; vertical-align: top" colspan="3">
                                                    <div>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td style="width: 10px;">
                                                                </td>
                                                                <td style="width: 10%;">
                                                                </td>
                                                                <td style="width: 39%;">
                                                                    <asp:Label ID="Label_Title3" runat="server" SkinID="Label_WarningBold" 
                                                                        Text="جميع حركات الحضور والانصراف للموظفين المحولين سيتم الغائها من تاريخ التحويل"></asp:Label>
                                                                </td>
                                                                <td>
                                                                </td>
                                                                <td style="width: 10%;">
                                                                </td>
                                                                <td style="width: 39%;">
                                                                </td>
                                                                <td style="width: 5px;">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 100%; vertical-align: top" colspan="3">
                                                    <div>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td style="width: 10px;">
                                                                </td>
                                                                <td style="width: 10%;">
                                                                    <asp:Label ID="lblProject" runat="server" SkinID="Label_DefaultNormal" Text="إختر المشروع"
                                                                        Width="80px"></asp:Label>
                                                                </td>
                                                                <td style="width: 39%;">
                                                                    <asp:DropDownList ID="ddlProject" runat="server" AutoPostBack="True" SkinID="DropDownList_LargNormal">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                </td>
                                                                <td style="width: 10%;">
                                                                    <asp:Label ID="lblTrnsDate" runat="server" SkinID="Label_DefaultNormal" Text="إختر التاريخ"
                                                                        Width="80px"></asp:Label>
                                                                </td>
                                                                <td style="width: 39%;">
                                                                    <igtxt:WebMaskEdit ID="txtTrnsDate" runat="server" InputMask="##/##/####" meta:resourcekey="txtIssueDateResource1"
                                                                        SkinID="WebMaskEdit_Fix" AutoPostBack="True">
                                                                    </igtxt:WebMaskEdit>
                                                                </td>
                                                                <td style="width: 5px;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 10px;">
                                                                </td>
                                                                <td style="width: 10%;">
                                                                    <asp:Label ID="lblReason" runat="server" SkinID="Label_DefaultNormal" Text="سبب التنقل"
                                                                        Width="80px"></asp:Label>
                                                                </td>
                                                                <td style="width: 39%;">
                                                                    <asp:TextBox ID="txtCompanyConditions" runat="server" MaxLength="8000" Height="60px"
                                                                        TextMode="MultiLine" Width="440px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                </td>
                                                                <td style="width: 10%;">
                                                                </td>
                                                                <td style="width: 39%;">
                                                                    &nbsp;</td>
                                                                <td style="width: 5px;">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 2%; vertical-align: top">
                                                </td>
                                                <td style="width: 96%; vertical-align: top">
                                                    <table style="border: thin solid #C0C0C0; width: 100%;">
                                                        <tr>
                                                            <td style="width: 45%;">
                                                                <asp:Label ID="Label_Title2" runat="server" Text="قوائم المشاريع بالموظفين المسندين لها فى التاريخ المحدد"
                                                                    SkinID="Label_CopyRightsBold"></asp:Label>
                                                            </td>
                                                            <td style="width: 10%; vertical-align: top">
                                                            </td>
                                                            <td style="width: 45%;">
                                                                <asp:Label ID="Label_Title1" runat="server" Text="قائمة الموظفين المسندين للمشروع الحالى فى التاريخ المحدد"
                                                                    SkinID="Label_CopyRightsBold"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 45%;">
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCode" runat="server" MaxLength="30" meta:resourcekey="txtCodeResource1"
                                                                                SkinID="TextBox_LargeNormalC" AutoPostBack="True"></asp:TextBox>
                                                                        </td>
                                                                        <td style="width: 25px;">
                                                                            <igtxt:WebImageButton ID="btnSearchCode" runat="server" Height="18px" AutoSubmit="False"
                                                                                meta:resourcekey="btnSearchCodeResource1" Overflow="NoWordWrap" UseBrowserDefaults="False"
                                                                                Width="24px">
                                                                                <Alignments TextImage="ImageBottom" />
                                                                                <Appearance>
                                                                                    <Image Url="./Img/forum_search.gif" />
                                                                                </Appearance>
                                                                            </igtxt:WebImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td style="width: 10%; vertical-align: top">
                                                            </td>
                                                            <td style="width: 45%;">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 2%; vertical-align: top">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 2%; vertical-align: top">
                                                </td>
                                                <td style="width: 96%; vertical-align: top">
                                                    <table style="border: thin solid #C0C0C0; width: 100%;">
                                                        <tr>
                                                            <td style="width: 45%;">
                                                                <ignav:UltraWebTree ID="UltraWebTree_Others" runat="server" CheckBoxes="True" EnableAppStyling="False"
                                                                    Font-Names="Tahoma" Font-Size="10pt" Height="320px" Selectable="False" StyleSetName="Default">
                                                                    <ClientSideEvents NodeChecked="UltraWebTree1_NodeChecked" />
                                                                    <NodePaddings Bottom="7px" />
                                                                </ignav:UltraWebTree>
                                                            </td>
                                                            <td style="width: 5%; vertical-align: top">
                                                                <asp:Button ID="Button1" runat="server" Text="&gt;&gt;&gt;&gt;&gt;" Width="100%"
                                                                    BorderStyle="Solid" BorderWidth="1px" />
                                                            </td>
                                                            <td style="width: 45%;">
                                                                <ignav:UltraWebTree ID="UltraWebTree_Projects" runat="server" CheckBoxes="True" EnableAppStyling="False"
                                                                    Font-Names="Tahoma" Font-Size="10pt" Height="320px" Selectable="False" StyleSetName="Default">
                                                                    <ClientSideEvents NodeChecked="UltraWebTree1_NodeChecked" />
                                                                    <NodePaddings Bottom="7px" />
                                                                </ignav:UltraWebTree>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="width: 2%; vertical-align: top">
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </ContentTemplate>
                            </igtab:Tab>
                        </Tabs>
                    </igtab:UltraWebTab>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
