<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CrosstabReport.aspx.cs"
    Inherits="AdMonitorReport.Report.CrosstabReport" %>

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
            hideContentLoading();
            FilterLoadingPanel.Hide();

            if (SavedInformation.Contains("IsEditing") && SavedInformation.Get("IsEditing") == true) {
                $('.configuration-panel').addClass("maximize");
                $('.configuration-panel').show();
            }
            if (SavedInformation.Contains("ReportLoaded") && SavedInformation.Get("ReportLoaded") == true) {
                $('.report-panel').show();
            }

            // Reconstruct filter items
            $('.filter-item').remove();
            for (var i = 0; i < FieldName.GetItemCount() ; i++) {
                var fieldName = FieldName.GetItem(i).text;
                if (FilterInformationHidden.Contains(fieldName)) {
                    var fieldValues = FilterInformationHidden.Get(fieldName).split(';');
                    for (var j = 0; j < fieldValues.length; j++) {
                        var fieldValue = fieldValues[j];
                        var op;
                        if (FieldName.GetItem(i).value.toLowerCase().indexOf("_datetime") >= 0) {
                            var dates = fieldValue.split(',');
                            var d1 = new Date(parseInt(dates[0]));
                            var d2 = new Date(parseInt(dates[1]));
                            $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> is from <strong>" + d1.toDateString() + "</strong> to <strong>" + d2.toDateString() + "</strong> <a class='remove'>remove</a></div>");
                        } else {
                            if (FieldName.GetItem(i).value.toLowerCase().indexOf("_number") >= 0) {
                                op = "=";
                            } else {
                                op = "is";
                            }
                            $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> " + op + " <strong>" + fieldValue + "</strong> <a class='remove'>remove</a></div>");
                        }
                    }
                }
            }

            $('.remove').click(function () {
                var fName = $(this).parent().children('strong:first').text();
                var fValue = $(this).parent().children('strong:eq(1)').text();
                removeFilter(fName, fValue);
                $(this).parent().remove();
            });
        }

        function showAttributePopup(id) {
            var values = "";
            if (AttributesInformationHidden.Get("Rows") !== undefined) {
                values += 'rows=' + AttributesInformationHidden.Get('Rows') + "&";
            }
            if (AttributesInformationHidden.Get('Columns') !== undefined) {
                values += 'columns=' + AttributesInformationHidden.Get('Columns') + "&";
            }
            if (AttributesInformationHidden.Get('Units') !== undefined) {
                values += 'units=' + AttributesInformationHidden.Get('Units') + "&";
            }

            values += "period=" + Period.GetValue() + "&";
            values += "from=" + (FromDate.GetDate() == null ? "" : FromDate.GetDate().getTime()) + "&";
            values += "to=" + (ToDate.GetDate() == null ? "" : ToDate.GetDate().getTime());

            parent[id + '_AttributesInformation'] = AttributesInformationHidden;
            parent[id + '_RowsInformation'] = RowsInformationLabel;
            parent[id + '_ColumnsInformation'] = ColumnsInformationLabel;
            parent[id + '_UnitsInformation'] = UnitsInformationLabel;
            parent[id + '_GenerateReportButton'] = GenerateReport;
            parent[id + '_FieldName'] = FieldName;
            parent[id + '_AddFilter'] = AddFilter;
            parent[id + '_ClearFilter'] = ClearFilter;
            showPopup('Choose attributes', 'Report/SelectAttributes.aspx?prefix=' + id + '&' + values, 600, 470);
        }

        $(window).resize(function () {
            resizePivot();
        });

        function resizePivot() {
            $('#pivotContainer').height($('.report-panel').height() - $('#exportContainer').outerHeight(true) - 50);
        }

        function showLoading() {
            //showContentLoading('<%= Request["prefix"] %>');
            showContentLoading();
        }

        function validate() {
            if ((Period.GetValue() == 0 && FromDate.GetDate() && ToDate.GetDate() && FromDate.GetDate() <= ToDate.GetDate()) || Period.GetValue() > 0) {
                ChooseAttributesButton.SetEnabled(true);
                if (AttributesInformationHidden.Contains("Units") && AttributesInformationHidden.Get("Units") !== ""
                && ((AttributesInformationHidden.Contains("Rows") && AttributesInformationHidden.Get("Rows") !== "")
                || (AttributesInformationHidden.Contains("Columns") && AttributesInformationHidden.Get("Columns") !== ""))) {
                    GenerateReport.SetEnabled(true);
                    FieldName.SetEnabled(true);
                    AddFilter.SetEnabled(true);
                    ClearFilter.SetEnabled(true);
                }
            }
            else {
                ChooseAttributesButton.SetEnabled(false);
                GenerateReport.SetEnabled(false);
                FieldName.SetEnabled(false);
                AddFilter.SetEnabled(false);
                ClearFilter.SetEnabled(false);
            }

            if (Period.GetValue() == 0) {
                FromDate.SetEnabled(true);
                ToDate.SetEnabled(true);
            } else {
                FromDate.SetEnabled(false);
                ToDate.SetEnabled(false);
            }
        }

        function removeFilter(fName, fValue) {
            if (FilterInformationHidden.Contains(fName)) {
                var value = FilterInformationHidden.Get(fName) == undefined ? "" : (FilterInformationHidden.Get(fName) + ";");

                // Check if value is date range
                if (value.indexOf(",") >= 0) {
                    // Remove immediately
                    FilterInformationHidden.Remove(fName);
                    return;
                }

                if (value.indexOf(fValue + ";") >= 0) {
                    value = value.replace(fValue + ";", "");
                }
                if (value[value.length - 1] == ";") {
                    value = value.substr(0, value.length - 1);
                }
                if (value == "") {
                    FilterInformationHidden.Remove(fName);
                } else {
                    FilterInformationHidden.Set(fName, value);
                }
            }
        }

        function addFilter() {
            // Get filter by name
            var fieldName = FieldName.GetText();
            if (fieldName === null || fieldName === "") {
                return;
            }

            //if (FilterInformationHidden.Contains(fieldName)) {
            //    ErrorMessage.SetText("This attribute is added to filtering conditions already.");
            //    return;
            //}

            var dataType = FieldName.GetValue().toLowerCase().substring(FieldName.GetValue().indexOf('_') + 1);
            if (dataType === "combobox") {
                var oldValue = FilterInformationHidden.Get(fieldName) == undefined ? "" : (FilterInformationHidden.Get(fieldName) + ";");
                if (oldValue.indexOf(ListFieldValue.GetValue() + ";") < 0) {
                    $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> is <strong>" + ListFieldValue.GetValue() + "</strong> <a class='remove'>remove</a></div>");
                    FilterInformationHidden.Set(fieldName, oldValue + ListFieldValue.GetValue());
                }
            }
            else if (dataType === "number") {
                var oldValue = FilterInformationHidden.Get(fieldName) == undefined ? "" : (FilterInformationHidden.Get(fieldName) + ";");
                if (oldValue.indexOf(SpinFieldValue.GetValue() + ";") < 0) {
                    $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> = <strong>" + SpinFieldValue.GetValue() + "</strong> <a class='remove'>remove</a></div>");
                    FilterInformationHidden.Set(fieldName, oldValue + SpinFieldValue.GetValue());
                }
            }
            else if (dataType === "datetime") {
                var oldValue = FilterInformationHidden.Get(fieldName) == undefined ? "" : (FilterInformationHidden.Get(fieldName) + ";");
                if (oldValue == "") {
                    $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> is from <strong>" + FromDateFieldValue.GetDate().toDateString() + "</strong> to <strong>" + ToDateFieldValue.GetDate().toDateString() + "</strong> <a class='remove'>remove</a></div>");
                    FilterInformationHidden.Set(fieldName, oldValue + FromDateFieldValue.GetDate().getTime() + "," + ToDateFieldValue.GetDate().getTime());
                }
            }
            else {
                var oldValue = FilterInformationHidden.Get(fieldName) == undefined ? "" : (FilterInformationHidden.Get(fieldName) + ";");
                if (oldValue.indexOf(TextFieldValue.GetValue() + ";") < 0) {
                    $('#filter-configuration-pane').append("<div class='filter-item'><strong>" + fieldName + "</strong> contains <strong>" + TextFieldValue.GetValue() + "</strong> <a class='remove'>remove</a></div>");
                    FilterInformationHidden.Set(fieldName, oldValue + TextFieldValue.GetValue());
                }
            }

            $('.remove').click(function () {
                var fName = $(this).parent().children('strong:first').text();
                var fValue = $(this).parent().children('strong:eq(1)').text();
                removeFilter(fName, fValue);
                $(this).parent().remove();
            });
        }

        function clearFilter() {
            $('.filter-item').remove();
            FilterInformationHidden.Clear();
        }

        function cellClick(s, e) {
            SavedInformation.Set("ColumnIndex", e.ColumnIndex);
            SavedInformation.Set("RowIndex", e.RowIndex);
            if (e.Value == null || e.Value == undefined || e.Value == "" || e.Value == 0 || e.RowValueType !== "Value" || e.ColumnValueType !== "Value") {
                return;
            }
            showLoading();
            __doPostBack('<%= CrosstabUpdatePanel.ClientID %>', "detailview");
        }

        function drilldownClose() {
            SavedInformation.Remove("ColumnIndex");
            SavedInformation.Remove("RowIndex");
            SavedInformation.Remove("ShowDrillDown");
        }

        function ShowDrillDown() {
            var html = $('#drilldownContainer').html();
            showPopupWithHtml("Detail values", html, 1000, 600, drilldownClose);
            hideContentLoading();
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

        function exportDrillDown(s, e) {
            __doPostBack('<%= CrosstabUpdatePanel.ClientID %>', 'export');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="CrosstabUpdatePanel" runat="server" class="report-panel hidden"
        UpdateMode="Conditional">
        <ContentTemplate>
            <dx:ASPxHiddenField runat="server" ID="SavedInformation" ClientInstanceName="SavedInformation">
            </dx:ASPxHiddenField>
            <div class="overlay"></div>
            <div id="drilldownContainer" class="hidden">
                <dx:ASPxGridView ID="DetailGridView" runat="server" AutoGenerateColumns="False" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="SectorName"
                            ShowInCustomizationForm="True" VisibleIndex="2" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="CampaignName"
                            ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn FieldName="CampaignStartDate"
                            ShowInCustomizationForm="True" VisibleIndex="7" Visible="false">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="CampaignEndDate"
                            ShowInCustomizationForm="True" VisibleIndex="8" Visible="false">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="GroupName" ShowInCustomizationForm="True"
                            VisibleIndex="14" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AdvertiserName"
                            ShowInCustomizationForm="True" VisibleIndex="18" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="BrandName" ShowInCustomizationForm="True"
                            VisibleIndex="22">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ProductName"
                            ShowInCustomizationForm="True" VisibleIndex="27" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ModelName" ShowInCustomizationForm="True"
                            VisibleIndex="31">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Price" Caption="Cost"
                            ShowInCustomizationForm="True" VisibleIndex="53" PropertiesTextEdit-DisplayFormatString="{0:#,##},000đ">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PriceUSD" Caption="Cost"
                            ShowInCustomizationForm="True" VisibleIndex="54" PropertiesTextEdit-DisplayFormatString="C">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PositionName"
                            ShowInCustomizationForm="True" VisibleIndex="58">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PageName" ShowInCustomizationForm="True"
                            VisibleIndex="68">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="SiteName" ShowInCustomizationForm="True"
                            VisibleIndex="73">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PublisherName"
                            ShowInCustomizationForm="True" VisibleIndex="77" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn FieldName="RunDate" Caption="Appeared Date"
                            ShowInCustomizationForm="True" VisibleIndex="78" SortOrder="Ascending">
                        </dx:GridViewDataDateColumn>
                    </Columns>
                    <SettingsPager Mode="ShowAllRecords">
                    </SettingsPager>
                    <Settings ShowVerticalScrollBar="True" VerticalScrollableHeight="500" ShowStatusBar="Hidden" />
                    <SettingsLoadingPanel Mode="ShowOnStatusBar" />
                    <ClientSideEvents EndCallback="function (s, e) { ShowDrillDown(); }" />
                </dx:ASPxGridView>
                <br />
                <dx:ASPxGridViewExporter ID="DetailGridViewExporter" runat="server" GridViewID="DetailGridView"></dx:ASPxGridViewExporter>
                <dx:ASPxButton runat="server" ID="DownloadDrilldownButton" Text="Download this detail report">
                    <ClientSideEvents Click="exportDrillDown" />
                </dx:ASPxButton>
            </div>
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
                        <td style="width: 30px;">&nbsp;
                        </td>
                        <td>
                            <strong>Currency type:</strong>
                        </td>
                        <td>
                            <dx:ASPxRadioButton ID="CurrencyTypeVND" runat="server" AutoPostBack="True"
                                Checked="True" GroupName="CurrencyType" CssClass="float" Text="VNĐ">
                                <ClientSideEvents CheckedChanged="function (s, e) { showLoading(); }" />
                            </dx:ASPxRadioButton>
                            <dx:ASPxRadioButton ID="CurrencyTypeUSD" runat="server" AutoPostBack="True" GroupName="CurrencyType"
                                Text="USD" CssClass="float">
                                <ClientSideEvents CheckedChanged="function (s, e) { showLoading(); }" />
                            </dx:ASPxRadioButton>
                        </td>
                    </tr>
                </table>
                <dx:ASPxButton runat="server" ID="EditReport" Text="Edit" AutoPostBack="false" CssClass="float-right">
                    <ClientSideEvents Click="function(s,e) { showConfiguration(400); }" />
                </dx:ASPxButton>
                <div class="clear"></div>
            </div>
            <dx:ASPxPivotGridExporter ID="PivotGridReportExporter" runat="server"
                ASPxPivotGridID="PivotGridReport"
                OnCustomExportCell="PivotGridReportExporter_CustomExportCell"
                OnExportFinished="PivotGridReportExporter_ExportFinished"
                OnCustomExportFieldValue="PivotGridReportExporter_CustomExportFieldValue"
                OnCustomExportHeader="PivotGridReportExporter_CustomExportHeader">
                <OptionsPrint PrintHeadersOnEveryPage="True" VerticalContentSplitting="Exact">
                    <PageSettings PaperKind="A4" Margins="0, 0, 0, 0" />
                </OptionsPrint>
            </dx:ASPxPivotGridExporter>
            <div id="pivotContainer" class="marginTop10 margin10 marginRight10 paddingRight10 paddingBottom10"
                style="overflow: auto;">
                <uc1:ReportHeader runat="server" ID="ReportHeader" />
                <dx:ASPxPivotGrid ID="PivotGridReport" runat="server"
                    ClientInstanceName="PivotGridReport"
                    OnCustomCellDisplayText="PivotGridReport_CustomCellDisplayText"
                    Width="100%" SaveStateToCookies="true"
                    OnCustomCellStyle="PivotGridReport_CustomCellStyle" OnHtmlCellPrepared="PivotGridReport_HtmlCellPrepared">
                    <%--<OptionsLayout StoreAllOptions="True" StoreAppearance="True" />--%>
                    <Styles>
                        <CellStyle Cursor="pointer" />
                    </Styles>
                    <Prefilter Enabled="False" />
                    <OptionsView ShowFilterHeaders="False" ShowHorizontalScrollBar="false" ShowGrandTotalsForSingleValues="True"
                        ShowTotalsForSingleValues="True" ShowCustomTotalsForSingleValues="True" />
                    <OptionsPager>
                        <PageSizeItemSettings ShowAllItem="True" Visible="True"
                            Items="5, 10, 20, 50, 100, 200">
                        </PageSizeItemSettings>
                    </OptionsPager>
                    <Styles>
                        <CellStyle CssClass="tooltip"></CellStyle>
                    </Styles>
                    <ClientSideEvents CellClick="cellClick" />
                </dx:ASPxPivotGrid>
                <uc1:ReportFooter runat="server" ID="ReportFooter" />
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
    <asp:UpdatePanel ID="ConfigurationUpdatePanel" runat="server" class="configuration-panel hidden"
        UpdateMode="Conditional">
        <ContentTemplate>
            <dx:ASPxRoundPanel ID="ChooseDateRangePanel" runat="server" HeaderText="STEP 1: Choose Data Period"
                CssClass="float margin10 marginTop10 dock-panel" ShowDefaultImages="False" BackColor="White"
                Width="350px">
                <ClientSideEvents Init="validate" />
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
                                    <dx:ASPxLabel runat="server" Text="Date range:" Font-Bold="true"
                                        CssClass="float paddingTop3">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel runat="server" Text="from" AssociatedControlID="FromDate"
                                        CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                                    </dx:ASPxLabel>
                                    <dx:ASPxDateEdit ID="FromDate" runat="server" ClientInstanceName="FromDate" CssClass="float"
                                        Width="100px" ClientEnabled="false">
                                        <ClientSideEvents DateChanged="validate" />
                                    </dx:ASPxDateEdit>
                                    <dx:ASPxLabel runat="server" Text="to" AssociatedControlID="ToDate"
                                        CssClass="float paddingLeft5 paddingRight5 paddingTop3">
                                    </dx:ASPxLabel>
                                    <dx:ASPxDateEdit ID="ToDate" runat="server" CssClass="float" Width="100px" ClientInstanceName="ToDate"
                                        ClientEnabled="false">
                                        <ClientSideEvents DateChanged="validate" />
                                    </dx:ASPxDateEdit>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
            <dx:ASPxRoundPanel ID="ChooseAttributesPane" runat="server"
                CssClass="float margin10 marginTop10 dock-panel" HeaderText="STEP 2: Choose Attributes"
                ShowDefaultImages="False" Width="350px" BackColor="White">
                <PanelCollection>
                    <dx:PanelContent runat="server" SupportsDisabledAttribute="True">
                        <dx:ASPxButton ID="ChooseAttributesButton" runat="server" AutoPostBack="False" ClientEnabled="false"
                            Text="Choose attributes" Width="100%" ClientInstanceName="ChooseAttributesButton">
                        </dx:ASPxButton>
                        <dx:ASPxHiddenField ID="AttributesInformationHidden" runat="server" ClientInstanceName="AttributesInformationHidden">
                        </dx:ASPxHiddenField>
                        <table>
                            <tr>
                                <td colspan="2">Rows:</td>
                            </tr>
                            <tr>
                                <td style="width: 20px;"></td>
                                <td>
                                    <dx:ASPxLabel ID="RowsInformationLabel" runat="server" ClientInstanceName="RowsInformationLabel"
                                        Font-Bold="true">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">Columns:</td>
                            </tr>
                            <tr>
                                <td></td>
                                <td style="font-weight: bold;">
                                    <dx:ASPxLabel ID="ColumnsInformationLabel" runat="server" ClientInstanceName="ColumnsInformationLabel"
                                        Font-Bold="true">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">Units</td>
                            </tr>
                            <tr>
                                <td></td>
                                <td style="font-weight: bold;">
                                    <dx:ASPxLabel ID="UnitsInformationLabel" runat="server" ClientInstanceName="UnitsInformationLabel"
                                        Font-Bold="true">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
            <dx:ASPxRoundPanel ID="FilterPane" runat="server" ClientInstanceName="FilterPane"
                CssClass="float margin10 marginTop10 dock-panel" HeaderText="STEP 3: Filter Result"
                ShowDefaultImages="False" Width="350px" BackColor="White">
                <PanelCollection>
                    <dx:PanelContent runat="server" SupportsDisabledAttribute="True">
                        <dx:ASPxLoadingPanel ID="FilterLoadingPanel" ClientInstanceName="FilterLoadingPanel"
                            runat="server" Modal="true" ContainerElementID="FilterPane">
                        </dx:ASPxLoadingPanel>
                        <dx:ASPxLabel ID="ErrorMessage" ClientInstanceName="ErrorMessage"
                            runat="server" CssClass="failureNotification block">
                        </dx:ASPxLabel>
                        <dx:ASPxLabel runat="server" Text="Filter by attribute:" AssociatedControlID="FieldName">
                        </dx:ASPxLabel>
                        <dx:ASPxComboBox ID="FieldName" runat="server" Width="330px" SelectedIndex="0" AutoPostBack="true"
                            ClientInstanceName="FieldName" OnSelectedIndexChanged="FieldName_SelectedIndexChanged"
                            ClientEnabled="false">
                            <ClientSideEvents SelectedIndexChanged="function (s,e) { FilterLoadingPanel.Show(); }" />
                        </dx:ASPxComboBox>
                        <asp:MultiView ID="FilterConfigurations" runat="server" ActiveViewIndex="-1">
                            <asp:View ID="FilterByText" runat="server">
                                <div style="text-align: center; padding: 5px">contains</div>
                                <dx:ASPxTextBox ID="TextFieldValue" runat="server" Width="330px" ClientInstanceName="TextFieldValue">
                                </dx:ASPxTextBox>
                            </asp:View>
                            <asp:View ID="FilterByList" runat="server">
                                <div style="text-align: center; padding: 5px">is</div>
                                <dx:ASPxComboBox ID="ListFieldValue" runat="server" Width="330px" ClientInstanceName="ListFieldValue"
                                    AllowMouseWheel="true" CallbackPageSize="20" EnableCallbackMode="true" IncrementalFilteringMode="Contains">
                                </dx:ASPxComboBox>
                            </asp:View>
                            <asp:View ID="FilterByNumber" runat="server">
                                <div style="text-align: center; padding: 5px">is equal to</div>
                                <dx:ASPxSpinEdit ID="SpinFieldValue" runat="server" Width="330px" Height="21px" Number="0"
                                    ClientInstanceName="SpinFieldValue">
                                </dx:ASPxSpinEdit>
                            </asp:View>
                            <asp:View ID="FilterByDate" runat="server">
                                <div style="text-align: center; padding: 5px">from</div>
                                <dx:ASPxDateEdit ID="FromDateFieldValue" runat="server" Width="330px" ClientInstanceName="FromDateFieldValue">
                                </dx:ASPxDateEdit>
                                <div style="text-align: center; padding: 5px">to</div>
                                <dx:ASPxDateEdit ID="ToDateFieldValue" runat="server" Width="330px" ClientInstanceName="ToDateFieldValue">
                                </dx:ASPxDateEdit>
                            </asp:View>
                        </asp:MultiView>
                        <dx:ASPxButton ID="AddFilter" runat="server" Text="Add" CssClass="float marginTop5"
                            AutoPostBack="false" ClientInstanceName="AddFilter" ClientEnabled="false">
                            <ClientSideEvents Click="addFilter" />
                        </dx:ASPxButton>
                        <dx:ASPxButton ID="ClearFilter" runat="server" Text="Clear" CssClass="float margin10 marginTop5"
                            AutoPostBack="false" ClientInstanceName="ClearFilter" ClientEnabled="false">
                            <ClientSideEvents Click="clearFilter" />
                        </dx:ASPxButton>
                        <div class="clear"></div>
                        <div id="filter-configuration-pane" class="paddingLeft5 paddingRight5 paddingBottom10 marginTop10">
                            <dx:ASPxHiddenField ID="FilterInformationHidden" runat="server" ClientInstanceName="FilterInformationHidden">
                            </dx:ASPxHiddenField>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
            <div class="float margin10 marginTop10">
                <dx:ASPxButton ID="GenerateReport" runat="server" Text="Run report" CssClass="float"
                    Width="150px"
                    ClientInstanceName="GenerateReport" ClientEnabled="false" OnClick="GenerateReport_Click">
                    <ClientSideEvents Click="function(s,e) { showLoading(); }" />
                </dx:ASPxButton>
                <dx:ASPxButton ID="CancelEditing" runat="server" Text="Close editor" CssClass="float margin5"
                    Width="150px"
                    ClientInstanceName="CancelEditing" ClientVisible="false" AutoPostBack="false">
                    <ClientSideEvents Click="function(s,e) { hideConfiguration(); }" />
                </dx:ASPxButton>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
