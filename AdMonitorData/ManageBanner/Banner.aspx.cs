using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.IO;
using System.Security.Cryptography;
using System.Net;
using HtmlAgilityPack;

namespace AdMonitorData
{
    public partial class Banner : System.Web.UI.Page
    {
        protected BannerCollection bannerCollect;
        protected int flag = 0;
        protected Data.Banner banner;
        protected string user;
        protected Data.Banner banneritem;
        protected int id;
        protected string msgerror = "", msg = "";
        protected string campaigncb, positioncb;


        protected void Page_Load(object sender, EventArgs e)
        {
            //rGrid.EnableRowsCache = false;
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
            string script3 = "$(document).ready(function () { $(\".showcampaignpage\").each(function () {$(this).fancybox({'width': '85%','height': '70%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script3", script3, true);
            txtExpand.Text = "1";
            txtExpand.Visible = false;
            //campaigncb = rcbxCampaign.SelectedValue;
            //positioncb = rcbxPosition.Value.ToString();
            InputDataDropCampaign();
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                if (int.TryParse(Request["id"], out id))
                {
                    banner = BannerDA.SelectByID(id);
                    banner.Source = (banner.Source);
                    //StreamWriter wrt = new StreamWriter("D:\\Temp Checksum\\checksum.txt", true);
                    //wrt.WriteLine(checksum+"\r\n");
                    //wrt.Close();
                    //StreamWriter StreamW = new StreamWriter("D:\\temp\\checksum.txt");
                    //StreamW.Write(checksum);
                    //StreamW.Write("--");
                    //StreamW.Close();

                    InputGridView();
                }
            }

            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        banner = BannerDA.SelectByID(id);
                        banner.Source = (banner.Source);

                        InputDataDropPosition();
                        if (banner != null)
                        {
                            if (banner.CampaignID > 0)
                            {
                                rcbxCampaign.Value = banner.CampaignID.ToString();
                                Campaign campaign = CampaignDA.SelectByID(Convert.ToInt32(banner.CampaignID));
                                rcbxCampaign.Text = campaign.Name;
                            }
                            if (banner.PositionID > 0)
                            {
                                rcbxPosition.SelectedItem.ValueString = banner.PositionID.ToString();
                                Position position = PositionDA.SelectByID(Convert.ToInt32(banner.PositionID));
                                rcbxPosition.Text = position.Name;
                            }
                            LiteralCampaign.Text = "<a class='showcampaignpage' href='/Popup/Pop-upCampaign.aspx?popup=campaign' target=\"_blank\">Add new campaign</a>";
                            if (banner.IsRichBanner == true)
                            {
                                cbxRichBanner.Checked = true;
                            }
                            if (banner.IsRichBanner == false)
                            {
                                cbxRichBanner.Checked = false;
                            }
                        }
                        else
                        {
                            //banner null
                        }
                    }
                }
            }
            else
            {
                if (banner.Page.SiteID == 3)
                {
                    txtExpand.Visible = true;
                }
            }
        }

        void InputDataDropPosition()
        {
            if (banner != null)
            {
                var page = PageDA.SelectByID(banner.PageID.Value);
                var positioncollect = PositionDA.SelectByTypePageID(page.TypePageID.Value);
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
        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxCampaign"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(campaigncb))
        //        {
        //            rcbxCampaign.Value.ToString() = campaigncb;
        //        }
        //    }
        //    if (Request["ctl00$MainContent$rcbxPosition"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(positioncb))
        //        {
        //            rcbxPosition.Value.ToString() = positioncb;
        //        }
        //    }
        //}

        void InputGridView()
        {
            if (banner != null)
            {
                bannerCollect = BannerDA.SelectByChecksum(banner.Checksum);
                rGrid.DataSource = bannerCollect;
                rGrid.DataBind();
            }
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
            float rate = 1;
            if (!float.TryParse(txtExpand.Text, out rate))
            {
                msgerror = "Error! You must enter the rate of expand!";
                return false;
            }
            banner.CampaignID = int.Parse(rcbxCampaign.Value.ToString());
            banner.PositionID = int.Parse(rcbxPosition.Value.ToString());
            banner.IsRichBanner = cbxRichBanner.Checked;
            banner.Status = int.Parse(rcbxBannerstatus.Value.ToString());
            banner.ModifyDate = DateTime.Now;
            banner.ExpandRatio = Math.Round(rate, 2);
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
                        for (int i = 0; i < bannerCollect.Count();++i )
                        {
                            banneritem = BannerDA.SelectByID(bannerCollect[i].ID);
                            if (banneritem.X > 0 || banneritem.Y > 0 || banneritem.Width > 0 || banneritem.Height > 0)
                            {
                                banneritem.CampaignID = banner.CampaignID;
                                banneritem.UserName = user;
                                BannerDA.Update(banneritem);
                            }
                        }
                        InputGridView();
                        campaign = CampaignDA.SelectByID(banner.CampaignID.Value);
                        if (campaign.StartDate == null)
                        {
                            //var banneroldest = DateBannerRunDA.SelectOldestByBannerID(banner.ID);
                            //campaign.StartDate = banneroldest.Date;
                            DateBannerRun dbrStartDate = DateBannerRunDA.GetStartDayCampaignOfBanner(Convert.ToInt32(campaign.ID));
                            DateBannerRun dbrEndDate = DateBannerRunDA.GetEndDayCampaignOfBanner(Convert.ToInt32(campaign.ID));
                            campaign.StartDate = dbrStartDate.Date;
                            campaign.EndDate = dbrEndDate.Date;
                            CampaignDA.Update(campaign);
                        }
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

        protected void editbutton_Click(object sender, EventArgs e)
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
                            banner.ModifyUser = user;
                        }
                        BannerDA.Update(banner);
                        msg = "Update successful!";
                        campaign = CampaignDA.SelectByID(banner.CampaignID.Value);
                        if (campaign.StartDate == null)
                        {
                            var banneroldest = DateBannerRunDA.SelectOldestByBannerID(banner.ID);
                            campaign.StartDate = banneroldest.Date;
                            CampaignDA.Update(campaign);
                        }
                        InputGridView();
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

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            LinkButton Lnk = (LinkButton)sender;
            int id = int.Parse(Lnk.CommandArgument);
            banner = BannerDA.SelectByID(id);
            banner.IsDeleted = true;
            BannerDA.Update(banner);
            msg = "Banner deleted";
            InputGridView();
        }

        //protected void rGrid_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = e.NewPageIndex;
        //    InputGridView();
        //    rGrid.DataBind();
        //}

 
        //protected void rGrid_PageSizeChanged(object sender, Telerik.Web.UI.GridPageSizeChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = 0;
        //    InputGridView();
        //    rGrid.DataBind();
        //}

        protected string ReplaceSource(string str)
        {
            string str1 = str.Replace("mekongmedia.com.vn", "vietdev.vn");
            return str1;
        }

        protected void rcbxCampaign_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idcampaign = id;
            if (!string.IsNullOrEmpty(campaigncb))
            {
                idcampaign = int.Parse(campaigncb);
                rcbxCampaign.SelectedItem.ValueString = campaigncb;
            }
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                if (int.TryParse(Request["id"], out id))
                {
                    banner = BannerDA.SelectByID(id);
                    LiteralCampaign.Text = "<a class=\"showcampaignpage\" href='/Popup/Pop-upCampaign.aspx?id=" + idcampaign + "&popup=campaign' target=\"_blank\">Edit campaign</a>";
                }
            }
        }

        protected void rcbxPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            rcbxCampaign.SelectedItem.ValueString = campaigncb;
            long positionID;
            if (long.TryParse(rcbxPosition.Value.ToString(), out positionID))
            {
                Position position = PositionDA.SelectByID(positionID);
                if (position != null && position.SiteID == 3) // chỉ xét trên trang dân trí
                {
                    string postionSize = position.Size;
                    postionSize = position.Size.Replace(" expand ", " ");
                    postionSize = postionSize.Replace(" x ", " ");
                    postionSize = postionSize.Replace("x", " ");
                    string[] arrSize = postionSize.Split(' ');
                    //for (int i = 0; i < arrSize.Length; i+=2)
                    //{
                    int width, height;
                    float rate = 1;
                    if (banner.ExpandRatio != null)
                    {
                        rate = (float)banner.ExpandRatio;
                    }
                    if (int.TryParse(arrSize[0], out width) && int.TryParse(arrSize[1], out height))
                    {
                        if (banner.Width != null && banner.Height != null)
                        {
                            rate = (float)Math.Round((float)(banner.Width * banner.Height) / (width * height), 2);
                        }
                    }
                    //}
                    ShowBannerExpand.Text = "Banner Expand  ";
                    txtExpand.Visible = true;
                    txtExpand.Text = rate.ToString();
                }
            }
        }


    }
}