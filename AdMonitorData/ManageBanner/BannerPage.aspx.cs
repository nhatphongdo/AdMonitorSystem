using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Net;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Web.Mail;
namespace AdMonitorData
{
    public partial class BannerPage : System.Web.UI.Page
    {
        Data.Banner banner;
        protected BannerCollection bannerCollect;
        protected PageCollection pageCollect;
        protected SiteCollection siteCollect;
        protected PositionCollection positionCollect;
        protected int bannerNotCampaign, bannerAddCampaign_ToDay, bannerAddCampaign_Yesterday, bannerAddCampaign_ThisWeek;
        protected int bannerAddCampaign_ThisMonth, bannerAddCampaign_LastMonth, bannerAddCampaign_Last3Month, newCampaignToday;
        protected int newBannerToday;
        protected int pageID;
        protected string msgerror = "", msg = "";
        protected string sitecb = "", idpage = "", idposition;
        protected int flag = 0;
        protected int bannertuan1, bannertuan2, bannertuan3, countAllBanner;
        protected DateTime date;

        protected void Page_Load(object sender, EventArgs e)
        {

            //string strIp;
            //strIp = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            //if (strIp == null)
            //{
            //    strIp = Request.ServerVariables["REMOTE_ADDR"];
            //}
            newBannerToday = BannerDA.CountNewBannerToday();
            newCampaignToday = CampaignDA.CountNewCampaignToDay();
            bannerNotCampaign = BannerDA.CountBannerNotAddCampaignOrPosition();
            bannerAddCampaign_ToDay = BannerDA.CountBannerAddCampaignToDay();
            bannerAddCampaign_Yesterday = BannerDA.CountBannerAddCampaign_Yesterday();
            bannerAddCampaign_ThisWeek = BannerDA.CountBannerAddCampaign_ThisWeek();
            bannerAddCampaign_ThisMonth = BannerDA.CountBannerAddCampaign_ThisMonth();
            bannerAddCampaign_LastMonth = BannerDA.CountBannerAddCampaign_LastMonth();
            bannerAddCampaign_Last3Month = BannerDA.CountBannerAddCampaign_Last3Month();

            bannertuan1 = BannerDA.CountBannerAddCampaignByWeek(1);
            bannertuan2 = BannerDA.CountBannerAddCampaignByWeek(2);
            bannertuan3 = BannerDA.CountBannerAddCampaignByWeek(3);

            countAllBanner = (bannertuan1 + bannertuan2 + bannertuan3) / 3;
            if (countAllBanner > 0)
            {
                float n = (float)bannerNotCampaign / (float)countAllBanner;
                date = DateTime.Now.AddDays((n * 7) + 1);
            }
            if (!string.IsNullOrEmpty(Label1.Text))
            {
                int.TryParse(Label1.Text, out flag);
            }

            //sitecb = rcbxSite.Value.ToString();
            Input_rcbxSite();
            //idpage = rcbxPage.Value.ToString();
            //idposition = rcbxPosition.Value.ToString();
            if (!IsPostBack)
            {
                InputGridView();
            }
            else
            {
                if (!string.IsNullOrEmpty(sitecb))
                {
                    rcbxSite.Value = sitecb;
                }
            }
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);
        }

        protected string EditPosition(string id, string campaign, string position)
        {
            if (string.IsNullOrEmpty(campaign) && string.IsNullOrEmpty(position))
            {
                return "";
            }
            if (!string.IsNullOrEmpty(position) && !string.IsNullOrEmpty(campaign))
            {
                return position;
            }
            if (!string.IsNullOrEmpty(position) && string.IsNullOrEmpty(campaign))
            {
                return position;
            }
            var banner = BannerDA.SelectByID(long.Parse(id));
            if (banner == null)
            {
                return "";
            }
            var listPosition = PositionDA.SelectByPageID(banner.PageID.Value);
            if (listPosition.Count == 0)
            {
                return "Not found positions!";
            }
            StringBuilder result = new StringBuilder("<select id='postion" + id + "' onchange='updatePosition(this, \"" + id + "\", \"result" + id + "\")' >");
            result.Append("<option value=''>Select position</option>");
            foreach (var item in listPosition)
            {
                result.Append("<option value='");
                result.Append(item.ID.ToString());
                result.Append("'>");
                result.Append(item.Name);
                result.Append("</option>");
            }
            result.Append("</select>");

            return result.ToString();
        }

        void Input_rcbxSite()
        {
            siteCollect = SiteDA.SelectAll();
            rcbxSite.DataSource = siteCollect;
            rcbxSite.TextField = "Name";
            rcbxSite.ValueField = "ID";
            rcbxSite.DataBind();
        }
        void Input_rcbxPage(int siteID)
        {
            pageCollect = PageDA.SelectBySiteID(siteID);
            rcbxPage.DataSource = pageCollect;
            rcbxPage.TextField = "Name";
            rcbxPage.ValueField = "ID";
            rcbxPage.DataBind();
        }

        void Input_rcbxPosition(int pageID)
        {
            positionCollect = PositionDA.SelectByPageID(pageID);
            rcbxPosition.DataSource = positionCollect;
            rcbxPosition.TextField = "Name";
            rcbxPosition.ValueField = "ID";
            rcbxPosition.DataBind();
        }

        void InputGridView()
        {
            DateBannerRun datebannerrun = DateBannerRunDA.SelectDateNew();
            DateTime date = datebannerrun.Date.Value;
            bannerCollect = BannerDA.SelectByPageIDNewDateNotCampaign();
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int pageid)
        {
            bannerCollect = BannerDA.SelectByPageIDNewDateNotCampaignOrPosition(pageid);
            //if (bannerCollect.Count == 0)
            //{
            //    bannerCollect = BannerDA.SelectByPageID(pageid);
            //}
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int pageid, int positionid)
        {
            bannerCollect = BannerDA.SelectByPageIDAndPositionID(pageid, positionid);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            LinkButton Lnk = (LinkButton)sender;
            int id = int.Parse(Lnk.CommandArgument);
            banner = BannerDA.SelectByID(id);
            banner.IsDeleted = true;
            BannerDA.Update(banner);
            msg = "Banner deleted";
            ResetGridviewData();
        }

        protected void gridviewdata_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("MyCustomCommand"))
            {
                GridViewRow clickedRow = ((LinkButton)e.CommandSource).NamingContainer as GridViewRow;
                Label lblID = (Label)clickedRow.FindControl("LinkButton1");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(idposition))
            {
                bannerCollect = BannerDA.SelectByPageIDAndPositionID(int.Parse(rcbxPage.Value.ToString()), int.Parse(idposition));
                Label1.Text = "4";
            } else if (!string.IsNullOrEmpty(idpage))
            {
                bannerCollect = BannerDA.SelectByPageIDWithAllBanner(int.Parse(rcbxPage.Value.ToString()));
                Label1.Text = "1";
            }
            else
            {
                bannerCollect = BannerDA.SelectByPageIDWithAllBanner(0);
                Label1.Text = "2";
            }
            //rGrid.PageIndex = 0;
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        //protected void rcbxSite_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    literalShowLink.Text = "";
        //    rcbxPage.SelectedItem = null;
        //    rcbxPosition.SelectedItem = null;
        //    //rcbxPosition.DataSource = null;
        //    Input_rcbxPage(int.Parse(sitecb));
        //    if (rcbxPage.Items.Count > 0)
        //    {
        //        InputGridView(int.Parse(rcbxPage.Items[0].Value.ToString()));
        //        idpage = rcbxPage.Items[0].Value.ToString();
        //        rcbxPage.Value = idpage;
        //        AdMonitorData.Data.Page page = PageDA.SelectByID(int.Parse(rcbxPage.Items[0].Value.ToString()));
        //        ResetGridviewData();
        //        if (page != null)
        //        {
        //            literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
        //        }
        //        Input_rcbxPosition(page.ID);
        //    }
        //    else
        //    {
        //        InputGridView(0);
        //    }
        //    //rGrid.CurrentPageIndex = 0;
        //    rGrid.DataBind();
        //    //  Label1.Text = "";
        //}

        //protected void rcbxPage_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    sitecb = rcbxSite.SelectedValue;
        //    int pageID = int.Parse(rcbxPage.SelectedValue);
        //    AdMonitorData.Data.Page page = PageDA.SelectByID(pageID);
        //    if (page != null)
        //    {
        //        literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
        //    }
        //    rcbxPosition.ClearSelection();
        //    Input_rcbxPosition(page.ID);
        //    ResetGridviewData();
        //    rGrid.CurrentPageIndex = 0;
        //    rGrid.DataBind();
        //}

        //protected void rcbxPosition_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    sitecb = rcbxSite.SelectedValue;
        //    idpage = rcbxPage.Value;
        //    idposition = rcbxPosition.SelectedValue;
        //    ResetGridviewData();
        //    rGrid.PageIndex = 1;
        //    rGrid.DataBind();
        //}

        protected void ResetGridviewData()
        {
            if (flag == 1) // load banner theo page
            {
                if (!string.IsNullOrEmpty(rcbxPage.Value.ToString()))
                {
                    bannerCollect = BannerDA.SelectByPageIDWithAllBanner(int.Parse(rcbxPage.Value.ToString()));
                    rGrid.DataSource = bannerCollect;
                }
            }
            else if (flag == 2) //load tat ca banner
            {
                bannerCollect = BannerDA.SelectByPageIDWithAllBanner(0);
                rGrid.DataSource = bannerCollect;
            }
            else if (flag == 3) // load banner da add campaign hom nay
            {
                if (string.IsNullOrEmpty(idpage))
                {
                    idpage = "0";
                }
                bannerCollect = BannerDA.SelectByBannerAddedToday(int.Parse(idpage));
                rGrid.DataSource = bannerCollect;
            }
            else if (flag == 4) // load banner theo position
            {
                if (string.IsNullOrEmpty(idposition))
                {
                    idposition = "0";
                }
                bannerCollect = BannerDA.SelectByPageIDAndPositionID(int.Parse(idpage), int.Parse(idposition));
                rGrid.DataSource = bannerCollect;
            }
            else if (flag == 6)// load banner moi vua lay ngay hom qua
            {
                if (string.IsNullOrEmpty(idpage))
                {
                    idpage = "0";
                }
                bannerCollect = BannerDA.SelectByBannerWithPage_Yesterday(int.Parse(idpage));
                rGrid.DataSource = bannerCollect;
            }
            else if (flag == 7)// load banner moi vua lay ngay hom qua
            {
                if (string.IsNullOrEmpty(idpage))
                {
                    idpage = "0";
                }
                InputGridViewNewBannerAfterByDate(int.Parse(idpage));
            }
            else
            {
                if (!string.IsNullOrEmpty(idposition))
                {
                    Input_rcbxPage(int.Parse(rcbxSite.Value.ToString()));
                    rcbxPage.Value = idpage;
                    rcbxPosition.Value = idposition;
                    Input_rcbxPosition(int.Parse(idpage));
                    if (rcbxPage.Items.Count > 0)
                    {
                        InputGridView(int.Parse(idpage));
                    }
                }
                else if (!string.IsNullOrEmpty(idpage))
                {
                    Input_rcbxPage(int.Parse(rcbxSite.Value.ToString()));
                    rcbxPage.Value = idpage;
                    Input_rcbxPosition(int.Parse(idpage));
                    if (rcbxPage.Items.Count > 0)
                    {
                        InputGridView(int.Parse(idpage));
                    }
                }
                else
                {
                    InputGridView();
                }
            }
        }

        //protected void rGrid_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = e.NewPageIndex;
        //    ResetGridviewData();
        //    rGrid.DataBind();
        //}

        //protected void rGrid_PageSizeChanged(object sender, Telerik.Web.UI.GridPageSizeChangedEventArgs e)
        //{
        //    rGrid.CurrentPageIndex = 0;
        //    ResetGridviewData();
        //    rGrid.DataBind();
        //}

        protected void Button2_Click(object sender, EventArgs e)
        {
            InputGridViewBannerAdded_Today();

            Label1.Text = "3";
        }
        void InputGridViewBannerAdded_Today()
        {
            if (string.IsNullOrEmpty(rcbxPage.Value.ToString()))
            {
                idpage = "0";
            }
            bannerCollect = BannerDA.SelectByBannerAddedToday(int.Parse(idpage));
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
            rcbxSite.SelectedItem = null;
            rcbxPage.SelectedItem = null;
            rcbxPosition.SelectedItem = null;
        }

        protected string GetChecksum(string filePath)
        {
            string str;
            try
            {
                var uri = new Uri(filePath);
                var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(filePath);
                var response = webRequestObject.GetResponse();

                // Open data stream
                var webStream = response.GetResponseStream();

                if (!Directory.Exists("D:\\Temp Checksum\\"))
                {
                    Directory.CreateDirectory("D:\\Temp Checksum\\");
                }
                var outputStream = new FileStream("D:\\Temp Checksum\\" + uri.Segments[uri.Segments.Length - 1], FileMode.Create);

                var buffer = new byte[1024];
                var count = webStream.Read(buffer, 0, 1024);
                while (count > 0)
                {
                    outputStream.Write(buffer, 0, count);
                    count = webStream.Read(buffer, 0, 1024);
                }
                str = outputStream.Name;
                // Cleanup
                outputStream.Close();
                webStream.Close();
                response.Close();
            }
            catch
            {
                return "";
            }

            using (FileStream stream = File.OpenRead(str))
            {
                SHA512Managed sha = new SHA512Managed();
                byte[] checksum = sha.ComputeHash(stream);
                return BitConverter.ToString(checksum).Replace("-", String.Empty);
            }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            BannerCollection bncollect = new BannerCollection();
            bncollect = BannerDA.SelectAll();
            if (bncollect.Count > 0)
            {
                foreach (Data.Banner bannerItem in bncollect)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(bannerItem.Source))
                        {
                            Data.Banner bnr = new Data.Banner();
                            bnr = BannerDA.SelectByID(bannerItem.ID);
                            string checksum = GetChecksum(bnr.Source);
                            if (!string.IsNullOrEmpty(checksum))
                            {
                                bnr.Checksum = checksum;
                                BannerDA.Update(bnr);
                            }
                        }
                    }
                    catch { }
                }
            }
        }

        //protected void btnListBannerBefore_Click(object sender, EventArgs e)
        //{
        //    InputGridViewBanner3105(1);
        //    Label1.Text = "4";

        //}

        //protected void btnListBannerAfter_Click(object sender, EventArgs e)
        //{
        //    InputGridViewBanner3105(0);
        //    Label1.Text = "5";
        //}

        //void InputGridViewBanner3105(int index)
        //{
        //    DateBannerRun datebannerrun = DateBannerRunDA.SelectDateNew();
        //    DateTime date = datebannerrun.Date.Value;
        //    bannerCollect = BannerDA.SelectByBanner3105(index);
        //    rGrid.DataSource = bannerCollect;
        //    rGrid.DataBind();
        //    rcbxSite.ClearSelection();
        //    rcbxPage.ClearSelection();
        //}

        protected void btnNewBannerYesterday_Click(object sender, EventArgs e)
        {
            InputGridViewNewBannerYesterday(0);
            Label1.Text = "6";
        }

        void InputGridViewNewBannerYesterday(int index)
        {
            bannerCollect = BannerDA.SelectByNewBannerYesterday();
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
            rcbxSite.SelectedItem = null;
            rcbxPage.SelectedItem = null;
            rcbxPosition.SelectedItem = null;
        }

        protected void viewbutton_Click(object sender, EventArgs e)
        {
            InputGridViewNewBannerAfterByDate(0);
            Label1.Text = "7";
        }

        void InputGridViewNewBannerAfterByDate(int pageid)
        {
            DateTime afterdate = DateTime.ParseExact(txtselectday.Text, "d/M/yyyy", null);
            var bannerCollect = BannerDA.SelectByBannerAfterByDate(afterdate,pageid);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
            //rcbxSite.ClearSelection();
            //rcbxPage.ClearSelection();
            //rcbxPosition.ClearSelection();
        }


        //protected void Button3_Click(object sender, EventArgs e)
        //{
        //    Int32 Decimal = 10;

        //    Int32 BinaryHolder;
        //    char[] BinaryArray;
        //    string BinaryResult = "";
        //    while (Decimal > 0)
        //    {
        //        BinaryHolder = Decimal % 2;
        //        BinaryResult += BinaryHolder;
        //        Decimal = Decimal / 2;
        //    }
        //    // The algoritm gives us the binary number in reverse order (mirrored)
        //    // We store it in an array so that we can reverse it back to normal
        //    BinaryArray = BinaryResult.ToCharArray();
        //    Array.Reverse(BinaryArray);
        //    BinaryResult = new string(BinaryArray);
        //    int t;
        //    t = 10 & 4;
        //}
        protected string ReplaceSource(string str)
        {
            string str1 = str.Replace("mekongmedia.com.vn", "vietdev.vn");
            return str1;
        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            literalShowLink.Text = "";
            rcbxPage.SelectedItem = null;
            rcbxPosition.SelectedItem = null;
            //rcbxPosition.DataSource = null;
            Input_rcbxPage(int.Parse(rcbxSite.Value.ToString()));
            if (rcbxPage.Items.Count > 0)
            {
                InputGridView(int.Parse(rcbxPage.Items[0].Value.ToString()));
                idpage = rcbxPage.Items[0].Value.ToString();
                rcbxPage.Value = idpage;
                AdMonitorData.Data.Page page = PageDA.SelectByID(int.Parse(rcbxPage.Items[0].Value.ToString()));
                ResetGridviewData();
                if (page != null)
                {
                    literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
                }
                Input_rcbxPosition(page.ID);
            }
            else
            {
                InputGridView(0);
            }
            //rGrid.CurrentPageIndex = 0;
            rGrid.DataBind();
            //  Label1.Text = "";
        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            sitecb = rcbxSite.Value.ToString();
            int pageID = int.Parse(rcbxPage.Value.ToString());
            AdMonitorData.Data.Page page = PageDA.SelectByID(pageID);
            if (page != null)
            {
                literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
            }
            rcbxPosition.SelectedItem = null;
            Input_rcbxPosition(page.ID);
            ResetGridviewData();
            //rGrid.CurrentPageIndex = 0;
            rGrid.DataBind();
        }

        protected void rcbxPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            sitecb = rcbxSite.Value.ToString();
            idpage = rcbxPage.Value.ToString();
            idposition = rcbxPosition.Value.ToString();
            ResetGridviewData();
            rGrid.PageIndex = 1;
            rGrid.DataBind();
        }
    }
}