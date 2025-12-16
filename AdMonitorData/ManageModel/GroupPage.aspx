<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="GroupPage.aspx.cs" Inherits="AdMonitorData.GroupPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(1);
        });
    </script>
    <title>Group Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Group Page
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
                        Group Name
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="400" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Sector
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="rcbxSector" runat="server" Width="400px" CallbackPageSize="10" EnableCallbackMode="True" IncrementalFilteringMode="Contains" DropDownHeight="220px"></dx:ASPxComboBox>
                        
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
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add group" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update group" OnClick="editbutton_Click">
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
                <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" DataSourceID="LinqDataSource1" KeyFieldName="ID" width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Sector Name" FieldName="Sector.Name" VisibleIndex="1">
                            <DataItemTemplate>
                                <%#Eval("Sector.Name") %>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Group Name" FieldName="Name" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataHyperLinkColumn Caption="Group" FieldName="ID" VisibleIndex="3">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>
                                <a href="GroupPage.aspx?id=<%#Eval("ID") %>">Edit</a>
                            </DataItemTemplate>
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
                    </SettingsPager>
                    <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True"  />
                </dx:ASPxGridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
        EntityTypeName="" TableName="Groups" Where="IsDeleted != @IsDeleted" OrderBy="ID desc">
        <WhereParameters>
            <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
        </WhereParameters>
    </asp:LinqDataSource>
</asp:Content>
