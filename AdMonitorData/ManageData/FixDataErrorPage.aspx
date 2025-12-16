<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FixDataErrorPage.aspx.cs" Inherits="AdMonitorData.FixDataErrorPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(6);
        });
    </script>
    <title>Fix data error Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <dx:ASPxButton ID="btnFixPosition" runat="server" Text="FIX POSITION" OnClick="btnFixPosition_Click"></dx:ASPxButton>
    <dx:ASPxGridView ID="grid" runat="server" SettingsPager-PageSize="5000"></dx:ASPxGridView>
    <dx:ASPxButton ID="btnFixModel" runat="server" Text="FIX MODEL" OnClick="btnFixModel_Click"></dx:ASPxButton>
    <dx:ASPxButton ID="btnFixCampaign" runat="server" Text="FIX CAMPAIGN" OnClick="btnFixCampaign_Click"></dx:ASPxButton>

    <dx:ASPxButton ID="btnAddAdvertiser" runat="server" Text="Add advertiser" OnClick="btnAddAdvertiser_Click"></dx:ASPxButton>
</asp:Content>
