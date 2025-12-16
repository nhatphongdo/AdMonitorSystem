<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PositionPricePage.aspx.cs" Inherits="AdMonitorData.PositionPricePage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(5);
        });
    </script>
    <style type="text/css">
        .style1 {
            width: 110px;
        }
    </style>
    <style type="text/css">
        .rgFilterRow .rgFilterBox {
            display: none !important;
        }

        .rgFilterRow td:first-child .rgFilterBox {
            display: inherit !important;
        }
    </style>
    <title>Position Price Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Position Price Page
    </div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %>
        </div>
        <div class="success">
            <%=msg %>
        </div>
        <div class="leftCol">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <table>
                <tr>
                    <td class="style1">
                        <div>
                            Site
                        </div>
                        <div class="comboUpdate">
                            TypePage
                        </div>
                        <div class="comboUpdate">
                            Position
                        </div>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" Width="400" CallbackPageSize="20" EnableCallbackMode="true" AutoPostBack="true" OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged" SelectedIndex="0" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                <div style="margin-top: 4px;"></div>
                                <dx:ASPxComboBox ID="rcbxTypePage" runat="server" ValueType="System.String" Width="400" CallbackPageSize="20" EnableCallbackMode="true" AutoPostBack="true" OnSelectedIndexChanged="rcbxTypePage_SelectedIndexChanged" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                <div style="margin-top: 4px;"></div>
                                <dx:ASPxComboBox ID="rcbxPosition" runat="server" ValueType="System.String" Width="400" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="style1">Price
                    </td>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <dx:ASPxTextBox ID="txtprice" runat="server" Width="174px"></dx:ASPxTextBox>
                                </td>
                                <td>VND/1 ngày</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="style1">Date Modify Price
                    </td>
                    <td>
                        <dx:ASPxDateEdit runat="server" ID="txtDateModifyPrice" Width="175px"
                            EditFormat="Custom" EditFormatString="dd/MM/yyyy">
                        </dx:ASPxDateEdit>
                    </td>
                </tr>
                <%if (!string.IsNullOrEmpty(Request["id"]))
                  { %>
                <tr>
                    <td class="style1">Delete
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
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add position price" OnClick="addbutton_Click"
                Width="156px">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update position price" OnClick="editbutton_Click"
                Width="156px">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" Width="100%" AutoGenerateColumns="False">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Position Name" FieldName="Position.Name" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Share" FieldName="Position.Share" VisibleIndex="1">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Price" FieldName="Price" VisibleIndex="2">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Date Modify Price" FieldName="DateModify" VisibleIndex="3" PropertiesTextEdit-DisplayFormatString="dd/MM/yyyy">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Size" FieldName="Position.Size" VisibleIndex="4">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Position" FieldName="ID" VisibleIndex="5">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>
                                <a href="PositionPricePage.aspx?id=<%#Eval("ID") %>&price=<%#Eval("Price") %>">Edit</a>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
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
            EntityTypeName="" TableName="Positions" Where="IsDeleted != @IsDeleted">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>
