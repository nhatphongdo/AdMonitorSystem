using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web.ASPxEditors;
using DevExpress.Web.ASPxTreeView;

namespace AdMonitorReport.Report
{
	public partial class SelectAttributes : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				var startTime = DateTime.MinValue;
				var endTime = DateTime.MaxValue;
				if (!string.IsNullOrEmpty(Request["period"]))
				{
					if (Request["period"] == "0")
					{
						long number;
						if (long.TryParse(Request["from"], out number))
						{
							startTime = new DateTime(number);
						}
						if (long.TryParse(Request["to"], out number))
						{
							endTime = new DateTime(number);
						}
					}
					else
					{
						int number;
						if (int.TryParse(Request["period"], out number))
						{
							endTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
							startTime = endTime.AddMonths(-number);
						}
					}
				}

				MakeAttribute(startTime, endTime);
				MakeUnits();

				if (!string.IsNullOrEmpty(Request["rows"]))
				{
					var items = Request["rows"].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (var item in items)
					{
						AttributeList.Items.Remove(AttributeList.Items.FindByText(item));
						//TimeList.Items.Remove(TimeList.Items.FindByText(item));
						SelectionTreeView.Nodes[0].Nodes.Add(item);
					}
				}
				if (!string.IsNullOrEmpty(Request["columns"]))
				{
					var items = Request["columns"].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (var item in items)
					{
						AttributeList.Items.Remove(AttributeList.Items.FindByText(item));
						//TimeList.Items.Remove(TimeList.Items.FindByText(item));
						SelectionTreeView.Nodes[1].Nodes.Add(item);
					}
				}
				if (!string.IsNullOrEmpty(Request["units"]))
				{
					var items = Request["units"].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (var item in items)
					{
						UnitList.Items.FindByText(item).Selected = true;
					}
				}
			}
			else
			{
				if (Request["__EVENTTARGET"] == ContentUpdatePanel.ClientID)
				{
					var items = Request["__EVENTARGUMENT"].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					if (items.Length == 3)
					{
						var itemIndex = int.Parse(items[1]);
						if (items[0] == "Rows")
						{
							// Add to Rows
							var node = SelectionTreeView.Nodes[0].Nodes.FindRecursive(n => n.Text == items[2]);
							if (node != null)
							{
								return;
							}
							node = SelectionTreeView.Nodes[1].Nodes.FindRecursive(n => n.Text == items[2]);
							if (node == null)
							{
								SelectionTreeView.Nodes[0].Nodes.Add(AttributeList.Items[itemIndex].Text);
								AttributeList.Items.RemoveAt(itemIndex);
							}
							else
							{
								SelectionTreeView.Nodes[0].Nodes.Add(node.Text);
								node.Parent.Nodes.Remove(node);
							}
						}
						else if (items[0] == "Columns")
						{
							//Add to Columns
							var node = SelectionTreeView.Nodes[1].Nodes.FindRecursive(n => n.Text == items[2]);
							if (node != null)
							{
								return;
							}
							node = SelectionTreeView.Nodes[0].Nodes.FindRecursive(n => n.Text == items[2]);
							if (node == null)
							{
								SelectionTreeView.Nodes[1].Nodes.Add(AttributeList.Items[itemIndex].Text);
								AttributeList.Items.RemoveAt(itemIndex);
							}
							else
							{
								SelectionTreeView.Nodes[1].Nodes.Add(node.Text);
								node.Parent.Nodes.Remove(node);
							}
						}
					}
					else if (items.Length == 1)
					{
						if (items[0] == "Rows" || items[0] == "Columns")
						{
							return;
						}

						var node = SelectionTreeView.Nodes.FindRecursive(n => n.Text == items[0]);
						if (node == null)
						{
							return;
						}

						node.Parent.Nodes.Remove(node);
						for (var i = 0; i < AttributeList.Items.Count; i++)
						{
							if (AttributeList.Items[i].Text.CompareTo(items[0]) > 0)
							{
								AttributeList.Items.Insert(i, new DevExpress.Web.ASPxEditors.ListEditItem(items[0], items[0]));
								return;
							}
						}
						AttributeList.Items.Add(items[0], items[0]);
					}
				}
			}
		}

		void MakeAttribute(DateTime startTime, DateTime endTime)
		{
			var keys = ReportAttributes.Attributes.Keys.OrderBy(a => a);
			foreach (var item in keys)
			{
				//if (startTime < new DateTime(2012, 07, 01) && item.ToLower() == "advertiser")
				//{
				//	continue;
				//}

				AttributeList.Items.Add(item, item);
			}
		}

		void MakeUnits()
		{
			foreach (var item in ReportAttributes.Units.Keys)
			{
				UnitList.Items.Add(item, item);
			}
		}

		protected void OKButton_Click(object sender, EventArgs e)
		{
			var rows = string.Empty;
			foreach (var node in SelectionTreeView.Nodes[0].Nodes)
			{
				rows += (node as TreeViewNode).Text + ";";
			}
			rows = rows.TrimEnd(';');

			var columns = string.Empty;
			foreach (var node in SelectionTreeView.Nodes[1].Nodes)
			{
				columns += (node as TreeViewNode).Text + ";";
			}
			columns = columns.TrimEnd(';');

			var units = string.Empty;
			foreach (var item in UnitList.SelectedItems)
			{
				units += (item as ListEditItem).Value + ";";
			}
			units = units.TrimEnd(';');

			if (rows.Length == 0 && columns.Length == 0)
			{
				ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('Rows or Columns of crosstab must be defined.')", true);
				return;
			}
			if (units.Length == 0)
			{
				ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('At least one unit must be selected.')", true);
				return;
			}

			// Close popup and return values
			ScriptManager.RegisterStartupScript(this, this.GetType(), "callUpdateAttributes", string.Format("<script type='text/javascript'>updateAttributes('{0}', '{1}', '{2}');</script>", rows, columns, units), false);
		}
	}
}