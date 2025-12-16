<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CampaignPage.aspx.cs" Inherits="AdMonitorData.CampaignPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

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

            $(".showdialog1").each(function () {
                $(this).fancybox({
                    'width': '70%',
                    'height': '30%',
                    'autoScale': true,
                    'transitionIn': 'none',
                    'transitionOut': 'none',
                    'type': 'iframe'
                });
            });

            $(".showdialog3").each(function () {
                $(this).fancybox({
                    'width': '87%',
                    'height': '70%',
                    'autoScale': true,
                    'transitionIn': 'none',
                    'transitionOut': 'none',
                    'type': 'iframe'
                });
            });
        });
    </script>
    <title>Campaign Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Campaign Page
    </div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %>
        </div>
        <div class="success">
            <%=msg %>
        </div>
        <div class="leftCol">
            <table>
                <tr>
                    <td>Campaign
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Product<br />
                    Model

                    </td>
                    <td>
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxProduct" runat="server" Width="400px" TextFormatString="{0}" DropDownWidth="700" CallbackPageSize="10" IncrementalFilteringMode="Contains" EnableCallbackMode="True" AutoPostBack="True" OnSelectedIndexChanged="rcbxProduct_SelectedIndexChanged">
                                    <Columns>
                                        <dx:ListBoxColumn Caption="Product Name" FieldName="Name" />
                                        <dx:ListBoxColumn Caption="Brand Name" FieldName="BrandName" />
                                        <dx:ListBoxColumn Caption="Advertiser Name" FieldName="AdvertiserName" />
                                    </Columns>
                                </dx:ASPxComboBox>
                                <%--<br />
                                <asp:Literal ID="literalInsertGroup" runat="server"></asp:Literal>
                                <asp:Literal ID="literalSeeMore" runat="server"></asp:Literal>--%>
                                <dx:ASPxComboBox ID="rcbxModel" runat="server" ValueType="System.String" Width="400px" CallbackPageSize="10" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <a class="showdialog" href="/Popup/Pop-upProduct.aspx" target="_blank">Add new Product</a> / 
                                <a class="showdialog" href="/Popup/Pop-upBrand.aspx" target="_blank">Brand</a> /
                        <a class="showdialog3" href="/Popup/Pop-upModel.aspx" target="_blank">Add new model</a> /
                                <a class="showdialog1" href="/Popup/Pop-upAdvertiser.aspx" target="_blank">Advertiser</a>
                    </td>
                </tr>
                <tr>
                    <td>Ad status
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxstatus" runat="server" Width="400px" SelectedIndex="1">
                            <Items>
                                <dx:ListEditItem Text="None" Value=" " />
                                <dx:ListEditItem Text="New Model" Value="New model" />
                                <dx:ListEditItem Text="New Campaign" Value="New campaign" />
                                <dx:ListEditItem Text="New Brand" Value="New Brand" />
                            </Items>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Description
                    </td>
                    <td>
                        <dx:ASPxMemo runat="server" ID="txtdesc" TextMode="MultiLine" Rows="3" Width="400" Height="100%">
                        </dx:ASPxMemo>
                    </td>
                </tr>
                <%if (!string.IsNullOrEmpty(Request["id"]))
                  { %>
                <tr>
                    <td>Delete
                    </td>
                    <td>
                        <dx:ASPxCheckBox runat="server" ID="cbxDelete">
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
                <%}%>
            </table>
        </div>
        <div class="rightcol" style="min-height: 170px;">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add campaign" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update campaign" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div style="margin-left: 350px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2">
            <ProgressTemplate>
                <img src="images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" DataSourceID="LinqDataSource1" KeyFieldName="ID" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Campaign Name" FieldName="Name" VisibleIndex="2">
                            <DataItemTemplate>
                                <%#Eval("Name") %><br />
                                <a href="CampaignDetailPage.aspx?id=<%#Eval("ID") %>" target="_blank" style="color: Blue">See detail</a>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn FieldName="StartDate" VisibleIndex="4">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="EndDate" VisibleIndex="5">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="AdNewStatus" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Model" FieldName="Model.Name" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Campaign" FieldName="ID" VisibleIndex="9">
                            <DataItemTemplate>
                                <a href="CampaignPage.aspx?id=<%#Eval("ID")%>">Edit</a>
                            </DataItemTemplate>
                        </dx:GridViewDataDateColumn>
                    </Columns>
                    <SettingsBehavior AllowSelectByRowClick="True" />
                    <SettingsPager PageSize="50">
                        <FirstPageButton Visible="True">
                        </FirstPageButton>
                        <LastPageButton Visible="True">
                        </LastPageButton>
                        <PageSizeItemSettings Visible="True">
                        </PageSizeItemSettings>
                    </SettingsPager>
                    <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowFilterRowMenu="True" />
                    <Styles>
                        <Cell HorizontalAlign="Center" VerticalAlign="Middle">
                        </Cell>
                    </Styles>
                </dx:ASPxGridView>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
            EntityTypeName="" TableName="Campaigns" Where="IsDeleted != @IsDeleted" OrderBy="ID DESC">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>

