<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CampaignDetailPage.aspx.cs" Inherits="AdMonitorData.CampaignDetailPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxEditors" tagprefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(3);
        });
    </script>
    <script type="text/javascript">
        !window.jQuery && document.write('<script src="/Scripts/jquery-1.5.1.min.js"><\/script>');
    </script>
    <title>Campaign Detail Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        <%if (campaign != null)
          { %>
        <table>
            <tr>
                <td>
                    <a href="CampaignPage.aspx">Campaign</a>
                </td>
                <td>
                    <b>
                        <%=campaign.Name %></b>
                </td>
            </tr>
            <tr>
                <td>
                    Start day
                </td>
                <td>
                    <b>
                        <%=campaign.StartDate != null ? String.Format("{0:dd/MM/yyyy}", campaign.StartDate):"N/A" %></b>
                </td>
            </tr>
            <tr>
                <td>
                    End day
                </td>
                <td>
                    <b><b>
                        <%=campaign.EndDate != null ? String.Format("{0:dd/MM/yyyy}", campaign.EndDate):"N/A" %></b></b>
                </td>
            </tr>
            <tr>
                <td>
                    Ad New Status
                </td>
                <td>
                    <%if (!string.IsNullOrEmpty(campaign.AdNewStatus))
                      {%>
                    <b>
                        <%=campaign.AdNewStatus%></b>
                    <%}
                      else
                      { %>
                    <b>N/A</b>
                    <%} %>
                </td>
            </tr>
            <tr>
                <td>
                    Model
                </td>
                <td>
                    <a href="ModelPage.aspx?id=<%=campaign.Model.ID%>" target="_blank"><b>
                        <%=campaign.Model.Name%></b></a>
                </td>
            </tr>
        </table>
        <%} %>
    </div>
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    </div>
    <br />
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" Width="100%" AutoGenerateColumns="False" OnLoad="rGrid_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Banner" VisibleIndex="0">
                            <DataItemTemplate>
                                <%#Eval("Source") == null ? "" : Eval("Type").ToString().ToLower() == "image" ? "<img style='width:auto' src='" + Eval("Source").ToString() + "'/>" : "<embed src='" + Eval("Source").ToString() + "' style='width:auto' wmode='transparent'></embed>"%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Position" VisibleIndex="1">
                            <DataItemTemplate>
                                <%#Eval("PositionID") == null ? "<a href='Banner.aspx?id=" + Eval("ID") + "' >Add new position</a>" : Eval("Position.Name") + "<br/><a href='Banner.aspx?id=" + Eval("ID") + "' >Edit position</a>"%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Size" VisibleIndex="2" FieldName="Size">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Site" VisibleIndex="3">
                            <DataItemTemplate>
                                <a href="<%#Eval("Page.Site.Link") %>" target="_blank"><%#Eval("Page.Site.Name") %></a>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Page" VisibleIndex="4">
                            <DataItemTemplate>
                                <a href="<%#Eval("Page.Link") %>" target="_blank"><%#Eval("Page.Name") %></a>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior AllowSelectByRowClick="True" />
                    <SettingsPager PageSize="20">
                        <FirstPageButton Visible="True">
                        </FirstPageButton>
                        <LastPageButton Visible="True">
                        </LastPageButton>
                        <PageSizeItemSettings Visible="True">
                        </PageSizeItemSettings>
                    </SettingsPager>
                    <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" />
                </dx:ASPxGridView>                
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
