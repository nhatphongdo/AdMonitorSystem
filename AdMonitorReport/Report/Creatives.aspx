<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Creatives.aspx.cs"
    Inherits="AdMonitorReport.Report.Creatives" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        body {
            height: auto;
        }
    </style>
    <script type="text/javascript">
        function downloadURL(url) {
            //var iframe;
            //iframe = document.getElementById("hiddenDownloader");
            //if (iframe == null) {
            //    iframe = document.createElement('iframe');
            //    iframe.id = "hiddenDownloader";
            //    iframe.style.display = 'none';
            //    document.body.appendChild(iframe);
            //}
            //iframe.src = url;
            //window.location.href("/Report/DownloadBanner.aspx?link=" + url);
            $.ajax({
                type: 'POST',
                url: '/Report/DownloadBanner.aspx',
                data: 'link=' + url,
                success: function (html) {
                    alert("Download completed!");
                }
            });
        }
        function downloadClick() {
            downloadURL($('#DownloadLink').val());
        }
        function ViewBannerClick(element, key) {
            alert(key);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="DownloadLink" runat="server" ClientIDMode="Static" />
    <div style="text-align: center;">
        <dx:ASPxObjectContainer ID="CreativeObject" runat="server"></dx:ASPxObjectContainer>
    </div>
    <div style="margin: 10px auto; width: 200px;">
        <dx:ASPxButton ID="DownloadButton" runat="server" Text="Download creative" Width="200px"
            OnClick="DownloadButton_Click">
        </dx:ASPxButton>
    </div>
    <div>
        <dx:ASPxGridView ID="PositionView" runat="server" AutoGenerateColumns="False"
            Width="100%">
            <Columns>
                <dx:GridViewDataTextColumn Caption="Site name" FieldName="Site"
                    VisibleIndex="0">
                    <HeaderStyle Font-Bold="True" Font-Italic="False" HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Center" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Page name" FieldName="Page"
                    VisibleIndex="1">
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Center" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Position name" FieldName="Position"
                    VisibleIndex="2">
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Center" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="View banner" FieldName="Banner" VisibleIndex="3">
                    <DataItemTemplate>
                        <a href="/Report/Creatives.aspx?id=<%= Request["id"] %>&bannersource=<%# Eval("Banner") %>">View </a>
                    </DataItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Center" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Download Banner" FieldName="Banner" VisibleIndex="4">
                    <DataItemTemplate>
                        <dx:ASPxButton ID="DownloadButton" runat="server" Text="Download" Width="100px"
                            PostBackUrl='<%# "~/Report/DownloadBanner.aspx?link=" + Eval("Banner").ToString() %>'>
                        </dx:ASPxButton>
                    </DataItemTemplate>
                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" />
                </dx:GridViewDataTextColumn>
            </Columns>
        </dx:ASPxGridView>
    </div>
</asp:Content>
