<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SelectAttributes.aspx.cs" Inherits="AdMonitorReport.Report.SelectAttributes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        td.dxe
        {
            vertical-align: top;
        }
    </style>
    <script id="dxss_CrosstabReport_Create_Popup" type="text/javascript">
        var prefixID = '<%= this.Request["prefix"] %>';

        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            endRequestHandler(null, null);
        });

        function endRequestHandler(sender, args) {
            $('.attribute-item').draggable({
                helper: "clone",
                cursor: "move",
                hoverClass: ""
            });

            $('.crosstab-item').droppable({

                drop: function (event, ui) {
                    var itemIndex = $(ui.draggable).parent().index();
                    // alert($(ui.draggable).text().trim());
                    __doPostBack('<%= ContentUpdatePanel.ClientID %>', $(this).text().trim() + ";" + itemIndex + ";" + $(ui.draggable).text().trim())

                }
            });

            $('.crosstab-item').draggable({

                helper: "clone",
                cursor: "move",
                hoverClass: ""
            });

            $('.attribute-list').droppable({
                drop: function (event, ui) {
                    __doPostBack('<%= ContentUpdatePanel.ClientID %>', $(ui.draggable).text().trim());
                }
            });

            LoadingPanel.Show();
        }

        function updateAttributes(rows, columns, units) {
            var attrHidden = findObject(parent, prefixID + "_AttributesInformation");
            if (attrHidden !== null && attrHidden !== undefined) {
                attrHidden.Set("Rows", rows);
                attrHidden.Set("Columns", columns);
                attrHidden.Set("Units", units);
            }

            // Set shown information
            var obj = findObject(parent, prefixID + "_RowsInformation");
            if (obj !== null && obj !== undefined) {
                obj.SetText(rows.replace(/;/g, "<br />"));
            }
            obj = findObject(parent, prefixID + "_ColumnsInformation");
            if (obj !== null && obj !== undefined) {
                obj.SetText(columns.replace(/;/g, "<br />"));
            }
            obj = findObject(parent, prefixID + "_UnitsInformation");
            if (obj !== null && obj !== undefined) {
                obj.SetText(units.replace(/;/g, "<br />"));
            }

            if (units != "" && (rows != "" || columns != "")) {
                obj = findObject(parent, prefixID + "_GenerateReportButton");
                if (obj !== null && obj !== undefined) {
                    obj.SetEnabled(true);
                }
                obj = findObject(parent, prefixID + "_FieldName");
                if (obj !== null && obj !== undefined) {
                    obj.SetEnabled(true);
                }
                obj = findObject(parent, prefixID + "_AddFilter");
                if (obj !== null && obj !== undefined) {
                    obj.SetEnabled(true);
                }
                obj = findObject(parent, prefixID + "_ClearFilter");
                if (obj !== null && obj !== undefined) {
                    obj.SetEnabled(true);
                }
            }

            closePopup();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdateProgress runat="server" AssociatedUpdatePanelID="ContentUpdatePanel">
        <ProgressTemplate>
            <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" ClientInstanceName="LoadingPanel">
            </dx:ASPxLoadingPanel>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="ContentUpdatePanel" runat="server">
        <ContentTemplate>
            <table style="border-spacing: 0; width: 100%; height: 350px; padding: 10px;">
                <tr style="height: 30px;">
                    <td>ATTRIBUTES</td>
                    <td>CROSSTAB</td>
                    <td>UNITS</td>
                </tr>
                <tr>
                    <td style="width: 33%; vertical-align: top;">
                        <dx:ASPxListBox ID="AttributeList" runat="server" Height="100%" Width="100%" CssClass="attribute-list">
                            <ItemStyle CssClass="attribute-item" />
                        </dx:ASPxListBox>
                    </td>
                    <td style="width: 33%; vertical-align: top;">
                        <dx:ASPxTreeView ID="SelectionTreeView" runat="server" Height="100%" Width="100%">
                            <Styles>
                                <Node CssClass="crosstab-item">
                                </Node>
                            </Styles>
                            <Nodes>
                                <dx:TreeViewNode Expanded="True" Text="Rows">
                                    <Image Url="~/Content/Images/high.png">
                                    </Image>
                                </dx:TreeViewNode>
                                <dx:TreeViewNode Expanded="True" Text="Columns">
                                    <Image Url="~/Content/Images/low.png">
                                    </Image>
                                </dx:TreeViewNode>
                            </Nodes>
                        </dx:ASPxTreeView>
                    </td>
                    <td style="width: 33%; vertical-align: top;">
                        <dx:ASPxCheckBoxList ID="UnitList" runat="server" Height="100%" Width="100%">
                        </dx:ASPxCheckBoxList>
                    </td>
                </tr>
            </table>
            <div style="padding: 10px; float: right;">
                <dx:ASPxButton ID="OKButton" runat="server" Text="OK" CssClass="float margin10"
                    Width="55px" OnClick="OKButton_Click">
                </dx:ASPxButton>
                <dx:ASPxButton ID="CancelButton" runat="server" Text="Cancel" Width="55px" CssClass="float margin10"
                    AutoPostBack="false">
                    <ClientSideEvents Click="closePopup" />
                </dx:ASPxButton>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
