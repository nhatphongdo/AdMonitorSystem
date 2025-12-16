using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Data;

namespace AdMonitorData
{
    public partial class Pop_up : System.Web.UI.Page
    {

        //Campaign
        protected int id, idproduct;
        protected string msgerror = "", msg = "", msgProduct = "", msgModel = "";
        protected string productcb;
        protected Campaign campaign;
        protected string popup = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["popup"]))
            {
                popup = Request["popup"];
                if (popup.Equals("campaign"))
                {
                    //productcb = rcbxProduct.SelectedValue;
                    //literalInsertBrand.Text = "";
                    InputData_rcbxProduct();
                    if (!IsPostBack)
                    {

                        if (int.TryParse(Request["id"], out id))
                        {
                            campaign = CampaignDA.SelectByID(id);
                            if (campaign != null)
                            {
                                txtname.Text = campaign.Name;
                                var product = ProductDA.SelectByCampaignID(campaign.ID);
                                if (product != null)
                                {
                                    rcbxProduct.Value = product.ID.ToString();
                                    rcbxProduct.Text = product.Name;
                                }
                                if (!string.IsNullOrEmpty(rcbxProduct.Value.ToString()))
                                {
                                    Input_rcbxModel(int.Parse(rcbxProduct.Value.ToString()));
                                    rcbxModel.Value = campaign.ModelID.ToString();
                                }
                                rcbxstatus.Value = campaign.AdNewStatus;
                                txtdesc.Text = campaign.Description;
                                cbxDelete.Checked = campaign.IsDeleted.Value;
                            }
                            else
                            {
                                //banner null
                            }
                        }
                        else
                        {
                        }

                    }
                }
            }
        }
        bool ValidateData()
        {
            if (int.TryParse(Request["id"], out id))
            {
                campaign = new Campaign();
                campaign.ID = id;
            }
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of campaign!";
                return false;
            }

            campaign.Name = txtname.Text;

            if (rcbxModel.Value == null)
            {
                msgerror = "Error! You must enter the name of model or model not exist!";
                return false;
            }
            campaign.ModelID = Convert.ToInt32(rcbxModel.Value.ToString());
            campaign.AdNewStatus = rcbxstatus.Value.ToString();
            campaign.Description = txtdesc.Text;
            if (campaign.EndDate == null)
            {
                campaign.EndDate = DateTime.Now;
            }
            campaign.IsDeleted = cbxDelete.Checked;
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            campaign = new Data.Campaign();
            campaign.ID = 1;
            if (ValidateData())
            {
                campaign.DateMonitor = DateTime.Now;
                CampaignDA.Insert(campaign);
                msg = "Add campaign successful!";
                //LinqDataSource1.DataBind();
                //rGrid.Rebind();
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
                campaign = CampaignDA.SelectByID(int.Parse(Request["id"]));
                if (campaign != null)
                {
                    if (ValidateData())
                    {
                        CampaignDA.Update(campaign);
                        msg = "Update successful!";
                        //LinqDataSource1.DataBind();
                        //rGrid.Rebind();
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

        void IsExitsGroup()
        {
            if (!string.IsNullOrEmpty(productcb))
            {
                rcbxProduct.Value = productcb;
                var product = ProductDA.SelectByID(int.Parse(productcb));
                if (product != null)
                {
                    if (product.GroupID == null)
                    {
                        literalInsertGroup.Text = "This product is not Group <a href='GroupPage.aspx' target='_blank'>Insert Group</a><br />";
                    }
                    else
                    {
                        literalInsertGroup.Text = "";
                        literalSeeMore.Text = "<a href='ProductPage.aspx?id=" + rcbxProduct.Value.ToString() + "' target='_blank'></a>";
                    }

                }
            }
        }

        void InputData_rcbxProduct()
        {
            var productcollect = ProductDA.SelectAllByBrandAvertiser();
            rcbxProduct.DataSource = productcollect;
            rcbxProduct.ValueField = "ID";
            rcbxProduct.TextField = "Name";
            rcbxProduct.DataBind();
        }

        void Input_rcbxModel(int productID)
        {
            rcbxModel.SelectedItem = null;
            var modelCollect = ModelDA.SelectByProductID(productID);
            rcbxModel.DataSource = modelCollect;
            rcbxModel.TextField = "Name";
            rcbxModel.ValueField = "ID";
            rcbxModel.DataBind();
        }

        //protected void rcbxProduct_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    IsExitsGroup();

        //    if (!string.IsNullOrEmpty(productcb))
        //    {
        //        Input_rcbxModel(int.Parse(productcb));

        //        literalSeeMore.Text = "<a href='ProductPage.aspx?id=" + productcb + "' target='_blank'></a>";
        //    }
        //    else //not selected product, reset model combobox
        //    {
        //        Input_rcbxModel(-1);
        //    }
        //}

        protected void rcbxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsExitsGroup();

            if (!string.IsNullOrEmpty(productcb))
            {
                Input_rcbxModel(int.Parse(productcb));

                literalSeeMore.Text = "<a href='ProductPage.aspx?id=" + productcb + "' target='_blank'></a>";
            }
            else //not selected product, reset model combobox
            {
                Input_rcbxModel(-1);
            }
        }
    }
}