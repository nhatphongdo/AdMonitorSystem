using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitor.Data;
using DevExpress.Data.PivotGrid;
using DevExpress.Web.ASPxPivotGrid;
using Xtra = DevExpress.XtraPivotGrid;

namespace AdMonitorReport.Report
{
    public class ReportProcessor
    {
        public enum CurrencyType
        {
            VND,
            USD
        }

        public string Criteria
        {
            get;
            private set;
        }

        public ASPxPivotGrid PivotGrid
        {
            get;
            set;
        }

        public IQueryable DataSource
        {
            get;
            private set;
        }

        public CurrencyType Currency
        {
            get;
            set;
        }


        private List<string> _rows;
        private List<string> _columns;
        private List<string> _units;
        private string _filters;
        private List<string> _filterValues;


        public ReportProcessor(string criteria, ASPxPivotGrid pivot, IQueryable dataSource, CurrencyType currencyType = CurrencyType.VND)
        {
            PivotGrid = pivot;
            Criteria = criteria;
            Currency = currencyType;
            DataSource = dataSource;

            _rows = new List<string>();
            _columns = new List<string>();
            _units = new List<string>();
            _filterValues = new List<string>();

            // Process criteria
            ProcessCriteria();

            // Generate report
            Generate();
        }

        private void ProcessCriteria()
        {
            var lines = Criteria.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                if (line.ToLower().StartsWith("[row]:"))
                {
                    var items = line.Substring(6).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    _rows.AddRange(items);
                }
                else if (line.ToLower().StartsWith("[column]:"))
                {
                    var items = line.Substring(9).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    _columns.AddRange(items);
                }
                else if (line.ToLower().StartsWith("[unit]:"))
                {
                    var items = line.Substring(7).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    _units.AddRange(items);
                }
                else if (line.ToLower().StartsWith("[filter]:"))
                {
                    _filters = line.Substring(9);

                    // Fix for Linq Data Source
                    // Literal string
                    //_filters = _filters.Replace('\'', '"').Replace("\"\"", "'");
                    // AND
                    //_filters = _filters.Replace(" And ", " && ");
                    // OR
                    //_filters = _filters.Replace(" Or ", " || ");
                    // [ and ]
                    //_filters = _filters.Replace("[", "");
                    //_filters = _filters.Replace("]", "");
                }
            }
        }


        private static PivotGridField GenerateField(
            string fieldTitle,
            Attribute field,
            Xtra.PivotArea area,
            Xtra.PivotGridAllowedAreas allowedArea = Xtra.PivotGridAllowedAreas.All)
        {
            var pivotField = new PivotGridField
                                 {
                                     Caption = fieldTitle,
                                     FieldName = field.FieldName,
                                     Area = area,
                                     AllowedAreas = allowedArea
                                 };
            
            pivotField.Options.AllowFilter = DevExpress.Utils.DefaultBoolean.False;
            pivotField.Options.AllowDrag = DevExpress.Utils.DefaultBoolean.False;

            if (field.FieldName.ToUpper().StartsWith("WEEK("))
            {
                pivotField.GroupInterval = Xtra.PivotGroupInterval.DateWeekOfYear;
                pivotField.FieldName = field.FieldName.Substring(field.FieldName.IndexOf('(') + 1, field.FieldName.IndexOf(')') - field.FieldName.IndexOf('(') - 1);
            }
            else if (field.FieldName.ToUpper().StartsWith("MONTH("))
            {
                pivotField.GroupInterval = Xtra.PivotGroupInterval.DateMonth;
                pivotField.FieldName = field.FieldName.Substring(field.FieldName.IndexOf('(') + 1, field.FieldName.IndexOf(')') - field.FieldName.IndexOf('(') - 1);
            }
            else if (field.FieldName.ToUpper().StartsWith("QUARTER("))
            {
                pivotField.GroupInterval = Xtra.PivotGroupInterval.DateQuarter;
                pivotField.FieldName = field.FieldName.Substring(field.FieldName.IndexOf('(') + 1, field.FieldName.IndexOf(')') - field.FieldName.IndexOf('(') - 1);
                pivotField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                pivotField.ValueFormat.FormatString = "Quarter {0}";
            }
            else if (field.FieldName.ToUpper().StartsWith("YEAR("))
            {
                pivotField.GroupInterval = Xtra.PivotGroupInterval.DateYear;
                pivotField.FieldName = field.FieldName.Substring(field.FieldName.IndexOf('(') + 1, field.FieldName.IndexOf(')') - field.FieldName.IndexOf('(') - 1);
            }
            else if (field.FieldName.ToUpper().StartsWith("DATE("))
            {
                pivotField.GroupInterval = Xtra.PivotGroupInterval.Date;
                pivotField.FieldName = field.FieldName.Substring(field.FieldName.IndexOf('(') + 1, field.FieldName.IndexOf(')') - field.FieldName.IndexOf('(') - 1);
            }

            switch (field.SummaryDisplayType.ToUpper())
            {
                case "PERCENT_OF_COLUMN":
                    pivotField.SummaryDisplayType = PivotSummaryDisplayType.PercentOfColumn;
                    break;
                case "PERCENT_OF_ROW":
                    pivotField.SummaryDisplayType = PivotSummaryDisplayType.PercentOfRow;
                    break;
            }

            switch (field.SummaryType.ToUpper())
            {
                case "SUM":
                    pivotField.SummaryType = PivotSummaryType.Sum;
                    break;
                case "COUNT":
                    pivotField.SummaryType = PivotSummaryType.Count;
                    break;
                case "AVERAGE":
                    pivotField.SummaryType = PivotSummaryType.Average;
                    break;
                default:
                    pivotField.SummaryType = PivotSummaryType.Sum;
                    break;
            }

            if (!string.IsNullOrEmpty(field.DisplayFormat))
            {
                pivotField.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                pivotField.CellFormat.FormatString = field.DisplayFormat;
            }

            if (area == Xtra.PivotArea.RowArea)
            {
                pivotField.ValueStyle.Wrap = DevExpress.Utils.DefaultBoolean.False;
            }

            pivotField.ExportBestFit = true;

            return pivotField;
        }

        public void Generate()
        {
            PivotGrid.Groups.Clear();
            PivotGrid.Fields.Clear();

            // Generate columns
            var group = new List<PivotGridField>();
            foreach (var column in _columns)
            {
                var pivotColumn = GenerateField(column, ReportAttributes.Attributes[column], Xtra.PivotArea.ColumnArea, Xtra.PivotGridAllowedAreas.ColumnArea);
                if (pivotColumn.GroupInterval == Xtra.PivotGroupInterval.DateMonth || pivotColumn.GroupInterval == Xtra.PivotGroupInterval.DateQuarter || pivotColumn.GroupInterval == Xtra.PivotGroupInterval.DateWeekOfYear)
                {
                    if (!FindField(PivotGrid.Fields, Xtra.PivotGroupInterval.DateYear, Xtra.PivotArea.ColumnArea))
                    {
                        var yearColumn = GenerateField("By Year", ReportAttributes.Attributes["By Year"], Xtra.PivotArea.ColumnArea, Xtra.PivotGridAllowedAreas.ColumnArea);
                        PivotGrid.Fields.Add(yearColumn);
                        group.Add(yearColumn);
                    }
                }

                PivotGrid.Fields.Add(pivotColumn);
                group.Add(pivotColumn);
            }
            PivotGrid.Groups.Add(group.ToArray(), "Columns");

            // Generate rows
            group.Clear();
            foreach (var row in _rows)
            {
                var pivotRow = GenerateField(row, ReportAttributes.Attributes[row], Xtra.PivotArea.RowArea, Xtra.PivotGridAllowedAreas.RowArea);
                if (pivotRow.GroupInterval == Xtra.PivotGroupInterval.DateMonth || pivotRow.GroupInterval == Xtra.PivotGroupInterval.DateQuarter || pivotRow.GroupInterval == Xtra.PivotGroupInterval.DateWeekOfYear)
                {
                    if (!FindField(PivotGrid.Fields, Xtra.PivotGroupInterval.DateYear, Xtra.PivotArea.RowArea))
                    {
                        var yearRow = GenerateField("By Year", ReportAttributes.Attributes["By Year"], Xtra.PivotArea.RowArea, Xtra.PivotGridAllowedAreas.RowArea);
                        PivotGrid.Fields.Add(yearRow);
                        group.Add(yearRow);
                    }
                }

                PivotGrid.Fields.Add(pivotRow);
                group.Add(pivotRow);
            }
            PivotGrid.Groups.Add(group.ToArray(), "Rows");

            // Generate fields
            foreach (var unit in _units)
            {
                var pivotField = GenerateField(unit, ReportAttributes.Units[unit], Xtra.PivotArea.DataArea, Xtra.PivotGridAllowedAreas.DataArea);
                if (unit.ToLower() == "cost")
                {
                    if (Currency == CurrencyType.USD)
                    {
                        pivotField.FieldName += "USD";
                    }
                }
                if (pivotField.SummaryDisplayType != PivotSummaryDisplayType.Default)
                {
                    // Add original field if needed
                    if (!_units.Contains(unit.Substring(5)))
                    {
                        var fieldAttribute = ReportAttributes.Units[unit.Substring(5)];
                        var originalField = GenerateField(fieldAttribute.Name, fieldAttribute, Xtra.PivotArea.DataArea, Xtra.PivotGridAllowedAreas.DataArea);
                        PivotGrid.Fields.Add(originalField);
                    }
                }
                PivotGrid.Fields.Add(pivotField);
            }

            // Set Prefilter value
            if (DataSource != null && !string.IsNullOrEmpty(_filters))
            {
                //PivotGrid.Prefilter.CriteriaString = _filters;
                DataSource = DataSource.Where(_filters);
            }
        }

        private static bool FindField(PivotGridFieldCollection fields, Xtra.PivotGroupInterval groupInterval, Xtra.PivotArea area)
        {
            foreach (var field in fields)
            {
                if ((field as PivotGridField).Area == area && (field as PivotGridField).GroupInterval == groupInterval)
                {
                    return true;
                }
            }

            return false;
        }
    }
}