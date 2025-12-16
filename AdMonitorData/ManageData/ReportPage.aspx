<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ReportPage.aspx.cs" Inherits="AdMonitorData.ReportPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(6);
        });
    </script>
    <title>Report Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Report Page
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
                    <td>Sector
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxSector" runat="server" ValueType="System.String" CallbackPageSize="10" EnableCallbackMode="true" Width="400"></dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Advertiser
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxAdvertiser" runat="server" ValueType="System.String" CallbackPageSize="10" EnableCallbackMode="true" Width="400"></dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Product
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxProduct" runat="server" Width="400px" CallbackPageSize="10" EnableCallbackMode="True" DropDownHeight="220px" DropDownWidth="500px">
                            <Columns>
                                <dx:ListBoxColumn Caption="Product Name" FieldName="Name" />
                                <dx:ListBoxColumn Caption="Group Name" FieldName="Group.Name" />
                            </Columns>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Brand
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxBrand" runat="server" Width="400px" CallbackPageSize="10" EnableCallbackMode="True" DropDownHeight="220px" DropDownWidth="700px">
                            <Columns>
                                <dx:ListBoxColumn Caption="Brand Name" FieldName="Name" />
                                <dx:ListBoxColumn Caption="Product Name" FieldName="Product.Name" />
                                <dx:ListBoxColumn Caption="Advertiser Name" FieldName="Advertiser.Name" />
                            </Columns>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Site
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" CallbackPageSize="10" EnableCallbackMode="true" Width="400px" DropDownHeight="220px"></dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>Date from
                    </td>
                    <td>
                        <dx:ASPxDateEdit runat="server" ID="txtfromday" Width="180px"
                            EditFormat="Custom" EditFormatString="dd/MM/yyyy" Height="29px">
                        </dx:ASPxDateEdit>
                        To
                        <dx:ASPxDateEdit runat="server" ID="txttoday" Width="180" EditFormat="Custom"
                            EditFormatString="dd/MM/yyyy">
                        </dx:ASPxDateEdit>
                    </td>
                </tr>
                <tr>
                    <td>Break by month
                    </td>
                    <td>

                        <dx:ASPxCheckBox ID="cbxBreakMonth" runat="server">
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
            </table>
        </div>
        <div class="rightcol" style="min-height: 70px;">
            <dx:ASPxButton runat="server" ID="addbutton" Text="Export to excel" OnClick="reportbutton_Click">
            </dx:ASPxButton>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div class="displaybox" style="width: 100%; x-overflow: auto">
        <asp:Panel ID="Panel1" runat="server" Width="800px" ScrollBars="Both">
            <asp:GridView runat="server" ID="gridviewdata" Width="799px" BackColor="White" BorderColor="#999999"
                BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" AllowPaging="True"
                PageSize="20">
                <FooterStyle BackColor="#CCCCCC" />
                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                <SortedAscendingHeaderStyle BackColor="#808080" />
                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                <SortedDescendingHeaderStyle BackColor="#383838" />
            </asp:GridView>
        </asp:Panel>
    </div>
</asp:Content>
