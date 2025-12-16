<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SectorPage.aspx.cs" Inherits="AdMonitorData.SectorPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(1);
        });
    </script>
    <title>Sector Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Sector Page</div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
        <div class="leftCol">
            <table>
                <tr>
                    <td>
                        Name
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="469px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <%if (!string.IsNullOrEmpty(Request["id"]))
                  { %>
                <tr>
                    <td>
                        Delete
                    </td>
                    <td>
                        <dx:ASPxCheckBox runat="server" ID="cbxDelete">
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
                <%}%>
            </table>
        </div>
        <div class="rightcol" style="min-height: 70px;">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add sector" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update sector" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div style="margin-left: 400px">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <img src="images/WebResource.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
        <ContentTemplate>
            <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" DataSourceID="LinqDataSource1" KeyFieldName="ID" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn Caption=" Sector Name" FieldName="Name" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataHyperLinkColumn Caption="Sector" VisibleIndex="2">
                        <DataItemTemplate>
                            <a href="SectorPage.aspx?id=<%#Eval("ID") %>">Edit</a>
                        </DataItemTemplate>
                        <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                        </CellStyle>
                    </dx:GridViewDataHyperLinkColumn>
                </Columns>
                <SettingsBehavior AllowSelectByRowClick="True" />
                <SettingsPager PageSize="50">
                    <PageSizeItemSettings Visible="True">
                    </PageSizeItemSettings>
                </SettingsPager>
                <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" />
            </dx:ASPxGridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
        EntityTypeName="" TableName="Sectors" Where="IsDeleted != @IsDeleted">
        <WhereParameters>
            <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
        </WhereParameters>
    </asp:LinqDataSource>
</asp:Content>

