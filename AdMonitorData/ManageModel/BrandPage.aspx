<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="BrandPage.aspx.cs" Inherits="AdMonitorData.BrandPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(1);
        });
    </script>
    <title>Brand Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Brand Page</div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
        <div class="leftCol">
            <table>
                <tr>
                    <td>
                        Brand Name
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="txtname" runat="server" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Advertiser
                    </td>
                    <td>
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <dx:ASPxComboBox ID="rcbxAdvertiser" Width="400" runat="server" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Product
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxProduct" runat="server" Width="400px" EnableCallbackMode="True" CallbackPageSize="20" IncrementalFilteringMode="Contains" TextFormatString="{0}" DropDownWidth="600px" > 
                            <Columns>
                                <dx:ListBoxColumn Caption="Product Name" FieldName="Name" />
                                <dx:ListBoxColumn Caption="Group Name" FieldName="Group.Name" />
                            </Columns>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <%if (!string.IsNullOrEmpty(Request["id"]) && Request["id"] != "0")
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
        <div class="rightcol" style="min-height: 70px;">
            <%if (string.IsNullOrEmpty(Request["id"]) || Request["id"] == "0" )
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add Brand" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update Brand" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div style="margin-left: 350px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <img src="images/loading1.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" KeyFieldName="ID" Width="100%">

                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Product Name" FieldName="Product.Name" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Advertiser Name" FieldName="Advertiser.Name" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Brand Name" FieldName="Name" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataHyperLinkColumn Caption="Brand" FieldName="ID" VisibleIndex="3">
                            <DataItemTemplate>
                                <a href="BrandPage.aspx?id=<%#Eval("ID") %>&adid=<%#adid %>">Edit</a>
                            </DataItemTemplate>
                            <Settings AllowAutoFilter="False" />
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataHyperLinkColumn>
                    </Columns>

                    <SettingsBehavior AllowSelectByRowClick="True" />

                    <SettingsPager PageSize="50">
                        <FirstPageButton Visible="True">
                        </FirstPageButton>
                        <LastPageButton Visible="True">
                        </LastPageButton>
                        <PageSizeItemSettings Visible="True">
                        </PageSizeItemSettings>
                        <PageSizeItemSettings Visible="True">
                        </PageSizeItemSettings>
                    </SettingsPager>

                    <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowFilterRowMenu="True" />

                </dx:ASPxGridView>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
            EntityTypeName="" TableName="Brands" Where="IsDeleted != @IsDeleted" OrderBy="ID DESC">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>

