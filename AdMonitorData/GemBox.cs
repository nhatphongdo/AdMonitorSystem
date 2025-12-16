using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GemBox.Spreadsheet;
using System.IO;

namespace UpdateVIB
{
    internal class GemBox
    {
        /// <summary>
        /// Register Gembox instance
        /// </summary>
        private static void RegisterGemBox()
        {
            SpreadsheetInfo.SetLicense("EQU1-4YRI-KEYA-HERE");
        }

        /// <summary>
        /// Create new instance of ExcelFile
        /// </summary>
        /// <returns>New instance of ExcelFile</returns>
        public static ExcelFile CreateExcelFile()
        {
            RegisterGemBox();
            return new ExcelFile();
        }

        /// <summary>
        /// VLookup a specific value on a lookup range
        /// </summary>
        /// <param name="lookupValue"></param>
        /// <param name="lookupRange"></param>
        /// <param name="columnIndex">The zero-based index of the column to lookup</param>
        /// <returns></returns>
        public static string VLookup(string lookupValue, CellRange lookupRange, int columnIndex)
        {
            for (int i = 0; i <= lookupRange.LastRowIndex; i++)
            {
                if (lookupRange[i, 0].Value != null)
                {
                    if (lookupValue == lookupRange[i, 0].Value.ToString())
                    {
                        return lookupRange[i, columnIndex].Value.ToString();
                    }
                }
            }
            return "#N/A";
        }

        /// <summary>
        /// Load an excel file (csv,txt,xls,xlsx) to Gembox
        /// </summary>
        /// <param name="fileName">Use to determine which type of stream</param>
        /// <param name="inputStream">Input Stream of Excel file</param>
        /// <returns></returns>
        public static ExcelFile Load(string fileName, Stream inputStream)
        {
            ExcelFile excel = new ExcelFile();
            if (fileName.Contains(".csv"))
            {
                excel.LoadCsv(inputStream, ',');
            }
            else if (fileName.Contains(".txt"))
            {
                excel.LoadCsv(inputStream, '\t');
            }
            else if (fileName.Contains(".xlsx"))
            {
                excel.LoadXlsx(inputStream, XlsxOptions.None);
            }
            else if (fileName.Contains(".xls"))
            {
                excel.LoadXls(inputStream);
            }
            return excel;
        }

        /// <summary>
        /// Save excel file
        /// </summary>
        /// <param name="excel">The source ExcelFile need to be saved</param>
        /// <param name="destinationFile">The destination file name</param>
        public static void Save(ExcelFile excel, string destinationFile)
        {
            if (destinationFile.Contains(".csv"))
            {
                excel.SaveCsv(destinationFile, ',');
            }
            else if (destinationFile.Contains(".txt"))
            {
                excel.SaveCsv(destinationFile, '\t');
            }
            else if (destinationFile.Contains(".xlsx"))
            {
                excel.SaveXlsx(destinationFile);
            }
            else if (destinationFile.Contains(".xls"))
            {
                excel.SaveXls(destinationFile);
            }
        }
    }
}
