<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AdMonitorData.login" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login to website</title>
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="page">
        <div class="header">
            Ad Monitor Admin
        </div>
        <div class="menu">
            <ul>
            </ul>
            <p class="statusLogin"><span>You are not login </span></p>
        </div>
        <div class="main">
            <div class="left">
            </div>
            <div class="displaybox">
                <div style="width: 600px; margin: 30px auto; border: 3px; border-color: Blue">
                    <h2>Log In
                    </h2>
                    <p>
                        Please enter your username and password.
                    </p>
                    <b>If you do not have an account, please contact the webmaster
                    </b>
                    <div class="accountInfo">
                        <dx:ASPxLabel ID="lbmassage" runat="server" ForeColor="Red">
                        </dx:ASPxLabel>
                    </div>
                    <fieldset class="login">
                        <legend>Account Information</legend>
                        <div style="width: 253px; margin: 10px auto;">
                            <table width="250px">
                                <tr>
                                    <td>User name:
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="txtUsername" runat="server"></dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Password:
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="txtpass" runat="server" Password="True"></dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <p>
                                            <dx:ASPxCheckBox ID="cbRememberMe" runat="server"></dx:ASPxCheckBox>
                                            <dx:ASPxLabel ID="RememberMeLabel" runat="server" AssociatedControlID="cbRememberMe" CssClass="inline" Text="Keep me loggin in"></dx:ASPxLabel>
                                        </p>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>
                                        <dx:ASPxButton ID="btlogin" runat="server" Text="Login" OnClick="btlogin_Click"></dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </fieldset>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
