using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Linq.Mapping;
using AdMonitorData.Data;

namespace AdMonitorData.Reports
{
    public partial class ShowCrosstab : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                //MakeAttribute();
                //MakeUnits();
            }
        }
        //void MakeAttribute()
        //{
        //    RadListBoxItem item = new RadListBoxItem();
        //    var model = new AttributeMappingSource().GetModel(typeof(AdMonitorDataContext));
        //    // int index = 1;
        //    // string str = "";
        //    foreach (var mt in model.GetTables())
        //    {
        //        if (!mt.TableName.Equals("dbo.[User]") && !mt.TableName.Equals("dbo.History") && !mt.TableName.Equals("dbo.AdvertiserProduct") && !mt.TableName.Equals("dbo.DateBannerRun") && !mt.TableName.Equals("dbo.DateBannerRun") && !mt.TableName.Equals("dbo.Publisher") && !mt.TableName.Equals("dbo.PositionPrice") && !mt.TableName.Equals("dbo.TypePage"))
        //        {
        //            string strtemp = mt.TableName.Substring(mt.TableName.IndexOf('.') + 1);
        //            if (strtemp.IndexOf('[') != -1)
        //            {
        //                strtemp = strtemp.Substring(1);
        //                strtemp = strtemp.Substring(0, strtemp.Length - 1);
        //            }
        //            if (strtemp.Equals("Advertiser"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Brand"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Campaign"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Group"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Model"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Page"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Position"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Brand"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Product"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Sector"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            else if (strtemp.Equals("Site"))
        //            {
        //                item = new RadListBoxItem();
        //                item.Text = strtemp;
        //                item.Value = strtemp;
        //                RadListBox1.Items.Add(item);
        //            }
        //            //else if (strtemp.Equals("TypePage"))
        //            //{
        //            //    item = new RadListBoxItem();
        //            //    item.Text = strtemp;
        //            //    RadListBox1.Items.Add(item);
        //            //}
        //            // string strTable = strtemp + "s";

        //            //foreach (var cl in mt.RowType.DataMembers)
        //            //{
        //            //    str += cl.Name + ";";
        //            //}
        //            //table.Rows.Add(2, "Name", index);
        //            // index++;
        //        }
        //    }
        //    item = new RadListBoxItem();
        //    item.Text = "Date";
        //    item.Value = "Date";
        //    RadListBox1.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "Date by months";
        //    item.Value = "DateByMonths";
        //    RadListBox1.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "Date by weeks";
        //    item.Value = "DateByWeeks";
        //    RadListBox1.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "Date by Years";
        //    item.Value = "DateByYears";
        //    RadListBox1.Items.Add(item);
        //}
        //void MakeUnits()
        //{
        //    RadListBoxItem item = new RadListBoxItem();
        //    item.Text = "(%V) Insertions";
        //    item.Value = "V_insertion";
        //    RadListBox2.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "(%H) Insertions";
        //    item.Value = "H_insertion";
        //    RadListBox2.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "Cost";
        //    item.Value = "Cost";
        //    RadListBox2.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "(%V) Cost";
        //    item.Value = "V_Cost";
        //    RadListBox2.Items.Add(item);
        //    item = new RadListBoxItem();
        //    item.Text = "(%H) Cost";
        //    item.Value = "H_cost";
        //    RadListBox2.Items.Add(item);
        
        //}
        //protected void RadTreeView1_NodeDrop(object sender, RadTreeNodeDragDropEventArgs e)
        //{
        //    e.SourceDragNode.Remove();

        //    if (e.HtmlElementID == RadListBox1.ClientID)
        //    {
        //        RadListBoxItem item = new RadListBoxItem();
        //        item.Text = e.SourceDragNode.Text;

        //        if (RadListBox1.SelectedIndex > -1)
        //        {
        //            RadListBox1.Items.Insert(RadListBox1.SelectedIndex + 1, item);
        //        }
        //        else
        //        {
        //            RadListBox1.Items.Add(item);
        //        }
        //    }
        //    else
        //    {
        //        if (e.DestDragNode.Level == 0)
        //        {
        //            e.DestDragNode.Nodes.Add(e.SourceDragNode);
        //        }
        //        else
        //        {
        //            e.DestDragNode.InsertAfter(e.SourceDragNode);
        //        }
        //    }
        //}
        //protected void RadListBox1_ItemDropped(object sender, RadListBoxDroppedEventArgs e)
        //{
        //    if (e.HtmlElementID == RadTreeView1.ClientID)
        //    {
        //        if (RadTreeView1.SelectedNode != null)
        //        {
        //            foreach (RadListBoxItem item in e.SourceDragItems)
        //            {
        //                RadTreeNode node = new RadTreeNode(item.Text);
                        
        //                if (RadTreeView1.SelectedNode.Level == 0)
        //                {
        //                    if (RadTreeView1.SelectedValue.Equals("Columns"))
        //                    {
        //                        if (!node.Text.Contains("Date"))
        //                        {
        //                            return;
        //                        }
        //                        else
        //                        {
        //                            RadTreeView1.SelectedNode.Nodes.Add(node);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        RadTreeView1.SelectedNode.Nodes.Add(node);
        //                    }
        //                }
        //                else
        //                {
        //                    RadTreeView1.SelectedNode.InsertAfter(node);
        //                }
                        
        //                item.Remove();
        //            }
        //        }
        //    }
        //}
    }
}