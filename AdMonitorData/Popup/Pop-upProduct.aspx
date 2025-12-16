<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pop-upProduct.aspx.cs"
    Inherits="AdMonitorData.Popup.Pop_upProduct" %>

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
                    Product Name
                </td>
                <td>
                    <%--<asp:TextBox runat="server" ID="txtname" Width="395"></asp:TextBox>--%>
                    <dx:ASPxTextBox ID="txtname" runat="server" Width="395"></dx:ASPxTextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Group
                </td>
                <td>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <dx:ASPxComboBox ID="rcbxGroup" runat="server" ValueType="System.String" Width="400" CallbackPageSize="10" EnableCallbackMode="true" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                </td>
            </tr>
        </table>
    </div>
    <div class="rightcol" style="min-height: 70px;">
        <%if (string.IsNullOrEmpty(Request["id"]))
          { %>
        <%--<asp:Button runat="server" ID="addbutton" Text="Add product" OnClick="addbutton_Click" />--%>
        <dx:ASPxButton ID="addbutton" runat="server" Text="Add product" OnClick="addbutton_Click"></dx:ASPxButton>
        <%}%>
    </div>
    </form>
</body>
</html>
