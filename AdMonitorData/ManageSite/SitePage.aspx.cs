using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class SitePage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected Site site;
        protected int id;
        protected string publishercb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //publishercb = rcbxPublisher.SelectedValue;
            InputData_rcbxPublisher();
            if (!IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        site = SiteDA.SelectByID(id);
                        if (site != null)
                        {
                            txtname.Text = site.Name;
                            txtlink.Text = site.Link;                     
                            txttype.Text = site.Type;
                            if (site.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            else
                            {
                                cbxDelete.Checked = false;
                            }
                            if (site.PublisherID != null)
                            {
                                rcbxPublisher.SelectedItem = rcbxPublisher.Items.FindByValue(site.PublisherID.ToString());
                                rcbxPublisher.Text = site.Publisher.Name;
                            }
                        }
                        else
                        {
                            //banner null
                        }
                    }
                }
            }
        }
        void InputData_rcbxPublisher()
        {
            var sectorcollect = PublisherDA.SelectAll();
            rcbxPublisher.DataSource = sectorcollect;
            rcbxPublisher.ValueField = "ID";
            rcbxPublisher.TextField = "Name";
            rcbxPublisher.DataBind();
        }

        bool ValidateData()
        {
            if (int.TryParse(Request["id"], out id))
            {
                site = new Site();
                site.ID = id;
            }
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of site!";
                return false;
            }
            site.Name = txtname.Text;
            site.Link = txtlink.Text;
            site.Type = txttype.Text;
            site.IsDeleted = cbxDelete.Checked;

            if (rcbxPublisher.Value == null)
            {
                msgerror = "Error! You must enter the name of publisher or publisher not exist!";
                return false;
            }
            site.PublisherID = int.Parse(rcbxPublisher.SelectedItem.Value.ToString());
            return true;
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxPublisher"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(publishercb))
        //        {
        //            rcbxPublisher.SelectedValue = publishercb;
        //        }
        //    }
        //}
        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            site = new Data.Site();
            site.ID = 1;
            if (ValidateData())
            {
                SiteDA.Insert(site);
                msg = "Add site successful!";
                LinqDataSource1.DataBind();
                rGrid.DataBind();
            }
            else
            {
                //error
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                site = SiteDA.SelectByID(int.Parse(Request["id"]));
                if (site != null)
                {
                    if (ValidateData())
                    {
                       SiteDA.Update(site);
                        msg = "Update successful!";
                        LinqDataSource1.DataBind();
                        rGrid.DataBind();
                    }
                    else
                    {
                        //error
                    }
                }
                else
                {
                    //error
                }
            }
        }

    }
}