using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData.Popup
{
    public partial class Pop_upAddCampaignBanner : System.Web.UI.Page
    {
        protected BannerCollection bannerCollect;
        protected int flag = 0;
        protected Data.Banner banner;
        protected Data.Campaign campaign;
        protected string user;
        protected Data.Banner banneritem;
        protected int id;
        protected string msgerror = "", msg = "";
        protected string campaigncb, positioncb;

        protected void Page_Load(object sender, EventArgs e)
        {
            txtExpand.Visible = false;
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                if (int.TryParse(Request["id"], out id))
                {
                    banner = BannerDA.SelectByID(id);
                    InputDataDropPosition();
                    if (banner.PositionID > 0)
                    {
                        rcbxPosition.Value = banner.Position.ID;
                        rcbxPosition.Text = banner.Position.Name;
                    }
                }
            }
            InputDataDropCampaign();
            InputData_rcbxProduct();
            if (!IsPostBack)
            {
            }
            else
            {
                
            }
        }

        void InputDataDropPosition()
        {
            if (banner != null)
            {
                var page = PageDA.SelectByID(banner.PageID.Value);
                var positioncollect = PositionDA.SelectByPageID(page.ID);
                rcbxPosition.DataSource = positioncollect;
                rcbxPosition.ValueField = "ID";
                rcbxPosition.TextField = "Name";
                rcbxPosition.DataBind();
            }
        }

        void InputDataDropCampaign()
        {
            var sitecollect = CampaignDA.SelectAll();
            rcbxCampaign.DataSource = sitecollect;
            rcbxCampaign.ValueField = "ID";
            rcbxCampaign.TextField = "Name";
            rcbxCampaign.DataBind();
        }

        bool ValidateData()
        {
            banner.IsDeleted = false;
            if (rcbxCampaign.Value == null)
            {
                msgerror = "Error! You must enter the name of campaign or campaign not exist!";
                return false;
            }
            if (rcbxPosition.Value == null)
            {
                msgerror = "Error! You must enter the name of position or position not exist!";
                return false;
            }
            //float rate = 1;
            //if (!float.TryParse(txtExpand.Text, out rate))
            //{
            //    msgerror = "Error! You must enter the rate of expand!";
            //    return false;
            //}
            banner.CampaignID = int.Parse(rcbxCampaign.Value.ToString());
            banner.PositionID = int.Parse(rcbxPosition.Value.ToString());
            banner.IsRichBanner = cbxRichBanner.Checked;
            banner.Status = int.Parse(rcbxBannerstatus.Value.ToString());
            banner.ModifyDate = DateTime.Now;
            //banner.ExpandRatio = Math.Round(rate, 2);
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                banner = BannerDA.SelectBySimpleID(int.Parse(Request["id"]));
                Campaign campaign;

                if (banner != null)
                {
                    if (ValidateData())
                    {
                        if (Session["Userlogin"] != null)
                        {
                            user = Session["Userlogin"].ToString();
                            banner.UserName = user;
                        }
                        BannerDA.Update(banner);
                        msg = "Add campaign for banner successful!";
                        var bannerCollect = BannerDA.SelectByChecksum(banner.Checksum);
                        for (int i = 0; i < bannerCollect.Count(); ++i)
                        {
                            banneritem = BannerDA.SelectByID(bannerCollect[i].ID);
                            if (banneritem.X > 0 || banneritem.Y > 0 || banneritem.Width > 0 || banneritem.Height > 0)
                            {
                                banneritem.CampaignID = banner.CampaignID;
                                banneritem.Status = banner.Status;
                                banneritem.IsRichBanner = banner.IsRichBanner;
                                banneritem.UserName = user;
                                BannerDA.Update(banneritem);
                            }
                        }
                        campaign = CampaignDA.SelectByID(banner.CampaignID.Value);
                        if (campaign.StartDate == null)
                        {
                            DateBannerRun dbrStartDate = DateBannerRunDA.GetStartDayCampaignOfBanner(Convert.ToInt32(campaign.ID));
                            DateBannerRun dbrEndDate = DateBannerRunDA.GetEndDayCampaignOfBanner(Convert.ToInt32(campaign.ID));
                            campaign.StartDate = dbrStartDate.Date;
                            campaign.EndDate = dbrEndDate.Date;
                            CampaignDA.Update(campaign);
                        }
                        //AdMonitorData.AddCampaignPage.SiteID = PageDA.SelectByID(banner.PageID.Value).SiteID.Value;
                        //AdMonitorData.AddCampaignPage.PageID = banner.PageID.Value;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "this.parent.location.reload();", true);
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

        protected void rcbxCampaign_SelectedIndexChanged(object sender, EventArgs e)
        {
            LiteralCampaign.Text = "<a class=\"showcampaignpage\" href='/ManageCampaign/CampaignPage.aspx?id=" + rcbxCampaign.Value.ToString() +
                "&popup=campaign' target=\"_blank\">Edit campaign</a>";
        }
        //protected void rcbxPosition_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //rcbxCampaign.SelectedItem.ValueString = campaigncb;
        //long positionID = 0;
        //if (long.TryParse(rcbxPosition.Value.ToString(), out positionID))
        //{
        //    Position position = PositionDA.SelectByID(positionID);
        //    if (position != null && position.SiteID == 3) // chỉ xét trên trang dân trí
        //    {
        //        string postionSize = position.Size;
        //        postionSize = position.Size.Replace(" expand ", " ");
        //        postionSize = postionSize.Replace(" x ", " ");
        //        postionSize = postionSize.Replace("x", " ");
        //        string[] arrSize = postionSize.Split(' ');
        //        //for (int i = 0; i < arrSize.Length; i+=2)
        //        //{
        //        int width, height;
        //        float rate = 1;
        //        if (banner.ExpandRatio != null)
        //        {
        //            rate = (float)banner.ExpandRatio;
        //        }
        //        if (int.TryParse(arrSize[0], out width) && int.TryParse(arrSize[1], out height))
        //        {
        //            if (banner.Width != null && banner.Height != null)
        //            {
        //                rate = (float)Math.Round((float)(banner.Width * banner.Height) / (width * height), 2);
        //            }
        //        }
        //        //}
        //        ShowBannerExpand.Text = "Banner Expand  ";
        //        txtExpand.Visible = true;
        //        txtExpand.Text = rate.ToString();
        //    }
        //}
        //}
        //------------------Proccess add new campaign--------------------------------------------

        void InputData_rcbxProduct()
        {
            //var productcollect = ProductDA.SelectAllByBrandAvertiser();
            var productcollect = ProductDA.SelectAll();
            rcbxProduct.DataSource = productcollect;
            rcbxProduct.ValueField = "ID";
            rcbxProduct.TextField = "Name";
            rcbxProduct.DataBind();
        }

        void Input_Data_rcbxBrand(long productID)
        {
            BrandCollection brandcollect = BrandDA.SelectByProductID(productID);
            rcbxBrand.DataSource = brandcollect;
            rcbxBrand.ValueField = "ID";
            rcbxBrand.TextField = "Name";
            rcbxBrand.DataBind();
        }

        void Input_rcbxModel(long brandID)
        {
            rcbxModel.Items.Clear();
            rcbxModel.Text = null;
            rcbxModel.Value = null;
            var modelCollect = ModelDA.SelectByBrandID(brandID);
            rcbxModel.DataSource = modelCollect;
            rcbxModel.TextField = "Name";
            rcbxModel.ValueField = "ID";
            rcbxModel.DataBind();
        }
        bool ValidateDataAddCampaign()
        {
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
            if (rcbxstatus.Value == null)
            {
                campaign.AdNewStatus = "";
            }
            else
            {
                campaign.AdNewStatus = rcbxstatus.Value.ToString();
            }
            campaign.Description = txtdesc.Text;
            if (campaign.EndDate == null)
            {
                campaign.EndDate = DateTime.Now;
            }
            campaign.IsDeleted = false;
            return true;
        }
        protected void rcbxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Input_Data_rcbxBrand(long.Parse(rcbxProduct.Value.ToString()));
            
        }

        protected void btnAddNewCampaign_Click(object sender, EventArgs e)
        {
            campaign = new Data.Campaign();
            campaign.ID = 1;
            if (ValidateDataAddCampaign())
            {
                campaign.DateMonitor = DateTime.Now;
                CampaignDA.Insert(campaign);
                msg = "Add new campaign successful!";
            }
            else
            {
                //error
            }

        }

        protected void rcbxBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            Input_rcbxModel(long.Parse(rcbxBrand.Value.ToString()));
        }
    }
}