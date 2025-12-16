<%@ Page Title="" Language="C#" MasterPageFile="~/Reports/Report.Master" AutoEventWireup="true"
    CodeBehind="PlanReportPage.aspx.cs" Inherits="AdMonitorData.Reports.PlanReportPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <%--    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(2);
            ShowToolTip();

        });
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="rp-title">
        Plan Report
    </div>
    <div class="rp-inputbox">
        <%--<div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>--%>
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
                                        <%--<asp:Button ID="btnChooseAdvertiser" runat="server" Text="Choose this Advertiser"
                                            OnClick="btnChooseAdvertiser_Click" />--%>
                                        <dx:ASPxButton ID="btnChooseAdvertiser" runat="server" Text="Choose this Advertiser"
                                            OnClick="btnChooseAdvertiser_Click">
                                        </dx:ASPxButton>
                                    </td>
                                    <td>
                                        Break by
                                        <%--<asp:RadioButton ID="RadioButtonDay" runat="server" GroupName="BreakBy" Text="Day"
                                            Checked="true" />--%>
                                        <dx:ASPxRadioButton ID="RadioButtonDay" runat="server" GroupName="BreakBy" Text="Day"
                                            Checked="true">
                                        </dx:ASPxRadioButton>
                                        <%--<asp:RadioButton ID="RadioButtonWeek" runat="server" GroupName="BreakBy" Text="Week" />--%>
                                        <dx:ASPxRadioButton ID="RadioButtonWeek" runat="server" GroundName="BreakBy" Text="Week">
                                        </dx:ASPxRadioButton>
                                        <%--<asp:RadioButton ID="RadioButtonMonth" runat="server" GroupName="BreakBy" Text="Month" />--%>
                                        <dx:ASPxRadioButton ID="RadioButtonMonth" runat="server" GroundName="BreakBy" Text="Month">
                                        </dx:ASPxRadioButton>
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
                                        <%--<asp:Button ID="Button1" runat="server" Text="Choose this Brand" OnClick="Button1_Click" />--%>
                                        <dx:ASPxButton ID="Button1" runat="server" Text="Choose this Brand" OnClick="Button1_Click">
                                        </dx:ASPxButton>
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
                                        <%--<asp:CheckBox ID="cbxVND" runat="server" Text="VND" />--%>
                                        <dx:ASPxCheckBox ID="cbxVND" runat="server" Text="VND">
                                        </dx:ASPxCheckBox>
                                        <%--<asp:CheckBox ID="cbxUSD" runat="server" Text="USD" />--%>
                                        <dx:ASPxCheckBox ID="cbxUSD" runat="server" Text="USD">
                                        </dx:ASPxCheckBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div>
                            <%--<asp:Label ID="LabletableCamps" runat="server" Text=""></asp:Label>--%>
                            <dx:ASPxLabel ID="LabletableCamps" runat="server" Text="">
                            </dx:ASPxLabel>
                            <table class="select-box" cellpadding="0" cellspacing="0">
                            </table>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="button-container" style="min-height: 100px;">
            <%--<asp:Button Width="100px" runat="server" ID="btnSeeReport" Text="See Report" OnClick="SeeReport_Click"
                CssClass="button" />--%>
            <dx:ASPxButton Width="100px" runat="server" ID="btnSeeReport" Text="See Report" OnClick="SeeReport_Click"
                CssClass="button">
            </dx:ASPxButton>
            <br />
            <%--<asp:Button Width="100px" runat="server" ID="btnSaveReport" Text="Export to excel"
                CssClass="button" OnClick="btnSaveReport_Click" />--%>
            <dx:ASPxButton Width="100px" runat="server" ID="btnSaveReport" Text="Export to excel"
                CssClass="button" OnClick="btnSaveReport_Click">
            </dx:ASPxButton>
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
</asp:Content>
