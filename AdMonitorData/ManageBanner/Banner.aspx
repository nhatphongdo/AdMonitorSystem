<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Banner.aspx.cs" Inherits="AdMonitorData.Banner" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(2);
        });
    </script>
    <title>Banner</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Add campaign
    </div>
    <div>
        <%if (banner != null)
          { %>
        <%if (banner.Type.ToLower() == "flash")
          { %>
        <div id="contancebanner" style="float: left; width: auto; height: auto">
            <object class="imagebanner">
                <embed src="<%=banner.Source  %>" wmode="transparent" width="<%=banner.Width %>"
                    height="<%=banner.Height %>"></embed>
            </object>
        </div>
        <div style="clear: both">
        </div>
        <%}
          else
          { %>
        <img src="<%=banner.Source %>" class="imagebanner" width="<%=banner.Width %>" height="<%=banner.Height %>" />
        <%} %>
        <%} %>
    </div>
    <div>
        <div class="leftCol">
            <div class="error">
                <%=msgerror %>
            </div>
            <div class="success">
                <%=msg %>
            </div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <table>
                <% if (banner != null)
                   {%>
                <tr>
                    <td>Size
                    </td>
                    <td>
                        <%=banner.Width == null ? 0 : banner.Width%>
                        x
                        <%=banner.Height == null ? 0 : banner.Height%>
                    </td>
                </tr>
                <%} %>
                <tr>
                    <td>Campaign
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxCampaign" runat="server" EnableTheming="True" AutoPostBack="True" ValueType="System.String"
                                    Width="400px" CallbackPageSize="20" EnableCallbackMode="True" OnSelectedIndexChanged="rcbxCampaign_SelectedIndexChanged" IncrementalFilteringMode="Contains">
                                </dx:ASPxComboBox>
                                <br />
                                <asp:Literal ID="LiteralCampaign" runat="server"></asp:Literal>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                </tr>
                <tr>
                    <td>Position
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxPosition" runat="server" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" OnSelectedIndexChanged="rcbxPosition_SelectedIndexChanged" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                <asp:Literal ID="ShowBannerExpand" runat="server"></asp:Literal>
                                <dx:ASPxTextBox ID="txtExpand" runat="server" Width="98px"></dx:ASPxTextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td>Banner status
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxBannerstatus" runat="server" ValueType="System.String" IncrementalFilteringMode="Contains">
                            <Items>
                                <dx:ListEditItem Text="None" Value="0" Selected="true" />
                                <dx:ListEditItem Text="FREE COST" Value="1"  />
                              <%--  <dx:ListEditItem Text="NO BRAND" Value="2" />
                                <dx:ListEditItem Text="UNSPECIFIED" Value="3" />--%>
                                <dx:ListEditItem Text="MISCELLANEOUS" Value="4" />
                            </Items>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Rich Banner
                    </td>
                    <td>
                        <dx:ASPxCheckBox ID="cbxRichBanner" runat="server">
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
            </table>
        </div>
        <div class="rightcol" style="min-height: 100px;">
            <%if (!string.IsNullOrEmpty(Request["id"]) && !string.IsNullOrEmpty(Request["status"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add banner" OnClick="addbutton_Click"></dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update banner" OnClick="editbutton_Click"></dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <div style="margin-left: 400px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <img src="images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="UpdatePanel3">
            <ProgressTemplate>
                <img src="images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" Width="100%" >
                    <Columns >
                        <dx:GridViewDataBinaryImageColumn FieldName="Type" Caption="Banner" VisibleIndex="2" CellStyle-HorizontalAlign="Center">
                            <DataItemTemplate>
                                <%#Eval("Type").ToString().ToLower() == "image" ? "<img style='width:auto' src='" + (Eval("Source").ToString()) + "'/>" : "<embed src='" + (Eval("Source").ToString()) + "' width='auto' wmode='transparent'></embed>"%>
                                <p>
                                    <a class="showbanner" href="<%#(Eval("Source").ToString())%>" onclick="" target="_blank">View full size</a>
                                </p>
                            </DataItemTemplate>
                        </dx:GridViewDataBinaryImageColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="3" Caption="Page Image" CellStyle-HorizontalAlign="Center">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>
                                <a class="showimage" href="ShowImage.aspx?id=<%# Eval("ID") %>" target="_blank">See Capture</a>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Position.Name" Caption="Position" VisibleIndex="4" CellStyle-HorizontalAlign="Center">
                            <Settings AllowAutoFilter="False" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="5" Caption="Campaign" CellStyle-HorizontalAlign="Center">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>
                                <%#Eval("CampaignID") == null ? "<a href='Banner.aspx?id=" + Eval("ID") + "&status=new'>Add Campaign</a>" : Eval("Campaign.Name") + "<br/><a href='Banner.aspx?id=" + Eval("ID") + "'>Edit campaign</a>"%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="6" Caption="Banner" CellStyle-HorizontalAlign="Center">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>

                                <dx:ASPxHyperLink ID="LinkButton1" CommandArgument='<%# Eval("ID") %>' runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete?');" OnClick="LinkButton1_Click" Text="Delete">
                                </dx:ASPxHyperLink>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>                        
                    </Columns>
                    <Settings ShowFilterRow="True" />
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
</asp:Content>

