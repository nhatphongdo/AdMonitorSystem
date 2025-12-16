using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class Page : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected AdMonitorData.Data.Page page;
        protected int id;
        protected string sitecb, typepagecb;
        protected void Page_Load(object sender, EventArgs e)
        {
            InputData_rcbxSite();
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(Request["id"]))
                {
                    if (rcbxSite.Items.Count > 0)
                    {
                        rcbxSite.SelectedItem = rcbxSite.Items[0];
                        InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                        InputDropPage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                    }
                }
                else
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        page = PageDA.SelectByID(id);
                        if (page != null)
                        {
                            txtname.Text = page.Name;
                            txtlink.Text = page.Link;
                            rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(page.SiteID.ToString());
                            InputDropPage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                            rcbxTypePage.SelectedItem = rcbxTypePage.Items.FindByValue(page.TypePageID.ToString());
                            InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                            if (page.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            else
                            {
                                cbxDelete.Checked = false;
                            }
                        }
                        else
                        {
                            //
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(sitecb))
                {
                    InputGridView(int.Parse(sitecb));
                    rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(sitecb);
                }
            }
        }
        void InputData_rcbxSite()
        {
            var sitecollect = SiteDA.SelectAll();
            rcbxSite.DataSource = sitecollect;
            rcbxSite.ValueField = "ID";
            rcbxSite.TextField = "Name";
            rcbxSite.DataBind();
        }
        void InputData_rcbxTypePage()
        {
            var typepagecollect = TypePageDA.SelectAll();
            rcbxTypePage.DataSource = typepagecollect;
            rcbxTypePage.ValueField = "ID";
            rcbxTypePage.TextField = "Name";
            rcbxTypePage.DataBind();
        }

        bool ValidateData()
        {
            if (int.TryParse(Request["id"], out id))
            {
                page = new AdMonitorData.Data.Page();
                page.ID = id;
            }
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of page!";
                return false;
            }
            page.Name = txtname.Text;
            page.Link = txtlink.Text;
            if (rcbxSite.Value == null)
            {
                msgerror = "Error! You must enter the name of site or site not exist!";
                return false;
            }
            page.SiteID = int.Parse(rcbxSite.SelectedItem.Value.ToString());
            if (rcbxTypePage.Value == null)
            {
                msgerror = "Error! You must enter the name of type page or page not exist!";
                return false;
            }
            page.TypePageID = int.Parse(rcbxTypePage.SelectedItem.Value.ToString());
            if (cbxDelete.Checked == true)
            {
                page.IsDeleted = true;
            }
            else
            {
                page.IsDeleted = false;
            }
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            page = new Data.Page();
            page.ID = 1;
            if (ValidateData())
            {
                PageDA.Insert(page);
                msg = "Add page successful!";
                InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
            }
            else
            {
                //error
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                page = PageDA.SelectByID(int.Parse(Request["id"]));
                if (page != null)
                {
                    if (ValidateData())
                    {
                        PageDA.Update(page);
                        msg = "Update successful!";
                        InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));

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

        void InputGridView(int siteid)
        {
            var PageCollect = PageDA.SelectBySiteID(siteid);
            rGrid.DataSource = PageCollect;
            rGrid.DataBind();
        }

        void InputDropPage(int siteID)
        {
            var typepageCollect = TypePageDA.SelectByTypePageID(siteID);
            rcbxTypePage.DataSource = typepageCollect;
            rcbxTypePage.TextField = "Name";
            rcbxTypePage.ValueField = "ID";
            rcbxTypePage.DataBind();
        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            rcbxTypePage.SelectedItem = null;
            InputDropPage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
            InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
        }

        protected void rGrid_Load(object sender, EventArgs e)
        {
            if (rcbxSite.Value != null)
            {
                InputGridView(int.Parse(rcbxSite.Value.ToString()));
            }
        }

    }
}