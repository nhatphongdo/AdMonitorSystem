using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using AdMonitorData.Data;
using System.Data.Linq.Mapping;

namespace AdMonitorData.Reports
{
    public partial class CrosstabReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //string script = "$(document).ready(function () { $(\".showdialog\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
        }

         protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            RadTreeList1.ClearSelectedItems();
            RadTreeList1.AllowRecursiveSelection = (sender as CheckBox).Checked;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //SelectedItemsLabel.Text = "";
            //if (RadTreeList1.SelectedItems.Count > 0)
                //foreach (TreeListDataItem item in RadTreeList1.SelectedItems)
                //{
                //    SelectedItemsLabel.Text += item["Name"].Text + "; ";
                //    string str = item.ParentItem["Name"].Text;
                //}
        }

        //protected void RadTreeList1_NeedDataSource(object sender, TreeListNeedDataSourceEventArgs e)
        //{
        //    //CampaignCollection campcollect = CampaignDA.SelectAll();

        //    DataTable table = new DataTable();
        //    table.Columns.Add("ID");
        //    table.Columns.Add("Name");
        //    table.Columns.Add("TypeID");
        //    var model = new AttributeMappingSource().GetModel(typeof(AdMonitorDataContext));
        //    int index = 1;
        //    foreach (var mt in model.GetTables())
        //    {
        //        if (!mt.TableName.Equals("dbo.[User]") && !mt.TableName.Equals("dbo.History") && !mt.TableName.Equals("dbo.AdvertiserProduct") && !mt.TableName.Equals("dbo.DateBannerRun") && !mt.TableName.Equals("dbo.DateBannerRun") && !mt.TableName.Equals("dbo.Publisher") && !mt.TableName.Equals("dbo.PositionPrice"))
        //        {
        //            string strtemp = mt.TableName.Substring(mt.TableName.IndexOf('.') + 1);
        //            if (strtemp.IndexOf('[')!= -1)
        //            {
        //                strtemp = strtemp.Substring(1);
        //                strtemp = strtemp.Substring(0,strtemp.Length-1);
        //            }
        //            if (strtemp.Equals("Advertiser"))
        //            {
        //                table.Rows.Add("Adv", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Adv");
        //            }
        //            else if (strtemp.Equals("Brand"))
        //            {
        //                table.Rows.Add("Bra", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Bra");
        //            }
        //            else if (strtemp.Equals("Campaign"))
        //            {
        //                table.Rows.Add("Camp", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Camp");
        //                table.Rows.Add("StartDate", "Campaign Start Date", "Camp");
        //                table.Rows.Add("EndDate", "Campaign End Date", "Camp");
        //                table.Rows.Add("AdNewStatus", "Status", "Camp");
        //            }
        //            else if (strtemp.Equals("Group"))
        //            {
        //                table.Rows.Add("Grou", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Grou");
        //            }
        //            else if (strtemp.Equals("Model"))
        //            {
        //                table.Rows.Add("Mod", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Mod");
        //            }
        //            else if (strtemp.Equals("Page"))
        //            {
        //                table.Rows.Add("Pag", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Pag");
        //            }
        //            else if (strtemp.Equals("Position"))
        //            {
        //                table.Rows.Add("Posi", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Posi");
        //                table.Rows.Add("Size", "Size", "Posi");
        //            }
        //            else if (strtemp.Equals("Brand"))
        //            {
        //                table.Rows.Add("Bra", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Bra");
        //            }
        //            else if (strtemp.Equals("Product"))
        //            {
        //                table.Rows.Add("Pro", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Pro");
        //            }
        //            else if (strtemp.Equals("Sector"))
        //            {
        //                table.Rows.Add("Sec", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Sec");
        //            }
        //            else if (strtemp.Equals("Site"))
        //            {
        //                table.Rows.Add("Si", strtemp, null);
        //                table.Rows.Add("Name", "Name", "Si");
        //            }
        //            else if (strtemp.Equals("TypePage"))
        //            {
        //                table.Rows.Add("TypePa", strtemp, null);
        //                table.Rows.Add("Name", "Name", "TypePa");
        //            }
        //            else if (strtemp.Equals("Banner"))
        //            {
        //                table.Rows.Add("Ban", strtemp, null);
        //               // table.Rows.Add("Banner", "Name", "Banner");
        //            }



        //            string strTable = strtemp + "s";

        //            //foreach (var cl in mt.RowType.DataMembers)
        //            //{
        //            //    str += cl.Name + ";";
        //            //}
        //            //table.Rows.Add(2, "Name", index);
        //            index++;
        //        }
        //    }
        //    table.Rows.Add("Weekday", "Weekday", null);
        //    table.Rows.Add(index.ToString(), "Monday",  "Weekday");
        //    table.Rows.Add(index.ToString(), "Tuesday", "Weekday");
        //    table.Rows.Add(index.ToString(), "Wednesday","Weekday");
        //    table.Rows.Add(index.ToString(), "Thursday","Weekday");
        //    table.Rows.Add(index.ToString(), "Friday",  "Weekday");
        //    table.Rows.Add(index.ToString(), "Saturday","Weekday");
        //    table.Rows.Add(index.ToString(), "Sunday",  "Weekday");
        //    //AdvertiserCollection advcol = AdvertiserDA.SelectAll();
        //    //foreach (var item in advcol)
        //    //{
        //    //    table.Rows.Add(item.ID, item.Name, 1);
        //    //}
        //    //BrandCollection brandcol = BrandDA.SelectAll();
        //    //foreach (var item in brandcol)
        //    //{
        //    //    table.Rows.Add(item.ID, item.Name, 2);
        //    //}
        //    //CampaignCollection campcol = CampaignDA.SelectAll();
        //    //foreach (var item in campcol)
        //    //{
        //    //    table.Rows.Add(item.ID, item.Name, 3);
        //    //}
        //    //GroupCollection groupcol = GroupDA.SelectAll();
        //    //foreach (var item in groupcol)
        //    //{
        //    //    table.Rows.Add(item.ID, item.Name, 4);
        //    //}
        //    //for (int i = 0; i < campcollect.Count; ++i)
        //    //{
        //    //    table.Rows.Add(campcollect[i].ID, campcollect[i].Name, 1);
        //    //}
        //    //table.Rows.Add(1, "Winter", null);
        //    //table.Rows.Add(2, "Summer", null);

        //    //table.Rows.Add(3, "Biathlon", 1);
        //    //table.Rows.Add(4, "Figure skating", 1);
        //    //table.Rows.Add(5, "Alpine skiing", 1);
        //    //table.Rows.Add(6, "Ski jumping", 1);

        //    //table.Rows.Add(7, "Basketball", 2);
        //    //table.Rows.Add(8, "Boxing", 2);
        //    //table.Rows.Add(9, "Swimming", 2);
        //    //table.Rows.Add(10, "Volleyball", 2);
        //    //table.Rows.Add(11, "Wrestling", 2);
        //    //table.Rows.Add(12, "Cycling", 2);

        //    (sender as RadTreeList).DataSource = table;
        //}
    }
    
}