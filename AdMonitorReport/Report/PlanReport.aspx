<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PlanReport.aspx.cs" Inherits="AdMonitorReport.Report.PlanReport" %>

<%@ Register Src="~/Report/ReportHeader.ascx" TagPrefix="uc1" TagName="ReportHeader" %>
<%@ Register Src="~/Report/ReportFooter.ascx" TagPrefix="uc1" TagName="ReportFooter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script id="dxss_CrosstabReport" type="text/javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            endRequestHandler(null, null);
        });

        function endRequestHandler(sender, e) {
            initTooltips('.tooltip');

            resizePivot();
            resizeList();
            hideContentLoading();

            if (SavedInformation.Contains("IsEditing") && SavedInformation.Get("IsEditing") == true) {
                $('.configuration-panel').addClass("maximize");
                $('.configuration-panel').show();
            }
            if (SavedInformation.Contains("ReportLoaded") && SavedInformation.Get("ReportLoaded") == true) {
                $('.report-panel').show();
            }
        }

        $(window).resize(function () {
            resizePivot();
            resizeList();
        });

        function resizePivot() {
            $('#pivotContainer').height($('.report-panel').height() - $('#exportContainer').outerHeight(true) - 50);
        }

        function resizeList() {
            $('#listContainer').height($('.configuration-panel').height() - $('#settingsContainer').outerHeight(true) - 20);
        }

        function showLoading() {
            //showContentLoading('<%= Request["prefix"] %>');
            showContentLoading();
        }

        function showCreatives(id) {
            showPopup("Creatives", "Report/Creatives.aspx?id=" + id, 800, 600);
        }

        function validate() {
            if ((Period.GetValue() == 0 && dateFrom.GetDate() && dateTo.GetDate() && dateFrom.GetDate() <= dateTo.GetDate()) || Period.GetValue() > 0) {
                cbxAdvertiser.SetEnabled(true);
                cbxBrand.SetEnabled(true);
                if (typeof UpdateTime != "undefined") {
                    UpdateTime.SetVisible(true);
                }
            }
            else {
                cbxAdvertiser.SetEnabled(false);
                cbxBrand.SetEnabled(false);
                if (typeof UpdateTime != "undefined") {
                    UpdateTime.SetVisible(false);
                }
            }

            if (Period.GetValue() == 0) {
                dateFrom.SetEnabled(true);
                dateTo.SetEnabled(true);
            } else {
                dateFrom.SetEnabled(false);
                dateTo.SetEnabled(false);
            }

            if (cbxAdvertiser.GetSelectedItem() != null) {
                btnAdvertiser.SetEnabled(true);
            }
            if (cbxBrand.GetSelectedItem() != null) {
                btnBrand.SetEnabled(true);
            }
        }

        function InitPopupMenuHandler(s, e) {
            $('.dxpgCell').bind("contextmenu", OnGridContextMenu);
        }

        function OnGridContextMenu(evt) {
            PivotContextMenu.ShowAtPos(evt.clientX + ASPxClientUtils.GetDocumentScrollLeft(), evt.clientY + ASPxClientUtils.GetDocumentScrollTop());
            return OnPreventContextMenu(evt);
        }

        function OnPreventContextMenu(evt) {
            return ASPxClientUtils.PreventEventAndBubble(evt);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="PlanReportUpdatePanel" runat="server" class="report-panel hidden"
        UpdateMode="Conditional">
        <ContentTemplate>
            <dx:ASPxHiddenField runat="server" ID="SavedInformation" ClientInstanceName="SavedInformation">
            </dx:ASPxHiddenField>
            <div class="overlay"></div>
            <div id="exportContainer" class="margin10 marginTop10 marginRight10 dock-panel paddingTop10 paddingBottom10 paddingLeft10 paddingRight10">
                <table class="float" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <strong>Export to:</strong>
                        </td>
                        <td>
                            <dx:ASPxComboBox ID="listExportFormat" runat="server" CssClass="margin5" Style="vertical-align: middle;"
                                SelectedIndex="0" ValueType="System.String" Width="61px">
                                <Items>
                                    <dx:ListEditItem Text="Excel" Value="1" />
                                    <dx:ListEditItem Text="Pdf" Value="0" />
                                    <%--<dx:ListEditItem Text="Mht" Value="2" />--%>
                                    <dx:ListEditItem Text="Rtf" Value="3" />
                                    <%--<dx:ListEditItem Text="Text" Value="4" />
                                                        <dx:ListEditItem Text="Html" Value="5" />--%>
                                </Items>
                            </dx:ASPxComboBox>
                        </td>
                        <td>
                            <dx:ASPxButton ID="buttonSaveAs" runat="server" ToolTip="Export and save" CssClass="margin15"
                                Style="vertical-align: middle;" OnClick="buttonSaveAs_Click" Text="Save" Width="51px"
                                AutoPostBack="true">
                            </dx:ASPxButton>
                        </td>
                        <td>
                            <dx:ASPxButton ID="buttonOpen" runat="server" ToolTip="Export and open" CssClass="margin5"
                                Style="vertical-align: middle" Text="Open" Width="51px" AutoPostBack="false">
                                <ClientSideEvents Click="function (s,e) { window.open(window.location.href + '&action=export'); }" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <dx:ASPxButton runat="server" ID="EditReport" Text="Edit" AutoPostBack="false" CssClass="float-right">
                    <ClientSideEvents Click="function(s,e) { showConfiguration('80%', function() { resizeList(); }); }" />
                </dx:ASPxButton>
                <div class="clear"></div>
            </div>
            <dx:ASPxPivotGridExporter ID="PivotGridReportExporter" runat="server" ASPxPivotGridID="PlanReportPivot"
                OnCustomExportCell="PivotGridReportExporter_CustomExportCell" OnCustomExportFieldValue="PivotGridReportExporter_CustomExportFieldValue"
                OnCustomExportHeader="PivotGridReportExporter_CustomExportHeader">
                <OptionsPrint PrintHeadersOnEveryPage="True">
                    <PageSettings PaperKind="A4" Margins="0,0,0,0" />
                </OptionsPrint>
            </dx:ASPxPivotGridExporter>
            <div id="pivotContainer" class="marginTop10 margin10 marginRight10 paddingBottom10"
                style="overflow: auto;">
                <uc1:ReportHeader ID="ReportHeader1" runat="server" />
                <dx:ASPxPivotGrid ID="PlanReportPivot" runat="server"
                    Width="100%" ClientInstanceName="PlanReportPivot"
                    OnCustomCellStyle="PlanReportPivot_CustomCellStyle"
                    OnCustomCellDisplayText="PlanReportPivot_CustomCellDisplayText"
                    OnCustomFieldValueCells="PlanReportPivot_CustomFieldValueCells"
                    OnFieldValueDisplayText="PlanReportPivot_FieldValueDisplayText"
                    ClientIDMode="AutoID" OnHtmlCellPrepared="PlanReportPivot_HtmlCellPrepared">
                    <Fields>
                        <dx:PivotGridField ID="fieldAdvertiser" Area="RowArea" AreaIndex="0"
                            FieldName="Advertiser" AllowedAreas="RowArea" GroupIndex="0" ExportBestFit="true"
                            InnerGroupIndex="0" Options-AllowDrag="False" Options-AllowFilter="False">
                            <ValueStyle Wrap="False">
                            </ValueStyle>
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldBrand" Area="RowArea" AreaIndex="1"
                            FieldName="Brand" AllowedAreas="RowArea" GroupIndex="0"
                            InnerGroupIndex="1" Options-AllowDrag="False" ExportBestFit="true">
                            <ValueStyle Wrap="False">
                            </ValueStyle>
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldCampaign" Area="RowArea" AreaIndex="2"
                            FieldName="Campaign" AllowedAreas="RowArea" GroupIndex="0"
                            InnerGroupIndex="2" Options-AllowDrag="False" ExportBestFit="true">
                            <ValueStyle Wrap="False">
                            </ValueStyle>
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldSite" Area="RowArea" AreaIndex="3" FieldName="Site"
                            AllowedAreas="RowArea" GroupIndex="0" InnerGroupIndex="3"
                            Options-AllowDrag="False" ExportBestFit="true">
                            <ValueStyle Wrap="False">
                            </ValueStyle>
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldCreative" Area="RowArea" AreaIndex="4"
                            FieldName="CreativeID" AllowedAreas="RowArea" GroupIndex="0"
                            InnerGroupIndex="4" Caption="Creatives" Options-AllowDrag="False" ExportBestFit="true">
                            <ValueTemplate>
                                <a href="javascript:void(0);" onclick="javascript:showCreatives('<%# Container.Value.ToString() %>'); ">Creatives</a>
                            </ValueTemplate>
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldDateYear" AllowedAreas="ColumnArea"
                            Area="ColumnArea" AreaIndex="0" FieldName="Date" GroupInterval="DateYear"
                            Caption="Year" GroupIndex="1" InnerGroupIndex="0"
                            UnboundFieldName="fieldDateYear" Options-AllowDrag="False"
                            Options-ShowTotals="False" ExportBestFit="true">
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldDateMonth" AllowedAreas="ColumnArea"
                            Area="ColumnArea" AreaIndex="1" FieldName="Date" GroupInterval="DateMonth"
                            Caption="Month" GroupIndex="1" InnerGroupIndex="1"
                            UnboundFieldName="fieldDateMonth" Options-ShowGrandTotal="False"
                            Options-ShowTotals="False" Options-AllowDrag="False" ExportBestFit="true">
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldDateWeek" AllowedAreas="ColumnArea"
                            Area="ColumnArea" AreaIndex="2" FieldName="Date"
                            GroupInterval="DateWeekOfYear" Caption="Week" GroupIndex="1"
                            InnerGroupIndex="2" UnboundFieldName="fieldDateWeek"
                            ValueFormat-FormatString="Week {0}" ValueFormat-FormatType="Custom"
                            Options-ShowGrandTotal="False" Options-ShowTotals="False"
                            Options-AllowDrag="False" ExportBestFit="true">
                            <ValueStyle Wrap="False" />
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldDateDay" AllowedAreas="ColumnArea"
                            Area="ColumnArea" AreaIndex="3" FieldName="Date" GroupInterval="DateDay"
                            Caption="Day" GroupIndex="1" InnerGroupIndex="3"
                            UnboundFieldName="fieldDateDay" Options-ShowGrandTotal="False"
                            Options-ShowTotals="False" Options-AllowDrag="False" ExportBestFit="true">
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldPrice" AllowedAreas="DataArea" Area="DataArea"
                            AreaIndex="0" FieldName="Price" Caption="VNĐ" TotalCellFormat-FormatString="{0:#,##},000đ"
                            TotalCellFormat-FormatType="Custom" ExportBestFit="true">
                            <ValueStyle Wrap="False" />
                        </dx:PivotGridField>
                        <dx:PivotGridField ID="fieldPriceUSD" AllowedAreas="DataArea" Area="DataArea"
                            AreaIndex="1" Caption="USD" FieldName="PriceUSD" ExportBestFit="true"
                            TotalCellFormat-FormatString="$#,##.00" TotalCellFormat-FormatType="Custom">
                            <HeaderStyle Wrap="False" />
                        </dx:PivotGridField>
                    </Fields>
                    <OptionsView ShowDataHeaders="False" ShowRowTotals="False"
                        ShowGrandTotalsForSingleValues="True" ShowFilterHeaders="False" />
                    <OptionsPager Visible="False">
                    </OptionsPager>
                    <Styles>
                        <FieldValueStyle TopAlignedRowValues="True">
                        </FieldValueStyle>
                        <CellStyle CssClass="tooltip"></CellStyle>
                    </Styles>
                    <Groups>
                        <dx:PivotGridWebGroup ShowNewValues="True" />
                        <dx:PivotGridWebGroup ShowNewValues="True" />
                    </Groups>
                </dx:ASPxPivotGrid>
                <uc1:ReportFooter ID="ReportFooter1" runat="server" />
            </div>
            <dx:ASPxPopupMenu runat="server" ID="PivotContextMenu" ClientInstanceName="PivotContextMenu" PopupAction="RightMouseClick">
                <Items>
                    <dx:MenuItem Text="Highlight">
                        <Items>
                            <dx:MenuItem Text="Red"></dx:MenuItem>
                            <dx:MenuItem Text="Green"></dx:MenuItem>
                            <dx:MenuItem Text="Blue"></dx:MenuItem>
                            <dx:MenuItem Text="Gray"></dx:MenuItem>
                        </Items>
                    </dx:MenuItem>
                </Items>
                <ClientSideEvents Init="InitPopupMenuHandler" />
            </dx:ASPxPopupMenu>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="ConfigurationUpdatePanel" runat="server" class="configuration-panel hidden">
        <ContentTemplate>
            <dx:ASPxHiddenField runat="server" ID="CampaignsInformation" ClientInstanceName="CampaignsInformation">
            </dx:ASPxHiddenField>
            <div id="settingsContainer">
                <dx:ASPxRoundPanel runat="server" HeaderText="STEP 1: Choose Data Period"
                    CssClass="float margin10 marginTop10 dock-panel" ShowDefaultImages="false">
                    <ClientSideEvents Init="function (s,e) { validate(); resizeList(); }" />
                    <PanelCollection>
                        <dx:PanelContent>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel runat="server" Text="Period:" AssociatedControlID="Period"
                                            Font-Bold="true" CssClass="float paddingTop3">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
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
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel runat="server" Text="Date range:" Font-Bold="true" CssClass="float paddingTop3">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel runat="server" Text="from" AssociatedControlID="dateFrom"
                                            CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                                        </dx:ASPxLabel>
                                        <dx:ASPxDateEdit ID="dateFrom" runat="server" ClientInstanceName="dateFrom" CssClass="float"
                                            Width="100px" ClientEnabled="false">
                                            <ClientSideEvents DateChanged="validate" />
                                        </dx:ASPxDateEdit>
                                        <dx:ASPxLabel runat="server" Text="to" AssociatedControlID="dateTo"
                                            CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                                        </dx:ASPxLabel>
                                        <dx:ASPxDateEdit ID="dateTo" runat="server" CssClass="float" Width="100px" ClientInstanceName="dateTo"
                                            ClientEnabled="false">
                                            <ClientSideEvents DateChanged="validate" />
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <dx:ASPxButton runat="server" ID="UpdateTime" ClientInstanceName="UpdateTime" Text="Update Data Period" CssClass="float-right"
                                            Visible="False" ClientVisible="False">
                                            <ClientSideEvents Click="showLoading" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <dx:ASPxRoundPanel runat="server" HeaderText="STEP 2: Choose Advertisers or Brands (up to 5)"
                    CssClass="float margin10 marginTop10 dock-panel" ShowDefaultImages="false">
                    <PanelCollection>
                        <dx:PanelContent>
                            <table>
                                <tr>
                                    <td><strong>Advertiser</strong></td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxAdvertiser" runat="server" DropDownStyle="DropDownList" IncrementalFilteringMode="Contains"
                                            EnableCallbackMode="true" CallbackPageSize="20" TextField="Name" ValueField="ID"
                                            ToolTip="Choose an Advertiser" Width="300px" ClientEnabled="false" ClientInstanceName="cbxAdvertiser">
                                            <ClientSideEvents SelectedIndexChanged="function (s, e) { if (cbxAdvertiser.GetSelectedItem() != null) { btnAdvertiser.SetEnabled(true); } }" />
                                        </dx:ASPxComboBox>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="btnAdvertiser" runat="server" Text="Add to list" ClientInstanceName="btnAdvertiser"
                                            ToolTip="Choose this advertiser" ClientEnabled="false" OnClick="btnAdvertiser_Click">
                                            <ClientSideEvents Click="showLoading" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td><strong>Brand</strong></td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxBrand" runat="server" DropDownStyle="DropDownList" IncrementalFilteringMode="Contains"
                                            EnableCallbackMode="true" CallbackPageSize="20" TextField="Key" ValueField="Key"
                                            ToolTip="Choose a Brand" Width="300px" ClientEnabled="false"
                                            ClientInstanceName="cbxBrand">
                                            <ClientSideEvents SelectedIndexChanged="function (s, e) { if (cbxBrand.GetSelectedItem() != null) { btnBrand.SetEnabled(true); } }" />
                                        </dx:ASPxComboBox>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="btnBrand" runat="server" Text="Add to list" ToolTip="Choose this brand"
                                            ClientEnabled="false" ClientInstanceName="btnBrand" OnClick="btnBrand_Click">
                                            <ClientSideEvents Click="showLoading" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <dx:ASPxRoundPanel runat="server" HeaderText="STEP 3: Choose Attributes and Run"
                    CssClass="float margin10 marginTop10 dock-panel" ShowDefaultImages="false">
                    <PanelCollection>
                        <dx:PanelContent>
                            <table cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>Break by:</td>
                                    <td>
                                        <dx:ASPxRadioButton ID="rdbDay" runat="server" GroupName="BreakBy" Text="Day" Checked="true">
                                        </dx:ASPxRadioButton>
                                    </td>
                                    <td>
                                        <dx:ASPxRadioButton ID="rdbWeek" runat="server" GroupName="BreakBy" Text="Week">
                                        </dx:ASPxRadioButton>
                                    </td>
                                    <td style="width: 80px">
                                        <dx:ASPxRadioButton ID="rdbMonth" runat="server" GroupName="BreakBy" Text="Month">
                                        </dx:ASPxRadioButton>
                                    </td>
                                    <td>Currency type: </td>
                                    <td>
                                        <dx:ASPxCheckBox ID="cbxVND" runat="server" Text="VNĐ" ClientInstanceName="cbxVND">
                                        </dx:ASPxCheckBox>
                                    </td>
                                    <td>
                                        <dx:ASPxCheckBox ID="cbxUSD" runat="server" Text="USD" ClientInstanceName="cbxUSD">
                                        </dx:ASPxCheckBox>
                                    </td>
                                </tr>
                            </table>
                            <div>
                                <dx:ASPxButton Width="100px" ID="btnSeePlanReport" runat="server" Text="Run report"
                                    CssClass="float" Enabled="false" OnClick="btnSeePlanReport_Click" ClientInstanceName="btnSeePlanReport">
                                    <ClientSideEvents Click="function (s,e) { if (cbxVND.GetChecked() == false && cbxUSD.GetChecked() == false) { alert('You must choose at least one kind of currency.'); e.processOnServer = false; } else { showLoading(); } }" />
                                </dx:ASPxButton>
                                <dx:ASPxButton ID="CancelEditing" runat="server" Text="Close editor" Width="100px"
                                    CssClass="float margin5"
                                    ClientInstanceName="CancelEditing" ClientVisible="false" AutoPostBack="false">
                                    <ClientSideEvents Click="function(s,e) { hideConfiguration(); }" />
                                </dx:ASPxButton>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <div class="clear"></div>
            </div>
            <div id="listContainer" class="margin10 marginTop10 marginRight10" style="overflow: auto">
                <dx:ASPxTreeList ID="treeList" runat="server" Width="100%" Height="100%" AutoGenerateColumns="False"
                    KeyFieldName="ID" ParentFieldName="Parent" KeyboardSupport="True" ClientInstanceName="treeList">
                    <Columns>
                        <dx:TreeListTextColumn FieldName="Advertiser" VisibleIndex="1">
                        </dx:TreeListTextColumn>
                        <dx:TreeListTextColumn FieldName="Brand" VisibleIndex="2">
                        </dx:TreeListTextColumn>
                        <dx:TreeListTextColumn FieldName="Campaign" VisibleIndex="3">
                        </dx:TreeListTextColumn>
                        <dx:TreeListTextColumn FieldName="Site" VisibleIndex="4">
                        </dx:TreeListTextColumn>
                    </Columns>
                    <SettingsBehavior ExpandCollapseAction="NodeDblClick" />
                    <Settings ShowTreeLines="true" SuppressOuterGridLines="true" GridLines="Vertical" />
                    <SettingsSelection Recursive="true" Enabled="true" AllowSelectAll="true" />
                    <SettingsBehavior AllowFocusedNode="True" />
                    <Border BorderStyle="Solid" />
                    <ClientSideEvents SelectionChanged="function (s,e) { treeList.GetSelectedNodeValues('ID', function(result) { if (result.length == 0) { btnSeePlanReport.SetEnabled(false); } else { btnSeePlanReport.SetEnabled(true); } }); }" />
                </dx:ASPxTreeList>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

