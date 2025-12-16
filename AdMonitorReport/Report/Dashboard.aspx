<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs" Inherits="AdMonitorReport.Report.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            endRequestHandler(null, null);
        })

        function endRequestHandler(sender, e) {
            hideContentLoading();
        }

        $(window).resize(function () {
            // Resize zone's size
            //setZoneWidth();
        });

        var timeoutHandler;
        function setZoneWidth() {
            if (typeof LeftZone !== "undefined" && typeof RightZone !== "undefined") {
                var width = $(window).innerWidth() / 2 - 25;
                if (width < 510) {
                    width = 510;
                }
                var oldWidth = LeftZone.GetWidth();
                if (Math.abs(oldWidth - width) > 10) {
                    LeftZone.SetWidth(width);
                    RightZone.SetWidth(width);

                    if (timeoutHandler !== null) {
                        clearTimeout(timeoutHandler);
                    }
                    timeoutHandler = setTimeout("setChartWidth(" + (width - 30) + ");", 2000);
                }
            }
        }

        function setChartWidth(width) {
            SectorChart.PerformCallback(width);
            SiteChart.PerformCallback(width);
            AdvertiserChart.PerformCallback(width);
            BrandChart.PerformCallback(width);
            TrendChart.PerformCallback(width);

            timeoutHandler = null;
        }

        function showLoading() {
            //showContentLoading('<%= Request["prefix"] %>');
            showContentLoading('body');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="DashboardUpdatePanel" runat="server" style="height: 100%; overflow: auto;"
        ClientIDMode="Static">
        <ContentTemplate>
            <dx:ASPxDockZone ID="LeftZone" runat="server" PanelSpacing="10px" ZoneUID="Zone1"
                CssClass="float margin10 marginTop10 marginBottom10"
                ClientInstanceName="LeftZone">
                <Styles>
                    <DockingAllowedStyle BackColor="#57B0E3">
                    </DockingAllowedStyle>
                    <PanelPlaceholder BackColor="#ffffff">
                    </PanelPlaceholder>
                    <DockingForbiddenStyle BackColor="#FF5050">
                    </DockingForbiddenStyle>
                </Styles>
            </dx:ASPxDockZone>
            <dx:ASPxDockZone ID="RightZone" runat="server" PanelSpacing="10px" ZoneUID="Zone2"
                CssClass="float margin10 marginTop10 marginBottom10"
                ClientInstanceName="RightZone">
                <Styles>
                    <DockingAllowedStyle BackColor="#57B0E3">
                    </DockingAllowedStyle>
                    <PanelPlaceholder BackColor="#ffffff">
                    </PanelPlaceholder>
                    <DockingForbiddenStyle BackColor="#FF5050">
                    </DockingForbiddenStyle>
                </Styles>
                <ClientSideEvents Init="setZoneWidth" />
            </dx:ASPxDockZone>
            <dx:ASPxDockPanel ID="ASPxDockPanel1" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone1" PanelUID="Panel1" ShowCloseButton="False"
                HeaderText="Top 10 Sectors" AllowedDockState="DockedOnly" VisibleIndex="0" ShowShadow="true">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <dx:WebChartControl ID="SectorChart" runat="server"
                            AppearanceNameSerializable="Light" Height="300px"
                            PaletteBaseColorNumber="2" PaletteName="Flow" Width="480px"
                            ClientInstanceName="SectorChart"
                            OnCustomCallback="SectorChart_CustomCallback" BackColor="White"
                            OnCustomDrawAxisLabel="Chart_CustomDrawAxisLabel">
                            <borderoptions visible="False" />
                            <diagramserializable>
                                        <dx:XYDiagram>
                                            <axisx visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Sector" title-visible="True"><autoscalebreaks enabled="True" /><label enableantialiasing="True"><resolveoverlappingoptions allowhide="False" allowrotate="False" 
                                        minindent="10" /></label><range sidemarginsenabled="True" /></axisx>
                                            <axisy visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Total Spent Cost (billions VNĐ)" title-visible="True"><autoscalebreaks 
                                        maxcount="11" /><label enableantialiasing="True"></label><range sidemarginsenabled="True" /><numericoptions 
                                        format="Number" /></axisy>
                                            <defaultpane backcolor="White"><shadow visible="True" /></defaultpane>
                                        </dx:XYDiagram>
                                    </diagramserializable>
                            <fillstyle>
                                        <optionsserializable><dx:SolidFillOptions /></optionsserializable>
                                    </fillstyle>
                            <legend visible="False"></legend>
                            <seriesserializable>
                                        <dx:Series Name="SectorSeries" ArgumentDataMember="ItemName" 
                                        ValueDataMembersSerializable="ItemValue" LabelsVisibility="True">
                                            <viewserializable><dx:SideBySideBarSeriesView><fillstyle 
                                        fillmode="Gradient"><optionsserializable><dx:RectangleGradientFillOptions 
                                        Color2="Highlight" /></optionsserializable></fillstyle><shadow 
                                        visible="True" /></dx:SideBySideBarSeriesView></viewserializable>
                                            <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True" 
                                        Antialiasing="True" ResolveOverlappingMode="Default" ShowForZeroValues="True"><shadow 
                                        visible="True" /><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><linestyle 
                                        dashstyle="Dot" /><pointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                            <legendpointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></legendpointoptionsserializable>
                                        </dx:Series>
                                    </seriesserializable>
                            <seriestemplate>
                                        <viewserializable><dx:SideBySideBarSeriesView></dx:SideBySideBarSeriesView></viewserializable>
                                        <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True"><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><pointoptionsserializable><dx:PointOptions></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                        <legendpointoptionsserializable><dx:PointOptions></dx:PointOptions></legendpointoptionsserializable>
                                    </seriestemplate>
                            <crosshairoptions>
                                        <commonlabelpositionserializable><dx:CrosshairMousePosition /></commonlabelpositionserializable>
                                    </crosshairoptions>
                            <tooltipoptions>
                                        <tooltippositionserializable><dx:ToolTipMousePosition /></tooltippositionserializable>
                                    </tooltipoptions>
                        </dx:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White">
                    <Content BackColor="White">
                    </Content>
                </Styles>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel2" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone1" PanelUID="Panel2" ShowCloseButton="False" HeaderText="Top 10 Sites"
                AllowedDockState="DockedOnly" VisibleIndex="1">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <dx:WebChartControl ID="SiteChart" runat="server"
                            AppearanceNameSerializable="Light" Height="300px"
                            PaletteBaseColorNumber="2" PaletteName="Flow" Width="480px"
                            ClientInstanceName="SiteChart"
                            OnCustomCallback="SiteChart_CustomCallback" BackColor="White" OnCustomDrawAxisLabel="Chart_CustomDrawAxisLabel">
                            <borderoptions visible="False" />
                            <diagramserializable>
                                        <dx:XYDiagram>
                                            <axisx visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Site" title-visible="True"><autoscalebreaks enabled="True" /><label enableantialiasing="True"><resolveoverlappingoptions allowhide="False" allowrotate="False" 
                                        minindent="10" /></label><range sidemarginsenabled="True" /></axisx>
                                            <axisy visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Total Spent Cost (billions VNĐ)" title-visible="True"><autoscalebreaks 
                                        maxcount="11" /><label enableantialiasing="True"></label><range sidemarginsenabled="True" /><numericoptions 
                                        format="Number" /></axisy>
                                            <defaultpane backcolor="White"><shadow visible="True" /></defaultpane>
                                        </dx:XYDiagram>
                                    </diagramserializable>
                            <fillstyle>
                                        <optionsserializable><dx:SolidFillOptions /></optionsserializable>
                                    </fillstyle>
                            <legend visible="False"></legend>
                            <seriesserializable>
                                        <dx:Series Name="SiteSeries" ArgumentDataMember="ItemName" 
                                        ValueDataMembersSerializable="ItemValue" LabelsVisibility="True">
                                            <viewserializable><dx:SideBySideBarSeriesView><fillstyle 
                                        fillmode="Gradient"><optionsserializable><dx:RectangleGradientFillOptions 
                                        Color2="Highlight" /></optionsserializable></fillstyle><shadow 
                                        visible="True" /></dx:SideBySideBarSeriesView></viewserializable>
                                            <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True" 
                                        Antialiasing="True" ResolveOverlappingMode="Default" ShowForZeroValues="True"><shadow 
                                        visible="True" /><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><linestyle 
                                        dashstyle="Dot" /><pointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                            <legendpointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></legendpointoptionsserializable>
                                        </dx:Series>
                                    </seriesserializable>
                            <seriestemplate>
                                        <viewserializable><dx:SideBySideBarSeriesView></dx:SideBySideBarSeriesView></viewserializable>
                                        <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True"><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><pointoptionsserializable><dx:PointOptions></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                        <legendpointoptionsserializable><dx:PointOptions></dx:PointOptions></legendpointoptionsserializable>
                                    </seriestemplate>
                            <crosshairoptions>
                                        <commonlabelpositionserializable><dx:CrosshairMousePosition /></commonlabelpositionserializable>
                                    </crosshairoptions>
                            <tooltipoptions>
                                        <tooltippositionserializable><dx:ToolTipMousePosition /></tooltippositionserializable>
                                    </tooltipoptions>
                        </dx:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White" />
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel3" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone1" PanelUID="Panel3" ShowCloseButton="False" HeaderText="Top 10 Advertisers"
                AllowedDockState="DockedOnly" VisibleIndex="2">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <dx:WebChartControl ID="AdvertiserChart" runat="server"
                            AppearanceNameSerializable="Light" Height="300px"
                            PaletteBaseColorNumber="2" PaletteName="Flow" Width="480px"
                            ClientInstanceName="AdvertiserChart"
                            OnCustomCallback="AdvertiserChart_CustomCallback" BackColor="White" OnCustomDrawAxisLabel="Chart_CustomDrawAxisLabel">
                            <borderoptions visible="False" />
                            <diagramserializable>
                                        <dx:XYDiagram>
                                            <axisx visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Advertiser" title-visible="True"><autoscalebreaks enabled="True" /><label enableantialiasing="True"><resolveoverlappingoptions allowhide="False" allowrotate="False" 
                                        minindent="10" /></label><range sidemarginsenabled="True" /></axisx>
                                            <axisy visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Total Spent Cost (billions VNĐ)" title-visible="True"><autoscalebreaks 
                                        maxcount="11" /><label enableantialiasing="True"></label><range sidemarginsenabled="True" /><numericoptions 
                                        format="Number" /></axisy>
                                            <defaultpane backcolor="White"><shadow visible="True" /></defaultpane>
                                        </dx:XYDiagram>
                                    </diagramserializable>
                            <fillstyle>
                                        <optionsserializable><dx:SolidFillOptions /></optionsserializable>
                                    </fillstyle>
                            <legend visible="False"></legend>
                            <seriesserializable>
                                        <dx:Series Name="AdvertiserSeries" ArgumentDataMember="ItemName" 
                                        ValueDataMembersSerializable="ItemValue" LabelsVisibility="True">
                                            <viewserializable><dx:SideBySideBarSeriesView><fillstyle 
                                        fillmode="Gradient"><optionsserializable><dx:RectangleGradientFillOptions 
                                        Color2="Highlight" /></optionsserializable></fillstyle><shadow 
                                        visible="True" /></dx:SideBySideBarSeriesView></viewserializable>
                                            <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True" 
                                        Antialiasing="True" ResolveOverlappingMode="Default" ShowForZeroValues="True"><shadow 
                                        visible="True" /><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><linestyle 
                                        dashstyle="Dot" /><pointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                            <legendpointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></legendpointoptionsserializable>
                                        </dx:Series>
                                    </seriesserializable>
                            <seriestemplate>
                                        <viewserializable><dx:SideBySideBarSeriesView></dx:SideBySideBarSeriesView></viewserializable>
                                        <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True"><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><pointoptionsserializable><dx:PointOptions></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                        <legendpointoptionsserializable><dx:PointOptions></dx:PointOptions></legendpointoptionsserializable>
                                    </seriestemplate>
                            <crosshairoptions>
                                        <commonlabelpositionserializable><dx:CrosshairMousePosition /></commonlabelpositionserializable>
                                    </crosshairoptions>
                            <tooltipoptions>
                                        <tooltippositionserializable><dx:ToolTipMousePosition /></tooltippositionserializable>
                                    </tooltipoptions>
                        </dx:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White" />
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel4" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone2" PanelUID="Panel4" ShowCloseButton="False" HeaderText="Top 10 Brands"
                AllowedDockState="DockedOnly" VisibleIndex="0">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <dx:WebChartControl ID="BrandChart" runat="server"
                            AppearanceNameSerializable="Light" Height="300px"
                            PaletteBaseColorNumber="2" PaletteName="Flow" Width="480px"
                            ClientInstanceName="BrandChart"
                            OnCustomCallback="BrandChart_CustomCallback" BackColor="White" OnCustomDrawAxisLabel="Chart_CustomDrawAxisLabel">
                            <borderoptions visible="False" />
                            <diagramserializable>
                                        <dx:XYDiagram>
                                            <axisx visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Brand" title-visible="True"><autoscalebreaks enabled="True" /><label enableantialiasing="True"><resolveoverlappingoptions allowhide="False" allowrotate="False" 
                                        minindent="10" /></label><range sidemarginsenabled="True" /></axisx>
                                            <axisy visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Total Spent Cost (billions VNĐ)" title-visible="True"><autoscalebreaks 
                                        maxcount="11" /><label enableantialiasing="True"></label><range sidemarginsenabled="True" /><numericoptions 
                                        format="Number" /></axisy>
                                            <defaultpane backcolor="White"><shadow visible="True" /></defaultpane>
                                        </dx:XYDiagram>
                                    </diagramserializable>
                            <fillstyle>
                                        <optionsserializable><dx:SolidFillOptions /></optionsserializable>
                                    </fillstyle>
                            <legend visible="False"></legend>
                            <seriesserializable>
                                        <dx:Series Name="BrandSeries" ArgumentDataMember="ItemName" 
                                        ValueDataMembersSerializable="ItemValue" LabelsVisibility="True">
                                            <viewserializable><dx:SideBySideBarSeriesView><fillstyle 
                                        fillmode="Gradient"><optionsserializable><dx:RectangleGradientFillOptions 
                                        Color2="Highlight" /></optionsserializable></fillstyle><shadow 
                                        visible="True" /></dx:SideBySideBarSeriesView></viewserializable>
                                            <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True" 
                                        Antialiasing="True" ResolveOverlappingMode="Default" ShowForZeroValues="True"><shadow 
                                        visible="True" /><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><linestyle 
                                        dashstyle="Dot" /><pointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                            <legendpointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></legendpointoptionsserializable>
                                        </dx:Series>
                                    </seriesserializable>
                            <seriestemplate>
                                        <viewserializable><dx:SideBySideBarSeriesView></dx:SideBySideBarSeriesView></viewserializable>
                                        <labelserializable><dx:SideBySideBarSeriesLabel LineVisible="True"><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><pointoptionsserializable><dx:PointOptions></dx:PointOptions></pointoptionsserializable></dx:SideBySideBarSeriesLabel></labelserializable>
                                        <legendpointoptionsserializable><dx:PointOptions></dx:PointOptions></legendpointoptionsserializable>
                                    </seriestemplate>
                            <crosshairoptions>
                                        <commonlabelpositionserializable><dx:CrosshairMousePosition /></commonlabelpositionserializable>
                                    </crosshairoptions>
                            <tooltipoptions>
                                        <tooltippositionserializable><dx:ToolTipMousePosition /></tooltippositionserializable>
                                    </tooltipoptions>
                        </dx:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White" />
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel5" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone2" PanelUID="Panel5" ShowCloseButton="False" HeaderText="The highest spends campaign"
                AllowedDockState="DockedOnly" VisibleIndex="1">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <%--Show one highest spends campaign with big flash creative "banner ad" with noting
                                the Advertiser, Brand on the Dashboard.--%>
                        <table width="100%">
                            <tr>
                                <td colspan="2" style="vertical-align: middle; text-align: center;">
                                    <dx:ASPxObjectContainer ID="TopCampaignCreative" runat="server"
                                        AlternateText="Loading error">
                                    </dx:ASPxObjectContainer>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 70px;">Advertiser:
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="TopCampaignAdvertiser" runat="server" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>Brand:
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="TopCampaignBrand" runat="server" Font-Bold="true"></dx:ASPxLabel>
                                </td>
                            </tr>
                        </table>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White" />
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel6" runat="server" CssClass="dock-panel"
                OwnerZoneUID="Zone2" PanelUID="Panel6" ShowCloseButton="False" HeaderText="Market Trends"
                AllowedDockState="DockedOnly" VisibleIndex="2">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                        <%--Market Trends in Charting View (Lines), Varied in 2 types:
                                   1. if "input stage" is From….To & Range >=2 month, data trend is by month, else in by week
                                   2. If "input stage" is Drop down list & option "last 1 month", data trend is by week, else by month.--%>
                        <dx:WebChartControl ID="TrendChart" runat="server"
                            AppearanceNameSerializable="Light" Height="300px"
                            PaletteBaseColorNumber="2" PaletteName="Flow" Width="480px"
                            ClientInstanceName="TrendChart"
                            OnCustomCallback="TrendChart_CustomCallback" BackColor="White">
                            <borderoptions visible="False" />
                            <diagramserializable>
                                        <dx:XYDiagram>
                                            <axisx visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Time" title-visible="True"><autoscalebreaks enabled="True" /><label enableantialiasing="True"><resolveoverlappingoptions allowhide="False" allowrotate="False" 
                                        minindent="10" /></label><range sidemarginsenabled="True" /></axisx>
                                            <axisy visibleinpanesserializable="-1" title-font="Tahoma, 10pt" 
                                        title-text="Total Spent Cost (billions VNĐ)" title-visible="True"><autoscalebreaks 
                                        maxcount="11" /><label enableantialiasing="True"></label><range sidemarginsenabled="True" /><numericoptions 
                                        format="Number" /></axisy>
                                            <defaultpane backcolor="White"><shadow visible="True" /></defaultpane>
                                        </dx:XYDiagram>
                                    </diagramserializable>
                            <fillstyle>
                                        <optionsserializable><dx:SolidFillOptions /></optionsserializable>
                                    </fillstyle>
                            <legend visible="False"></legend>
                            <seriesserializable>
                                        <dx:Series Name="TrendSeries" ArgumentDataMember="Date" 
                                        ValueDataMembersSerializable="TotalCost" LabelsVisibility="True">
                                            <viewserializable><dx:LineSeriesView><shadow visible="True" /></dx:LineSeriesView></viewserializable>
                                            <labelserializable><dx:PointSeriesLabel Antialiasing="True" LineVisible="True" 
                                        ResolveOverlappingMode="Default"><shadow visible="True" /><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><linestyle dashstyle="Dot" /><pointoptionsserializable><dx:PointOptions><valuenumericoptions format="Number" /></dx:PointOptions></pointoptionsserializable></dx:PointSeriesLabel></labelserializable>
                                            <legendpointoptionsserializable><dx:PointOptions><argumentnumericoptions 
                                        precision="2" /><valuenumericoptions format="Number" precision="2" /></dx:PointOptions></legendpointoptionsserializable>
                                        </dx:Series>
                                    </seriesserializable>
                            <seriestemplate>
                                        <viewserializable><dx:LineSeriesView></dx:LineSeriesView></viewserializable>
                                        <labelserializable><dx:PointSeriesLabel LineVisible="True"><fillstyle><optionsserializable><dx:SolidFillOptions /></optionsserializable></fillstyle><pointoptionsserializable><dx:PointOptions></dx:PointOptions></pointoptionsserializable></dx:PointSeriesLabel></labelserializable>
                                        <legendpointoptionsserializable><dx:PointOptions></dx:PointOptions></legendpointoptionsserializable>
                                    </seriestemplate>
                            <crosshairoptions>
                                        <commonlabelpositionserializable><dx:CrosshairMousePosition /></commonlabelpositionserializable>
                                    </crosshairoptions>
                            <tooltipoptions>
                                        <tooltippositionserializable><dx:ToolTipMousePosition /></tooltippositionserializable>
                                    </tooltipoptions>
                        </dx:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Styles Content-BackColor="White" />
            </dx:ASPxDockPanel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
