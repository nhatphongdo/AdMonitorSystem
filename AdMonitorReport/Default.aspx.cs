using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web.ASPxEditors;
using DevExpress.Web.ASPxTabControl;
using DevExpress.Web.ASPxSplitter;
using DevExpress.Web.ASPxHiddenField;
using DevExpress.Web.ASPxRoundPanel;

namespace AdMonitorReport
{

	public partial class Default : System.Web.UI.Page
	{
		protected static Type[] IDUpdatableControlTypes = new Type[] 
		{
			typeof(UpdatePanel),
			typeof(ASPxButton),
			typeof(ASPxComboBox),
			typeof(ASPxSplitter),
			typeof(ASPxHiddenField),
			typeof(ASPxLabel),
			typeof(ASPxRoundPanel),
			typeof(ASPxFilterControl)
		};


		protected void Page_Load(object sender, EventArgs e)
		{
			if (Request["__EVENTTARGET"] == ContentUpdatePanel.ClientID)
			{
				if (Request["__EVENTARGUMENT"] == "RunDashboard")
				{
					RunButton_Click(RunButton, new EventArgs());
				}
			}
		}

		protected void MainMenu_ItemClick(object source, DevExpress.Web.ASPxMenu.MenuItemEventArgs e)
		{
			ContentTemplate.Controls.Clear();
			var id = "Tab_" + DateTime.Now.Ticks;
			Control container = null;

			var number = 0;
			switch (e.Item.Name.ToLower())
			{
				case "planreport":
					if (SavedTabs.Contains("PlanReport"))
					{
						number = (int)SavedTabs.Get("PlanReport") + 1;
						SavedTabs.Set("PlanReport", number);
					}
					else
					{
						SavedTabs.Set("PlanReport", number);
					}
					ReportTabPages.Tabs.Add("Plan Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/plan.png");
					container = LoadPaneContent(1, id);
					break;

				case "crosstabreport":
					if (SavedTabs.Contains("CrosstabReport"))
					{
						number = (int)SavedTabs.Get("CrosstabReport") + 1;
						SavedTabs.Set("CrosstabReport", number);
					}
					else
					{
						SavedTabs.Set("CrosstabReport", number);
					}
					ReportTabPages.Tabs.Add("Crosstab Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/crosstab.png");
					container = LoadPaneContent(2, id);
					break;

				case "dailyreport":
					if (SavedTabs.Contains("DailyReport"))
					{
						number = (int)SavedTabs.Get("DailyReport") + 1;
						SavedTabs.Set("DailyReport", number);
					}
					else
					{
						SavedTabs.Set("DailyReport", number);
					}
					ReportTabPages.Tabs.Add("Daily Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/daily.png");
					container = LoadPaneContent(3, id);
					break;

				case "cpmreport":
					if (SavedTabs.Contains("CPMReport"))
					{
						number = (int)SavedTabs.Get("CPMReport") + 1;
						SavedTabs.Set("CPMReport", number);
					}
					else
					{
						SavedTabs.Set("CPMReport", number);
					}
					ReportTabPages.Tabs.Add("CPM Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/cpm.png");
					container = LoadPaneContent(4, id);
					break;

				case "performanceevaluation":
					if (SavedTabs.Contains("PerformanceEvaluation"))
					{
						number = (int)SavedTabs.Get("PerformanceEvaluation") + 1;
						SavedTabs.Set("PerformanceEvaluation", number);
					}
					else
					{
						SavedTabs.Set("PerformanceEvaluation", number);
					}
					ReportTabPages.Tabs.Add("Performance Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/performance.png");
					container = LoadPaneContent(5, id);
					break;

				case "graphchart":
					if (SavedTabs.Contains("GraphChart"))
					{
						number = (int)SavedTabs.Get("GraphChart") + 1;
						SavedTabs.Set("GraphChart", number);
					}
					else
					{
						SavedTabs.Set("GraphChart", number);
					}
					ReportTabPages.Tabs.Add("Graph Report" + (number > 0 ? string.Format(" ({0})", number) : ""), id, "~/Content/icons/graph.png");
					container = LoadPaneContent(6, id);
					break;
				default:
					return;
			}
			if (container != null)
			{
				ContentTemplate.Controls.Add(container);
			}

			ReportTabPages.ActiveTabIndex = ReportTabPages.Tabs.Count - 1;
			ScriptManager.RegisterStartupScript(this, this.GetType(), "SetTabPage", "<script language='javascript'>GenerateTabPage();</script>", false);
		}

		protected void TabClose_Click(object sender, EventArgs e)
		{
			var button = sender as ASPxButton;
			var tab = ReportTabPages.Tabs.FindByName(button.CommandArgument);
			ReportTabPages.Tabs.Remove(tab);
			ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectTabPage", string.Format("<script language='javascript'>SelectTabPage('{0}');</script>", ReportTabPages.ActiveTab.Name), false);
		}

		protected static Control LoadPaneContent(int type, string prefixId, string parameters = "")
		{
			var container = new DevExpress.Web.ASPxPanel.ASPxPanel()
				{
					ID = prefixId,
					ClientIDMode = System.Web.UI.ClientIDMode.Static,
					CssClass = "page-container",
					Width = Unit.Percentage(100),
					Height = Unit.Percentage(100)
				};

			Control control;

			switch (type)
			{
				case 0:
					// Initialize new Dashboard
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}{2}'></iframe>", "Report/Dashboard.aspx", prefixId, parameters));
					container.Controls.Add(control);
					break;
				case 1:
					// Initialize new Plan Report Control
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/PlanReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				case 2:
					// Initialize new Crosstab Report Control
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/CrosstabReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				case 3:
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/DailyReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				case 4:
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/CPMReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				case 5:
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/PerformanceReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				case 6:
					control = new LiteralControl(string.Format("<iframe src='{0}?prefix={1}'></iframe>", "Report/GraphReport.aspx", prefixId));
					container.Controls.Add(control);
					break;
				default:
					break;
			}

			return container;
		}

		protected static void UpdateControlID(Control rootControl, string prefix)
		{
			foreach (var item in rootControl.Controls)
			{
				var control = item as Control;
				if (!string.IsNullOrEmpty(control.ID) && IDUpdatableControlTypes.Contains(control.GetType()))
				{
					control.ID = String.Format("{0}_{1}", prefix, control.ID);
				}

				UpdateControlID(control, prefix);
			}
		}

		protected void RunButton_Click(object sender, EventArgs e)
		{
			var number = 0;
			if (SavedTabs.Contains("Overviews"))
			{
				number = (int)SavedTabs.Get("Overviews") + 1;
				SavedTabs.Set("Overviews", number);
			}
			else
			{
				SavedTabs.Set("Overviews", number);
			}

			ContentTemplate.Controls.Clear();
			var id = "Tab_" + DateTime.Now.Ticks;
			ReportTabPages.Tabs.Add("Overview" + (number > 0 ? string.Format("({0})", number) : ""), id, "");
			var parameters = "";
			if (FromDate.Value != null && ToDate.Value != null)
			{
				parameters = string.Format("&from_date={0}&to_date={1}", FromDate.Date.Ticks, ToDate.Date.Ticks);
			}
			else
			{
				var endTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
				parameters = string.Format("&from_date={0}&to_date={1}", endTime.AddMonths(-int.Parse(Period.Value.ToString())).Ticks, endTime.Ticks);
			}

			var container = LoadPaneContent(0, id, parameters);
			if (container != null)
			{
				ContentTemplate.Controls.Add(container);
			}

			ReportTabPages.ActiveTabIndex = ReportTabPages.Tabs.Count - 1;
			ScriptManager.RegisterStartupScript(this, this.GetType(), "SetTabPage", "<script language='javascript'>GenerateTabPage();</script>", false);

			ContentUpdatePanel.Update();
		}
	}
}