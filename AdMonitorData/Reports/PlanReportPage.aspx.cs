using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Collections;
using System.Data;
using System.Text;
using System.Globalization;
using GemBox.Spreadsheet;

namespace AdMonitorData.Reports
{
    public partial class PlanReportPage : System.Web.UI.Page
    {
        #region define global variables
        protected long id;

        protected string msgerror = "", msg = "", tableCamp = "";
        protected string msgBrand = "";
        protected ArrayList arraylist = new ArrayList();
        protected DateBannerRunCollection datebannerrun = new DateBannerRunCollection();
        protected bool isClick = false;
        protected DateTime minDate = new DateTime(2300, 1, 1), maxDate = new DateTime(2000, 1, 1);
        DateTime firstdate = new DateTime(), lastdate = new DateTime();
        int totaldateof_allweek = 0;
        int weekofyearFirst = 0, weekofyearLast = 0;
        protected DateTime FirstDayOfMonthStartCamp, LastDayOfMonthEndCamp;
        protected int numberofAllDay = 0;
        protected string result = "";
        protected long advertiserCost = 0, brandCost = 0, campaignCost = 0, siteCost = 0;
        protected double advertiserCostUSD = 0, brandCostUSD = 0, campaignCostUSD = 0, siteCostUSD = 0;
        DateTime startDate = new DateTime();
        DateTime endDate = new DateTime();
        protected long campaignid = 0, siteid = 0;
        protected DateTime dateruncampaign = new DateTime();
        bool isExportExcel = false;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(LabletableCamps.Text))
            {
                LabletableCamps.Text = "<table class=\"select-box\" cellpadding=\"0\" cellspacing=\"0\">";
                LabletableCamps.Text += "<tr class=\"tb-title\" ><td style=\"width:220px\">Advertiser</td><td style=\"width:220px\">Brand</td><td style=\"width:360px\">Campaign</td><td style=\"width:200px\">Site</td><td style=\"width:100px\">Creative</td></tr>";
                //    LabletableCamps.Text += "</tr></table>";
            }
            tableCamp = LabletableCamps.Text;
            InputData_rcbxAdvertiser();
            InputData_rcbxBrand();
            if (!IsPostBack)
            {
                cbxUSD.Checked = true;
                cbxVND.Checked = true;
            }
            string script = "$(document).ready(function () { $(\".showcreative\").each(function () {$(this).fancybox({'width': '85%','height': '85%','autoScale': false,'transitionIn': 'none','transitionOut': 'none','type': 'iframe' });});});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", script, true);

        }

        void InputData_rcbxAdvertiser()
        {
            var sectorcollect = AdvertiserDA.SelectAll();
            rcbxAdvertiser.DataSource = sectorcollect;
            rcbxAdvertiser.DataValueField = "ID";
            rcbxAdvertiser.DataTextField = "Name";
            rcbxAdvertiser.DataBind();
        }

        void InputData_rcbxBrand()
        {
            var brandCollect = BrandDA.SelectAll();
            rcbxBrand.DataSource = brandCollect;
            rcbxBrand.DataValueField = "ID";
            rcbxBrand.DataTextField = "Name";
            rcbxBrand.DataBind();
        }

        protected void btnChooseAdvertiser_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rcbxAdvertiser.SelectedValue))
            {
                long advid = long.Parse(rcbxAdvertiser.SelectedValue);
                Advertiser advertiser = AdvertiserDA.SelectByID(advid);
                BrandCollection brandCollection = BrandDA.SelectAllWithAdvertiserID(advid);
                CampaignCollection campaignCollection = new CampaignCollection();
                BannerCollection bannerCollection = new BannerCollection();
                ArrayList listCampaign = new ArrayList();
                ArrayList listBanner = new ArrayList();
                if (brandCollection.Count > 0)
                {
                    foreach (Brand brand in brandCollection)
                    {
                        campaignCollection = CampaignDA.SelectByBrandID(brand.ID);
                        if (campaignCollection.Count > 0)
                        {
                            listCampaign.Add(campaignCollection);
                            foreach (Campaign campaign in campaignCollection)
                            {
                                bannerCollection = BannerDA.SelectByCampaignID(campaign.ID);
                                if (bannerCollection.Count > 0)
                                {
                                    bannerCollection = new BannerCollection(from item1 in bannerCollection orderby item1.Page.SiteID.Value select item1);
                                    foreach (var ban in bannerCollection)
                                    {
                                        bool flag = false;
                                        for (int i = 0; i < listBanner.Count; ++i)
                                        {
                                            Data.Banner br = (Data.Banner)listBanner[i];
                                            if (br.Page.SiteID.Value == ban.Page.SiteID.Value)
                                            {
                                                flag = true;
                                                break;
                                            }
                                        }
                                        if (!flag)
                                        {
                                            listBanner.Add(ban);
                                        }
                                    }

                                }
                            }
                        }
                    }
                }

                string hidenAdvertiser = "", hidenBrand = "", hidenCampaign = "", hidenSite = "";
                tableCamp = tableCamp.Replace("</table>", "");
                string classAdvID = "";
                classAdvID = "adv" + rcbxAdvertiser.SelectedValue;
                //add advertiser vào table
                hidenAdvertiser += rcbxAdvertiser.SelectedValue + ";";
                tableCamp += "<tr><td><input onclick='UnCheck(\"" + classAdvID + "\",\"\", this);SetAdv(\"ListAdvertiserID\", this);' class='advertisercb' id=\"ad" + rcbxAdvertiser.SelectedValue + "\" type=\"checkbox\" checked=\"true\" value=\"" + rcbxAdvertiser.SelectedValue + "\" />" + rcbxAdvertiser.Text + " </td>";
                if (hidenAdvertiser != "")
                {
                    hidenAdvertiser = hidenAdvertiser.Substring(0, hidenAdvertiser.Length - 1);
                }
                hidenAdvertiser = GeneralHidenValue(hidenAdvertiser, ListAdvertiserID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListAdvertiserID.Value = hidenAdvertiser;
                //add danh sach brand vao table
                tableCamp += "<td>";
                if (brandCollection.Count > 0)
                {
                    tableCamp += "<div class='" + classAdvID + "'>";
                    foreach (Brand brand in brandCollection)
                    {
                        hidenBrand += brand.ID + ";";
                        tableCamp += "<input id=\"cb" + brand.ID + "\" class='cbbrand' onclick=\"UnCheck('brand" + brand.ID + "', 'ad" + brand.AdvertiserID + "',this);SetBrand('ListBrandID',this)\" type=\"checkbox\" checked=\"true\" value=\"" + brand.ID + "\" />" + brand.Name + "<br/>";
                    }
                    tableCamp += "</div>";
                }
                if (hidenBrand != "")
                {
                    hidenBrand = hidenBrand.Substring(0, hidenBrand.Length - 1);
                }
                hidenBrand = GeneralHidenValue(hidenBrand, ListBrandID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListBrandID.Value = hidenBrand;
                tableCamp += "</td>";
                //add danh sach campaign vao table
                tableCamp += "<td>";

                for (int i = 0; i < listCampaign.Count; ++i)
                {
                    CampaignCollection campCollect = (CampaignCollection)listCampaign[i];

                    if (campCollect.Count > 0)
                    {
                        tableCamp += "<div class='" + classAdvID + " brand" + campCollect[0].Model.BrandID + "'>";
                        foreach (Campaign campaign in campCollect)
                        {
                            hidenCampaign += campaign.ID + ";";
                            tableCamp += "<input id=\"cam" + campaign.ID + "\" onclick=\"ResetCheck('cb" + campaign.Model.BrandID + "', this);SetCampaign('ListCampaignID', this)\"  type=\"checkbox\" checked=\"true\" value=\"" + campaign.ID + "\" />" + campaign.Name + "<br/>";
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit" +campaign.ID, "BindCheckBox('cam" + campaign.ID + "','ListCampaignID'," + campaign.ID + ");", true);
                        }
                        tableCamp += "</div>";
                    }
                }

                if (hidenCampaign != "")
                {
                    hidenCampaign = hidenCampaign.Substring(0, hidenCampaign.Length - 1);
                }
                hidenCampaign = GeneralHidenValue(hidenCampaign, ListCampaignID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListCampaignID.Value = hidenCampaign;
                tableCamp += "</td>";
                //add danh sach site vao table
                tableCamp += "<td>";
                for (int i = 0; i < listBanner.Count; ++i)
                {

                    Data.Banner banner = (Data.Banner)listBanner[i];
                    tableCamp += "<input class='cbsite' id=\"" + banner.Page.SiteID + "\" onchange=\"SetSite('ListSiteID',this)\" type=\"checkbox\" checked=\"true\" value=\"" + banner.Page.SiteID + "\" />" + banner.Page.Site.Name + "<br/>";
                    hidenSite += banner.Page.SiteID + ";";
                }
                if (hidenSite != "")
                {
                    hidenSite = hidenSite.Substring(0, hidenSite.Length - 1);
                }
                hidenSite = GeneralHidenValue(hidenSite, ListSiteID.Value);
                //khoi tao gia tri cho hidenSite
                ListSiteID.Value = hidenSite;
                tableCamp += "</td><td style=\"text-align:center\">";
                for (int i = 0; i < listBanner.Count; ++i)
                {

                    Data.Banner banner = (Data.Banner)listBanner[i];
                    tableCamp += "<a class=\"showcreative\"  href='../Popup/Pop-upCreative.aspx?camp=" + banner.CampaignID + "&site=" + banner.Page.SiteID + "' target='_blank'>See creative</a><br/>";
                    hidenSite += banner.Page.SiteID + ";";
                }
                tableCamp += "</td></tr>";
                tableCamp += "</table>";
                LabletableCamps.Text = tableCamp;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('You must enter the name of advertiser !!'); ", true);
            }

        }

        string GeneralHidenValue(string newValue, string oldValue)
        {
            string result = "";
            if (!string.IsNullOrEmpty(oldValue))
            {
                result = oldValue;
                string[] arrOld = oldValue.Split(';');
                if (!string.IsNullOrEmpty(newValue))
                {
                    string[] arrNew = newValue.Split(';');
                    foreach (var item in arrNew)
                    {
                        if (!arrOld.Contains(item))
                        {
                            result += ";" + item;
                        }
                    }
                    return result;
                }
                else
                {
                    return oldValue;
                }
            }
            else
            {
                return newValue;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rcbxBrand.SelectedValue))
            {
                long brandid = long.Parse(rcbxBrand.SelectedValue);
                Brand brand = BrandDA.SelectByID(brandid);
                Advertiser advertiser = AdvertiserDA.SelectByID(brand.AdvertiserID.Value);
                CampaignCollection campaignCollection = new CampaignCollection();
                BannerCollection bannerCollection = new BannerCollection();
                ArrayList listCampaign = new ArrayList();
                ArrayList listBanner = new ArrayList();
                campaignCollection = CampaignDA.SelectByBrandID(brand.ID);
                if (campaignCollection.Count > 0)
                {
                    listCampaign.Add(campaignCollection);
                    foreach (Campaign campaign in campaignCollection)
                    {
                        bannerCollection = BannerDA.SelectByCampaignID(campaign.ID);
                        if (bannerCollection.Count > 0)
                        {
                            bannerCollection = new BannerCollection(from item1 in bannerCollection orderby item1.Page.SiteID.Value select item1);
                            foreach (var ban in bannerCollection)
                            {
                                bool flag = false;
                                for (int i = 0; i < listBanner.Count; ++i)
                                {
                                    Data.Banner br = (Data.Banner)listBanner[i];
                                    if (br.Page.SiteID.Value == ban.Page.SiteID.Value)
                                    {
                                        flag = true;
                                        break;
                                    }
                                }
                                if (!flag)
                                {
                                    listBanner.Add(ban);
                                }
                            }
                        }
                    }
                }
                string hidenAdvertiser = "", hidenBrand = "", hidenCampaign = "", hidenSite = "";
                tableCamp = tableCamp.Replace("</table>", "");
                string classAdvID = "";
                classAdvID = "adv" + advertiser.ID;
                //add advertiser vào table
                hidenAdvertiser += advertiser.ID + ";";
                tableCamp += "<tr><td><input onclick='UnCheck(\"" + classAdvID + "\",\"\", this);SetAdv(\"ListAdvertiserID\", this);' class='advertisercb' id=\"ad" + advertiser.ID + "\" type=\"checkbox\" checked=\"true\" value=\"" + advertiser.ID + "\" />" + advertiser.Name + " </td>";
                if (hidenAdvertiser != "")
                {
                    hidenAdvertiser = hidenAdvertiser.Substring(0, hidenAdvertiser.Length - 1);
                }
                hidenAdvertiser = GeneralHidenValue(hidenAdvertiser, ListAdvertiserID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListAdvertiserID.Value = hidenAdvertiser;
                //add danh sach brand vao table
                tableCamp += "<td>";
                tableCamp += "<div class='" + classAdvID + "'>";
                hidenBrand += brand.ID + ";";
                tableCamp += "<input id=\"cb" + brand.ID + "\" class='cbbrand' onclick=\"UnCheck('brand" + brand.ID + "', 'ad" + brand.AdvertiserID + "',this);SetBrand('ListBrandID',this)\" type=\"checkbox\" checked=\"true\" value=\"" + brand.ID + "\" />" + brand.Name + "<br/>";
                tableCamp += "</div>";
                if (hidenBrand != "")
                {
                    hidenBrand = hidenBrand.Substring(0, hidenBrand.Length - 1);
                }
                hidenBrand = GeneralHidenValue(hidenBrand, ListBrandID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListBrandID.Value = hidenBrand;
                tableCamp += "</td>";
                //add danh sach campaign vao table
                tableCamp += "<td>";

                for (int i = 0; i < listCampaign.Count; ++i)
                {
                    CampaignCollection campCollect = (CampaignCollection)listCampaign[i];

                    if (campCollect.Count > 0)
                    {
                        tableCamp += "<div class='" + classAdvID + " brand" + campCollect[0].Model.BrandID + "'>";
                        foreach (Campaign campaign in campCollect)
                        {
                            hidenCampaign += campaign.ID + ";";
                            tableCamp += "<input id=\"cam" + campaign.ID + "\" onclick=\"ResetCheck('cb" + campaign.Model.BrandID + "', this);SetCampaign('ListCampaignID', this)\"  type=\"checkbox\" checked=\"true\" value=\"" + campaign.ID + "\" />" + campaign.Name + "<br/>";
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit" +campaign.ID, "BindCheckBox('cam" + campaign.ID + "','ListCampaignID'," + campaign.ID + ");", true);
                        }
                        tableCamp += "</div>";
                    }
                }

                if (hidenCampaign != "")
                {
                    hidenCampaign = hidenCampaign.Substring(0, hidenCampaign.Length - 1);
                }
                hidenCampaign = GeneralHidenValue(hidenCampaign, ListCampaignID.Value);
                //khoi tao gia tri cho HidenCampaign
                ListCampaignID.Value = hidenCampaign;
                tableCamp += "</td>";
                //add danh sach site vao table
                tableCamp += "<td>";
                for (int i = 0; i < listBanner.Count; ++i)
                {

                    Data.Banner banner = (Data.Banner)listBanner[i];
                    tableCamp += "<input class='cbsite' id=\"" + banner.Page.SiteID + "\" onchange=\"SetSite('ListSiteID',this)\" type=\"checkbox\" checked=\"true\" value=\"" + banner.Page.SiteID + "\" />" + banner.Page.Site.Name + "<br/>";
                    hidenSite += banner.Page.SiteID + ";";
                }
                if (hidenSite != "")
                {
                    hidenSite = hidenSite.Substring(0, hidenSite.Length - 1);
                }
                hidenSite = GeneralHidenValue(hidenSite, ListSiteID.Value);
                //khoi tao gia tri cho hidenSite
                ListSiteID.Value = hidenSite;
                tableCamp += "</td></tr>";
                tableCamp += "</table>";
                LabletableCamps.Text = tableCamp;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('You must enter the name of advertiser !!'); ", true);
            }
        }

        protected void SeeReport_Click(object sender, EventArgs e)
        {
            isExportExcel = false;
            string[] ListCampID = ListCampaignID.Value.Split(';');
            if (ListCampID != null)
            {
                if (!GetDate(ref startDate, ref endDate))
                {
                    return;
                }
                isClick = true;
                GetData();
                if (arraylist.Count > 0)
                {
                    MakeDisplay();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('No result !!'); ", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('No campaign !!'); ", true);
            }
        }

        bool GetDate(ref DateTime startDay, ref DateTime endDay)
        {
            if (!string.IsNullOrEmpty(txtfromday.Text) && !string.IsNullOrEmpty(txttoday.Text))
            {
                startDay = DateTime.ParseExact(txtfromday.Text, "dd/MM/yyyy", null);
                endDay = DateTime.ParseExact(txttoday.Text, "dd/MM/yyyy", null);
                int isday = (endDay - startDay).Days;
                if (isday < 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Date invalid !!'); ", true);
                    return false;
                }

            }
            else if (!string.IsNullOrEmpty(txtfromday.Text) && string.IsNullOrEmpty(txttoday.Text))
            {
                startDay = DateTime.ParseExact(txtfromday.Text, "dd/MM/yyyy", null);
            }
            else if (string.IsNullOrEmpty(txtfromday.Text) && !string.IsNullOrEmpty(txttoday.Text))
            {
                endDay = DateTime.ParseExact(txttoday.Text, "dd/MM/yyyy", null);
            }
            return true;
        }

        protected void GetData()
        {
            string[] ListCampID = ListCampaignID.Value.Split(';');
            if (ListCampID != null)
            {
                for (int i = 0; i < ListCampID.Length; i++)
                {
                    //if (RadListBoxCampaign.Items[i].Checked)
                    //{

                    ArrayList infocampaign = new ArrayList();
                    //long campaignID = long.Parse(RadListBoxCampaign.Items[i].Value);
                    long campaignID = 0;
                    if (long.TryParse(ListCampID[i], out campaignID))
                    {
                        DateBannerRunCollection datebannerrun = DateBannerRunDA.SelectByCampaignID(campaignID, startDate, endDate);
                        if (datebannerrun.Count > 0)
                        {
                            long brandID = datebannerrun[0].Banner.Campaign.Model.BrandID.Value;
                            long advertiserID = datebannerrun[0].Banner.Campaign.Model.Brand.AdvertiserID.Value;
                            long totalCost = 0;
                            double totalCostUSD = 0;
                            foreach (var item in datebannerrun)
                            {
                                if (item.Banner.Status != 1)// cost bang 0 cho cac banner tu quang cao
                                {
                                    PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                                    totalCost += pospri.Price.Value;
                                    Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                                    totalCostUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                                }
                            }
                            infocampaign.Add(advertiserID);
                            infocampaign.Add(brandID);
                            infocampaign.Add(campaignID);
                            if (datebannerrun[0].Date < minDate)
                            {
                                minDate = datebannerrun[0].Date.Value;
                            }
                            if (datebannerrun[datebannerrun.Count - 1].Date > maxDate)
                            {
                                maxDate = datebannerrun[datebannerrun.Count - 1].Date.Value;
                            }
                            infocampaign.Add(datebannerrun);
                            infocampaign.Add(totalCost);
                            infocampaign.Add(totalCostUSD);
                            arraylist.Add(infocampaign);
                        }
                    }
                    // }
                }
            }

        }

        void MakeDisplay()
        {
            //get first and last day of week 
            firstdate = minDate;
            lastdate = maxDate;
            int countweeks = MakeWeek(ref firstdate, ref lastdate);
            totaldateof_allweek = countweeks * 7;
            //lay ngay dau tien cua thang chay campaign va ngay cuoi cung cua thang ket thuc chay campaign
            FirstDayOfMonthStartCamp = new DateTime(firstdate.Year, firstdate.Month, 1);
            LastDayOfMonthEndCamp = new DateTime(lastdate.Year, lastdate.Month, 1).AddMonths(1).AddDays(-1);
            //tinh tong so ngay cua thang dau va thang ket thuc
            numberofAllDay = (LastDayOfMonthEndCamp - FirstDayOfMonthStartCamp).Days;
            // lay chi so tuan dau tien va chi so tuan cuoi cung 
            weekofyearFirst = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            weekofyearLast = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);


            StringBuilder strBuilder = new StringBuilder();
            //tao bang 
            strBuilder.Append("<table id='PlanReport'  cellspacing='0' cellpadding='0'>");

            // Tao nam
            strBuilder.Append(CreateYear());

            //Tao thang
            strBuilder.Append(CreateMonth());

            //Tao tuan
            if (RadioButtonWeek.Checked) // neu chon xem theo tuan
            {
                strBuilder.Append(CreateWeek());
            }
            //tao ngay
            if (RadioButtonDay.Checked) // neu chon xem theo ngay
            {
                strBuilder.Append(CreateWeek());
                strBuilder.Append(CreateDay());
            }

            long oldAdID = 0, oldBrandID = 0, oldCampaignID = 0;
            foreach (ArrayList item in arraylist) //ung voi moi advertiser
            {
                campaignCost = (long)item[4]; //lay tong gia cua campaign de tinh gia cho advertiser va brand
                campaignCostUSD = (double)item[5]; // tinh gia theo USD

                strBuilder.Append(GetAdvertiserName((long)item[0], ref oldAdID));

                strBuilder.Append(GetBrandName((long)item[1], ref oldBrandID));

                strBuilder.Append(GetCampaignName((long)item[2], ref oldCampaignID));

                strBuilder.Append(GetSiteName((DateBannerRunCollection)item[3]));
            }
            strBuilder.Append("</table>");
            result = strBuilder.ToString();


        }

        void MakeDisplayByDay()
        {
        }

        int MakeWeek(ref DateTime FirstDateOfWeek, ref DateTime LastDateOfWeek)
        {
            int countweek = 0;
            for (int i = 0; i < 8; ++i)//lay ngay thu 2 cua tuan dau tien
            {
                if (FirstDateOfWeek.DayOfWeek != DayOfWeek.Monday)
                {
                    FirstDateOfWeek = FirstDateOfWeek.AddDays(-1);
                }
                else
                    break;
            }
            for (int i = 0; i < 8; ++i)//lay ngay chu nhat cua tuan cuoi cung
            {
                if (LastDateOfWeek.DayOfWeek != DayOfWeek.Sunday)
                {
                    LastDateOfWeek = LastDateOfWeek.AddDays(1);
                }
                else
                    break;
            }
            countweek = ((LastDateOfWeek - FirstDateOfWeek).Days + 2) / 7;
            return countweek;
        }

        //void MakeDisplayByWeek()
        //{
        //    StringBuilder strBuilder = new StringBuilder();
        //    //tao bang 
        //    strBuilder.Append("<table id='PlanReport'  cellspacing='0' cellpadding='0'>");
        //    // Tao nam
        //    strBuilder.Append(CreateYear());

        //    //Tao thang
        //    strBuilder.Append(CreateMonth());

        //    //Tao tuan
        //    if (RadioButtonWeek.Checked) // neu chon xem theo tuan
        //    {
        //        strBuilder.Append(CreateWeek());
        //    }
        //    long oldAdID = 0, oldBrandID = 0, oldCampaignID = 0;
        //    foreach (ArrayList item in arraylist) //ung voi moi advertiser
        //    {
        //        campaignCost = (long)item[4]; //lay tong gia cua campaign de tinh gia cho advertiser va brand
        //        campaignCostUSD = (double)item[5]; // tinh gia theo USD

        //        strBuilder.Append(GetAdvertiserName((long)item[0], ref oldAdID));

        //        strBuilder.Append(GetBrandName((long)item[1], ref oldBrandID));

        //        strBuilder.Append(GetCampaignName((long)item[2], ref oldCampaignID));

        //        strBuilder.Append(GetSiteName((DateBannerRunCollection)item[3]));
        //    }
        //    strBuilder.Append("</table>");
        //    result = strBuilder.ToString();
        //}

        //void MakeDisplayByMonth()
        //{
        //    StringBuilder strBuilder = new StringBuilder();
        //    //tao bang 
        //    strBuilder.Append("<table id='PlanReport'  cellspacing='0' cellpadding='0'>");
        //    // Tao nam
        //    strBuilder.Append(CreateYear());

        //    //Tao thang
        //    strBuilder.Append(CreateMonth());
        //    long oldAdID = 0, oldBrandID = 0, oldCampaignID = 0;
        //    foreach (ArrayList item in arraylist) //ung voi moi advertiser
        //    {
        //        campaignCost = (long)item[4]; //lay tong gia cua campaign de tinh gia cho advertiser va brand
        //        campaignCostUSD = (double)item[5]; // tinh gia theo USD

        //        strBuilder.Append(GetAdvertiserName((long)item[0], ref oldAdID));

        //        strBuilder.Append(GetBrandName((long)item[1], ref oldBrandID));

        //        strBuilder.Append(GetCampaignName((long)item[2], ref oldCampaignID));

        //        strBuilder.Append(GetSiteName((DateBannerRunCollection)item[3]));
        //    }
        //    strBuilder.Append("</table>");
        //    result = strBuilder.ToString();
        //}

        string CreateColumnByCountDate(int count)
        {
            StringBuilder strB = new StringBuilder("");
            if (RadioButtonMonth.Checked)
            {
                DateTime dateTemp = firstdate;
                if (firstdate.Year == lastdate.Year)
                {
                    for (int i = firstdate.Month; i <= lastdate.Month; ++i)
                    {
                        strB.Append("<td>");
                        strB.Append("</td>");
                    }
                }
                else
                {
                    for (int i = firstdate.Year; i <= lastdate.Year; ++i)
                    {
                        if (i == firstdate.Year)
                        {
                            for (int j = firstdate.Month; j <= 12; ++j)
                            {
                                strB.Append("<td>");
                                strB.Append("</td>");
                            }
                        }
                        else if (i == lastdate.Year)
                        {
                            for (int j = 1; j <= lastdate.Month; ++j)
                            {
                                strB.Append("<td>");
                                strB.Append("</td>");
                            }
                        }
                        else
                        {
                            for (int j = 1; j <= 12; ++j)
                            {
                                strB.Append("<td>");
                                strB.Append("</td>");
                            }
                        }
                    }
                }
            }
            else if (RadioButtonWeek.Checked)
            {
                DateTime dateTemp = firstdate;
                // xu ly tuan dau tien
                int numberofday = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                if (numberofday == 0)
                {
                    numberofday = 1;
                }
                else
                {
                    numberofday = 8 - numberofday;
                }
                if (firstdate.Year == lastdate.Year)
                {
                    // get number of week
                    strB.Append("<td </td>");
                    // xu ly cac tuan nam giua
                    for (int i = weekofyearFirst + 1; i < weekofyearLast; i++)
                    {
                        strB.Append("<td ></td>");
                    }
                    // xu ly tuan cuoi cung
                    numberofday = (int)LastDayOfMonthEndCamp.DayOfWeek;
                    if (numberofday == 0)
                    {
                        numberofday = 1;
                    }
                    strB.Append("<td ></td>");
                }
                else
                {
                    // get number of week
                    for (int i = FirstDayOfMonthStartCamp.Year; i <= LastDayOfMonthEndCamp.Year; ++i)
                    {
                        if (i == FirstDayOfMonthStartCamp.Year)
                        {
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = weekofyearFirst; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td >");
                         
                                strB.Append("</td>");
                            }
                        }
                        else if (i == LastDayOfMonthEndCamp.Year)
                        {
                            DateTime datefirstyear = new DateTime(i, 1, 1);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datefirstyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = Weekoflastdayyear; j <= weekofyearLast; ++j)
                            {
                                strB.Append("<td >");
                                strB.Append("</td>");
                            }
                        }
                        else
                        {
                            DateTime datefirstyear = new DateTime(i, 1, 1);
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekofirstdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datefirstyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = Weekofirstdayyear; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td>");
                                strB.Append("</td>");
                            }
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i <= count; ++i)
                {
                    strB.Append("<td></td>");
                }
            }
            return strB.ToString();
        }

        string GetAdvertiserName(long id, ref long oldAdID)
        {
            string[] ListAdvID = ListAdvertiserID.Value.Split(';');
            StringBuilder strB = new StringBuilder("");
            if (id == oldAdID)
                return "";
            long cost = 0;
            double costUSD = 0;
            foreach (ArrayList item in arraylist)
            {
                if ((long)item[0] == id)
                {
                    cost += (long)item[4];
                    costUSD += (double)item[5];
                }
            }
            for (int i = 0; i < ListAdvID.Length; i++)
            {
                // for (int i = 0; i < RadListBoxAdvertiser.Items.Count(); ++i)
                // {
                //    if (id.ToString() == RadListBoxAdvertiser.Items[i].Value)
                if (id.ToString() == ListAdvID[i])
                {
                    Advertiser adv = AdvertiserDA.SelectByID(id);
                    oldAdID = id;
                    if (RadioButtonWeek.Checked)
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    else if (RadioButtonMonth.Checked)
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td>" + adv.Name + "</td><td ></td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    else
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td >" + adv.Name + "</td><td ></td>" + CreateColumnByCountDate(numberofAllDay + 2) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td >" + adv.Name + "</td><td ></td>" + CreateColumnByCountDate(numberofAllDay + 2) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr style = \"background: #ECE5E5;font-weight: bold; \"><td >" + adv.Name + "</td><td ></td>" + CreateColumnByCountDate(numberofAllDay + 2) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    return strB.ToString();
                }
            }
            return "";
        }

        string GetBrandName(long id, ref long oldBrandID)
        {
            string[] ListBrID = ListBrandID.Value.Split(';');
            StringBuilder strB = new StringBuilder("");
            if (id == oldBrandID)
                return "";
            long cost = 0;
            double costUSD = 0;
            foreach (ArrayList item in arraylist)
            {
                if ((long)item[1] == id)
                {
                    cost += (long)item[4];
                    costUSD += (double)item[5];
                }
            }
            for (int i = 0; i < ListBrID.Length; ++i)
            {
                //for (int i = 0; i < RadListBoxBrand.Items.Count(); ++i)
                //{
                //    if (id.ToString() == RadListBoxBrand.Items[i].Value)
                //    {
                if (id.ToString() == ListBrID[i])
                {
                    Brand br = BrandDA.SelectByID(id);
                    oldBrandID = id;
                    if (RadioButtonWeek.Checked)
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    else if (RadioButtonMonth.Checked)
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    else
                    {
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                        else
                        {
                            strB.Append("<tr><td></td><td>" + br.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay + 1) + "<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                        }
                    }
                    return strB.ToString();
                }

            }
            return "";
        }

        string GetCampaignName(long id, ref long oldCamID)
        {
            string[] ListCampID = ListCampaignID.Value.Split(';');
            StringBuilder strB = new StringBuilder("");
            if (id == oldCamID)
                return "";

            //for (int i = 0; i < RadListBoxCampaign.Items.Count(); ++i)
            //{
            //    if (id.ToString() == RadListBoxCampaign.Items[i].Value)
            //    {
            for (int i = 0; i < ListCampID.Length; ++i)
            {
                if (id.ToString() == ListCampID[i])
                {
                    Campaign camp = CampaignDA.SelectByID(id);
                    oldCamID = id;
                    if (isExportExcel)
                    {
                        if (RadioButtonWeek.Checked)
                        {
                            string strTrim = camp.Name;
                            strTrim = strTrim.Remove(13) + "...";
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                        else if (RadioButtonMonth.Checked)
                        {
                            string strTrim = camp.Name;
                            strTrim = strTrim.Remove(13) + "...";
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                        else
                        {
                            string strTrim = camp.Name;
                            if (strTrim.Length > 13)
                            {
                                strTrim = strTrim.Remove(13) + "...";
                            }
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td >" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                    }
                    else
                    {
                        if (RadioButtonWeek.Checked)
                        {
                            string strTrim = camp.Name;
                            strTrim = strTrim.Remove(13) + "...";
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                        else if (RadioButtonMonth.Checked)
                        {
                            string strTrim = camp.Name;
                            strTrim = strTrim.Remove(13) + "...";
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                        else
                        {
                            string strTrim = camp.Name;
                            if (strTrim.Length > 13)
                            {
                                strTrim = strTrim.Remove(13) + "...";
                            }
                            if (cbxUSD.Checked && cbxVND.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else if (cbxVND.Checked && !cbxUSD.Checked)
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td >" + campaignCost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                            else
                            {
                                strB.Append("<tr><td></td><td></td><td onmouseover='ShowThisCamp(this)' onmouseout='HideThisCamp(this)'>" + strTrim + "<div class='tooltipCampaign'>" + camp.Name + "</div></td><td></td>" + CreateColumnByCountDate(numberofAllDay) + "<td>" + campaignCostUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
                            }
                        }
                    }
                    return strB.ToString();
                }
            }
            return "";
        }

        string GetSiteName(DateBannerRunCollection collect)
        {
            StringBuilder strB = new StringBuilder("");
            long cost = 0;
            double costUSD = 0;
            collect = new DateBannerRunCollection(from item in collect orderby item.Banner.Page.SiteID.Value select item);
            long siteID = collect[0].Banner.Page.SiteID.Value;
            string[] arrTd = new string[numberofAllDay + 1];

            strB.Append("<tr><td></td><td></td><td></td><td>" + collect[0].Banner.Page.Site.Name + "</td>");
            if (RadioButtonMonth.Checked)
            {
                DateTime dateTemp = firstdate;
                if (FirstDayOfMonthStartCamp.Year == LastDayOfMonthEndCamp.Year)
                {
                    arrTd = new string[LastDayOfMonthEndCamp.Month - FirstDayOfMonthStartCamp.Month + 1];
                }
                else
                {
                    int numberMonth = 0;
                    for (int i = FirstDayOfMonthStartCamp.Year; i <= LastDayOfMonthEndCamp.Year; ++i)
                    {
                        if (i == FirstDayOfMonthStartCamp.Year)
                        {
                            numberMonth += 12 - FirstDayOfMonthStartCamp.Month + 1;
                        }
                        else if (i == LastDayOfMonthEndCamp.Year)
                        {
                            numberMonth += LastDayOfMonthEndCamp.Month;
                        }
                        else
                        {
                            numberMonth += 12;
                        }
                    }
                    arrTd = new string[numberMonth];
                }
                dateTemp = new DateTime(FirstDayOfMonthStartCamp.Year, FirstDayOfMonthStartCamp.Month, 1).AddMonths(1).AddDays(-1);
                arrTd[0] = "<td  ></td>";
                for (int j = 1; j < arrTd.Length - 1; ++j)
                {
                    // dateTemp = dateTemp.AddMonths(1);
                    //if (dateTemp.Month < 12)
                    //{
                    //    dateTemp = new DateTime(dateTemp.Year, dateTemp.Month + 1, 1).AddMonths(1).AddDays(-1);
                    //}
                    //else
                    //{
                    //    dateTemp = new DateTime(dateTemp.Year, dateTemp.Month + 1, 1).AddMonths(1).AddDays(-1);
                    //}
                    arrTd[j] = "<td ></td>";
                }
                dateTemp = new DateTime(LastDayOfMonthEndCamp.Year, LastDayOfMonthEndCamp.Month, 1).AddMonths(1).AddDays(-1);
                arrTd[arrTd.Length - 1] = "<td ></td>";
                foreach (var item in collect)
                {
                    if (item.Banner.Page.SiteID.Value != siteID) // neu khac site
                    {
                        for (int i = 0; i < arrTd.Length; ++i)
                        {
                            strB.Append(arrTd[i]);
                        }

                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else
                        {
                            strB.Append("<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        cost = 0;
                        costUSD = 0;
                        strB.Append("</tr><tr><td></td><td></td><td></td><td>" + item.Banner.Page.Site.Name + "</td>");
                        siteID = item.Banner.Page.SiteID.Value;
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        //to mau cho ngay nao chay
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);
                    }
                    else
                    {
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        //to mau cho ngay nao chay
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);
                    }
                }
                for (int i = 0; i < arrTd.Length; ++i)
                {
                    strB.Append(arrTd[i]);
                }
            }
            else if (RadioButtonWeek.Checked)
            {
                if (FirstDayOfMonthStartCamp.Year == LastDayOfMonthEndCamp.Year)
                {
                    arrTd = new string[weekofyearLast - weekofyearFirst + 1];
                }
                else
                {
                    int numberWeeks = 0;
                    for (int i = FirstDayOfMonthStartCamp.Year; i <= LastDayOfMonthEndCamp.Year; ++i)
                    {
                       
                        if (i == FirstDayOfMonthStartCamp.Year)
                        {
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekofirstdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            numberWeeks += Weekoflastdayyear - Weekofirstdayyear + 1;
                        }
                        else if (i == LastDayOfMonthEndCamp.Year)
                        {
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            numberWeeks += Weekoflastdayyear;
                        }
                        else
                        {
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            numberWeeks += Weekoflastdayyear;
                        }
                    }
                    arrTd = new string[numberWeeks];
                }
                int numberofday1 = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                if (numberofday1 == 0)
                    numberofday1 = 1;
                else
                    numberofday1 = 8 - numberofday1;
                int numberofday2 = (int)LastDayOfMonthEndCamp.DayOfWeek;
                if (numberofday2 == 0)
                    numberofday2 = 1;
                arrTd[0] = "<td  </td>";
                for (int j = 1; j < arrTd.Length - 1; ++j)
                {
                    arrTd[j] = "<td> </td>";
                }
                arrTd[arrTd.Length - 1] = "<td ></td>";

                foreach (var item in collect)
                {
                    if (item.Banner.Page.SiteID.Value != siteID) // neu khac site
                    {
                        //tuan dau co chay hay ko
                        for (int i = 0; i < arrTd.Length; ++i)
                        {
                            strB.Append(arrTd[i]);
                        }
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else
                        {
                            strB.Append("<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        cost = 0;
                        costUSD = 0;
                        strB.Append("</tr><tr><td></td><td></td><td></td><td>" + item.Banner.Page.Site.Name + "</td>");
                        siteID = item.Banner.Page.SiteID.Value;
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        //to mau cho ngay nao chay
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);
                    }
                    else
                    {
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        //to mau cho ngay nao chay
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);
                    }
                }
                for (int i = 0; i < arrTd.Length; ++i)
                {
                    strB.Append(arrTd[i]);
                }
            }
            else
            {
                for (int i = 0; i <= numberofAllDay; ++i)
                {
                    arrTd[i] = "<td></td>";
                }
                foreach (var item in collect)
                {
                    campaignid = item.Banner.CampaignID.Value;
                    siteid = item.Banner.Page.SiteID.Value;
                    //dateruncampaign = item.Date.Value;
                    if (item.Banner.Page.SiteID.Value != siteID)
                    {
                        for (int i = 0; i <= numberofAllDay; ++i)
                        {
                            strB.Append(arrTd[i]);
                            arrTd[i] = "<td></td>";
                        }
                        if (cbxUSD.Checked && cbxVND.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else if (cbxVND.Checked && !cbxUSD.Checked)
                        {
                            strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        else
                        {
                            strB.Append("<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td>");
                        }
                        cost = 0;
                        costUSD = 0;
                        strB.Append("</tr><tr><td></td><td></td><td></td><td>" + item.Banner.Page.Site.Name + "</td>");
                        siteID = item.Banner.Page.SiteID.Value;
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        //to mau cho ngay nao chay
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);
                    }
                    else
                    {
                        //to mau cho ngay nao chay
                        PositionPrice pospri = PositionPriceDA.SelectByPositionIDAndDate(item.Banner.PositionID.Value, item.Date.Value);
                        cost += pospri.Price.Value;
                        Rate rate = RateDA.SelectRateByMonth(item.Date.Value.Month);
                        costUSD += pospri.Price.Value * rate.ExchangeRate.Value * 1000;
                        AddDateRunColor(item.Date.Value, ref arrTd, collect, siteID);

                    }
                }

                for (int i = 0; i <= numberofAllDay; ++i)
                {
                    strB.Append(arrTd[i]);
                }
            }
            if (cbxUSD.Checked && cbxVND.Checked)
            {
                strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td><td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
            }
            else if (cbxVND.Checked && !cbxUSD.Checked)
            {
                strB.Append("<td >" + cost.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
            }
            else
            {
                strB.Append("<td>" + costUSD.ToString("#,#", CultureInfo.InvariantCulture) + "</td></tr>");
            }
            return strB.ToString();
        }

        void AddDateRunColor(DateTime date, ref string[] arrTd, DateBannerRunCollection collect, long siteID)
        {
            DateTime mDate = FirstDayOfMonthStartCamp;
            if (RadioButtonMonth.Checked)
            {
                for (int i = 0; i < numberofAllDay; ++i)
                {
                    if (date.Date == mDate.Date)
                    {
                        DateTime dateTemp = new DateTime(firstdate.Year, firstdate.Month, 1).AddMonths(1).AddDays(-1);
                        int FirstTemp = firstdate.Month;
                        int LastTemp = lastdate.Month;
                        DateTime DateLastMonth = new DateTime(LastDayOfMonthEndCamp.Year, LastDayOfMonthEndCamp.Month, 1).AddMonths(1).AddDays(-1);
                        if (FirstTemp == date.Month)
                        {
                            collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < DateLastMonth.AddDays(1) select item);
                            string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, DateLastMonth.AddDays(1));
                            arrTd[0] = "<td style='background:#0066FF' onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                            break;
                            //arrTd[0] = "<td  style='background:#0066FF' colspan=\"" + dateTemp.Day + "\"</td>";
                            //return;
                        }
                        FirstTemp = date.Month;
                        // dateTemp = new DateTime(dateTemp.Year, dateTemp.Month, 1).AddMonths(1).AddDays(-1);
                        int temp = date.Month - dateTemp.Month;
                        //if (temp == 0)
                        //    temp = 1;
                        for (int j = 1; j < arrTd.Length - 1; ++j)
                        {
                            if (temp == j)
                            {
                                dateTemp = new DateTime(date.Year, date.Month, 1);
                                dateTemp = dateTemp.AddMonths(1).AddDays(-1);
                                collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < DateLastMonth.AddDays(1) select item);
                                string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, DateLastMonth.AddDays(1));
                                arrTd[j] = "<td style='background:#0066FF'  onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                                break;
                                //arrTd[j] = "<td style='background:#0066FF' colspan=\"" + dateTemp.Day + "\"></td>";
                                //return;
                            }
                        }
                        if (LastTemp == date.Month)
                        {
                            dateTemp = new DateTime(LastDayOfMonthEndCamp.Year, LastDayOfMonthEndCamp.Month, 1).AddMonths(1).AddDays(-1);
                            collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < DateLastMonth.AddDays(1) select item);
                            string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, DateLastMonth.AddDays(1));
                            arrTd[arrTd.Length - 1] = "<td style='background:#0066FF' onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                            break;
                            //arrTd[arrTd.Length - 1] = "<td style='background:#0066FF'  colspan=\"" + dateTemp.Day + "\"</td>";
                            //return;
                        }
                    }
                    else
                    {
                        mDate = mDate.AddDays(1);
                    }
                }
            }
            else if (RadioButtonWeek.Checked)
            {
                //if (FirstDayOfMonthStartCamp.Year == LastDayOfMonthEndCamp.Year)
                //{
                    for (int i = 0; i < numberofAllDay; ++i)
                    {
                        if (date.Date == mDate.Date)
                        {
                            int numberofday1 = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                            if (numberofday1 == 0)
                                numberofday1 = 1;
                            else
                                numberofday1 = 8 - numberofday1;
                            int numberofday2 = (int)LastDayOfMonthEndCamp.DayOfWeek;
                            if (numberofday2 == 0)
                                numberofday2 = 1;
                            int weekofyearFirstTemp = weekofyearFirst;
                            int weekofyearLastTemp = weekofyearLast;
                            DateTime dateLastWeek = date;
                            for (int j = 0; j < 8; ++j)
                            {
                                if (dateLastWeek.DayOfWeek != DayOfWeek.Sunday)
                                {
                                    dateLastWeek = dateLastWeek.AddDays(1);
                                }
                                else
                                    break;
                            }
                            if (CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) == weekofyearFirst)
                            {
                                collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < dateLastWeek.AddDays(1) select item);
                                string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, dateLastWeek.AddDays(1));
                                arrTd[0] = "<td style='background:#0066FF'  onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                                break;
                            }
                            weekofyearFirstTemp = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            int temp = weekofyearFirstTemp - weekofyearFirst;
                            for (int j = 1; j < arrTd.Length - 1; ++j)
                            {
                                if (temp == j)
                                {
                                    collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < dateLastWeek.AddDays(1) select item);
                                    string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, dateLastWeek.AddDays(1));
                                    arrTd[j] = "<td style='background:#0066FF'  onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                                    break;
                                    // arrTd[j] = "<td style='background:#0066FF' colspan=\"7\"></td>";
                                }
                            }
                            if (CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) == weekofyearLast)
                            {
                                arrTd[arrTd.Length - 1] = "<td style='background:#0066FF' colspan=\"" + numberofday2 + "\"</td>";
                            }
                        }
                        else
                        {
                            mDate = mDate.AddDays(1);
                        }
                    }
                //}
                //else
                //{
                //    for (int i = 0; i < numberofAllDay; ++i)
                //    {
                //        if (date.Date == mDate.Date)
                //        {
                //            int numberofday1 = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                //            if (numberofday1 == 0)
                //                numberofday1 = 1;
                //            else
                //                numberofday1 = 8 - numberofday1;
                //            int numberofday2 = (int)LastDayOfMonthEndCamp.DayOfWeek;
                //            if (numberofday2 == 0)
                //                numberofday2 = 1;
                //            int weekofyearFirstTemp = weekofyearFirst;
                //            int weekofyearLastTemp = weekofyearLast;
                //            DateTime dateLastWeek = date;
                //            for (int j = 0; j < 8; ++j)
                //            {
                //                if (dateLastWeek.DayOfWeek != DayOfWeek.Sunday)
                //                {
                //                    dateLastWeek = dateLastWeek.AddDays(1);
                //                }
                //                else
                //                    break;
                //            }
                //            if (CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) == weekofyearFirst)
                //            {
                //                collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < dateLastWeek.AddDays(1) select item);
                //                string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, dateLastWeek.AddDays(1));
                //                arrTd[0] = "<td style='background:#0066FF'  onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                //                break;
                //            }
                //            weekofyearFirstTemp = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                //            int temp = weekofyearFirstTemp - weekofyearFirst;
                //            for (int j = 1; j < arrTd.Length - 1; ++j)
                //            {
                //                if (temp == j)
                //                {
                //                    collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < dateLastWeek.AddDays(1) select item);
                //                    string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, dateLastWeek.AddDays(1));
                //                    arrTd[j] = "<td style='background:#0066FF'  onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                //                    break;
                //                    // arrTd[j] = "<td style='background:#0066FF' colspan=\"7\"></td>";
                //                }
                //            }
                //            if (CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) == weekofyearLast)
                //            {
                //                arrTd[arrTd.Length - 1] = "<td style='background:#0066FF' colspan=\"" + numberofday2 + "\"</td>";
                //            }
                //        }
                //        else
                //        {
                //            mDate = mDate.AddDays(1);
                //        }
                //    }
                //}
            }
            else
            {
                for (int i = 0; i < numberofAllDay; ++i)
                {
                    if (date.Date == mDate.Date)
                    {
                        collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= mDate.Date && item.Date < mDate.AddDays(1) select item);
                        string siteInfo = GetSiteInfo(collect, siteID, mDate.Date, mDate.AddDays(1));
                        arrTd[i] = "<td style='background:#0066FF' onmouseover='ShowThis(this)' onmouseout='HideThis(this)'><div class='tooltip'>" + siteInfo + "</div></td>";
                        break;
                    }
                    else
                    {
                        mDate = mDate.AddDays(1);
                    }
                }
            }
        }

        string GetSiteInfo(DateBannerRunCollection collect, long siteID, DateTime startDate, DateTime endDate)
        {
            string str = "";
            //if (RadioButtonDay.Checked)
            //{
            str = "<table boder='0' cellspacing='0' cellpadding='0'><tr><td>Page Name</td> <td>Position Name</td></tr>";
            collect = new DateBannerRunCollection(from item in collect where item.Banner.Page.SiteID == siteID && item.Date >= startDate.Date && item.Date < endDate select item);
            foreach (var item in collect)
            {
                str += "<tr><td>";
                str += item.Banner.Page.Name;
                str += "</td><td>";
                str += item.Banner.Position.Name;
                //siteInfo += "<br/>";
                str += "</td></tr>";
            }
            str += "</table>";
            //}
            //else if (RadioButtonWeek.Checked)
            //{

            //}
            //else if (RadioButtonMonth.Checked)
            //{

            //}
            return str;
        }

        string CreateYear()
        {
            StringBuilder strB = new StringBuilder("");
            strB.Append("<tr><td style=\"text-align: center;font-weight: bold; background: #bbb; width: 100px;\">Advertiser name</td><td style=\"text-align: center;font-weight: bold; background: #bbb;  width: 100px;\">Brand name</td><td style=\"text-align: center;font-weight: bold; background: #bbb;  width: 100px\">Campaign Name</td><td style=\"text-align: center;font-weight: bold; background: #bbb; width: 60px\">Site Name</td>");
            DateTime dateTemp = firstdate;
            #region Xem theo ngay
            if (RadioButtonDay.Checked) // xem theo ngay
            {
                int numberOfYear = LastDayOfMonthEndCamp.Year - FirstDayOfMonthStartCamp.Year;
                if (numberOfYear == 0)//neu chi 1 nam 
                {
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((LastDayOfMonthEndCamp - FirstDayOfMonthStartCamp).Days + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else if (numberOfYear == 1) // neu 2 nam
                {
                    DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((MonthOfYear - FirstDayOfMonthStartCamp).Days + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold; \" colspan= \"" + ((LastDayOfMonthEndCamp - MonthOfYear).Days + 1) + "\">");
                    strB.Append("Year: " + LastDayOfMonthEndCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else // neu nhieu nam
                {
                    DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((MonthOfYear - FirstDayOfMonthStartCamp).Days + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    for (int i = FirstDayOfMonthStartCamp.Year + 1; i < LastDayOfMonthEndCamp.Year; ++i)
                    {
                        DateTime firstdayofyear = new DateTime(i, 1, 1);
                        DateTime lastdayofyear = new DateTime(i, 12, 31);
                        strB.Append("<td style=\"text-align: center; background: gold;\" colspan= \"" + ((lastdayofyear - firstdayofyear).Days + 1) + "\">");
                        strB.Append("Year: " + i);
                        strB.Append("</td>");
                    }
                    MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((LastDayOfMonthEndCamp - MonthOfYear).Days + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                }
            }
            #endregion

            #region Xem theo tuan

            else if (RadioButtonWeek.Checked)// xem theo tuan
            {
                int firstWeek, lastWeek;
                int numberOfYear = LastDayOfMonthEndCamp.Year - FirstDayOfMonthStartCamp.Year;
                if (numberOfYear == 0)//neu chi 1 nam 
                {
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((lastWeek - firstWeek) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else if (numberOfYear == 1) // neu 2 nam
                {
                    DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(MonthOfYear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((lastWeek - firstWeek) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(MonthOfYear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold; \" colspan= \"" + ((firstWeek - lastWeek) + 1) + "\">");
                    strB.Append("Year: " + LastDayOfMonthEndCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else // neu nhieu nam
                {
                    DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(MonthOfYear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((lastWeek - firstWeek) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    for (int i = FirstDayOfMonthStartCamp.Year + 1; i < LastDayOfMonthEndCamp.Year; ++i)
                    {
                        DateTime firstdayofyear = new DateTime(i, 1, 1);
                        DateTime lastdayofyear = new DateTime(i, 12, 31);
                        firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstdayofyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(lastdayofyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        strB.Append("<td style=\"text-align: center; background: gold;\" colspan= \"" + ((lastWeek - firstWeek) + 1) + "\">");
                        strB.Append("Year: " + i.ToString());
                        strB.Append("</td>");
                    }
                    MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(MonthOfYear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((lastWeek - firstWeek) + 1) + "\">");
                    strB.Append("Year: " + LastDayOfMonthEndCamp.Year.ToString());
                    strB.Append("</td>");
                }
            }
            #endregion

            #region Xem theo thang
            else // xem theo thang
            {
                int numberOfYear = LastDayOfMonthEndCamp.Year - FirstDayOfMonthStartCamp.Year;
                if (numberOfYear == 0)//neu chi 1 nam 
                {
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((LastDayOfMonthEndCamp.Month - FirstDayOfMonthStartCamp.Month) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else if (numberOfYear == 1) // neu 2 nam
                {
                    //DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((12 - FirstDayOfMonthStartCamp.Month) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    //MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold; \" colspan= \"" + (LastDayOfMonthEndCamp.Month) + "\">");
                    strB.Append("Year: " + LastDayOfMonthEndCamp.Year.ToString());
                    strB.Append("</td>");
                }
                else // neu nhieu nam
                {
                    DateTime MonthOfYear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + ((12 - FirstDayOfMonthStartCamp.Month) + 1) + "\">");
                    strB.Append("Year: " + FirstDayOfMonthStartCamp.Year.ToString());
                    strB.Append("</td>");
                    for (int i = FirstDayOfMonthStartCamp.Year + 1; i < LastDayOfMonthEndCamp.Year; ++i)
                    {
                        DateTime firstdayofyear = new DateTime(i, 1, 1);
                        DateTime lastdayofyear = new DateTime(i, 12, 31);
                        strB.Append("<td style=\"text-align: center; background: gold;\" colspan= \"" + (12) + "\">");
                        strB.Append("Year: " + i.ToString());
                        strB.Append("</td>");

                    }
                    MonthOfYear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    strB.Append("<td style=\"text-align: center;font-weight: bold; background: gold;\" colspan= \"" + (LastDayOfMonthEndCamp.Month) + "\">");
                    strB.Append("Year: " + LastDayOfMonthEndCamp.Year.ToString());
                    strB.Append("</td>");
                }
            }
            #endregion
            if (cbxUSD.Checked && cbxVND.Checked)
            {
                strB.Append("<td style=\";font-weight: bold; text-align: center\" colspan= \"2\">Total cost </td></tr>");
            }
            else if (cbxVND.Checked && !cbxUSD.Checked)
            {
                strB.Append("<td style=\";font-weight: bold; text-align: center\" >Total cost </td></tr>");
            }
            else
            {
                strB.Append("<td style=\";font-weight: bold; text-align: center\" >Total cost </td></tr>");
            }
            return strB.ToString();
        }

        string CreateMonth()
        {
            StringBuilder strB = new StringBuilder("");
            strB.Append("<tr><td></td><td></td><td></td><td></td>");
            DateTime dateTemp = firstdate;
            if (RadioButtonDay.Checked) // xem theo ngay
            {
                //neu 1 nam
                if (firstdate.Year == lastdate.Year)
                {
                    for (int i = firstdate.Month; i <= lastdate.Month; ++i)
                    {
                        dateTemp = new DateTime(dateTemp.Year, dateTemp.Month, 1).AddMonths(1).AddDays(-1);
                        strB.Append("<td style=\"text-align: center;font-weight: bold; \" colspan= \"" + dateTemp.Day + "\">");
                        strB.Append("Month: " + i.ToString());
                        strB.Append("</td>");
                        dateTemp = dateTemp.AddDays(1);
                    }
                }
                else  // neu nhieu nam
                {
                    for (int i = firstdate.Year; i <= lastdate.Year; ++i)
                    {
                        if (i == firstdate.Year)
                        {
                            for (int j = firstdate.Month; j <= 12; ++j)
                            {
                                dateTemp = new DateTime(i, j, 1).AddMonths(1).AddDays(-1);
                                strB.Append("<td style=\"text-align: center;font-weight: bold; \" colspan= \"" + dateTemp.Day + "\">");
                                strB.Append("Month: " + j.ToString());
                                strB.Append("</td>");
                                dateTemp = dateTemp.AddDays(1);
                            }

                        }
                        else if (i == lastdate.Year)
                        {
                            for (int j = 1; j <= lastdate.Month; ++j)
                            {
                                dateTemp = new DateTime(i, j, 1).AddMonths(1).AddDays(-1);
                                strB.Append("<td style=\"text-align: center;font-weight: bold; \" colspan= \"" + dateTemp.Day + "\">");
                                strB.Append("Month: " + j.ToString());
                                strB.Append("</td>");
                                dateTemp = dateTemp.AddDays(1);
                            }
                        }
                        else
                        {
                            for (int j = 1; j <= 12; ++j)
                            {
                                dateTemp = new DateTime(i, j, 1).AddMonths(1).AddDays(-1);
                                strB.Append("<td style=\"text-align: center;font-weight: bold; \" colspan= \"" + dateTemp.Day + "\">");
                                strB.Append("Month: " + j.ToString());
                                strB.Append("</td>");
                                dateTemp = dateTemp.AddDays(1);
                            }
                        }
                    }
                }
            }

            else if (RadioButtonWeek.Checked) //xem theo tuan
            {
                if (firstdate.Year == lastdate.Year) // neu 1 nam
                {
                    int firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    int lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    int startweekofmonth = firstWeek - 1;
                    for (int i = firstdate.Month; i <= lastdate.Month; ++i)
                    {
                        dateTemp = new DateTime(dateTemp.Year, i, 1).AddMonths(1).AddDays(-1);
                        //ngay cuoi thang nay thuoc tuan nao
                        int Weekoflastdaymonth = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTemp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        if (lastWeek > Weekoflastdaymonth)
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (Weekoflastdaymonth - startweekofmonth) + "\">");
                            strB.Append("Month: " + i.ToString());
                            strB.Append("</td>");
                            startweekofmonth = Weekoflastdaymonth;
                        }
                        else
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (lastWeek - startweekofmonth) + "\">");
                            strB.Append("Month: " + i.ToString());
                            strB.Append("</td>");
                        }
                        //dateTemp = dateTemp.AddDays(1);
                    }
                }
                else// neu nhieu nam
                {
                    // xu ly nam dau
                    int firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(FirstDayOfMonthStartCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    DateTime datelastyear = new DateTime(FirstDayOfMonthStartCamp.Year, 12, 31);
                    int lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    int startweekofmonth = firstWeek - 1;
                    for (int i = firstdate.Month; i <= 12; ++i)
                    {
                        dateTemp = new DateTime(dateTemp.Year, i, 1).AddMonths(1).AddDays(-1);
                        //ngay cuoi thang nay thuoc tuan nao
                        int Weekoflastdaymonth = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTemp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        if (lastWeek > Weekoflastdaymonth)
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (Weekoflastdaymonth - startweekofmonth) + "\">");
                            strB.Append("Month: " + i.ToString());
                            strB.Append("</td>");
                            startweekofmonth = Weekoflastdaymonth;
                        }
                        else
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (lastWeek - startweekofmonth) + "\">");
                            strB.Append("Month: " + i.ToString());
                            strB.Append("</td>");
                        }
                        //dateTemp = dateTemp.AddDays(1);
                    }
                    // xu ly cac nam tiep theo
                    for (int i = firstdate.Year + 1; i <= lastdate.Year - 1; ++i)
                    {
                        DateTime firstdateofyear = new DateTime(i, 1, 1);
                        DateTime lastdateofyaer = new DateTime(i, 12, 31);
                        firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstdateofyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(lastdateofyaer, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        startweekofmonth = firstWeek - 1;
                        for (int j = 1; j <= 12; ++j)
                        {
                            dateTemp = new DateTime(i, j, 1).AddMonths(1).AddDays(-1);
                            //ngay cuoi thang nay thuoc tuan nao
                            int Weekoflastdaymonth = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTemp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            if (lastWeek > Weekoflastdaymonth)
                            {
                                strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (Weekoflastdaymonth - startweekofmonth) + "\">");
                                strB.Append("Month: " + j.ToString());
                                strB.Append("</td>");
                                startweekofmonth = Weekoflastdaymonth;
                            }
                            else
                            {
                                strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (lastWeek - startweekofmonth) + "\">");
                                strB.Append("Month: " + j.ToString());
                                strB.Append("</td>");
                            }
                            //dateTemp = dateTemp.AddDays(1);
                        }
                    }
                    // xu ly nam cuoi
                    DateTime firstdateyear = new DateTime(LastDayOfMonthEndCamp.Year, 1, 1);
                    firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstdateyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                    startweekofmonth = firstWeek - 1;
                    for (int j = 1; j <= lastdate.Month; ++j)
                    {
                        dateTemp = new DateTime(lastdate.Year, j, 1).AddMonths(1).AddDays(-1);
                        //ngay cuoi thang nay thuoc tuan nao
                        int Weekoflastdaymonth = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateTemp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        if (lastWeek > Weekoflastdaymonth)
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (Weekoflastdaymonth - startweekofmonth) + "\">");
                            strB.Append("Month: " + j.ToString());
                            strB.Append("</td>");
                            startweekofmonth = Weekoflastdaymonth;
                        }
                        else
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \"  colspan= \"" + (lastWeek - startweekofmonth) + "\">");
                            strB.Append("Month: " + j.ToString());
                            strB.Append("</td>");
                        }
                        //dateTemp = dateTemp.AddDays(1);
                    }
                }
            }
            else// xem theo thang
            {
                if (firstdate.Year == lastdate.Year)
                {
                    for (int i = firstdate.Month; i <= lastdate.Month; ++i)
                    {
                        strB.Append("<td style=\"text-align: center;font-weight: bold; \" >");
                        strB.Append("Month: " + i.ToString());
                        strB.Append("</td>");
                    }
                }
                else // neu nhieu nam
                {
                    for (int i = firstdate.Month; i <= 12; ++i)
                    {
                        strB.Append("<td style=\"text-align: center;font-weight: bold; \" >");
                        strB.Append("Month: " + i.ToString());
                        strB.Append("</td>");
                    }

                    for (int i = firstdate.Year + 1; i <= lastdate.Year - 1; ++i)
                    {
                        for (int j = 1; j <= 12; ++j)
                        {
                            strB.Append("<td style=\"text-align: center;font-weight: bold; \" >");
                            strB.Append("Month: " + j.ToString());
                            strB.Append("</td>");
                        }
                    }

                    for (int i = 1; i <= lastdate.Month; ++i)
                    {
                        strB.Append("<td style=\"text-align: center;font-weight: bold; \" >");
                        strB.Append("Month: " + i.ToString());
                        strB.Append("</td>");
                    }
                }
            }
            if (cbxUSD.Checked && cbxVND.Checked)
            {
                strB.Append("<td style=\"font-weight: bold; text-align: center; width: 70px;\">VND(x1,000)</td><td style=\"font-weight: bold; text-align: center; width: 70px;\">USD</td></tr>");
            }
            else if (cbxVND.Checked && !cbxUSD.Checked)
            {
                strB.Append("<td style=\"font-weight: bold; text-align: center; width: 70px;\">VND(x1,000)</td></tr>");
            }
            else
            {
                strB.Append("<td style=\"font-weight: bold; text-align: center; width: 70px;\">USD</td></tr>");
            }
            return strB.ToString();
        }

        string CreateWeek()
        {
            StringBuilder strB = new StringBuilder("");
            strB.Append("<tr><td></td><td></td><td></td><td></td>");
            DateTime dateTemp = firstdate;
            // xu ly tuan dau tien
            if (RadioButtonDay.Checked) // xem theo ngay
            {
                int numberofday = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                if (numberofday == 0)
                {
                    numberofday = 1;
                }
                else
                {
                    numberofday = 8 - numberofday;
                }
                if (FirstDayOfMonthStartCamp.Year == LastDayOfMonthEndCamp.Year)
                {
                    // get number of week

                    strB.Append("<td style=\"text-align: center; font-weight: bold;\" colspan= \"" + numberofday.ToString() + "\">");
                    strB.Append("Week: " + weekofyearFirst.ToString());
                    strB.Append("</td>");
                    // xu ly cac tuan nam giua
                    for (int i = weekofyearFirst + 1; i < weekofyearLast; ++i)
                    {
                        strB.Append("<td style=\"text-align: center; font-weight: bold; \" colspan= \"7\">");
                        strB.Append("Week: " + i.ToString());
                        strB.Append("</td>");
                    }
                    // xu ly tuan cuoi cung
                    numberofday = (int)LastDayOfMonthEndCamp.DayOfWeek;
                    if (numberofday == 0)
                    {
                        numberofday = 7;
                    }
                    strB.Append("<td style=\"text-align: center; font-weight: bold; \" colspan= \"" + numberofday.ToString() + "\">");
                    strB.Append("Week: " + weekofyearLast.ToString());
                    strB.Append("</td>");
                }
                else
                {
                    for (int i = FirstDayOfMonthStartCamp.Year; i <= LastDayOfMonthEndCamp.Year; ++i)
                    {
                        if (i == FirstDayOfMonthStartCamp.Year)
                        {
                            strB.Append("<td style=\"text-align: center; font-weight: bold;\" colspan= \"" + numberofday.ToString() + "\">");
                            strB.Append("Week: " + weekofyearFirst.ToString());
                            strB.Append("</td>");
                            DateTime datelastyear = new DateTime(i, 12, 30);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = weekofyearFirst+1; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold;\" colspan= \"7\">");
                                strB.Append("Week: " + j.ToString());
                                strB.Append("</td>");
                            }
                        }
                        else if (i == LastDayOfMonthEndCamp.Year)
                        {
                            numberofday = (int)LastDayOfMonthEndCamp.DayOfWeek;
                            if (numberofday == 0)
                            {
                                numberofday = 1;
                            }
                            DateTime datefirstyear = new DateTime(i, 1, 1);
                            int Weekofirstdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(LastDayOfMonthEndCamp, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = 1; j <= Weekofirstdayyear-1; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold;\" colspan= \"7\">");
                                strB.Append("Week: " + j.ToString());
                                strB.Append("</td>");
                            }
                            strB.Append("<td style=\"text-align: center; font-weight: bold; \" colspan= \"" + numberofday.ToString() + "\">");
                            strB.Append("Week: " + weekofyearLast.ToString());
                            strB.Append("</td>");
                        }
                        else
                        {
                            DateTime datelastyear = new DateTime(i,12,31);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

                            for (int j = 1; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold; \" colspan= \"7\">");
                                strB.Append("Week: " + i.ToString());
                                strB.Append("</td>");
                            }
                        }
                    }
                }
            }
            else if (RadioButtonWeek.Checked) // xem theo tuan
            {
                int numberofday = (int)FirstDayOfMonthStartCamp.DayOfWeek;
                if (numberofday == 0)
                {
                    numberofday = 1;
                }
                else
                {
                    numberofday = 8 - numberofday;
                }
                if (FirstDayOfMonthStartCamp.Year == LastDayOfMonthEndCamp.Year)
                {
                    // get number of week

                    strB.Append("<td style=\"text-align: center; font-weight: bold;\" >");
                    strB.Append("Week: " + weekofyearFirst.ToString());
                    strB.Append("</td>");
                    // xu ly cac tuan nam giua
                    for (int i = weekofyearFirst + 1; i < weekofyearLast; ++i)
                    {
                        strB.Append("<td style=\"text-align: center; font-weight: bold; \">");
                        strB.Append("Week: " + i.ToString());
                        strB.Append("</td>");
                    }
                    // xu ly tuan cuoi cung
                    numberofday = (int)LastDayOfMonthEndCamp.DayOfWeek;
                    if (numberofday == 0)
                    {
                        numberofday = 1;
                    }
                    strB.Append("<td style=\"text-align: center; font-weight: bold; \" >");
                    strB.Append("Week: " + weekofyearLast.ToString());
                    strB.Append("</td>");
                }
                else //tu 2 nam
                {
                    // get number of week
                    for (int i = FirstDayOfMonthStartCamp.Year; i <= LastDayOfMonthEndCamp.Year; ++i)
                    {
                        if (i == FirstDayOfMonthStartCamp.Year)
                        {
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = weekofyearFirst; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold; \">");
                                strB.Append("Week: " + j.ToString());
                                strB.Append("</td>");
                            }
                        }
                        else if (i == LastDayOfMonthEndCamp.Year)
                        {
                            DateTime datefirstyear = new DateTime(i, 1, 1);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datefirstyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = Weekoflastdayyear; j <= weekofyearLast; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold; \">");
                                strB.Append("Week: " + j.ToString());
                                strB.Append("</td>");
                            }
                        }
                        else
                        {
                            DateTime datefirstyear = new DateTime(i, 1, 1);
                            DateTime datelastyear = new DateTime(i, 12, 31);
                            int Weekofirstdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datefirstyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            int Weekoflastdayyear = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(datelastyear, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            for (int j = Weekofirstdayyear; j <= Weekoflastdayyear; ++j)
                            {
                                strB.Append("<td style=\"text-align: center; font-weight: bold; \">");
                                strB.Append("Week: " + j.ToString());
                                strB.Append("</td>");
                            }
                        }
                    }
                }
            }
            else // xem theo thang
            {

            }
            if (cbxUSD.Checked && cbxVND.Checked)
            {
                strB.Append("<td ></td><td ></td></tr>");
            }
            else if (cbxVND.Checked && !cbxUSD.Checked)
            {
                strB.Append("<td ></td></tr>");
            }
            else
            {
                strB.Append("<td ></td></tr>");
            }
            return strB.ToString();
        }

        string CreateDay()
        {
            StringBuilder strB = new StringBuilder("");
            strB.Append("<tr><td></td><td></td><td></td><td></td>");
            //lay ngay dau tien cua thang co chay campaign
            DateTime dateTemp = FirstDayOfMonthStartCamp;
            while (dateTemp.Date <= LastDayOfMonthEndCamp.Date) // lap den khi gap ngay cuoi cung cua thang có chay campaign
            {
                strB.Append("<td>");
                strB.Append(dateTemp.Date.ToString("dd"));
                strB.Append("</td>");
                dateTemp = dateTemp.AddDays(1);
            }
            if (cbxUSD.Checked && cbxVND.Checked)
            {
                strB.Append("<td ></td><td ></td></tr>");
            }
            else if (cbxVND.Checked && !cbxUSD.Checked)
            {
                strB.Append("<td ></td></tr>");
            }
            else
            {
                strB.Append("<td ></td></tr>");
            }
            return strB.ToString();
        }

        protected void btnSaveReport_Click(object sender, EventArgs e)
        {
            isExportExcel = true;
            GetData();
            MakeDisplay();
            int i = 1;
            while (i > 0)
            {
                int index = result.IndexOf("<div class='tooltipCampaign'>");
                if (index < 0)
                    break;
                int index2 = result.IndexOf("</div>", index);
                int count = index2 - index;
                result = result.Remove(index, count);
                i = index;
            }
            i = 1;
            while (i > 0)
            {
                int index = result.IndexOf("<div class='tooltip'>");
                if (index < 0)
                    break;
                int index2 = result.IndexOf("</div>", index);
                int count = index2 - index;
                result = result.Remove(index, count);
                i = index;
            }
            //**************
            //var excelfile = new ExcelFile();
            //var worksheet = excelfile.Worksheets.Add("PlanReport");

            //**************
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/ms-excel";
            Response.Charset = "utf-8";
            Response.AddHeader("Content-Disposition", "attachment;filename=PlantReport.xls");
            Response.ContentEncoding = Encoding.UTF8;
            result = result.Replace("<table id='PlanReport'  cellspacing='0' cellpadding='0'>", "<html><head><meta http-equiv=\"content-type\" content=\"text/html; charset=utf-8\"></head><body><table id='PlanReport' border = '1'  cellspacing='0' cellpadding='0'>");
            result = result.Replace("</table>", "</table></body></html>");
            Response.Write(result);
            Response.End();
        }
    }
}