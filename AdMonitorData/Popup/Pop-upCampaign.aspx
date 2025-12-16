<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pop-upCampaign.aspx.cs" Inherits="AdMonitorData.Pop_up" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script type="text/javascript" src="../Scripts/jquery-1.4.1.js"></script>
    <script type="text/javascript" src="../Scripts/site.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../Scripts/jquery-1.5.1.min.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.easing-1.3.pack.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.fancybox-1.3.4.pack.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.mousewheel-3.0.4.pack.js"></script>
    <link href="~/Styles/jquery.fancybox-1.3.4.css" media="screen" rel="stylesheet" type="text/css" />
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
    <link href="~/Styles/qsf.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
            <div class="error">
            <%=msgerror %></div>
        <div class="success">
            <%=msg %></div>
    <%if (popup.Equals("campaign"))
      { %>
    <div class="leftCol">
        <table>
            <tr>
                <td>
                    Campaign
                </td>
                <td>
                    <%--<asp:TextBox runat="server" ID="txtname" Width="400px"></asp:TextBox>--%>
                    <dx:ASPxTextBox ID="txtname" runat="server" Width="400px"></dx:ASPxTextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <div>
                        Product</div>
                    <div class="comboUpdate">
                        Model</div>
                </td>
                <td>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dx:ASPxComboBox ID="rcbxProduct" runat="server" Width="250px" CallbackPageSize="20" EnableCallbackMode="True" AutoPostBack="True" OnSelectedIndexChanged="rcbxProduct_SelectedIndexChanged" IncrementalFilteringMode="Contains" DisplayFormatString="{0}">
                                <Columns>
                                    <dx:ListBoxColumn Caption="Product Name" FieldName="Name" />
                                    <dx:ListBoxColumn Caption="Brand Name" FieldName="BrandName" />
                                    <dx:ListBoxColumn Caption="Advertiser Name" FieldName="AdvertiserName" />
                                </Columns>
                            </dx:ASPxComboBox>
                            <a class="showdialog" href="../ProductPage.aspx" target="_blank">Add new Product</a> /
                            <a href="../BrandPage.aspx" target="_blank">Brand</a>
                           
                            <br />
                            <asp:Literal ID="literalInsertGroup" runat="server"></asp:Literal>
                            <asp:Literal ID="literalSeeMore" runat="server"></asp:Literal>
                            <%--<asp:Literal ID="literalInsertBrand" runat="server"></asp:Literal>--%>
                            <dx:ASPxComboBox ID="rcbxModel" runat="server" CssClass="comboUpdate" Width="250px" ValueType="System.String" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                            <a href="../ModelPage.aspx" target="_blank">Add new model</a> /
                             <a href="../AdvertiserPage.aspx" target="_blank">Advertiser</a>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    Ad status
                </td>
                <td>
                    <dx:ASPxComboBox ID="rcbxstatus" runat="server" Width="400px" SelectedIndex="1" IncrementalFilteringMode="Contains">
                        <Items>
                            <dx:ListEditItem Text="None" Value="" />
                            <dx:ListEditItem Text="New Model" Value="New model" />
                            <dx:ListEditItem Text="New Campaign" Value="New campaign" />
                            <dx:ListEditItem Text="New Brand" Value="New Brand" />
                        </Items>
                        
                    </dx:ASPxComboBox>
                </td>
            </tr>
            <tr>
                <td>
                    Description
                </td>
                <td>
                    <%--<asp:TextBox runat="server" ID="txtdesc" TextMode="MultiLine" Rows="3" Width="400"></asp:TextBox>--%>
                    <dx:ASPxMemo ID="txtdesc" runat="server" Rows="3" Width="400px"></dx:ASPxMemo>
                </td>
            </tr>
            <%if (!string.IsNullOrEmpty(Request["id"]))
              { %>
            <tr>
                <td>
                    Delete
                </td>
                <td>
                    <%--<asp:CheckBox runat="server" ID="cbxDelete"></asp:CheckBox>--%>
                    <dx:ASPxCheckBox ID="cbxDelete" runat="server"></dx:ASPxCheckBox> 
                </td>
            </tr>
            <%}%>
        </table>
    </div>
    <div class="rightcol" style="min-height: 170px;">
        <%if (string.IsNullOrEmpty(Request["id"]))
          { %>
        <%--<asp:Button runat="server" ID="addbutton" Text="Add campaign" OnClick="addbutton_Click" />--%>
        <dx:ASPxButton ID="addbutton" runat="server" Text="Add campaign" OnClick="addbutton_Click"></dx:ASPxButton>
        <%}
          else
          { %>
        <%--<asp:Button runat="server" ID="editbutton" Text="Update campaign" OnClick="editbutton_Click" />--%>
        <dx:ASPxButton ID="editbutton" runat="server" Text="Update campaign" OnClick="editbutton_Click"></dx:ASPxButton>
        <%} %>
        <%--<br />
            <asp:Button runat="server" ID="Button1" CssClass="comboUpdate" Text="Update day"
                BackColor="#CCCCCC" OnClick="Button1_Click" />--%>
    </div>
    <%} %>
    </form>
</body>
</html>
