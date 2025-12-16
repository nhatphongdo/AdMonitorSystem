using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class FixDataErrorPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnFixPosition_Click(object sender, EventArgs e)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var positionCollect = from item in context.Positions
                                  where item.Share != null && item.IsDeleted != true
                                  orderby item.Name, item.Share, item.Size, item.SiteID, item.TypePageID
                                  select item;
            if (positionCollect.Count() > 0)
            {
                //grid.DataSource = positionCollect;
                //grid.DataBind();
                //return;
                var positionCollect2 = positionCollect.ToList();
                for (int i = 0; i < positionCollect2.Count(); )
                {
                    var item = positionCollect2[i];
                    for(int j = i + 1; j < positionCollect2.Count(); j++ )
                    {
                        if (j > positionCollect.Count() - 2)
                        {
                            return;
                        }
                        Position itemrun = positionCollect2[j];
                        if (string.Compare(item.Name, itemrun.Name, true) != 0 || item.TypePageID != itemrun.TypePageID || item.SiteID != itemrun.SiteID || item.Share != itemrun.Share || item.Size != itemrun.Size)
                        {
                            i = j;
                            break;
                        }
                        if (item.ID != itemrun.ID) // cung ten khac ID
                        {
                            if (item.TypePageID == itemrun.TypePageID && item.SiteID == itemrun.SiteID && item.Share == itemrun.Share && item.Size == itemrun.Size)
                            {
                                //lay danh sach banner cua position trung
                                var bannerCollect = from banner in context.Banners
                                                    where banner.PositionID == itemrun.ID && banner.IsDeleted != true
                                                    select banner;
                                var bnc = bannerCollect.ToList();
                                if (bannerCollect.Count() > 0)
                                {
                                    foreach (var bn in bnc)
                                    {
                                        Data.Banner bnr = new Data.Banner();
                                        bnr = BannerDA.SelectBySimpleID(bn.ID);
                                        if (bnr != null)
                                        {
                                            bnr.PositionID = item.ID;
                                            BannerDA.Update(bnr);
                                        }
                                    }
                                }
                                //cap nhat position price 
                                PositionPriceCollection positionrunPriceCollect = PositionPriceDA.SelectByPositionID(itemrun.ID);
                                if (positionrunPriceCollect.Count() > 0)
                                {
                                    foreach (var itemprice in positionrunPriceCollect)// duyet danh sach gia cua position sau
                                    {
                                        PositionPrice price = PositionPriceDA.SelectByIDFixData(itemprice.ID);
                                        price.PositionID = item.ID;
                                        PositionPriceDA.Update(price);
                                    }
                                }
                                Position premove = PositionDA.SelectByID(itemrun.ID);
                                if (premove != null)
                                {
                                    premove.IsDeleted = true;
                                    PositionDA.Update(premove);
                                }
                            }
                        }
                    }
                }
            }

        }

        protected void btnFixModel_Click(object sender, EventArgs e)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var campaigns = from campaign in context.Campaigns
                            where campaign.Model.Name == "KHONG XAC DINH" || campaign.Model.Name == "No Brand"
                            && campaign.IsDeleted != true
                         select campaign;
            if (campaigns.Count() > 0)
            {
                foreach (var item in campaigns)
                {
                    Model model = ModelDA.SelectByID(item.ModelID.Value);
                    Campaign camp = CampaignDA.SelectSimpleByID(item.ID);
                    if (camp != null)
                    {
                        camp.ModelID = 15857;
                        camp.Description = "Model Old: " + item.Model.Name;
                        CampaignDA.Update(camp);    
                    }
                }
            }
            var models = from model in context.Models
                         join campaign in context.Campaigns on model.ID equals campaign.ModelID
                         where model.Name == "KHONG XAC DINH" || model.Name == "No Brand"
                        && model.IsDeleted != true
                         select model;
            if (models.Count() > 0)
            {
                foreach (var model in models)
                {
                    Model md1 = ModelDA.SelectByID(model.ID);
                    md1.IsDeleted = true;
                    ModelDA.Update(md1);
                }
            }
            grid.DataSource = campaigns;
            grid.DataBind();
        }

        protected void btnFixCampaign_Click(object sender, EventArgs e)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var campaigns = from campaign in context.Campaigns
                            where campaign.Name == "" || campaign.Name == " "
                            select campaign;
            if (campaigns.Count() > 0)
            {
                foreach (var item in campaigns)
                {
                    Campaign cp = CampaignDA.SelectByID(item.ID);
                    CampaignDA.Delete(cp);
                }
            }
            grid.DataSource = campaigns;
            grid.DataBind();
        }

        protected void btnAddAdvertiser_Click(object sender, EventArgs e)
        {
            AdMonitorDataContext context = new AdMonitorDataContext();
            var models = from model in context.Models
                         where model.CreateDate == new DateTime(2011, 12, 31) && model.Brand.AdvertiserID  == null
                         select model;
            if (models.Count() > 0)
            {
                foreach (var model in models)
                {
                    Advertiser adv = new Advertiser();
                    adv.Name = model.Name.Replace("MODEL", "ADVERTISER");
                    adv.IsDeleted = false;
                     long advID = AdvertiserDA.Insert(adv);
                     Brand brand = BrandDA.SelectSimpleByID(model.BrandID.Value);
                    if (brand != null)
                    {
                        brand.AdvertiserID = int.Parse(advID.ToString());
                        BrandDA.Update(brand);
                    }
                }
            }
        }
    }
}