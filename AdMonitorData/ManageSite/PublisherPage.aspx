<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PublisherPage.aspx.cs" Inherits="AdMonitorData.PublisherPage" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 403px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(4);
        });
    </script>
    <title>Publisher Page</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title">
        Publisher Page
    </div>
    <div class="inputbox">
        <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
        <div class="leftCol">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <table style="width: 400px">
                <tr>
                    <td>
                        Name
                    </td>
                    <td class="style1">
                        <dx:ASPxTextBox runat="server" ID="txtname" Width="400px" >
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Description
                    </td>
                    <td class="style1">
                        <dx:ASPxMemo runat="server" ID="txtdescription" Height="52px" TextMode="MultiLine"
                            Width="400px">
                        </dx:ASPxMemo>
                    </td>
                </tr>
                <tr>
                    <td>
                        Phone
                    </td>
                    <td class="style1">
                        <dx:ASPxTextBox runat="server" ID="txtphone" Width="400px" >
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Address
                    </td>
                    <td class="style1">
                        <dx:ASPxTextBox runat="server" ID="txtaddress" Width="400px" >
                        </dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Email
                    </td>
                    <td class="style1">
                        <dx:ASPxTextBox runat="server" ID="txtemail" Width="400px" >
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
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add publisher" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update publisher" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <br />
    <div class="displaybox">
        <dx:ASPxGridView ID="rGrid" runat="server" AutoGenerateColumns="False" DataSourceID="LinqDataSource1" KeyFieldName="ID" Width="100%">
            <Columns>
                <dx:GridViewDataTextColumn Caption="Publisher Name" FieldName="Name" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Description" FieldName="Description" VisibleIndex="2">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Publisher" FieldName="ID" VisibleIndex="3">
                    <Settings AllowAutoFilter="False" />
                    <DataItemTemplate>
                        <a href="PublisherPage.aspx?id=<%#Eval("ID") %>">Edit</a>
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
        <asp:LinqDataSource ID="LinqDataSource1" runat="server" ContextTypeName="AdMonitorData.Data.AdMonitorDataContext"
            EntityTypeName="" TableName="Publishers" Where="IsDeleted != @IsDeleted" OrderBy="ID desc">
            <WhereParameters>
                <asp:Parameter Name="IsDeleted" DefaultValue="True" Type="Boolean" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
</asp:Content>
