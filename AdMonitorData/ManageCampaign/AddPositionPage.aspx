<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddPositionPage.aspx.cs" Inherits="AdMonitorData.AddPositionPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxCallback" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(3);
        });
        </script>
    <script type="text/javascript">
        !window.jQuery && document.write('<script src="/Scripts/jquery-1.4.1.min.js\"><\/script>');
        </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".showbanner").each(function () {
                $(this).fancybox({ 'transitionIn': 'elastic', 'transitionOut': 'elastic' });
            });
            $(".showimage").each(function () {
                $(this).fancybox({ 'width': '85%', 'height': '85%', 'autoScale': false, 'transitionIn': 'none', 'transitionOut': 'none', 'type': 'iframe' });
            });

        });
        </script>
    <title>Add Position Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <dx:ASPxCallback ID="ASPxCallback1" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <div class="title1">
        Add Position for Banner Page<br />
        <hr />
    </div>
    <div>
        Number of banner not add campaign or position:<b><%=bannerNotCampaign %></b>
        <br />
        Number of banner not add position: <b><%=bannerNotPosition %></b>
        <br />
        Number of new campaign today:<b style="color:#f00"> <%=newCampaignToday%></b>
        <br />
        Number of banner updated information today:<b style="color:#f00"> <%=bannerAddCampaign_ToDay %></b>
        <hr />
    </div>
    <dx:ASPxLabel ID="Label1" runat="server" Text="" Visible="false">
    </dx:ASPxLabel>
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table>
            <tr>
                <td>
                    <div>Website</div>
                    <br />
                    <div>Page</div>
                </td>
                <td style="width: 300px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dx:ASPxComboBox ID="rcbxSite" runat="server" Width="400px" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains" AutoPostBack="true" OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                            Callback.PerformCallback();
                                            LoadingPanel.Show();
                                        }" />
                            </dx:ASPxComboBox>

                            <dx:ASPxComboBox ID="rcbxPage" runat="server" Width="400px" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains" AutoPostBack="true" OnSelectedIndexChanged="rcbxPage_SelectedIndexChanged">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                                Callback.PerformCallback();
                                                LoadingPanel.Show();
                                            }" />
                            </dx:ASPxComboBox>
                            <asp:Literal ID="literalShowLink" runat="server"></asp:Literal>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <dx:ASPxLabel ID="lblflag" runat="server" Visible="false">
    </dx:ASPxLabel>
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" Width="100%" Settings-GridLines="Both" EnableRowsCache="false" OnPageIndexChanged="rGrid_PageIndexChanged" OnLoad="rGrid_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Banner" Width="300px" CellStyle-HorizontalAlign="Center">
                            <DataItemTemplate>
                                <%#Eval("Type").ToString().ToLower() == "image" ? "<img style='width:300px' src='" + (Eval("Source").ToString()) + "'/>" : "<embed src='" +(Eval("Source").ToString()) + "' width='300px' wmode='transparent'></embed>"%>
                                <p>
                                    <a class="showbanner" href="<%#Eval("Source")%>" onclick="" target="_blank">View full size</a>
                                </p>
                                <p>
                                    <a href="<%#Eval("Page.Link")%>" target="_blank">Go to page</a>
                                </p>
                                <p>
                                    Date Create: <%#Eval("CreateDate") != null ? ((DateTime)Eval("CreateDate")).ToString("dd/MM/yyyy") : "N/A" %>
                                </p>

                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Page Image" Width="75px" CellStyle-HorizontalAlign="Center">
                            <DataItemTemplate>
                               <p> 
                                   <a class="showimage" href="/ManageBanner/ShowImage.aspx?id=<%# Eval("ID") %>" target="_blank">See Capture</a>
                               </p>
                                <p>
                                    <%# Eval("Width") == null ? "" : Eval("Width") + " x " + Eval("Height")%>
                                </p>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Position" CellStyle-HorizontalAlign="Center">
                            <DataItemTemplate>
                                <div id='result<%#Eval("ID") %>'></div>
                                <%#EditPosition(Eval("ID").ToString(), (string)Eval("Campaign.Name"), (string)Eval("Position.Name"))%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Campaign"  CellStyle-HorizontalAlign="Justify">
                    <DataItemTemplate>
                        <%#Eval("Campaign.Name")%>
                    </DataItemTemplate>
                </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Banner" CellStyle-HorizontalAlign="Center">
                            <DataItemTemplate>
                                <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("ID") %>' runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="LinkButton1_Click">Delete</asp:LinkButton>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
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
                </dx:ASPxGridView>
                <asp:LinqDataSource ID="ComboBoxDataSource" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
                    EntityTypeName="" TableName="Campaigns" Where="IsDeleted != @IsDeleted" OrderBy="ID DESC">
                    <WhereParameters>
                        <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
                    </WhereParameters>
                </asp:LinqDataSource>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div style="position: fixed; top: 100%; right: 0%; width: 64px; height: 64px; display: none"
        id="load">
        <img src="/images/ajaxload.gif" />
    </div>
    <%--    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server"></dx:ASPxLoadingPanel>--%>
    <div style="margin-left: 400px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel" Modal="True">
                </dx:ASPxLoadingPanel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
</asp:Content>
