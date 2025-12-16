using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.IO;
using System.Drawing;
using System.Security.Cryptography;
using System.Globalization;
using DevExpress.Web.ASPxEditors;

namespace AdMonitorData
{
    public partial class BannerByHands : System.Web.UI.Page
    {
        protected Data.Banner banner;
        protected BannerCollection bannerCollect;
        protected PageCollection pageCollect;
        protected SiteCollection siteCollect;
        protected PositionCollection positionCollect;
        protected DateBannerRun datebannerrun;
        protected int pageID;
        protected string msgerror = "", msg = "";
        protected string sitecb = "", idpage = "", idposition;
        protected long id;

        // protected string Destination = "";
        protected void Page_Load(object sender, EventArgs e)
        {
          
            //sitecb = rcbxSite.SelectedValue;
            Input_rcbxSite();
            //idpage = rcbxPage.SelectedValue;
            //idposition = rcbxPosition.SelectedValue;
            DateTime dt = DateTime.Now;
            txtfromday.Text = String.Format("{0:dd/MM/yyyy}", dt);
            if (!IsPostBack)
            {
                if (long.TryParse(Request["ID"], out id))
                {
                    banner = BannerDA.SelectByID(id);
                    if (banner != null)
                    {
                        Input_rcbxPage(banner.Page.SiteID.Value);
                        Input_rcbxPosition(banner.PageID.Value);
                        rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(banner.Page.SiteID.Value.ToString());
                        //rcbxSite.Text = banner.Page.Site.Name;
                        rcbxPage.SelectedItem = rcbxPage.Items.FindByValue(banner.PageID.Value.ToString());
                        //rcbxPage.Text = banner.Page.Name;
                        rcbxPosition.SelectedItem = rcbxPosition.Items.FindByValue(banner.PositionID.Value.ToString());
                        //rcbxPosition.Text = banner.Position.Name;
                        cbxDelete.Checked = banner.IsDeleted.Value;
                        BannerFileUpload.Visible = false;
                        BannerFileUploadSub.Visible = false;
                        UploadFile.Visible = false;
                    }
                }
                InputGridView(0, 0, 0);
            }
            //else
            //{
            //    if (!string.IsNullOrEmpty(sitecb))
            //    {
            //        rcbxSite.SelectedValue = sitecb;
            //    }
            //} 
            string script = "$(document).ready(function () { $(\".showimage\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);
            string script2 = " $(document).ready(function () {$(\".showbanner\").each(function () {$(this).fancybox({'transitionIn': 'elastic','transitionOut': 'elastic' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script2", script2, true);

            // xu ly cap nhat date banner run cho thu 7 va chu nhat
            if (LabelIsUpdateBanner.Text != "1")
            {
                LabelIsUpdateBanner.Text = "1";
                DateTime today = DateTime.Now;
                if (today.DayOfWeek != DayOfWeek.Saturday && today.DayOfWeek != DayOfWeek.Sunday)
                {
                    UpdateBannerAddedWithHand(today);
                }
            }
        }

        bool UpdateBannerAddedWithHand(DateTime today)
        {
            for (int i = 0; i < 8; ++i)
            {
                if (today.DayOfWeek != DayOfWeek.Monday)
                {
                    today = today.AddDays(-1);
                }
                else
                {
                    break;
                }
            }
            DateTime sundayLastWeek = today.AddDays(-1);
            DateTime satudayLastWeek = today.AddDays(-2);
            return DateBannerRunDA.UpdateDateBannerRunHand(satudayLastWeek, sundayLastWeek);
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
        void InputGridView(int siteid)
        {
            bannerCollect = BannerDA.SelectBannerByHand(siteid, 0, 0);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int siteid, int pageid)
        {
            bannerCollect = BannerDA.SelectBannerByHand(siteid, pageid, 0);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }

        void InputGridView(int siteid, int pageid, int positionid)
        {
            bannerCollect = BannerDA.SelectBannerByHand(siteid, pageid, positionid);
            rGrid.DataSource = bannerCollect;
            rGrid.DataBind();
        }



        bool ValidateData()
        {
            if (rcbxSite.Value == null)
            {
                msgerror = "Error! You must enter the name of site or site not exist!";
                return false;
            }
            if (rcbxPage.Value == null)
            {
                msgerror = "Error! You must enter the name of page or page not exist!";
                return false;
            }
            if (rcbxPosition.Value == null)
            {
                msgerror = "Error! You must enter the position of banner!";
                return false;
            }
            if (string.IsNullOrEmpty(txtfromday.Text))
            {
                msgerror = "Error! You must enter the Date!";
                return false;
            }
            banner.IsDeleted = cbxDelete.Checked;
            banner.PageID = Convert.ToInt32(rcbxPage.SelectedItem.Value.ToString());
            banner.PositionID = Convert.ToInt32(rcbxPosition.SelectedItem.Value.ToString());
            banner.IsRichBanner = false;
            banner.IsHander = true;
            return true;
        }

        protected string GetChecksum(string filePath)
        {
            try
            {
                using (FileStream stream = File.OpenRead(filePath))
                {
                    SHA256Managed sha = new SHA256Managed();
                    byte[] checksum = sha.ComputeHash(stream);
                    return BitConverter.ToString(checksum).Replace("-", String.Empty);
                }
            }
            catch
            {
                return "";
            }
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            try
            {
                banner = new Data.Banner();
                if (ValidateData())
                {
                    //upload file
                    string sFolderPath = Server.MapPath("~") + "../";
                    HttpPostedFile myFile = BannerFileUpload.PostedFile;
                    HttpPostedFile myFileSub = BannerFileUploadSub.PostedFile;
                    string sFileName = myFile.FileName;
                    string sFileNameSub1 = sFileName;
                    string sFileNameSub = myFileSub.FileName;
                    string fileExten = Path.GetExtension(sFileName);
                    string fileExtenSub = Path.GetExtension(sFileNameSub);

                    if (fileExten == ".swf" || fileExten == ".png" || fileExten == ".jpg" || fileExten == ".jpeg" || fileExten == ".gif")
                    {

                        Site site = SiteDA.SelectByID(int.Parse(rcbxSite.SelectedItem.Value.ToString()));

                        if (site != null)
                        {
                            string str = site.Link.Substring(site.Link.LastIndexOf("//") + 2);
                            sFolderPath += "/Adfile/" + str.ToLower() + "/Flash/";
                            if (BannerFileUploadSub.HasFile)
                            {
                                if (fileExtenSub == ".swf" || fileExtenSub == ".png" || fileExtenSub == ".jpg" || fileExtenSub == ".jpeg" || fileExtenSub == ".gif")
                                {
                                    sFileName = AddTextEx(sFileName, "_standard");
                                    sFileNameSub = sFileNameSub1.Substring(0, sFileNameSub1.Length - fileExten.Length);
                                    sFileNameSub += "_expand" + fileExtenSub;
                                    myFileSub.SaveAs(string.Format(@"{0}\{1}", sFolderPath, sFileNameSub));

                                }
                            }
                            myFile.SaveAs(string.Format(@"{0}\{1}", sFolderPath, sFileName));
                            if (fileExten == ".swf")
                            {
                                SWFFileHeader fw = new SWFFileHeader(BannerFileUpload.FileContent);
                                banner.Width = fw.FrameSize.WidthInPixels;
                                banner.Height = fw.FrameSize.HeightInPixels;
                                banner.Type = "Flash";
                            }
                            else
                            {
                                System.Drawing.Image img = new Bitmap(BannerFileUpload.FileContent);
                                banner.Width = img.Width;
                                banner.Height = img.Height;
                                banner.Type = "Image";
                            }
                            banner.Source = "http://mekongmedia.com.vn/Admonitor/Adfile/" + str.ToLower() + "/Flash/" + sFileName;
                            string checksum = GetChecksum(sFolderPath + sFileName);
                            if (!string.IsNullOrEmpty(checksum))
                            {
                                banner.Checksum = checksum;
                            }
                            banner.CreateDate = DateTime.Now;
                            banner.ExpandRatio = 1;
                            long bannerID = BannerDA.Insert(banner); // insert banner
                            if (bannerID > 0)  // insert datebannerrun
                            {
                                DateBannerRun datebannerrun = new DateBannerRun();
                                datebannerrun.BannerID = bannerID;
                                DateTime date = new DateTime();
                                date = DateTime.ParseExact(txtfromday.Text, "dd/MM/yyyy", null);
                                datebannerrun.Date = date;
                                DateBannerRunDA.Insert(datebannerrun);
                                msg = "Add banner successful!";
                            }
                            banner = BannerDA.SelectByID(bannerID);
                            InputGridView(int.Parse(banner.Page.SiteID.Value.ToString()), int.Parse(banner.PageID.Value.ToString()), int.Parse(banner.PositionID.Value.ToString()));
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Banner File Invalid!!'); ", true);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                banner = BannerDA.SelectBySimpleID(int.Parse(Request["id"]));
                if (banner != null)
                {
                    if (ValidateData())
                    {
                        BannerDA.Update(banner);
                        msg = "Update successful! <a href='/BannerByHands.aspx'> Add new banner </a>";
                        banner = BannerDA.SelectByID(int.Parse(Request["id"]));
                        InputGridView(int.Parse(banner.Page.SiteID.Value.ToString()), int.Parse(banner.PageID.Value.ToString()), int.Parse(banner.PositionID.Value.ToString()));
                        // rGrid.Rebind();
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

        protected string GetDateBannerRun(long bannerid)
        {
            DateBannerRun datebannerrun = DateBannerRunDA.SelectByBannerIDWithDateNew(bannerid);
            if (datebannerrun != null)
            {
                return String.Format("{0:dd/MM/yyyy}", datebannerrun.Date.Value.Date);
            }
            return "";
        }

        protected string ReplaceSource(string str)
        {
            string str1 = str.Replace("mekongmedia.com.vn/Admonitor/Adfile", "flash.adex.vn");
            return str1;
        }

        protected string AddTextEx(string FileName, string Ex)
        {
            int LenNameSub = FileName.Length;
            string extention = Path.GetExtension(FileName);
            int LenExSub = extention.Length;
            FileName = FileName.Substring(0, LenNameSub - LenExSub);
            FileName += Ex + extention;
            return FileName;
        }

        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rcbxSite.SelectedItem.Value.ToString()))
            {
                literalShowLink.Text = "";
                rcbxPage.SelectedItem = null;
                rcbxPosition.SelectedItem = null;
                Input_rcbxPage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                if (rcbxPage.Items.Count > 0)
                {
                    InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()), int.Parse(rcbxPage.Items[0].Value.ToString()));
                    //idpage = rcbxPage.Items[0].Value;
                    rcbxPage.SelectedItem = rcbxPage.Items[0];
                    AdMonitorData.Data.Page page = PageDA.SelectByID(int.Parse(rcbxPage.Items[0].Value.ToString()));
                    //ResetGridviewData();
                    if (page != null)
                    {
                        literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
                    }
                    Input_rcbxPosition(page.ID);
                }
                else
                {
                    InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                }
                rGrid.PageIndex = 0;
                rGrid.DataBind();
                //  Label1.Text = "";
            }
            else
            {
                InputGridView(0, 0, 0);
            }

        }

        protected void rcbxPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            //sitecb = rcbxSite.SelectedValue;
            if (!string.IsNullOrEmpty(rcbxPage.SelectedItem.Value.ToString()))
            {
                int pageID = int.Parse(rcbxPage.SelectedItem.Value.ToString());
                AdMonitorData.Data.Page page = PageDA.SelectByID(pageID);
                if (page != null)
                {
                    literalShowLink.Text = "Link: <a href='" + page.Link + "' TARGET=\"_blank\">View page</a>";
                }
                rcbxPosition.SelectedItem = null;
                Input_rcbxPosition(pageID);
                InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()), page.ID);
                rGrid.PageIndex = 0;
                rGrid.DataBind();
            }
        }

        protected void rcbxPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            //idpage = rcbxPage.SelectedValue;
            if (!string.IsNullOrEmpty(rcbxPosition.SelectedItem.Value.ToString()))
            {
                int positionID = int.Parse(rcbxPosition.SelectedItem.Value.ToString());
                InputGridView(int.Parse(rcbxSite.SelectedItem.Value.ToString()), int.Parse(rcbxPage.SelectedItem.Value.ToString()), positionID);
                rGrid.PageIndex = 0;
                rGrid.DataBind();
            }

        }

        //protected void rGrid_Init(object sender, EventArgs e)
        //{
        //}

        //protected void rGrid_PageIndexChanged(object sender, EventArgs e)
        //{
        //    sitecb = rcbxSite.SelectedItem.Value.ToString();
        //    idposition = rcbxSite.SelectedItem.Value.ToString();
        //    idpage = rcbxPage.SelectedItem.Value.ToString();
        //    if (!string.IsNullOrEmpty(idposition) && !string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb), int.Parse(idpage), int.Parse(idposition));
        //    }
        //    else if (!string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb), int.Parse(idpage));
        //    }
        //    else if (string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb));
        //    }
        //    else
        //    {
        //        InputGridView(0);
        //    }
        //}

        //protected void rGrid_PageSizeChanged(object sender, EventArgs e)
        //{
        //    sitecb = rcbxSite.SelectedItem.Value.ToString();
        //    idposition = rcbxSite.SelectedItem.Value.ToString();
        //    idpage = rcbxPage.SelectedItem.Value.ToString();
        //    if (!string.IsNullOrEmpty(idposition) && !string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb), int.Parse(idpage), int.Parse(idposition));
        //    }
        //    else if (!string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb), int.Parse(idpage));
        //    }
        //    else if (string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
        //    {
        //        InputGridView(int.Parse(sitecb));
        //    }
        //    else
        //    {
        //        InputGridView(0);
        //    }
        //}

        protected void rGrid_Load(object sender, EventArgs e)
        {
            if (rcbxPage.Value != null && rcbxSite.Value != null && rcbxPosition.Value != null)
            {
                InputGridView(int.Parse(rcbxSite.Value.ToString()), int.Parse(rcbxPage.Value.ToString()), int.Parse(rcbxPosition.Value.ToString()));
            }
            else if (rcbxSite.Value != null && rcbxPage.Value != null)
            {
                InputGridView(int.Parse(rcbxSite.Value.ToString()), int.Parse(rcbxPage.Value.ToString()));
            }
            else if (rcbxSite.Value != null && rcbxPage.Value == null)
            {
                InputGridView(int.Parse(rcbxSite.Value.ToString()));
            }
            else
            {
                InputGridView(0);
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {

            //DevExpress.Web.ASPxGridView.ASPxGridView row = (DevExpress.Web.ASPxGridView.ASPxGridView)rGrid.GetRow(rGrid.FocusedRowIndex);
            //ASPxDateEdit s = (ASPxDateEdit)row.FindControl("ASPxDateEdit1");
            object val = rGrid.GetDataRow(rGrid.FocusedRowIndex);
            LinkButton Lnk = (LinkButton)sender;
            long id = long.Parse(Lnk.CommandArgument);
            DateBannerRun datebannerrun = DateBannerRunDA.SelectByBannerIDWithDateNew(id);
            if (datebannerrun.Date.Value.Date != DateTime.Now.Date)
            {
                DateBannerRun datebnr = new DateBannerRun();
                datebnr.BannerID = id;
                datebnr.Date = DateTime.Now.Date;
                DateBannerRunDA.Insert(datebnr);
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Banner updated date!!'); ", true);
            sitecb = rcbxSite.SelectedItem.Value.ToString();
            idposition = rcbxSite.SelectedItem.Value.ToString();
            idpage = rcbxPage.SelectedItem.Value.ToString();
            if (!string.IsNullOrEmpty(idposition) && !string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
            {
                InputGridView(int.Parse(sitecb), int.Parse(idpage), int.Parse(idposition));
            }
            else if (!string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
            {
                InputGridView(int.Parse(sitecb), int.Parse(idpage));
            }
            else if (string.IsNullOrEmpty(idpage) && !string.IsNullOrEmpty(sitecb))
            {
                InputGridView(int.Parse(sitecb));
            }
            else
            {
                InputGridView(0);
            }
        }
    }
}