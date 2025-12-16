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
    public partial class CampaignPage : System.Web.UI.Page
    {

        //Data.Campaign campaign;
        protected int id, idproduct;
        protected string msgerror = "", msg = "", msgProduct = "", msgModel = "";
        protected string productcb;
        protected Campaign campaign;
        protected void Page_Load(object sender, EventArgs e)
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
                            //rcbxProduct.Text = product.Name;
                        }
                        if (!string.IsNullOrEmpty(rcbxProduct.Value.ToString()))
                        {
                            Input_rcbxModel(int.Parse(rcbxProduct.Value.ToString()));
                            rcbxModel.Value = campaign.ModelID.ToString();
                        }
                        rcbxstatus.Value = campaign.AdNewStatus;
                        //txtdesc.Text = campaign.Description;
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


        bool ValidateData()
        {
            if (!int.TryParse(Request["id"], out id))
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
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                campaign = CampaignDA.SelectSimpleByID(int.Parse(Request["id"]));
                if (campaign != null)
                {
                    if (ValidateData())
                    {
                        CampaignDA.Update(campaign);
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

        void IsExitsGroup()
        {
            if (!string.IsNullOrEmpty(rcbxProduct.Value.ToString()))
            {
                productcb = rcbxProduct.Value.ToString();
                var product = ProductDA.SelectByID(int.Parse(productcb));
                if (product != null)
                {
                    //if (product.GroupID == null)
                    //{
                    //    literalInsertGroup.Text = "This product is not Group <a class='showdialog3' href='/Popup/Pop-upModel.aspx' target='_blank'>Insert Group</a><br />";
                    //}
                    //else
                    //{
                    //    literalInsertGroup.Text = "";
                    //    literalSeeMore.Text = "<a href='ProductPage.aspx?id=" + rcbxProduct.Value.ToString() + "' target='_blank'></a>";
                    //}

                }
            }
        }

        //void IsExitsBrand()
        //{
        //    if (!string.IsNullOrEmpty(productcb))
        //    {
        //        rcbxProduct.SelectedValue = productcb;
        //        var brand = BrandDA.SelectByProductID(int.Parse(productcb));
        //        if (brand.Count == 0)
        //        {
        //            literalInsertBrand.Text = "This product is not Brand <a href='BrandPage.aspx' target='_blank'>Insert Brand</a><br />";
        //        }
        //        else
        //        {
        //            literalInsertBrand.Text = "";
        //        }
        //    }
        //}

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

        protected void rcbxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsExitsGroup();
            // IsExitsBrand();

            if (!string.IsNullOrEmpty(rcbxProduct.Value.ToString()))
            {
                Input_rcbxModel(int.Parse(rcbxProduct.Value.ToString()));

                //literalSeeMore.Text = "<a href='ProductPage.aspx?id=" + productcb + "' target='_blank'></a>";
            }
            else //not selected product, reset model combobox
            {
                Input_rcbxModel(-1);
            }
        }

        //protected void Button1_Click(object sender, EventArgs e) //cập nhật stardate và enddate của danh sách campaign theo datebannerrun 
        //{
        //    CampaignCollection campaignCollection = CampaignDA.SelectAll();
        //    if (campaignCollection.Count > 0)
        //    {
        //        using (AdMonitorDataContext context = new AdMonitorDataContext())
        //        {
        //            foreach (Campaign camp in campaignCollection)
        //            {
        //                BannerCollection bannerCollect = BannerDA.SelectByCampaignID(Convert.ToInt32(camp.ID));
        //                if (bannerCollect.Count > 0)
        //                {
        //                    var queryFirst = (from item in context.Campaigns
        //                                      join itembanner in context.Banners on item.ID equals itembanner.CampaignID
        //                                      join itemdatebannerrun in context.DateBannerRuns on itembanner.ID equals itemdatebannerrun.BannerID
        //                                      where item.ID == camp.ID && item.IsDeleted != true
        //                                      orderby itemdatebannerrun.Date ascending
        //                                      select itemdatebannerrun).First();

        //                    var queryLast = (from item in context.Campaigns
        //                                     join itembanner in context.Banners on item.ID equals itembanner.CampaignID
        //                                     join itemdatebannerrun in context.DateBannerRuns on itembanner.ID equals itemdatebannerrun.BannerID
        //                                     where item.ID == camp.ID && item.IsDeleted != true
        //                                     orderby itemdatebannerrun.Date descending
        //                                     select itemdatebannerrun).First();

        //                    DateBannerRun dbrStartDay = queryFirst;
        //                    DateBannerRun dbrEndDay = queryLast;
        //                    Campaign campaignTemp = CampaignDA.SelectByID(camp.ID);
        //                    campaignTemp.StartDate = dbrStartDay.Date;
        //                    campaignTemp.EndDate = dbrEndDay.Date;
        //                    CampaignDA.Update(campaignTemp);
        //                }
        //            }
        //        }
        //    }
        //}

        //protected DateTime? SetShippedDate(GridItem item)
        //{
        //    if (item.OwnerTableView.GetColumn("StartDate").CurrentFilterValue == string.Empty)
        //    {
        //        return new DateTime?();
        //    }
        //    else
        //    {
        //        DateTime d = DateTime.Parse(item.OwnerTableView.GetColumn("StartDate").CurrentFilterValue);
        //        return d;
        //    }
        //}
    }
}