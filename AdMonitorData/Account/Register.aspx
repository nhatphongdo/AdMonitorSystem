<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="AdMonitorData.Account.Register1" %>

<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register Member</title>
    <link href="~/Styles/Site.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="page">
        <form id="form1" runat="server">
        <div class="header">
            Ad Monitor Admin
        </div>
        <%if (Session["Userlogin"] != null)
          { %>
        <div class="menu">
            <ul>
                    <li><a href="#">Manage Model</a>
                        <ul>
                            <li><a href="/ManageModel/SectorPage.aspx">Sector </a></li>
                            <li><a href="/ManageModel/GroupPage.aspx">Group </a></li>
                            <li><a href="/ManageModel/ProductPage.aspx">Product </a></li>
                            <li><a href="/ManageModel/AdvertiserPage.aspx">Advertiser </a></li>
                            <li><a href="/ManageModel/BrandPage.aspx">Brand </a></li>
                            <li><a href="/ManageModel/ModelPage.aspx">Model </a></li>
                        </ul>
                    </li>
                    <li><a href="#">Manage Banner</a>
                        <ul>
                            <li><a href="/ManageBanner/CheckBannerRunPage.aspx">Check banner on site</a></li>
                            <li><a href="/ManageBannerBannerPage.aspx">Banner </a></li>
                        </ul>
                    </li>
                    <li><a href="#">Manage Campaign</a>
                        <ul>
                            <li><a href="/ManageCampaign/CampaignPage.aspx">Campaign</a></li>
                            <li><a href="/ManageCampaign/AddPositionPage.aspx">Add Position </a></li>
                            <li><a href="/ManageCampaign/AddCampaignPage.aspx">Add Campaign </a></li>
                        </ul>
                    </li>
                    <li><a href="#">Manage Website</a>
                        <ul>
                            <li><a href="/ManageSite/PublisherPage.aspx">Publisher </a></li>
                            <li><a href="/ManageSite/SitePage.aspx">Site </a></li>
                            <li><a href="/ManageSite/Page.aspx">Page </a></li>
                            <li><a href="/ManageSite/TypePage.aspx">Type Page </a></li>
                            <li><a href="/ManageSite/PositionPage.aspx">Position </a></li>
                        </ul>
                    </li>
                    <li><a href="#">Manage Price</a>
                        <ul>
                            <li><a href="/ManagePrice/PositionPricePage.aspx">Position Price </a></li>
                            <li><a href="/ManagePrice/RatePage.aspx">Rate</a></li>
                        </ul>
                    </li>
                    <%if (username == "adm")
                    {%>
                        <li><a href="#">Manage Data</a>
                            <ul>
                                <li><a href="/ManageData/ReportPage.aspx">Report</a></li>
                                <li><a href="/ManageData/ImportDataPage.aspx">Import Data</a></li>
                                <li><a href="/ManageData/FixDataErrorPage.aspx">Fix Data</a></li>
                                <li><a href="/Account/Register.aspx">Create Account</a></li>
                            </ul>
                        </li>
                    <%}%>
                </ul>
            <p class="statusLogin">
                Hello: <a href="#" style="color: Silver">
                    <%=username%></a>(<a href="/Logout.aspx" style="font-size: 12px; color: Orange; text-decoration: none">Logout</a>)
            </p>
            <%} %>
        </div>
        <div class="main">
            <div class="left">
            </div>
            <div class="displaybox">
                <h2>Create a New Account
                </h2>
                <p>
                    Use the form below to create a new account.
               
                </p>
                <p>
                    Passwords are required to be a minimum of
                   
                    <%= Membership.MinRequiredPasswordLength %>
                    characters in length.
               
                </p>
                <span div class="accountInfo">
                    <%--<asp:Label ID="lbmassage" runat="server" ForeColor="Red"></asp:Label>--%>
                    <dx:ASPxLabel ID="lbmassage" runat="server" ForeColor="Red">
                    </dx:ASPxLabel>
                </span>
                <div class="accountInfo">
                    <fieldset class="register">
                        <legend>Account Information</legend>

                        <%--<asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="txtUserName">User Name:</asp:Label>--%>
                        <dx:ASPxLabel ID="UserNameLabel" runat="server" AssociatedControlID="txtUserName"
                            Text="User Name: ">
                        </dx:ASPxLabel>
                        <%--<asp:TextBox ID="txtUserName" runat="server" CssClass="textEntry"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtUserName" runat="server" CssClass="textEntry">
                        </dx:ASPxTextBox>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName"
                            CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                            ValidationGroup="RegisterUserValidationGroup">Please supply a user name</asp:RequiredFieldValidator>

                        <br />

                        <%--<asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="txtPassword">Password:</asp:Label>--%>
                        <dx:ASPxLabel ID="PasswordLabel" runat="server" AssociatedControlID="txtPassword"
                            Text="Password: ">
                        </dx:ASPxLabel>
                        <%--<asp:TextBox ID="txtPassword" runat="server" CssClass="passwordEntry" TextMode="Password"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtPassword" runat="server" CssClass="passwordEntry"
                            TextMode="Password" Password="True">
                        </dx:ASPxTextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword"
                            CssClass="failureNotification" ErrorMessage="Password is required." ToolTip="Password is required."
                            ValidationGroup="RegisterUserValidationGroup">Please supply a password</asp:RequiredFieldValidator>

                        <br />

                        <%--<asp:Label ID="ConfirmPasswordLabel" runat="server" AssociatedControlID="txtConfirmPassword">Confirm Password:</asp:Label>--%>
                        <dx:ASPxLabel ID="ConfirmPasswordLabel" runat="server" AssociatedControlID="txtConfirmPassword"
                            ValidateRequestMode="Enabled" Text="Confirm Password: ">
                        </dx:ASPxLabel>
                        <%--<asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="passwordEntry" TextMode="Password"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtConfirmPassword" runat="server"
                            CssClass="passwordEntry" TextMode="Password" Password="True">
                        </dx:ASPxTextBox>
                        <asp:RequiredFieldValidator ControlToValidate="txtConfirmPassword" CssClass="failureNotification"
                            Display="Dynamic" ErrorMessage="Confirm Password is required." ID="ConfirmPasswordRequired"
                            runat="server" ToolTip="Confirm Password is required." ValidationGroup="RegisterUserValidationGroup">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="PasswordCompare" runat="server" ControlToCompare="txtPassword"
                            ControlToValidate="txtConfirmPassword" CssClass="failureNotification" Display="Dynamic"
                            ErrorMessage="The Password and Confirmation Password must match." ValidationGroup="RegisterUserValidationGroup">Password do not match</asp:CompareValidator>

                        <br />

                        <%--<asp:Label ID="FullNameLable" runat="server" AssociatedControlID="txtFullName">Full name:</asp:Label>--%>
                        <dx:ASPxLabel ID="FullNameLable" runat="server" AssociatedControlID="txtFullName"
                            Text="Full name:">
                        </dx:ASPxLabel>
                        <%--<asp:TextBox ID="txtFullName" runat="server" CssClass="textEntry"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtFullName" runat="server" CssClass="textEntry">
                        </dx:ASPxTextBox>

                        <br />

                        <%--<asp:Label ID="EmailLabel" runat="server" AssociatedControlID="txtEmail">E-mail:</asp:Label>--%>
                        <dx:ASPxLabel ID="EmailLabel" runat="server" AssociatedControlID="txtEmail" Text="E-mail:">
                        </dx:ASPxLabel>
                        <%--<asp:TextBox ID="txtEmail" runat="server" CssClass="textEntry"></asp:TextBox>--%>
                        <dx:ASPxTextBox ID="txtEmail" runat="server" CssClass="textEntry">
                        </dx:ASPxTextBox>
                        <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="txtEmail"
                            CssClass="failureNotification" ErrorMessage="E-mail is required." ToolTip="E-mail is required."
                            ValidationGroup="RegisterUserValidationGroup">*</asp:RequiredFieldValidator>

                        <br />
                    </fieldset>
                    <p class="submitButton">
                        <%--<asp:Button ID="Button1" runat="server" CommandName="MoveNext" Text="Create User"
                            ValidationGroup="RegisterUserValidationGroup" OnClientClick="msg()" />--%>
                        <%--<asp:Button ID="Button1" runat="server" CommandName="MoveNext" Text="Create User"
                            ValidationGroup="RegisterUserValidationGroup" OnClick="createUser_Click"/>--%>
                        <dx:ASPxButton ID="Button1" runat="server" CommandName="MoveNext" Text="Create User"
                            ValidationGroup="RegisterUserValidationGroup" OnClick="createUser_Click">
                        </dx:ASPxButton>
                    </p>
                    <%-- <p class="submitButton">
                         <asp:Button ID="CreateUserButton" runat="server" CommandName="MoveNext" Text="Create User"
                            ValidationGroup="RegisterUserValidationGroup" OnClick="createUser_Click" />
                    </p>--%>
                </div>
            </div>
        </form>
    </div>
</body>
</html>
