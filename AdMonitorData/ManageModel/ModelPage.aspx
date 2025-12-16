<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ModelPage.aspx.cs" Inherits="AdMonitorData.ModelPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(1);
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".showimage").each(function () {
                $(this).fancybox({
                    'width': '90%',
                    'height': '80%',
                    'autoScale': true,
                    'transitionIn': 'none',
                    'transitionOut': 'none',
                    'type': 'iframe'
                });
            });
        });
        </script>
    <title>Model Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Model Page
    </div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
        <div class="leftCol">
            <table>
                <tr>
                    <td>
                        Model Name
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Brand
                    </td>
                    <td>
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <dx:ASPxComboBox ID="rcbxBrand" runat="server" Width="400px" CallbackPageSize="20" EnableCallbackMode="True" IncrementalFilteringMode="Contains" DropDownWidth="700px" TextFormatString="{0}">
                            <Columns>
                                <dx:ListBoxColumn Caption="Brand Name" FieldName="Name" />
                                <dx:ListBoxColumn Caption="Product Name" FieldName="Product.Name" />
                                <dx:ListBoxColumn Caption="Advertiser Name" FieldName="Advertiser.Name" />
                            </Columns>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Image
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="txtimage" runat="server" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Description
                    </td>
                    <td>
                        <dx:ASPxMemo runat="server" ID="txtdesc" TextMode="MultiLine" Rows="3" Width="400">
                        </dx:ASPxMemo>
                    </td>
                </tr>
                <%if (!string.IsNullOrEmpty(Request["id"]))
                  { %>
                <tr>
                    <td>
                        Delete
                    </td>
                    <td>
                        <dx:ASPxCheckBox ID="cbxDelete" runat="server">
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
                <%}%>
            </table>
        </div>
        <div class="rightcol">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add model" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update model" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" Width="100%" DataSourceID="LinqDataSource1" KeyFieldName="ID">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Model" FieldName="ID" ReadOnly="True" VisibleIndex="5">
                            <DataItemTemplate>
                                <a href="ModelPage.aspx?id=<%#Eval("ID") %>">Edit</a>
                            </DataItemTemplate>
                            <Settings AllowAutoFilter="False" />
                            <EditFormSettings Visible="False" />
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Model Name" FieldName="Name" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Description" FieldName="Description" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataBinaryImageColumn Caption="Image" FieldName="Image" VisibleIndex="2">
                            <DataItemTemplate>
                                <img src="<%#Eval("Image") %>" style="max-height: 50px; max-width: 200px" />
                            </DataItemTemplate>
                        </dx:GridViewDataBinaryImageColumn>
                        <dx:GridViewDataTextColumn Caption="Brand" FieldName="Brand.Name" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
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
                </dx:ASPxGridView>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
            EntityTypeName="" TableName="Models" Where="IsDeleted != @IsDeleted" OrderBy="ID DESC">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>
