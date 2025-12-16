<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="RatePage.aspx.cs" Inherits="AdMonitorData.RatePage" %>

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
    <title>Rate Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Rate Page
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
                    <td></td>
                    <td>
                        <b><a href='http://www.vietcombank.com.vn/ExchangeRates/' target="_blank" >Get Exchange Rates </a></b>

                    </td>
                </tr>
                <tr>
                    <td>Foreign exchange type
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxForeignExchangeType" Width="200px" runat="server">
                            <Items>
                                <dx:ListEditItem Text="USD" Value="USD" Selected="true" />
                            </Items>
                        </dx:ASPxComboBox>
                    </td>
                    <td>
                        <a href='#'>New foreign exchange type </a>
                    </td>
                </tr>
                <tr>
                    <td>VND Price
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="txtvndprice" runat="server" Width="200px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>Date Modify Price
                    </td>
                    <td>
                        <dx:ASPxDateEdit runat="server" ID="txtDateModifyRate" Width="200px"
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
        <div class="rightcol" style="min-height: 95px;">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add rate" Width="156px"
                OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
           <dx:ASPxButton runat="server" ID="editbutton" Text="Update rate" Width="156px"
                OnClick="editbutton_Click">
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
                        <dx:GridViewDataTextColumn Caption="Foreign Exchange" FieldName="Type" VisibleIndex="0">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Price (VNĐ)" FieldName="VND" VisibleIndex="1">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Exchange Rate" FieldName="ExchangeRate" VisibleIndex="2">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Date Modify Price" FieldName="DateModify" VisibleIndex="3">
                            <PropertiesTextEdit DisplayFormatInEditMode="True" DisplayFormatString="dd/MM/yyyy">
                            </PropertiesTextEdit>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Rate" VisibleIndex="4">
                            <DataItemTemplate>
                                <a href="RatePage.aspx?id=<%#Eval("ID") %>">Edit</a>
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
            EntityTypeName="" TableName="Rates" Where="IsDeleted != @IsDeleted">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>
