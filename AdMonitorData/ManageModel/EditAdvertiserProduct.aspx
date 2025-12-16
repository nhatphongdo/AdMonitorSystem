<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="EditAdvertiserProduct.aspx.cs" Inherits="AdMonitorData.EditAdvertiserProduct" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(1);
        });
    </script>
    <title>Edit Advertiser Product</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        <%if (advertiser != null)
          { %>
        <a href="AdvertiserPage.aspx">Advertiser</a>: <b>
            <%=advertiser.Name %></b>
        <%} %>
    </div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
        <div class="leftCol">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <table>
                <tr>
                    <td>
                        <div>
                            Group</div>
                        <div class="comboUpdate">
                            Product</div>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxGroup" runat="server" Width="400px" AutoPostBack="True" IncrementalFilteringMode="Contains" EnableCallbackMode="True" CallbackPageSize="10" OnSelectedIndexChanged="rcbxGroup_SelectedIndexChanged" TextFormatString="{0}"  DropDownWidth="600px">
                                    <Columns>
                                        <dx:ListBoxColumn Caption="Group Name" FieldName="Name"/>
                                        <dx:ListBoxColumn Caption="Sector Name" FieldName="Sector.Name" />
                                    </Columns>
                                </dx:ASPxComboBox>
                                <asp:Literal ID="literalnote" runat="server"></asp:Literal>
                                <div style="margin-top:4px;"></div>
                                <dx:ASPxComboBox ID="rcbxProduct" runat="server" ValueType="System.String" Width="400" DropDownWidth="400px" CallbackPageSize="10" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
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
        <div class="rightcol" style="min-height: 70px;">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Width="80" Text="Add" OnClick="addbutton_Click"></dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Width="80" Text="Update" OnClick="editbutton_Click" ></dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" EnableRowsCache="false" AutoGenerateColumns="False" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Advertiser Name" VisibleIndex="0">
                            <DataItemTemplate>
                                <%#Eval("Advertiser.Name")%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Product Name" VisibleIndex="1">
                            <DataItemTemplate>
                                <%#Eval("Product.Name")%>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Edit" VisibleIndex="2">
                            <DataItemTemplate>
                                <a href="EditAdvertiserProduct.aspx?id=<%#Eval("ID") + (adid > 0? "&adid="+adid: "") %>">Edit</a>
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
    </div>
</asp:Content>
