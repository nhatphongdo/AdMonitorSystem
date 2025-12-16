<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlanReport.aspx.cs" Inherits="AdMonitorData.Reports.PlanReport" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="../Scripts/jquery-1.4.1.js"></script>
    <script type="text/javascript" src="../Scripts/site.js"></script>
    <script src="../Scripts/conversion.js" type="text/javascript"></script>
    <script type="text/javascript" src="/Scripts/jquery.fancybox-1.3.4.pack.js"></script>
    <script type="text/javascript" src="/Scripts/jquery.mousewheel-3.0.4.pack.js"></script>
    <link href="~/Styles/jquery.fancybox-1.3.4.css" media="screen" rel="stylesheet" type="text/css" />
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
    <link href="~/Styles/qsf.css" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
    <div class="rp-title">
        Plan Report
    </div>
    <div class="rp-inputbox">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="rp-left">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField ID="ListAdvertiserID" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="ListBrandID" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="ListCampaignID" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="ListSiteID" runat="server" ClientIDMode="Static" />
                    <div class="success">
                        <%=msg %></div>
                    <div class="rp-bannerleft">
                        <div class="rp-leftColRe">
                            <table>
                                <tr>
                                    <td>
                                        Advertiser
                                    </td>
                                    <td>
                                        <telerik:RadComboBox ID="rcbxAdvertiser" runat="server" type="text" EmptyMessage="Choose a advertiser"
                                            Height="200px" Width="300" HighlightTemplatedItems="true" EnableAutomaticLoadOnDemand="true"
                                            ShowMoreResultsBox="true" EnableVirtualScrolling="true" ItemsPerRequest="10">
                                        </telerik:RadComboBox>
                                        <asp:Button ID="btnChooseAdvertiser" runat="server" Text="Choose this Advertiser"
                                            OnClick="btnChooseAdvertiser_Click" />
                                    </td>
                                    <td>
                                        Break by
                                        <asp:RadioButton ID="RadioButtonDay" runat="server" GroupName="BreakBy" Text="Day"
                                            Checked="true" />
                                        <asp:RadioButton ID="RadioButtonWeek" runat="server" GroupName="BreakBy" Text="Week" />
                                        <asp:RadioButton ID="RadioButtonMonth" runat="server" GroupName="BreakBy" Text="Month" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Brand
                                    </td>
                                    <td>
                                        <telerik:RadComboBox ID="rcbxBrand" runat="server" type="text" EmptyMessage="Choose a brand"
                                            Height="200px" Width="300" HighlightTemplatedItems="true" EnableAutomaticLoadOnDemand="true"
                                            ShowMoreResultsBox="true" EnableVirtualScrolling="true" ItemsPerRequest="10">
                                        </telerik:RadComboBox>
                                        <asp:Button ID="Button1" runat="server" Text="Choose this Brand" OnClick="Button1_Click" />
                                    </td>
                                    <td>
                                        Date from
                                        <asp:TextBox runat="server" ID="txtfromday" Width="80"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" PopupButtonID="txtfromday"
                                            TargetControlID="txtfromday" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        To
                                        <asp:TextBox runat="server" ID="txttoday" Width="80"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="txttoday"
                                            TargetControlID="txttoday" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td>
                                        Foreign exchange
                                        <asp:CheckBox ID="cbxVND" runat="server" Text="VND" />
                                        <asp:CheckBox ID="cbxUSD" runat="server" Text="USD" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div>
                            <asp:Label ID="LabletableCamps" runat="server" Text=""></asp:Label>
                            <table class="select-box" cellpadding="0" cellspacing="0">
                            </table>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="button-container" style="min-height: 100px;">
            <asp:Button Width="100px" runat="server" ID="btnSeeReport" Text="See Report" OnClick="SeeReport_Click"
                CssClass="button" />
            <br />
            <asp:Button Width="100px" runat="server" ID="btnSaveReport" Text="Export to excel"
                CssClass="button" OnClick="btnSaveReport_Click" />
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div style="margin-left: 350px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2">
            <ProgressTemplate>
                <img src="../images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <style type="text/css">
        .displaybox table tr
        {
            border: none;
        }
        .displaybox table tr td
        {
            border: 1px solid #bbb;
        }
    </style>
    <div class="rp-displaybox">
        <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto">
            <%
                if (isClick)
                {%>
            <%=result %>
            <%
                }
            %>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
