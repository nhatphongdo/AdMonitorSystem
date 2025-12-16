using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class ImportDataPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void chooseFileButton_Click(object sender, EventArgs e)
        {
            string sFolderPath = Server.MapPath("~");
            sFolderPath += "../";
            HttpPostedFile myFile = excellFile.PostedFile;
            string sFileName = myFile.FileName;
            myFile.SaveAs(string.Format(@"{0}\{1}", sFolderPath, sFileName));
            sFolderPath += "/" + sFileName;
            ArrayList arrSheet = GetSheetName(sFolderPath);
            GridView2.DataSource = arrSheet;
            GridView2.DataBind();
            DataSet ds = GetDataExcel(sFolderPath, "2012");
            //DataSet ds2 = GetDataExcel(sFolderPath, "PageID_RD");
            //DataSet ds = GetDataExcel(sFolderPath, "online");
            DataTable dt = ds.Tables[0];
            //DataTable dt2 = ds2.Tables[0];
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            //ImportSector(dt);
            //ImportSector_Group(dt);
            //ImportSector_Group_Product(dt);
            ////ImportBrand(dt);
            //ImportModel_Campaign(dt);
            //ImportPosition(dt);
            ImportBanner(dt);
            //InsertPageID(dt, dt2);
        }

        private void ImportBanner(DataTable dt)
        {
            ArrayList arr = new ArrayList();
            long bannerID = 0;
            string campName = "", proName = "", brName = "";
            long campaignID = 0;
            int pID = 0, posID = 0;
            for (int i = 0; i < dt.Rows.Count; ++i)
            {
                DateTime dateRun = new DateTime();
                dateRun = Convert.ToDateTime(dt.Rows[i][0].ToString());
                dateRun = dateRun.Date;
                int month = dateRun.Month;
                int day = dateRun.Day;
                string siteName = dt.Rows[i][1].ToString();
                int pageID = Convert.ToInt32(dt.Rows[i][2].ToString());
                string typepageName = dt.Rows[i][3].ToString();
                string productName = dt.Rows[i][4].ToString();
                string brandName = dt.Rows[i][5].ToString();
                string campaignName = dt.Rows[i][6].ToString();
                string positionName = dt.Rows[i][7].ToString();
                string size = dt.Rows[i][8].ToString();
                long cost = long.Parse(dt.Rows[i][9].ToString());
                campName = campName.Replace(" ", "");
                proName = proName.Replace(" ", "");
                brName = brName.Replace(" ", "");
                PositionPriceCollection positionPriceCollect = PositionDA.SelectByName(positionName);
                int PosiID = 0;
                Site site1 = SiteDA.SelectByName(siteName);
                Data.Page page1 = Data.PageDA.SelectByID(pageID);
                foreach (var positionPrice in positionPriceCollect)
                {
                    if (string.Compare(positionPrice.Position.Name, positionName, false) == 0 && string.Compare(positionPrice.Position.Size.ToLower(), size.ToLower(), true) == 0 && positionPrice.Price.Value == cost && positionPrice.Position.SiteID == site1.ID && positionPrice.Position.TypePageID == page1.TypePageID)
                    {
                        PosiID = positionPrice.PositionID.Value;
                        break;
                    }
                }
                if (string.Compare(campName, campaignName.Replace(" ", ""), false) != 0 || string.Compare(brName, brandName.Replace(" ", ""), false) != 0 || string.Compare(proName, productName.Replace(" ", ""), false) != 0 || pageID != pID || PosiID != posID)
                {
                    campName = campaignName;
                    proName = productName;
                    brName = brandName;
                    campaignID = 0;
                    pID = pageID;
                    //if (PosiID > 0)
                    //{
                    //    posID = PosiID;
                    //}
                    CampaignCollection campaigncollect = CampaignDA.SelectByName(campaignName);
                    foreach (var campItem in campaigncollect)
                    {
                        if (campItem.Model.Brand != null)
                        {
                            if (string.Compare(campItem.Model.Brand.Name.Replace(" ", ""), brandName.Replace(" ", ""), false) == 0)
                            {
                                if (campItem.Model.Brand.Product != null)
                                {
                                    if (string.Compare(campItem.Model.Brand.Product.Name.Replace(" ", ""), productName.Replace(" ", ""), false) == 0)
                                    {
                                        campaignID = campItem.ID;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    if (campaignID > 0)
                    {
                        BannerCollection bannerOld = new BannerCollection();
                        if (PosiID > 0)
                        {
                            bannerOld = BannerDA.SelectByCampaignID(campaignID, PosiID, pageID);
                        }
                        if (bannerOld.Count > 0)//co banner cho campaign nay roi thi them ngay chay cho banner nay va update thong tin cho campaign
                        {
                            DateBannerRunCollection datebannerrunCollect = DateBannerRunDA.SelectByBannerID(bannerOld[0].ID);
                            if (datebannerrunCollect.Count > 0)
                            {
                                bool flag = false;
                                foreach (var datebannerrun in datebannerrunCollect)
                                {
                                    if (datebannerrun.Date.Value.Date == dateRun.Date)
                                    {
                                        bannerID = datebannerrun.BannerID.Value;
                                        flag = true;
                                        break;
                                    }
                                }
                                if (!flag)
                                {
                                    InsertDateBannerRun(bannerOld[0].ID, dateRun);
                                    bannerID = bannerOld[0].ID;
                                    UpdateCampaign(campaignID, dateRun);
                                }
                            }
                        }
                        else
                        {
                            PositionPriceCollection positionPricecollect = PositionDA.SelectByName(positionName);
                            Site site = SiteDA.SelectByName(siteName);
                            Data.Page page = Data.PageDA.SelectByID(pageID);
                            bool qqq = false;
                            if (positionPricecollect.Count > 0)
                            {
                                foreach (var ps in positionPricecollect)
                                {
                                    if (string.Compare(ps.Position.Name, positionName, false) == 0 && string.Compare(ps.Position.Size.ToLower(), size.ToLower(), true) == 0 && ps.Price.Value == cost && ps.Position.SiteID == site.ID && ps.Position.TypePageID == page.TypePageID)
                                    {
                                        PositionPrice posPrice = new PositionPrice();
                                        posPrice.PositionID = ps.PositionID;
                                        if (cost == 0)
                                        {
                                            posPrice.Price = 0;
                                        }
                                        else
                                        {
                                            posPrice.Price = cost;
                                        }
                                        posPrice.DateModify = new DateTime(dateRun.Year, dateRun.Month, 01);
                                        posPrice.IsDeleted = false;
                                        PositionPriceDA.Insert(posPrice);
                                        PosiID = int.Parse(ps.PositionID.ToString());
                                        qqq = true;
                                        break;
                                    }
                                }
                            }
                            if (positionPricecollect.Count == 0 || !qqq)
                            {
                                Position position = new Position();
                                position.Name = positionName;
                                position.SiteID = site.ID;
                                position.Size = size;
                                position.TypePageID = page.TypePageID;
                                position.IsDeleted = false;
                                long positionID = PositionDA.Insert(position);
                                PositionPrice posPrice = new PositionPrice();
                                posPrice.PositionID = int.Parse(positionID.ToString());
                                if (cost == 0)
                                {
                                    posPrice.Price = 0;
                                }
                                else
                                {
                                    posPrice.Price = cost;
                                }
                                posPrice.DateModify = new DateTime(dateRun.Year, dateRun.Month, 01);
                                posPrice.IsDeleted = false;
                                PositionPriceDA.Insert(posPrice);
                                PosiID = int.Parse(positionID.ToString());
                            }
                            bannerOld = BannerDA.SelectByCampaignID(campaignID, PosiID, pageID);
                            if (bannerOld.Count == 0)
                            {
                                Data.Banner banner = new Data.Banner();
                                banner.IsDeleted = false;
                                banner.CampaignID = campaignID;
                                banner.PositionID = PosiID;
                                posID = PosiID;
                                banner.PageID = pageID;
                                banner.ModifyDate = banner.CreateDate = new DateTime(2011, 12, 31);
                                banner.ModifyUser = "adm";
                                banner.ExpandRatio = 1;
                                bannerID = BannerDA.Insert(banner);

                                InsertDateBannerRun(bannerID, dateRun);
                                UpdateCampaign(campaignID, dateRun);
                            }
                            else
                            {
                                InsertDateBannerRun(bannerOld[0].ID, dateRun);
                                UpdateCampaign(campaignID, dateRun);
                            }
                        }
                    }
                }
                else
                {
                    if (campaignID > 0 && bannerID > 0)
                    {
                        InsertDateBannerRun(bannerID, dateRun);
                        UpdateCampaign(campaignID, dateRun);
                    }
                }
            }
            GridView1.DataSource = arr;
            GridView1.DataBind();
        }

        private void InsertPageID(DataTable dt, DataTable dtPageID)
        {
            ArrayList arr = new ArrayList();
            for (int i = 0; i < dt.Rows.Count; ++i)
            {
                string siteName = dt.Rows[i][1].ToString();
                //int pageID = int.Parse(dt.Rows[i][2].ToString());
                string typePageName = dt.Rows[i][3].ToString();

                for (int j = 0; j < dtPageID.Rows.Count; ++j)
                {
                    string _siteName = dtPageID.Rows[j][0].ToString();
                    int _pageID = int.Parse(dtPageID.Rows[j][1].ToString());
                    string _typePageName = dtPageID.Rows[j][2].ToString();
                    if (siteName.Equals(_siteName) && typePageName.Equals(_typePageName))
                    {
                        dt.Rows[i][2] = _pageID;
                        break;
                    }
                }
            }
            string filename = "DownloadMobileNoExcel.xls";
            System.IO.StringWriter tw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dt;
            dgGrid.DataBind();

            //Get the HTML for the control.
            dgGrid.RenderControl(hw);
            //Write the HTML back to the browser.
            //Response.ContentType = application/vnd.ms-excel;
            Response.ContentType = "application/vnd.ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "");
            this.EnableViewState = false;
            Response.Write(tw.ToString());
            Response.End();

            //HttpContext.Current.Response.Clear();
            //HttpContext.Current.Response.ClearContent();
            //HttpContext.Current.Response.ClearHeaders();
            //HttpContext.Current.Response.Buffer = true;
            //HttpContext.Current.Response.ContentType = "application/ms-excel";
            //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            //HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");

            //HttpContext.Current.Response.Charset = "utf-8";
            //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            ////sets font
            //HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            //HttpContext.Current.Response.Write("<BR><BR><BR>");
            ////sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            //HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
            //  "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
            //  "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            //int columnscount = GridView_Result.Columns.Count;

            //for (int j = 0; j < columnscount; j++)
            //{      //write in new column
            //    HttpContext.Current.Response.Write("<Td>");
            //    //Get column headers  and make it as bold in excel columns
            //    HttpContext.Current.Response.Write("<B>");
            //    HttpContext.Current.Response.Write(GridView_Result.Columns[j].HeaderText.ToString());
            //    HttpContext.Current.Response.Write("</B>");
            //    HttpContext.Current.Response.Write("</Td>");
            //}
            //Response.Clear();
            //string filename = "DownloadMobileNoExcel.xls";
            //Response.AddHeader("content-disposition", "attachment;filename="+ filename + "");
            //Response.ContentType = "application/vnd.ms-excel";
            //StringWriter stringWriter = new StringWriter();
            //HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWriter);
            //DataGrid dataExportExcel = new DataGrid();
            //dataExportExcel.ItemDataBound += new DataGridItemEventHandler(dataExportExcel_ItemDataBound);
            //dataExportExcel.DataSource = dt;
            //dataExportExcel.DataBind();
            //dataExportExcel.RenderControl(htmlWrite);
            //StringBuilder sbResponseString = new StringBuilder();
            //sbResponseString.Append("<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"> <head><meta http-equiv=\"Content-Type\" content=\"text/html;charset=windows-1252\"><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>"+ "hihihehe" +"</x:Name><x:WorksheetOptions><x:Panes></x:Panes></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head> <body>");
            //sbResponseString.Append(stringWriter + "</body></html>");
            //Response.Write(sbResponseString.ToString());
            //Response.End();

            //GridView1.DataSource = dt;
            //GridView1.DataBind();
        }

        void dataExportExcel_ItemDataBound(object sender, DataGridItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Header)
            {
                //Header Text Format can be done as follows
                e.Item.Font.Bold = true;

                //Adding Filter/Sorting functionality for the Excel
                int cellIndex = 0;
                while (cellIndex < e.Item.Cells.Count)
                {
                    e.Item.Cells[cellIndex].Attributes.Add("x:autofilter", "all");
                    e.Item.Cells[cellIndex].Width = 200;
                    e.Item.Cells[cellIndex].HorizontalAlign = HorizontalAlign.Center;
                    cellIndex++;
                }
            }
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                int cellIndex = 0;
                while (cellIndex < e.Item.Cells.Count)
                {
                    //Any Cell specific formatting should be done here
                    e.Item.Cells[cellIndex].HorizontalAlign = HorizontalAlign.Left;
                    cellIndex++;
                }
            }
        }


        private void InsertDateBannerRun(long bannerID, DateTime dateRun)
        {
            DateBannerRunCollection datebannerrunCollect = DateBannerRunDA.SelectByBannerID(bannerID);
            bool flag = false;
            if (datebannerrunCollect.Count > 0)
            {
                foreach (var datebannerrun in datebannerrunCollect)
                {
                    if (datebannerrun.Date.Value.Date == dateRun.Date)
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if (!flag)
            {
                DateBannerRun datrrun = new DateBannerRun();
                datrrun.BannerID = bannerID;
                datrrun.Date = dateRun;
                DateBannerRunDA.Insert(datrrun);
            }
        }

        private long InsertModel(long brandID, DateTime dateRun)
        {
            ModelCollection mdc = ModelDA.SelectByCreateDate(dateRun.Year);
            int index = 0;
            foreach (var md in mdc)
            {
                string[] modelName = md.Name.Split('_');
                if (int.TryParse(modelName[modelName.Length - 1], out index))
                {
                    index++;
                }
            }
            Model model = new Model();
            model.Name = "***MODEL_" + dateRun.Year.ToString() + "_" + index.ToString();
            model.BrandID = int.Parse(brandID.ToString());
            model.CreateDate = new DateTime(2011, 12, 31);
            model.IsDeleted = false;
            long modelID = ModelDA.Insert(model);
            return modelID;
        }

        private long InsertCampaign(long modelID, string campaignName)
        {
            Campaign campaign = new Campaign();
            campaign.Name = campaignName;
            campaign.DateMonitor = new DateTime(2011, 12, 31);
            campaign.ModelID = modelID;
            campaign.AdNewStatus = "New Campaign";
            campaign.IsDeleted = false;
            return CampaignDA.Insert(campaign);
        }

        private long InsertBrand(long productID, string brandName)
        {
            Brand brand = new Brand();
            brand.Name = brandName;
            brand.ProductID = int.Parse(productID.ToString());
            brand.IsDeleted = false;
            brand.CreateDate = new DateTime(2011, 12, 31);
            return BrandDA.Insert(brand);
        }

        private void UpdateCampaign(long campaignID, DateTime dateRun)
        {
            Campaign cp = CampaignDA.SelectByID(campaignID);
            if (cp.StartDate == null || cp.StartDate.Value.Date > dateRun.Date)
            {
                cp.StartDate = dateRun;
            }
            if (cp.EndDate == null || cp.EndDate.Value.Date < dateRun.Date)
            {
                cp.EndDate = dateRun;
            }
            CampaignDA.Update(cp);
        }

        private void ImportPosition(DataTable dt)
        {
            ArrayList arr = new ArrayList();
            //Position position = new Position();
            //SiteCollection sitecollect = SiteDA.SelectAll();
            TypePageCollection typecollect = TypePageDA.SelectAll();
            for (int i = 0; i < dt.Rows.Count; ++i)
            {
                string siteName = dt.Rows[i][0].ToString();
                string typePageID = dt.Rows[i][1].ToString();
                string typePageName = dt.Rows[i][2].ToString();
                string positionName = dt.Rows[i][3].ToString();
                string size = dt.Rows[i][4].ToString();
                string price = dt.Rows[i][6].ToString();
                Site site = SiteDA.SelectByName(siteName);
                Data.TypePage typePage = TypePageDA.SelectByID(long.Parse(typePageID));
                //Position position = PositionDA.SelectByName(positionName,site.ID, typePage.ID);
                Position position = new Position();
                position.Name = positionName;
                position.SiteID = site.ID;
                position.Size = size;
                position.TypePageID = int.Parse(typePageID);
                position.IsDeleted = false;
                long positionID = PositionDA.Insert(position);

                PositionPrice posPrice = new PositionPrice();
                posPrice.PositionID = int.Parse(positionID.ToString());
                if (string.IsNullOrEmpty(price))
                {
                    posPrice.Price = 0;
                }
                else
                {
                    posPrice.Price = long.Parse(price);
                }
                posPrice.DateModify = new DateTime(2011, 01, 01);
                posPrice.IsDeleted = false;
                PositionPriceDA.Insert(posPrice);

                //if(position != null)
                //    arr.Add( position.Name + " (" + size + ")");
            }
            GridView2.DataSource = arr;
            GridView2.DataBind();
        }

        //private static void ImportSector(DataTable dt)
        //{
        //    Sector sector = new Sector();
        //    SectorCollection sectorcollect = SectorDA.SelectAll();
        //    for (int i = 0; i < dt.Rows.Count; ++i)
        //    {
        //        string strName = dt.Rows[i][0].ToString();
        //        bool flag = false;
        //        foreach (var st in sectorcollect)
        //        {
        //            if (st.Name.Equals(strName))
        //            {
        //                flag = true;
        //                break;
        //            }
        //        }
        //        if (!flag)
        //        {
        //            sector.Name = strName;
        //            sector.IsDeleted = false;
        //            SectorDA.Insert(sector);
        //            sector = new Sector();
        //        }
        //    }
        //}

        //private static void ImportSector_Group(DataTable dt)
        //{
        //    Group group = new Group();
        //    GroupCollection groupcollect = GroupDA.SelectAll();
        //    for (int i = 0; i < dt.Rows.Count; ++i)
        //    {
        //        string sectorName = dt.Rows[i][0].ToString();
        //        string groupName = dt.Rows[i][1].ToString();
        //        bool flag = false;
        //        foreach (var gr in groupcollect)
        //        {
        //            if (gr.Name.Equals(groupName) && gr.Sector.Name.Equals(sectorName))
        //            {
        //                flag = true;
        //                break;
        //            }
        //        }
        //        if (!flag)
        //        {
        //            Sector sector = SectorDA.SelectByName(sectorName);
        //            group.Name = groupName;
        //            group.SectorID = sector.ID;
        //            group.IsDeleted = false;
        //            GroupDA.Insert(group);
        //            group = new Group();
        //        }
        //    }
        //}

        private void ImportBrand(DataTable dt)
        {
            //Brand brand = new Brand();
            BrandCollection brandcollect = BrandDA.SelectAll();
            for (int i = 0; i < brandcollect.Count - 1; i++)
            {
                Brand br = brandcollect[i];
                for (int j = i + 1; j < brandcollect.Count; j++)
                {
                    if (br.Name == brandcollect[j].Name)
                    {
                        BrandDA.Delete(br);
                        break;
                    }
                }
            }
            //ArrayList arr = new ArrayList();
            //for (int i = 0; i < dt.Rows.Count; ++i)
            //{
            //    bool flag = false;
            //    //string productname = dt.Rows[i][0].ToString();
            //    string brandname = dt.Rows[i][0].ToString();
            //    foreach (var item in brandcollect)
            //    {
            //        if (item.Name.ToUpper().CompareTo(brandname) == 0)
            //        {
            //            flag = true;
            //            break;
            //        }
            //    }
            //    if (!flag)
            //    {
            //        //arr.Add(brandname);
            //        //brand = new Brand();
            //        //Product product = ProductDA.SelectByName(productname);
            //        //if (product == null)// neu chua co product nay thi tao product
            //        //{
            //        //    product = new Product();
            //        //    product.Name = productname.ToString();
            //        //    product.IsDeleted = false;
            //        //    product.CreateDate = new DateTime(2011, 12, 31); 
            //        //    long proID = ProductDA.Insert(product);
            //        //    brand.Name = brandname;
            //        //    brand.ProductID = product.ID;
            //        //    brand.IsDeleted = false;
            //        //    brand.CreateDate = new DateTime(2011, 12, 31);
            //        //    BrandDA.Insert(brand);
            //        //}
            //        //else
            //        //{
            //        if (!string.IsNullOrEmpty(brandname))
            //        {
            //            brand = new Brand();
            //            brand.Name = brandname;
            //            brand.IsDeleted = false;
            //            brand.CreateDate = new DateTime(2011, 12, 31);
            //            BrandDA.Insert(brand);
            //        }
            //        //}
            //    }
            //}
            //GridView1.DataSource = arr;
            //GridView1.DataBind();
        }

        private void ImportModel_Campaign(DataTable dt)
        {
            ArrayList arr = new ArrayList();
            for (int i = 0; i < dt.Rows.Count; ++i)
            {
                string productName = dt.Rows[i][0].ToString();
                string brandName = dt.Rows[i][1].ToString();
                string modelName = dt.Rows[i][2].ToString();
                string campaignName = dt.Rows[i][3].ToString();
                //ProductCollection productcollect = ProductDA.SelectByNameCollect(productName);
                BrandCollection brandcollect = BrandDA.SelectByNameCollect(brandName);
                if (brandcollect.Count == 0)
                {
                    //Brand brand = new Brand();
                    //brand.Name = brandName;
                    //brand.IsDeleted = false;
                    //brand.CreateDate = new DateTime(2012, 12, 31);
                    //if (productcollect.Count > 0)
                    //{
                    //    brand.ProductID = productcollect[0].ID;
                    //}
                    //BrandDA.Insert(brand);
                }
                bool flag = false;
                foreach (var brandItem in brandcollect)
                {
                    if (brandItem.Product != null)
                    {
                        CultureInfo ci = new CultureInfo("en-US");
                        string str1 = brandItem.Product.Name.ToUpper().Replace(" ", "");
                        string str2 = productName.ToUpper().Replace(" ", "");
                        //int s = ci.CompareInfo.Compare(str1,str2, CompareOptions.StringSort);
                        if (string.Compare(str1, str2, true) == 0)
                        {

                            //them model, them campaign
                            Model model = new Model();
                            model.Name = modelName;
                            model.BrandID = brandItem.ID;
                            model.CreateDate = new DateTime(2011, 12, 31);
                            model.IsDeleted = false;
                            long modelID = ModelDA.Insert(model);
                            if (modelID > 0)
                            {
                                Campaign campaign = new Campaign();
                                campaign.Name = campaignName;
                                campaign.DateMonitor = new DateTime(2011, 12, 31);
                                campaign.ModelID = modelID;
                                campaign.AdNewStatus = "New Campaign";
                                campaign.IsDeleted = false;
                                CampaignDA.Insert(campaign);
                            }
                            flag = true;
                            break;
                        }
                    }
                    else
                    {
                        // chen thang brand ma ko cos product

                    }
                }
                if (!flag)
                    arr.Add(dt.Rows[i][0].ToString() + " ||  " + dt.Rows[i][1].ToString());
            }
            GridView2.DataSource = arr;
            GridView2.DataBind();
        }

        private static void ImportSector_Group_Product(DataTable dt)
        {
            Product product = new Product();
            ProductCollection productcollect = ProductDA.SelectAll123();
            for (int i = 0; i < dt.Rows.Count; ++i)
            {
                string sectorName = dt.Rows[i][0].ToString();
                string groupName = dt.Rows[i][1].ToString();
                string productName = dt.Rows[i][2].ToString();
                bool flag = false;
                foreach (var gr in productcollect)
                {
                    if (gr.Name == productName) // co product nay roi
                    {
                        if (gr.Group == null)//chua co group thi chen group vao
                        {
                            product = new Product();
                            Group group = GroupDA.SelectByName(groupName, sectorName);
                            product = ProductDA.SelectByID(gr.ID);
                            product.GroupID = group.ID;
                            ProductDA.Update(product);
                            flag = true;
                            break;
                        }
                        else
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    product = new Product();
                    Group group = GroupDA.SelectByName(groupName, sectorName);
                    product.Name = productName;
                    product.GroupID = group.ID;
                    product.IsDeleted = false;
                    ProductDA.Insert(product);
                }
            }
        }

        private static string OpenExcelFile(string fPath)
        {
            string connectionstring = String.Empty;
            string[] splitdot = fPath.Split(new char[1] { '.' });
            string dot = splitdot[splitdot.Length - 1].ToLower();
            if (dot == "xlsx")
            {
                connectionstring = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fPath + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\"";
            }
            return connectionstring;
        }

        public static string UploadFile(FileUpload fUpload)
        {
            string fPath = String.Empty;
            try
            {
                fPath = HttpContext.Current.Server.MapPath("~/upload/temp/" + fUpload.FileName);
                FileInfo fInfo = new FileInfo(fPath);
                if (fInfo.Exists)
                {
                    fInfo.Delete();
                }
                fUpload.SaveAs(fPath);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return fPath;
        }

        public static ArrayList GetSheetName(string fPath)
        {
            ArrayList sheetnames = new ArrayList();
            string connectionstring = OpenExcelFile(fPath);
            OleDbConnection cnn = new OleDbConnection(connectionstring);
            cnn.Open();

            DataTable table = new DataTable();
            table = cnn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            //doc tung dong trong bang luu tru tam
            for (int i = 0; i < table.Rows.Count; i++)
            {
                string name = table.Rows[i][2].ToString().Replace("'", "");//get ten tung sheet co trong bang luu tru
                //kiem tra sheet
                if (name.EndsWith("$"))
                {
                    sheetnames.Add(name.Replace("$", ""));
                }
            }
            cnn.Close();
            table.Dispose();
            return sheetnames;
        }

        public static DataSet GetDataExcel(string fPath, string sheetname)
        {
            DataSet ds = new DataSet();
            string connectionstring = OpenExcelFile(fPath);
            string query = "SELECT * FROM [" + sheetname + "$]";
            using (OleDbConnection cnn = new OleDbConnection(connectionstring))
            {
                cnn.Open();
                OleDbDataAdapter oleAdapter = new OleDbDataAdapter(query, cnn);
                oleAdapter.Fill(ds, sheetname);
                oleAdapter.Dispose();
                cnn.Close();
                cnn.Dispose();
            }
            return ds;
        }
    }
}