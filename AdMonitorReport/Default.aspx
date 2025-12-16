<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    Inherits="AdMonitorReport.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function() {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            endRequestHandler(null, null);
        });

        var menuTimeHandler;
        function endRequestHandler(sender, e) {
            validate();
            $('#content-box').height(window.innerHeight - $('#content-box').position().top - $('.footer').height() - 30);

            $('.menu-container .user-information a.name').hover(function () {
                menuTimeHandler = setTimeout("showUserMenu()", 300);
            },
            function () {
                if (menuTimeHandler != undefined && menuTimeHandler != null) {
                    clearTimeout(menuTimeHandler);
                }
                menuTimeHandler = setTimeout("hideUserMenu()", 300);
            });

            $('.menu-container .user-information .menu-popup').hover(function () {
                clearTimeout(menuTimeHandler);
            },
            function () {
                if (menuTimeHandler != undefined && menuTimeHandler != null) {
                    clearTimeout(menuTimeHandler);
                }
                menuTimeHandler = setTimeout("hideUserMenu()", 300);
            });
        }

        function showUserMenu() {
            $('.menu-container .user-information .menu-popup').css("top", $('.menu-container .user-information a.name').position().top + 70);
            $('.menu-container .user-information .menu-popup').animate({
                opacity: 'show',
                top: $('.menu-container .user-information a.name').position().top + 20
            }, 500);
        }

        function hideUserMenu() {
            $('.menu-container .user-information .menu-popup').animate({
                opacity: 'hide',
                top: $('.menu-container .user-information a.name').position().top + 70
            }, 500);
        }

        $(window).resize(function () {
            $('#content-box').height(window.innerHeight - $('#content-box').position().top - $('.footer').height() - 30);
        });

        function showLoading() {
            showContentLoading('body');
        }

        function validate() {
            if ((Period.GetValue() == 0 && FromDate.GetDate() && ToDate.GetDate() && FromDate.GetDate() <= ToDate.GetDate()) || Period.GetValue() > 0) {
                RunButton.SetEnabled(true);
            }
            else {
                RunButton.SetEnabled(false);
            }

            if (Period.GetValue() == 0) {
                $('#free-range').show();
            } else {
                $('#free-range').hide();
            }
        }

        function runDashboard() {
            showLoading();
            __doPostBack("<%= ContentUpdatePanel.ClientID %>", "RunDashboard");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <dx:ASPxGridView ID="HiddenGridView" runat="server" ClientVisible="false"></dx:ASPxGridView>
        <dx:ASPxPopupControl ID="MainPopup" runat="server" CloseAction="CloseButton"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
            ClientInstanceName="MainPopup" AllowDragging="True"
            EnableViewState="False" AllowResize="True" AutoUpdatePosition="True"
            ShowSizeGrip="True" ScrollBars="Auto" ContentStyle-BackColor="White">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <asp:UpdatePanel ID="ContentUpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="menu-container">
                    <img class="logo" src="Content/icons/logo_small.png" alt="Logo" />
                    <div class="float">
                        <dx:ASPxMenu ID="MainMenu" runat="server" OnItemClick="MainMenu_ItemClick"
                            HorizontalAlign="Left" EnableViewState="False">
                            <Items>
                                <dx:MenuItem Text="Basic report">
                                    <Items>
                                        <dx:MenuItem Name="PlanReport" Text="Plan report">
                                            <Image Url="~/Content/icons/plan.png">
                                            </Image>
                                        </dx:MenuItem>
                                        <dx:MenuItem Name="CrosstabReport" Text="Crosstab report">
                                            <Image Url="~/Content/icons/crosstab.png">
                                            </Image>
                                        </dx:MenuItem>
                                        <dx:MenuItem Name="DailyReport" Text="Daily report" Enabled="false">
                                            <Image Url="~/Content/icons/daily.png">
                                            </Image>
                                        </dx:MenuItem>
                                    </Items>
                                    <ItemStyle Cursor="default" />
                                </dx:MenuItem>
                                <dx:MenuItem Text="Advanced report">
                                    <Items>
                                        <dx:MenuItem Name="CPMReport" Text="CPM report" Enabled="false">
                                            <Image Url="~/Content/icons/cpm.png">
                                            </Image>
                                        </dx:MenuItem>
                                        <dx:MenuItem Name="PerformanceEvaluation" Text="Performance evaluation" Enabled="false">
                                            <Image Url="~/Content/icons/performance.png">
                                            </Image>
                                        </dx:MenuItem>
                                        <dx:MenuItem Name="GraphChart" Text="Graph / Chart" Enabled="false">
                                            <Image Url="~/Content/icons/graph.png">
                                            </Image>
                                        </dx:MenuItem>
                                    </Items>
                                    <ItemStyle Cursor="default" />
                                </dx:MenuItem>
                            </Items>
                            <ItemImage Height="16px" Width="16px">
                            </ItemImage>
                            <SubMenuItemImage Height="16px" Width="16px">
                            </SubMenuItemImage>
                            <ItemStyle Cursor="pointer" />
                            <ClientSideEvents ItemClick="function(s,e) { if (e.item.name == '') { e.processOnServer = false; return; } else { showLoading(); } }" />
                        </dx:ASPxMenu>
                    </div>
                    <div class="user-information">
                        Welcome, <a class="name"><%= User.Identity.Name %></a>
                        <ul class="menu-popup">
                            <li><a href="/Account/Profile.aspx#references" target="_blank">References</a></li>
                            <li><a href="/Account/Profile.aspx#aboutme" target="_blank">About me</a></li>
                            <li><a href="/Account/Logout.aspx">Logout</a></li>
                        </ul>
                    </div>
                </div>
                <dx:ASPxHiddenField ID="SavedTabs" runat="server"></dx:ASPxHiddenField>
                <div class="clear marginTop15">
                    <dx:ASPxHiddenField ID="TabInformationHidden" runat="server">
                    </dx:ASPxHiddenField>
                    <dx:ASPxTabControl ID="ReportTabPages" runat="server" ActiveTabIndex="0" Width="100%"
                        ClientInstanceName="ReportTabPages" EnableTabScrolling="true">
                        <Tabs>
                            <dx:Tab Name="DashboardTab" Text="">
                                <TabImage Url="~/Content/icons/dashboard.png">
                                </TabImage>
                            </dx:Tab>
                        </Tabs>
                        <TabTemplate>
                            <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        <dx:ASPxImage runat="server" Width="16px" Height="16px"
                                            ImageUrl="<%# Container.Tab.TabImage.Url %>">
                                        </dx:ASPxImage>
                                    </td>
                                    <td style="white-space: nowrap;">
                                        <dx:ASPxLabel runat="server" Text="<%# Container.Tab.Text %>"
                                            Cursor="pointer" Style="padding: 0px 5px;"
                                            Visible="<%# Container.Tab.Index > 0 %>">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="TabClose" runat="server" HorizontalAlign="Center"
                                            ToolTip="Close this tab" VerticalAlign="Middle" CssClass="tabClose"
                                            Font-Size="0pt" Visible="<%# Container.Tab.Index > 0 %>"
                                            CommandArgument="<%# Container.Tab.Name %>" OnClick="TabClose_Click"
                                            AutoPostBack="false"
                                            ClientSideEvents-Click="TabCloseClicked" EnableClientSideAPI="true">
                                            <Image Height="12px" Url="~/Content/icons/close.png" Width="12px">
                                            </Image>
                                            <Paddings Padding="2px" />
                                            <FocusRectPaddings Padding="2px" />
                                            <FocusRectBorder BorderStyle="None" />
                                            <Border BorderStyle="None" />
                                            <ClientSideEvents Click="showLoading" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </TabTemplate>
                        <TabStyle Cursor="pointer">
                        </TabStyle>
                        <ClientSideEvents ActiveTabChanged="ReportTabPageTabChanged" />
                    </dx:ASPxTabControl>
                    <dx:ASPxPanel ID="ContentTemplate" runat="server" ClientIDMode="Static" Width="100%"
                        Height="0px" ClientInstanceName="ContentTemplate">
                    </dx:ASPxPanel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div id="content-box" style="width: 100%; height: 500px;">
            <div id="DashboardTab" class="page-container" style="width: 100%; height: 100%;">
                <div class="clear margin10 paddingTop10" style="width: 380px;">
                    <dx:ASPxLabel runat="server" Text="Period:" AssociatedControlID="Period" Font-Bold="true"
                        CssClass="float paddingTop3" Width="115px">
                    </dx:ASPxLabel>
                    <dx:ASPxComboBox ID="Period" runat="server" ClientInstanceName="Period" CssClass="float margin5"
                        Width="252px">
                        <Items>
                            <dx:ListEditItem Text="Free Range" Value="0" />
                            <dx:ListEditItem Text="Last 1 month" Value="1" />
                            <dx:ListEditItem Text="Last 3 months" Value="3" />
                            <dx:ListEditItem Text="Last 6 months" Value="6" />
                            <dx:ListEditItem Text="Last 1 year" Value="12" />
                        </Items>
                        <ClientSideEvents ValueChanged="validate" />
                    </dx:ASPxComboBox>
                </div>
                <div id="free-range" class="clear margin10 paddingTop10" style="width: 380px; display: none;">
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Date range:" Font-Bold="true"
                        CssClass="float paddingTop3" Width="115px">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="from" AssociatedControlID="FromDate"
                        CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="FromDate" runat="server" ClientInstanceName="FromDate" CssClass="float"
                        Width="100px">
                        <ClientSideEvents DateChanged="validate" />
                    </dx:ASPxDateEdit>
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="to" AssociatedControlID="ToDate"
                        CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="ToDate" runat="server" CssClass="float" Width="100px" ClientInstanceName="ToDate">
                        <ClientSideEvents DateChanged="validate" />
                    </dx:ASPxDateEdit>
                </div>
                <div class="clear margin10" style="width: 380px;">
                    <dx:ASPxLabel runat="server" Text="Dashboard level:" Font-Bold="true" CssClass="float paddingTop3 marginTop15"
                        Width="115px">
                    </dx:ASPxLabel>
                    <dx:ASPxComboBox runat="server" CssClass="float margin5 marginTop15" Width="252px">
                        <Items>
                            <dx:ListEditItem Text="Market" Value="Market" Selected="true" />
                            <%--<dx:ListEditItem Text="Publisher" Value="Publisher" />
                                <dx:ListEditItem Text="Sector" Value="Sector" />--%>
                        </Items>
                    </dx:ASPxComboBox>
                </div>
                <div class="clear margin10 paddingTop10" style="width: 380px; text-align: right;">
                    <dx:ASPxButton runat="server" ID="RunButton" ClientInstanceName="RunButton" Text="Run report"
                        CssClass="float-right" ClientEnabled="false" AutoPostBack="false">
                        <ClientSideEvents Click="runDashboard" />
                    </dx:ASPxButton>
                </div>
            </div>
        </div>
    </div>
    <div class="clear">
    </div>
    <div class="footer">
        VietDev (C)
    </div>
</asp:Content>
