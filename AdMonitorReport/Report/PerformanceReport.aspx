<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PerformanceReport.aspx.cs" Inherits="AdMonitorReport.Report.PerformanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script id="dxss_PerformanceReport" type="text/javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            endRequestHandler(null, null);
        })

        function endRequestHandler(sender, e) {
            hideContentLoading();
        }

        $(window).resize(function () {
        })

        function showLoading() {
            showContentLoading('<%= Request["prefix"] %>');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
</asp:Content>
