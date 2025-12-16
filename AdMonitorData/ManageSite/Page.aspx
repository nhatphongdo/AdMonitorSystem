<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Page.aspx.cs" Inherits="AdMonitorData.Page" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 63px;
        }
        .rgFilterRow .rgFilterBox
        {
            display: none !important;
        }
        .rgFilterRow td:first-child .rgFilterBox
        {
            display: inherit !important;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(4);
        });
    </script>
    <title>Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Page</div>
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
                        Name
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Link
                    </td>
                    <td>
                        <dx:ASPxTextBox runat="server" ID="txtlink" Width="400px" Height="100%">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div>
                            Site</div>
                        <div class="comboUpdate">
                            TypePage</div>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" Width="400" OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged" AutoPostBack="True" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                <div style="margin-top:5px;"></div>
                                <dx:ASPxComboBox ID="rcbxTypePage" runat="server" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" Width="400" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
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
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add page" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update page" OnClick="editbutton_Click">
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
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <dx:ASPxGridView ID="rGrid" runat="server" EnableRowsCache="false" AutoGenerateColumns="False" Width="100%" OnLoad="rGrid_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Page Name" FieldName="Name" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Site Name" FieldName="Site.Name" VisibleIndex="1">
                            <Settings AllowAutoFilter="False" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataHyperLinkColumn Caption="Link" FieldName="Link" VisibleIndex="2">
                            <PropertiesHyperLinkEdit Target="_blank">
                            </PropertiesHyperLinkEdit>
                            <Settings AllowAutoFilter="False" />
                        </dx:GridViewDataHyperLinkColumn>
                        <dx:GridViewDataTextColumn Caption="Page" FieldName="ID" VisibleIndex="3">
                            <Settings AllowAutoFilter="False" />
                            <DataItemTemplate>
                                <a href="Page.aspx?id=<%#Eval("ID") %>">Edit</a>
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
