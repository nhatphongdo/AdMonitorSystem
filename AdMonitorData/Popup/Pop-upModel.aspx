<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pop-upModel.aspx.cs" Inherits="AdMonitorData.Popup.Pop_upModel" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
                    <div class="leftCol">
            <table>
                <tr>
                    <td>
                        Model Name
                    </td>
                    <td>
                        <%--<asp:TextBox runat="server" ID="txtname" Width="400px"></asp:TextBox>--%>                        
                        <dx:ASPxTextBox ID="txtname" runat="server" Width="400"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Brand
                    </td>
                    <td>
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <dx:ASPxComboBox ID="rcbxBrand" runat="server" Width="400px" TextFormatString="{0}" DropDownWidth="600" CallbackPageSize="10" EnableCallbackMode="True">
                            <Columns>
                                <dx:ListBoxColumn Caption="Brand Name" FieldName="Name" />
                                <dx:ListBoxColumn Caption="Product Name" FieldName="Product.Name" />
                                <dx:ListBoxColumn Caption="Advertiser Name" FieldName="Advertiser.Name" />
                            </Columns>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Image
                    </td>
                    <td>
                        <%--<asp:TextBox runat="server" ID="txtimage" Width="400px"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtimage" runat="server" Width="400px"></dx:ASPxTextBox>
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
        <div class="rightcol">
            <%if (string.IsNullOrEmpty(Request["id"]))
              { %>
            <%--<asp:Button runat="server" ID="addbutton" Text="Add model" OnClick="addbutton_Click" />--%>
            <dx:ASPxButton ID="addbutton" runat="server" Text="Add model" OnClick="addbutton_Click"></dx:ASPxButton>
            <%} %>
        </div>

    </form>
</body>
</html>
