using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class AdvertiserPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected Advertiser advertiser;
        protected int id;
        protected void Page_Load(object sender, EventArgs e)
        {
            rGrid.Settings.ShowFilterRowMenu = true;
            rGrid.EnableRowsCache = false;
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        advertiser = AdvertiserDA.SelectByID(id);
                        if (advertiser != null)
                        {
                            txtname.Text = advertiser.Name;
                            if (advertiser.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            if (advertiser.IsDeleted == false)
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

        protected void addbutton_Click(object sender, EventArgs e)
        {
            advertiser = new Data.Advertiser();
            advertiser.ID = 1;
            if (ValidateData())
            {
                AdvertiserDA.Insert(advertiser);
                msg = "Add advertiser successful!";
                LinqDataSource1.DataBind();
                rGrid.DataBind();
            }
            else
            {
                //error
            }
        }
        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of advertiser!";
                return false;
            }
            advertiser.Name = txtname.Text;
            if (cbxDelete.Checked == true)
            {
                advertiser.IsDeleted = true;
            }
            if (cbxDelete.Checked == false)
            {
                advertiser.IsDeleted = false;
            }
            return true;
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                advertiser = AdvertiserDA.SelectByID(int.Parse(Request["id"]));
                if (advertiser != null)
                {
                    if (ValidateData())
                    {
                        AdvertiserDA.Update(advertiser);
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