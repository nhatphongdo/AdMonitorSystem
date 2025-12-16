<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BannerAddedInfoPage.aspx.cs" Inherits="AdMonitorData.ManageBanner.BannerAddedInfoPage" %>
<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxCallback" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(2);
        });
    </script>
    <title>Check banner Old</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div class="title1">
        Check Banner Old<br />
        </div>
        <hr />
        <dx:ASPxCallback ID="ASPxCallback1" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <dx:ASPxLabel ID="Label1" runat="server" Text="" Visible="false">
    </dx:ASPxLabel>
    <div style="margin-left: 230px;" >
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table>
            <tr>
                <td class="title-brannerpage" style="padding-top:10px;">
                    <div style="padding-top:10px;">
                        Website</div>
                    <div>
                        Page</div>
                    <div style="padding-top:10px;">
                        Position</div>
                    
                </td>
                <td style="width: 600px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" Width="200px" AutoPostBack="true" CallbackPageSize="10"  OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged" IncrementalFilteringMode="Contains" DropDownHeight="220px">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                            Callback.PerformCallback();
                                            LoadingPanel.Show();
                                        }" />
                            </dx:ASPxComboBox>
                            <dx:ASPxComboBox ID="rcbxPage" CssClass="comboUpdate" runat="server" AutoPostBack="true" Width="200" OnSelectedIndexChanged="rcbxPage_SelectedIndexChanged" ValueType="System.String" IncrementalFilteringMode="Contains" DropDownHeight="220px" CallbackPageSize="10">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                            Callback.PerformCallback();
                                            LoadingPanel.Show();
                                        }" />
                            </dx:ASPxComboBox>
                            <dx:ASPxComboBox ID="rcbxPosition" runat="server" CssClass="comboUpdate" AutoPostBack ="true" Width="200" OnSelectedIndexChanged="rcbxPosition_SelectedIndexChanged" ValueType="System.String" IncrementalFilteringMode="Contains" DropDownHeight="220px" CallbackPageSize="10" >
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                            Callback.PerformCallback();
                                            LoadingPanel.Show();
                                        }" />
                            </dx:ASPxComboBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <div style="margin-left: 400px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <img src="images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <dx:aspxgridview ID="rGrid" runat="server" AutoGenerateColumns="False" Width="100%" Settings-GridLines="Both" EnableRowsCache="false">
                    <Columns>
                        <dx:gridviewdatatextcolumn Caption="Banner" Width="300px" CellStyle-HorizontalAlign="Center" VisibleIndex="0">
                            <DataItemTemplate>
                                <%#Eval("Type").ToString().ToLower() == "image" ? "<img style='width:250px;height:300px' src='" + (Eval("Source").ToString()) + "'/>" : "<embed src='" +(Eval("Source").ToString()) + "' width='350px' wmode='transparent'></embed>"%>
                                      
                                      <p>
                                       <a  class="showbanner" href="<%#Eval("Source")%>" onclick="" target="_blank">View full size</a>
                                      </p>
                                <p>
                                    <a class="showimage" href="ShowImage.aspx?id=<%# Eval("ID") %>" target="_blank">See Capture</a> 
                                </p>
                                      <p>
                                      Date Create: <%# Eval("CreateDate") == null?"N/A":((DateTime)Eval("CreateDate")).ToString("dd/MM/yyyy") %>
                                      </p>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:gridviewdatatextcolumn>
                        <dx:gridviewdatatextcolumn Caption="Position" FieldName="Position" Width="120px" CellStyle-HorizontalAlign="Center" VisibleIndex="1">
                          <%--  <DataItemTemplate>
                            <%#Eval("Position.Name")%>
                            </DataItemTemplate>--%>
                        </dx:gridviewdatatextcolumn>
                        <dx:gridviewdatatextcolumn Caption="Campaign" FieldName="Campaign" Width="280px" CellStyle-HorizontalAlign="Center" VisibleIndex="2">
                        <%--    <DataItemTemplate>
                                <%#Eval("Campaign.Name")%>
                            </DataItemTemplate>--%>
                        </dx:gridviewdatatextcolumn>
                        <dx:gridviewdatatextcolumn Caption="Banner" CellStyle-HorizontalAlign="Center" VisibleIndex="3">
                            <DataItemTemplate>
                                <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("ID") %>' runat="server"
                            OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="LinkButton1_Click">Delete</asp:LinkButton>
                            </DataItemTemplate>
                        </dx:gridviewdatatextcolumn>
                    </Columns>
                    <Styles>
                        <Header HorizontalAlign="Center" />
                    </Styles>
                    <SettingsBehavior AllowSelectByRowClick="True" />
                    <SettingsPager PageSize="50">
                        <FirstPageButton Visible="True">
                        </FirstPageButton>
                        <LastPageButton Visible="True">
                        </LastPageButton>
                        <PageSizeItemSettings Visible="True">
                        </PageSizeItemSettings>
                    </SettingsPager>
                    <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" />
                </dx:aspxgridview>

            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
            EntityTypeName="" TableName="Banners" Where="IsDeleted != @IsDeleted">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
    <div style="position: fixed; top: 100%; right: 0%; width: 64px; height: 64px; display: none"
        id="load">
        <img src="/images/loader64.gif" /></div
</asp:Content>
