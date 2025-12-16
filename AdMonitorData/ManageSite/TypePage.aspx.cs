using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class TypePage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected AdMonitorData.Data.TypePage typepage;
        protected int id;
        protected string sitecb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //sitecb = rcbxSite.SelectedValue;
            InputData_rcbxSite();
            if (!IsPostBack)
            {
 
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        typepage = TypePageDA.SelectByID(id);
                        if (typepage != null)
                        {
                            txtname.Text = typepage.Name;
                            rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(typepage.SiteID.ToString());
                            if (typepage.IsDeleted == true)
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
                            //banner null
                        }
                    }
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

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxSite"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(sitecb))
        //        {
        //            rcbxSite.SelectedValue = sitecb;
        //        }
        //    }
        //}

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            typepage = new Data.TypePage();
            typepage.ID = 1;
            if (ValidateData())
            {
                TypePageDA.Insert(typepage);
                msg = "Add type page successful!";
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
                typepage = TypePageDA.SelectByID(int.Parse(Request["id"]));
                if (typepage != null)
                {
                    if (ValidateData())
                    {
                        TypePageDA.Update(typepage);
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

        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of type page!";
                return false;
            }
            typepage.Name = txtname.Text;
            if (rcbxSite.Value == null)
            {
                msgerror = "Error! You must enter the name of website or site not exist!";
                return false;
            }
            typepage.SiteID = int.Parse(rcbxSite.SelectedItem.Value.ToString());
            typepage.IsDeleted = cbxDelete.Checked;

            return true;
        }
    }
}