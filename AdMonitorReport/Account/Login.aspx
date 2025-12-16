<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AdMonitorReport.Account.Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" xml:lang="en">
<head id="Head1" runat="server">
    <title><%: Page.Title %></title>
    <link rel="stylesheet" type="text/css" href="~/Styles/Site.css" />
    <script type="text/javascript" src="/Scripts/jquery-1.8.0.min.js"></script>
    <script type="text/javascript" src="/Scripts/jquery.easing-1.3.pack.js"></script>
    <script type="text/javascript" src="/Scripts/jquery-ui-1.8.23.min.js"></script>
    <script type="text/javascript" src="/Scripts/site.js"></script>
</head>
<body>
    <form runat="server">
        <table style="width: 100%; height: 100%;" cellpadding="0" cellspacing="0">
            <tr>
                <td style="vertical-align: middle; text-align: center;">
                    <div class="loginForm">
                        <dx:ASPxLabel ID="ErrorMessage" runat="server" CssClass="error-box" ClientVisible="false">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel ID="SuccessMessage" runat="server" CssClass="success-box" ClientVisible="false">
                        </dx:ASPxLabel>
                        <div class="login">
                            <a class="registerLink" href="/Account/Register.aspx?redirect_url=<%= Request["redirect_url"] %>">
                                Register now</a>
                            <div style="height: 35px;" class="clear"></div>
                            <dx:ASPxTextBox ID="Username" runat="server" CssClass="username" Font-Size="16px"
                                ForeColor="DimGray">
                                <ValidationSettings CausesValidation="True" SetFocusOnError="True" ErrorText="">
                                    <RequiredField IsRequired="True" ErrorText="" />
                                </ValidationSettings>
                                <ClientSideEvents Validation="function (s,e) { if (!e.isValid) { showErrorMessage('Username is missing'); } }" />
                            </dx:ASPxTextBox>
                            <div style="height: 15px;"></div>
                            <dx:ASPxTextBox ID="Password" runat="server" CssClass="password" Password="True"
                                Font-Size="16px" ForeColor="DimGray">
                                <ValidationSettings CausesValidation="True" SetFocusOnError="True">
                                    <RequiredField IsRequired="True" ErrorText=" " />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                            <dx:ASPxButton ID="LoginButton" runat="server" Text="Login" UseSubmitBehavior="true"
                                OnClick="LoginButton_Click" CssClass="loginButton" Native="true">
                            </dx:ASPxButton>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
