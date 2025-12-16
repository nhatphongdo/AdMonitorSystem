<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pop-upBrand.aspx.cs" Inherits="AdMonitorData.Popup.Pop_upBrand" %>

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
    <div class="error" style="width: 400px;">
        <%=msgerror %></div>
    <div class="success" style="width: 400px;">
        <%=msg %></div>
    <div class="leftCol">
        <table>
            <tr>
                <td>
                    Brand Name
                </td>
                <td>
                    <asp:TextBox runat="server" ID="txtname" Width="400px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Advertiser
                </td>
                <td>
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <dx:ASPxComboBox ID="rcbxAdvertiser" runat="server" ValueType="System.String" Width="400" EnableCallbackMode="true" CallbackPageSize="20" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
                </td>
            </tr>
            <tr>
                <td>
                    Product
                </td>
                <td>
                    <dx:ASPxComboBox ID="rcbxProduct" runat="server" ValueType="System.String" Width="400" enablecallbackmode="true" CallbackPageSize="20" IncrementalFilteringMode="Contains"></dx:ASPxComboBox>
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
    <div class="rightcol" style="min-height: 70px;">
        <%if (string.IsNullOrEmpty(Request["id"]))
          { %>
        <%--<asp:Button runat="server" ID="addbutton" Text="Add Brand" OnClick="addbutton_Click" />--%>
        <dx:ASPxButton ID="addbutton" runat="server" Text="Add Brand" OnClick="addbutton_Click" ></dx:ASPxButton>
        <%}
          else
          { %>
        <%--<asp:Button runat="server" ID="editbutton" Text="Update Brand" OnClick="editbutton_Click" />--%>
        <dx:ASPxButton ID="editbutton" runat="server" Text="Update Brand" OnClick="editbutton_Click"></dx:ASPxButton>
        <%} %>
    </div>
    </form>
</body>
</html>
