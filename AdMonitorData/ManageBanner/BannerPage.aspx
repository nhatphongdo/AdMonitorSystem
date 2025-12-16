<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="BannerPage.aspx.cs" Inherits="AdMonitorData.BannerPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
        <script type="text/javascript">
            $(document).ready(function () {
                showleftmenu(2);
            });
        </script>
        <script type="text/javascript">
            !window.jQuery && document.write('<script src="/Scripts/jquery-1.4.1.min.js\"><\/script>');
        </script>
    <style type="text/css">
        td.title-brannerpage div {
            margin-bottom:20px;
            height:25px;
        }
    </style>
    <title>Banner Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title1">
        Banner Page<br />
        </div>
        <hr />
        <div style="font-size: 18px;">
            Tốc độ thêm campaign cho banner: <strong>
                <%=countAllBanner %></strong>/1 tuần<br />
            Ngày dự kiến sẽ thêm được campaign cho tất cả banner: <strong>
                <%=date.ToString("dd/MM") %></strong>
        </div>
        Number of new banner today:<%=newBannerToday %>
        <br />
        Number of banner not add campaign or position:<%=bannerNotCampaign %>
        <br />
        Number of new campaign today:<%=newCampaignToday%>
        <br />
        Number of banner updated information today:<%=bannerAddCampaign_ToDay %>
        <br />
        Number of banner updated information yesterday:<%=bannerAddCampaign_Yesterday %>
        <br />
        Number of banner updated information this week:<%=bannerAddCampaign_ThisWeek %>
        <br />
        Number of banner updated information this month:<%=bannerAddCampaign_ThisMonth %>
        <br />
        Number of banner updated information last month:<%=bannerAddCampaign_LastMonth %>
        <br />
        Number of banner updated information last 3 months:<%=bannerAddCampaign_Last3Month %>
        <hr />
    <%--<asp:Label ID="Label1" runat="server" Text="" Visible="false"></asp:Label>--%>
    <dx:ASPxLabel ID="Label1" runat="server" Text="" Visible="false">
    </dx:ASPxLabel>
    <div>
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
                    
                    <div>
                        List banner</div>
                    <div>
                        Banner Last by date</div>
                </td>
                <td style="width: 600px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" Width="200px" AutoPostBack="true" CallbackPageSize="10" EnableCallbackMode="true" OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged" IncrementalFilteringMode="Contains" DropDownHeight="220px"></dx:ASPxComboBox>
                            <br />
                            <dx:ASPxComboBox ID="rcbxPage" CssClass="comboUpdate" runat="server" AutoPostBack="true" Width="200" OnSelectedIndexChanged="rcbxPage_SelectedIndexChanged" ValueType="System.String" IncrementalFilteringMode="Contains" DropDownHeight="220px" CallbackPageSize="10" EnableCallbackMode="true"></dx:ASPxComboBox>
                            <asp:Literal ID="literalShowLink" runat="server"></asp:Literal>
                            <br />
                            <dx:ASPxComboBox ID="rcbxPosition" runat="server" CssClass="comboUpdate" Width="200" OnSelectedIndexChanged="rcbxPosition_SelectedIndexChanged" ValueType="System.String" IncrementalFilteringMode="Contains" DropDownHeight="220px" CallbackPageSize="10" EnableCallbackMode="true"></dx:ASPxComboBox>
                            <br />
                            <dx:ASPxButton runat="server" ID="Button1" CssClass="comboUpdate left-button" Text="View All"
                                OnClick="Button1_Click" BackColor="#CCCCCC">
                            </dx:ASPxButton>
                            <dx:ASPxButton runat="server" ID="Button2" CssClass="comboUpdate left-button" Text="Banner updated info today"
                                BackColor="#CCCCCC" OnClick="Button2_Click">
                            </dx:ASPxButton>
                            <dx:ASPxButton runat="server" ID="btnNewBannerToday" CssClass="comboUpdate left-button"
                                Text="List new banner yesterday" BackColor="#CCCCCC" OnClick="btnNewBannerYesterday_Click">
                            </dx:ASPxButton>
                            <br />
                            <div>
                                <dx:ASPxDateEdit runat="server" ID="txtselectday" Width="195" EditFormat="Custom" 
                                    CssClass="comboUpdate left-button" EditFormatString="dd/MM/yyyy" >
                                </dx:ASPxDateEdit>
                                <dx:ASPxButton runat="server" ID="viewbutton" Text="View" OnClick="viewbutton_Click"
                                    BackColor="#CCCCCC" class="left-button" style="margin-top:5px;">
                                </dx:ASPxButton>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <dx:ASPxLabel ID="lblflag" runat="server" Visible="false">
    </dx:ASPxLabel>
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
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Banner" VisibleIndex="0" Width="350px">
                            <DataItemTemplate>
                                <%#Eval("Type").ToString().ToLower() == "image" ? "<img style='width:auto' src='" + (Eval("Source").ToString()) + "'/>" : "<embed src='" +(Eval("Source").ToString()) + "' width='auto' wmode='transparent'></embed>"%>
                                      
                                      <p>
                                       <a  class="showbanner" href="<%#Eval("Source")%>" onclick="" target="_blank">View full size</a>
                                      </p>
                                      <p>
                                      Date Create: <%# Eval("CreateDate") == null?"":((DateTime)Eval("CreateDate")).ToString("dd/MM/yyyy") %>
                                      </p>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Position" VisibleIndex="1">
                            <DataItemTemplate>
                                <div id='result<%#Eval("ID") %>'></div>
                            <%#EditPosition(Eval("ID").ToString(), (string)Eval("Campaign.Name"), (string)Eval("Position.Name"))%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Size" VisibleIndex="2">
                            <DataItemTemplate>
                                <%# Eval("Width") == null ? "" : Eval("Width") + "x" + Eval("Height")%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Page Image" VisibleIndex="3">
                            <DataItemTemplate>
                                <a class="showimage" href="ShowImage.aspx?id=<%# Eval("ID") %>" target="_blank">See Capture</a> 
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Campaign" VisibleIndex="4">
                            <DataItemTemplate>
                                <%#Eval("CampaignID") == null ? "<a href='Banner.aspx?id=" + Eval("ID") + "&status=new' target='_blank'>Add Campaign</a>" : Eval("Campaign.Name") + "<br/><a href='Banner.aspx?id=" + Eval("ID") + "' target='_blank'>Edit campaign</a>"%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Banner" VisibleIndex="5">
                            <DataItemTemplate>
                                <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("ID") %>' runat="server"
                            OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="LinkButton1_Click">Delete</asp:LinkButton>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowFilterRow="True" ShowGroupPanel="True" />
                </dx:ASPxGridView>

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
        <img src="/images/loader64.gif" /></div>
</asp:Content>

