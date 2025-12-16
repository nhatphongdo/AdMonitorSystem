<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="BannerByHands.aspx.cs" Inherits="AdMonitorData.BannerByHands" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxCallback" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxUploadControl" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            showleftmenu(2);
        });
    </script>

    <script type="text/javascript">
        // <![CDATA[
        function OnCountryChanged(obj) {
           // document.getElementById("DatePicker");
            alert($(obj).attr("DatePicker"));
            //grid.GetEditor("City").PerformCallback(cmbCountry.GetValue().toString());

        }
        // ]]> 
    </script>
    <title>Banner By Hand</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="title" style="width: 200px">
        ADD BANNER OPENX
    </div>
    <div>
        <div class="leftCol">
            <div class="error">
                <%=msgerror %>
            </div>
            <div class="success">
                <%=msg %>
            </div>
            <dx:ASPxLabel ID="Label1" runat="server" Text="" Visible="false"></dx:ASPxLabel>
            <dx:ASPxLabel ID="LabelIsUpdateBanner" runat="server" Text="" Visible="false"></dx:ASPxLabel>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <dx:ASPxCallback ID="ASPxCallback1" runat="server" ClientInstanceName="Callback">
                <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
            </dx:ASPxCallback>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td>Site
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="rcbxSite" runat="server" ValueType="System.String" Width="400" AutoPostBack="true" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="rcbxSite_SelectedIndexChanged">
                                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                            Callback.PerformCallback();
                                            LoadingPanel.Show();
                                        }" />
                                </dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>Page
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="rcbxPage" runat="server" ValueType="System.String" Width="400" CallbackPageSize="20" AutoPostBack="true" EnableCallbackMode="true" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="rcbxPage_SelectedIndexChanged"></dx:ASPxComboBox>
                                <asp:Literal ID="literalShowLink" runat="server"></asp:Literal>
                            </td>
                        </tr>
                        <tr>
                            <td>Position
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="rcbxPosition" runat="server" ValueType="System.String" Width="400" AutoPostBack="true" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="rcbxPosition_SelectedIndexChanged"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td><dx:ASPxLabel runat="server" ID="UploadFile" Text=" Upload file"></dx:ASPxLabel>
                            </td>
                            <td >
                                <dx:ASPxUploadControl ID="BannerFileUpload" runat="server" Width="400px">
                                </dx:ASPxUploadControl>
                                <dx:ASPxUploadControl ID="BannerFileUploadSub" runat="server" Width="400px">
                                </dx:ASPxUploadControl>
                            </td>
                        </tr>
                        <tr>
                            <td>Date
                            </td>
                            <td>
                                <dx:ASPxDateEdit runat="server" ID="txtfromday" Width="200px" EditFormat="Custom" EditFormatString="dd/MM/yyyy">
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                        <%if (!string.IsNullOrEmpty(Request["id"]))
                          { %>
                        <tr>
                            <td>Delete
                            </td>
                            <td>
                                <dx:ASPxCheckBox runat="server" ID="cbxDelete"></dx:ASPxCheckBox>
                            </td>
                        </tr>
                        <%}%>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="rightcol" style="min-height: 100px;">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <dx:ASPxButton runat="server" ID="addbutton" Text="Add banner" OnClick="addbutton_Click">
            </dx:ASPxButton>
            <%}
              else
              { %>
            <dx:ASPxButton runat="server" ID="editbutton" Text="Update banner" OnClick="editbutton_Click">
            </dx:ASPxButton>
            <%} %>
        </div>
        <div class="clear">
        </div>
    </div>
    <div>
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
            <ProgressTemplate>
                <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel" Modal="True">
                </dx:ASPxLoadingPanel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>

    <div class="displaybox">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>

                <dx:ASPxGridView ID="rGrid" runat="server" Width="100%" AutoGenerateColumns="False" OnLoad="rGrid_Load" KeyFieldName="ID">
                    <Columns>
                        <dx:GridViewDataBinaryImageColumn Caption="Banner" FieldName="Banner" VisibleIndex="0" Width="350px">
                            <PropertiesBinaryImage ImageWidth="300px"></PropertiesBinaryImage>
                            <DataItemTemplate>
                                <%#Eval("Type").ToString().ToLower() == "image" ? "<img style='width:auto' src='" + Eval("Source").ToString() + "'/>" : "<embed src='" + Eval("Source").ToString() + "' width='auto' wmode='transparent'></embed>"%>
                                <p>
                                    <a class="showbanner" href="<%#Eval("Source").ToString()%>" target="_blank">View full size</a>
                                </p>
                            </DataItemTemplate>
                        </dx:GridViewDataBinaryImageColumn>
                        <dx:GridViewDataDateColumn Caption="Date" VisibleIndex="1" Width="110px">
                            <DataItemTemplate>
                                <%#GetDateBannerRun(long.Parse(Eval("ID").ToString()))%>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Position" FieldName="Position.Name" VisibleIndex="2" Width="120px">
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Is Old Banner" VisibleIndex="3">
                            <DataItemTemplate>
                               <%-- <dx:ASPxDateEdit runat="server" ID="DatePicker" EditFormat="Date" Width="150px" EditFormatString="dd/MM/yyyy" Date="<%#DateTime.Now.Date %>"  EnableDefaultAppearance="true">
                                <ClientSideEvents DateChanged="function(s, e) { OnCountryChanged(this); }" />
                                </dx:ASPxDateEdit>--%>
                                <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("ID") %>' runat="server"
                                    OnClick="LinkButton1_Click">Is Old Banner</asp:LinkButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Banner" VisibleIndex="4" Width="50px">
                            <DataItemTemplate>
                                <a href="BannerByHands.aspx?id=<%#Eval("ID") %>">Edit</a>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <Header HorizontalAlign="Center" />
                    </Styles>
                    <SettingsBehavior AllowSelectByRowClick="True" />
                    <SettingsBehavior AllowFocusedRow="True" />
                    <SettingsBehavior ColumnResizeMode="Control" />
                    <SettingsPager PageSize="20">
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

