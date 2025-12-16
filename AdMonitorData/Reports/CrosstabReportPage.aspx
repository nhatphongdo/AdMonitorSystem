<%@ Page Title="" Language="C#" MasterPageFile="~/Reports/Report.Master" AutoEventWireup="true"
    CodeBehind="CrosstabReportPage.aspx.cs" Inherits="AdMonitorData.Reports.CrosstabReport" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../Scripts/jquery-1.4.3.min.js" type="text/javascript"></script>
    <script src="../Scripts/jquery.fancybox-1.3.4.pack.js" type="text/javascript"></script>
    <script src="../Scripts/jquery.js" type="text/javascript"></script>
    <script src="../Scripts/jquery-1.4.1-vsdoc.js" type="text/javascript"></script>
    <link href="../Styles/jquery.fancybox-1.3.4.css" rel="stylesheet" type="text/css" />
    <script src="../Scripts/jquery.easing-1.3.pack.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/jquery.mousewheel-3.0.4.pack.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".showdialog").each(function () {
                $(this).fancybox({
                    'width': '70%',
                    'height': '60%',
                    'autoScale': true,
                    'transitionIn': 'none',
                    'transitionOut': 'none',
                    'type': 'iframe'
                });
            });
        });
    </script>
    <style type="text/css">
        .RadTreeList .rtlTable td, .RadTreeList .rtlTable th
        {
            line-height: 1.3;
        }
        .siFieldset
        {
            width: 310px;
            padding: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- content start -->
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" />
    <%--      <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" />
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="RadTreeList1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RadTreeList1" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="SelectedItemsLabel" />
                </UpdatedControls>
            </telerik:AjaxSetting>
<%--            <telerik:AjaxSetting AjaxControlID="RadTreeList2">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RadTreeList2" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="SelectedItemLabel" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="CheckBox1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RadTreeList1" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="SelectedItemsLabel" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%
        </AjaxSettings>
    </telerik:RadAjaxManager>--%>
       <a class="showdialog" href="/Reports/ShowCrosstab.aspx" target="_blank">Attribute</a>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
        <ContentTemplate>
            <table>
                <%--        <thead>
           <tr>
                <th>
            <%--        <qsf:configuratorpanel runat="server" ID="ConfigurationPanel1" 
                        Title="Configurator">
                        <table>
                            <tr>
                                <td>
<asp:CheckBox OnCheckedChanged="CheckBox1_CheckedChanged" runat="server" ID="CheckBox1"
AutoPostBack="true" Text="Allow Recursive Selection (Used in multi row selection example)" />
                                </td>
                            </tr>
                        </table>
                    </qsf:configuratorpanel>--%>
                <%-- Multi row selection--%
                </th>
            </tr>
        </thead>--%>
                <tbody>
                    <tr valign="top">
                        <td>
                            <telerik:RadTreeList ID="RadTreeList1" runat="server" Width="330px" OnNeedDataSource="RadTreeList1_NeedDataSource"
                                DataKeyNames="ID" ParentDataKeyNames="TypeID" AutoGenerateColumns="false" AllowMultiItemSelection="true">
                                <Columns>
                                    <telerik:TreeListSelectColumn HeaderStyle-Width="38px">
                                    </telerik:TreeListSelectColumn>
                                    <%--<telerik:TreeListBoundColumn DataField="ID" HeaderText="" UniqueName="ID" HeaderStyle-Width="80px" />--%>
                                    <telerik:TreeListBoundColumn DataField="Name" HeaderText="ATTRIBUTES" UniqueName="Name" />
                                </Columns>
                            </telerik:RadTreeList>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Selected items:
                            <fieldset class="siFieldset">
                                <asp:Label ID="SelectedItemsLabel" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--<telerik:RadFormDecorator ID="RadFormDecorator1" runat="server" DecoratedControls="Fieldset" />
    <!-- content end -->
    <telerik:Footer runat="server" ID="Footer1"></telerik:Footer>--%>
</asp:Content>
