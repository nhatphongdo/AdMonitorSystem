using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;

namespace AdMonitorReport.Report
{
	public class Attribute
	{
		public string Name
		{
			get;
			set;
		}

		public string FieldName
		{
			get;
			set;
		}

		public string DataType
		{
			get;
			set;
		}

		public string[] DataList
		{
			get;
			set;
		}

		public string DisplayFormat
		{
			get;
			set;
		}

		public string SummaryType
		{
			get;
			set;
		}

		public string SummaryDisplayType
		{
			get;
			set;
		}

		public long MinValue
		{
			get;
			set;
		}

		public long MaxValue
		{
			get;
			set;
		}

		public Attribute()
		{
			Name = string.Empty;
			FieldName = string.Empty;
			DataType = string.Empty;
			DataList = new string[0];
			DisplayFormat = string.Empty;
			SummaryType = string.Empty;
			SummaryDisplayType = string.Empty;
			MinValue = 0;
			MaxValue = long.MaxValue;
		}
	}

	public static class ReportAttributes
	{
		public static Dictionary<string, Attribute> Attributes
		{
			get;
			private set;
		}

		public static Dictionary<string, Attribute> Units
		{
			get;
			private set;
		}


		static ReportAttributes()
		{
			var xmlFile = new XmlDocument();
			//Reports\ReportAttributes.xml
			xmlFile.Load(HttpContext.Current.Server.MapPath(@"\Report\ReportAttributes.xml"));

			Attributes = new Dictionary<string, Attribute>();

			// Initialize default attributes
			var attributeList = xmlFile.GetElementsByTagName("Attribute");
			foreach (var attr in attributeList)
			{
				var attribute = new Attribute();
				foreach (var child in (attr as XmlNode).ChildNodes)
				{
					switch ((child as XmlNode).Name.ToLower())
					{
						case "name":
							attribute.Name = (child as XmlNode).InnerText.Trim();
							break;
						case "fieldname":
							attribute.FieldName = (child as XmlNode).InnerText.Trim();
							break;
						case "datatype":
							attribute.DataType = (child as XmlNode).InnerText.Trim();
							if (attribute.DataType.ToLower() == "number")
							{
								// Get number range
								if ((child as XmlNode).Attributes["MinValue"] != null)
								{
									long number;
									if (long.TryParse((child as XmlNode).Attributes["MinValue"].Value, out number))
									{
										attribute.MinValue = number;
									}
								}
								if ((child as XmlNode).Attributes["MaxValue"] != null)
								{
									long number;
									if (long.TryParse((child as XmlNode).Attributes["MaxValue"].Value, out number))
									{
										attribute.MaxValue = number;
									}
								}
							}

							break;
						case "datalist":
							attribute.DataList = new string[(child as XmlNode).ChildNodes.Count];
							for (var i = 0; i < attribute.DataList.Length; i++)
							{
								attribute.DataList[i] = (child as XmlNode).ChildNodes[i].InnerText.Trim();
							}
							break;
						default:
							break;
					}
				}

				Attributes.Add(attribute.Name, attribute);
			}

			Units = new Dictionary<string, Attribute>();

			// Initialize default units
			var unitList = xmlFile.GetElementsByTagName("Unit");
			foreach (var attr in unitList)
			{
				var unit = new Attribute();
				foreach (var child in (attr as XmlNode).ChildNodes)
				{
					switch ((child as XmlNode).Name.ToLower())
					{
						case "name":
							unit.Name = (child as XmlNode).InnerText.Trim();
							break;
						case "fieldname":
							unit.FieldName = (child as XmlNode).InnerText.Trim();
							break;
						case "displayformat":
							unit.DisplayFormat = (child as XmlNode).InnerText.Trim();
							break;
						case "summarytype":
							unit.SummaryType = (child as XmlNode).InnerText.Trim();
							break;
						case "summarydisplaytype":
							unit.SummaryDisplayType = (child as XmlNode).InnerText.Trim();
							break;
						default:
							break;
					}
				}

				Units.Add(unit.Name, unit);
			}
		}
	}
}