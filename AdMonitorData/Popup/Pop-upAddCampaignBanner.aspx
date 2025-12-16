<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pop-upAddCampaignBanner.aspx.cs" Inherits="AdMonitorData.Popup.Pop_upAddCampaignBanner" %>

<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxCallbackPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxTabControl" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxRoundPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxGridView.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxCallback" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGlobalEvents" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxClasses" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v12.1" Namespace="DevExpress.Web.ASPxPanel" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script type="text/javascript" src="../Scripts/jquery-1.4.1.js"></script>
    <script type="text/javascript" src="../Scripts/site.js"></script>

    <link href="~/Styles/jquery.fancybox-1.3.4.css" media="screen" rel="stylesheet" type="text/css" />
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
    <link href="~/Styles/qsf.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        // <![CDATA[
        var postponedCallbackRequired = false;
        function OnSelectedIndexChanged(s, e) {
            // var item = ListBox.GetSelectedItem();
            if (CallbackPanel.InCallback())
                postponedCallbackRequired = true;
            else
                CallbackPanel.PerformCallback();
        }
        function OnEndCallback(s, e) {
            if (postponedCallbackRequired) {
                CallbackPanel.PerformCallback();
                postponedCallbackRequired = false;
            }
        }
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_initializeRequest(initializeRequest);
        prm.add_pageLoaded(pageLoaded);

        function initializeRequest(sender, args) {
            loadingPanel.ShowInElement(args._postBackElement);
        }

        function pageLoaded(sender, args) {
            var panels = args.get_panelsUpdated();
            if (panels.length > 0) {
                loadingPanel.Hide();
            }
        }
        // ]]> 
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table>
        <tr>
            <td>
                <div>
                    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" HeaderText="Banner" Width="500px" Height="350px">
                        <PanelCollection>
                            <dx:PanelContent>
                          <div style="width: 500px; height: 350px; float: inherit">
                                    <%if (banner != null)
                                      { %>
                                    <%if (banner.Type.ToLower() == "flash")
                                      { %>
                                    <div id="contancebanner">
                                        <object class="imagebanner">
                                            <embed src="<%=banner.Source%>" wmode="transparent" width="500px" height="350px"></embed>
                                        </object>
                                    </div>
                                    <%}
                                      else
                                      { %>
                                    <img src="<%=banner.Source%>" width="500px" height="<%=banner.Height == null ? 300 : banner.Height %>px" />
                                    <%}
                                      } %>
                                </div>
                                <div style="margin-left: 210px">
                                    <b>
                                        <a class="showimage" href="../ManageBanner/ShowImage.aspx?id=<%=banner.ID %>" target="_blank">See Capture</a>
                                    </b>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxRoundPanel>
                </div>
            </td>
            <td>
                <%--                <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                <dx:ASPxPageControl ID="TabPageCampaignManager" runat="server" ActiveTabIndex="0" EnableHierarchyRecreation="True" Width="500px" Height="350px" EnableCallBacks="true">
                    <TabPages>
                        <dx:TabPage Text="Add campaign for banner">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl1" runat="server">
                                    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                                        <ContentTemplate>--%>
                                    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Add campaign for banner" Width="500px" Height="350px">
                                        <PanelCollection>
                                            <dx:PanelContent ID="PanelContent" runat="server">
                                                <dx:ASPxCallbackPanel runat="server" ID="ASPxCallbackPanel1" ClientInstanceName="CallbackPanel" EnableAnimation="true" ShowLoadingPanel="true">
                                                    <%--<ClientSideEvents BeginCallback="function(s, e) { LoadingPanel.Show(); }" EndCallback="function(s, e) { LoadingPanel.Hide                                                               (); }"></ClientSideEvents>--%>
                                                    <PanelCollection>
                                                        <dx:PanelContent ID="PanelContent3" runat="server">
                                                            <div style="margin-top: 5px;">
                                                                <table>
                                                                    <tr>
                                                                        <td>Size</td>
                                                                        <td><%=banner.Width == null ? 0 : banner.Width%>x<%=banner.Height == null ? 0: banner.Height%></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Campaign</td>
                                                                        <td>

                                                                            <dx:ASPxComboBox ID="rcbxCampaign" runat="server" Width="250px" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" AutoPostBack="true" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="rcbxCampaign_SelectedIndexChanged">
                                                                            </dx:ASPxComboBox>
                                                                            <br />
                                                                            <asp:Literal ID="LiteralCampaign" runat="server"></asp:Literal>

                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Position</td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxPosition" runat="server" ValueType="System.String" Width="250px" CallbackPageSize="20" ableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                                                            <asp:Literal ID="ShowBannerExpand" runat="server"></asp:Literal>
                                                                            <dx:ASPxTextBox ID="txtExpand" runat="server" Width="98px"></dx:ASPxTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Banner status</td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxBannerstatus" runat="server" Width="250px" ValueType="System.String" IncrementalFilteringMode="Contains">
                                                                                <Items>
                                                                                    <dx:ListEditItem Text="None" Value="0" Selected="true" />
                                                                                    <dx:ListEditItem Text="FREE COST" Value="1" />
                                                                                    <%--<dx:ListEditItem Text="NO BRAND" Value="2" />
                                                                                    <dx:ListEditItem Text="UNSPECIFIED" Value="3" />--%>
                                                                                    <dx:ListEditItem Text="MISCELLANEOUS" Value="4" />
                                                                                </Items>
                                                                            </dx:ASPxComboBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Rich Banner</td>
                                                                        <td>
                                                                            <dx:ASPxCheckBox ID="cbxRichBanner" runat="server">
                                                                            </dx:ASPxCheckBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </div>
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                </dx:ASPxCallbackPanel>
                                                <b ><span style="color: #f00"><%=msgerror %></span> 
                                                   <span style="color: #0026ff"> <%=msg %></span></b>
                                                <div style="margin-left: 200px;">
                                                    <dx:ASPxButton runat="server" ID="addbutton" Text="Add banner" OnClick="addbutton_Click"></dx:ASPxButton>
                                                </div>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxRoundPanel>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Add new campaign">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl2" runat="server">
                                    <dx:ASPxRoundPanel ID="ASPxRoundPanel3" runat="server" HeaderText="Add new campaign" Width="500px" Height="350px">
                                        <PanelCollection>
                                            <dx:PanelContent ID="PanelContent1" runat="server">
                                                <dx:ASPxCallbackPanel runat="server" ID="ASPxCallbackPanel2" ClientInstanceName="CallbackPanel">
                                                    <ClientSideEvents EndCallback="OnEndCallback"></ClientSideEvents>
                                                    <PanelCollection>
                                                        <dx:PanelContent ID="PanelContent2" runat="server">
                                                            <div style="margin-top: 5px;">
                                                                <table>
                                                                    <tr>
                                                                        <td>Campaign</td>
                                                                        <td>
                                                                            <dx:ASPxTextBox runat="server" ID="txtname" Width="400px"></dx:ASPxTextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Product</td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxProduct" runat="server" Width="400px" AutoPostBack="true" ValueField="ID"
                                                                                EnableCallbackMode="true" IncrementalFilteringMode="StartsWith"
                                                                                CallbackPageSize="20" OnSelectedIndexChanged="rcbxProduct_SelectedIndexChanged" >
                                                                            </dx:ASPxComboBox>
                                                                        </td>
                                                                    </tr>
                                                                     <tr>
                                                                        <td>Brand </td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxBrand" runat="server" Width="400px" TextFormatString="{0}" DropDownWidth="600" CallbackPageSize="10" IncrementalFilteringMode="Contains" AutoPostBack="True"
                                                                                OnSelectedIndexChanged="rcbxBrand_SelectedIndexChanged" >
                                                                                <Columns>
                                                                                    <dx:ListBoxColumn Caption="Brand" FieldName="Name" />
                                                                                    <dx:ListBoxColumn Caption="Advertiser" FieldName="Advertiser.Name" />
                                                                                </Columns>
                                                                            </dx:ASPxComboBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                       
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Model</td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxModel" runat="server" Width="400px" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td></td>
                                                                        <td><a href="../ManageModel/ProductPage.aspx" target="_blank">Add new Product</a> /
                                                                                    <a href="../ManageModel/BrandPage.aspx" target="_blank">Brand</a> / 
                                                                        
                                                                            <a href="../ManageModel/ModelPage.aspx" target="_blank">Add new model</a> /
                                                                                    <a href="../ManageModel/AdvertiserPage.aspx" target="_blank">Advertiser</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Ad status </td>
                                                                        <td>
                                                                            <dx:ASPxComboBox ID="rcbxstatus" runat="server" Width="400px" ValueType="System.String">
                                                                                <Items>
                                                                                    <dx:ListEditItem Text="None" Value="" Selected="true" />
                                                                                    <dx:ListEditItem Text="New Model" Value="New model" />
                                                                                    <dx:ListEditItem Text="New Campaign" Value="New campaign" />
                                                                                    <dx:ListEditItem Text="New Brand" Value="New Brand" />
                                                                                </Items>
                                                                            </dx:ASPxComboBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Description</td>
                                                                        <td>
                                                                            <dx:ASPxMemo runat="server" ID="txtdesc" TextMode="MultiLine" Rows="3" Width="400"></dx:ASPxMemo>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </div>
                                                        </dx:PanelContent>
                                                    </PanelCollection>
                                                </dx:ASPxCallbackPanel>
                                                <div style="margin-left: 230px;">
                                                    <dx:ASPxButton runat="server" ID="btnAddNewCampaign" Text="Finish" OnClick="btnAddNewCampaign_Click"></dx:ASPxButton>
                                                </div>
                                                <b ><span style="color: #f00"><%=msgerror %></span> 
                                                   <span style="color: #0026ff"> <%=msg %></span></b>
                                            </dx:PanelContent>
                                        </PanelCollection>
                                    </dx:ASPxRoundPanel>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                    </TabPages>
                </dx:ASPxPageControl>
                <%-- </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                    <ProgressTemplate>
                        <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel" Modal="True">
                        </dx:ASPxLoadingPanel>
                    </ProgressTemplate>
                </asp:UpdateProgress>--%>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>

