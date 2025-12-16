using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;
using UpdateVIB;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class update : System.Web.UI.Page
    {
        string msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void UpdateButton_Click(object sender, EventArgs e)
        {
            DateTimeLabel1.Text = DateTime.Now.ToString();
            DateTimeLabel2.Text = DateTime.Now.ToString();
        }

        protected void btid_Click(object sender, EventArgs e)
        {
            using (Stream fileuploadstream = upload.FileContent)
            {

                if (!Regex.Match(upload.FileName, "\\.csv|\\.xls|\\.xlsx").Success)
                {
                    //thongbaofile = "File không đúng định dạng!";
                    return;
                }
                ExcelFile excel = UpdateVIB.GemBox.CreateExcelFile();
                excel = UpdateVIB.GemBox.Load(upload.FileName, fileuploadstream);
                ExcelWorksheet sheet = excel.Worksheets[0];
                int n = sheet.Rows.Count;
                if (n == 0)
                {
                    //thongbaofile = "Lỗi file không có thông tin cần update!";
                    return;
                }

                Advertiser adv = new Advertiser();
                Product product;

                for (int i = 1; i < n; ++i)
                {
                    //if (adv.Name != sheet.Rows[i].Cells[3].Value.ToString())
                    //{
                    adv = AdvertiserDA.SelectByName(sheet.Rows[i].Cells[3].Value.ToString());
                    if (adv == null)
                    {
                        product = ProductDA.SelectByName(sheet.Rows[i].Cells[2].Value.ToString());
                        //if (product != null)
                        //{
                        //    adv = InsertAdvertiser(sheet.Rows[i].Cells[3].Value.ToString());
                        //    InsertAdvertiserProduct(adv.ID, product.ID);
                        //}
                        //else
                        //{
                        if (product == null)
                        {
                            product = new Product();
                            product.ID = 1;
                            product.Name = sheet.Rows[i].Cells[2].Value.ToString();
                            product.IsDeleted = false;
                            product.ID = (int)ProductDA.Insert(product);
                            //msg += (i + 1) + "\t" + sheet.Rows[i].Cells[0].Value.ToString() + "\t" + sheet.Rows[i].Cells[1].Value.ToString() + "\t" + sheet.Rows[i].Cells[2].Value.ToString() + "\t" + sheet.Rows[i].Cells[3].Value.ToString() + "\r\n";
                            //adv = new Advertiser();
                        }
                        adv = InsertAdvertiser(sheet.Rows[i].Cells[3].Value.ToString());
                        InsertAdvertiserProduct(adv.ID, product.ID);
                            //continue;
                        //}

                    }
                    else
                    {
                        product = ProductDA.SelectByName(sheet.Rows[i].Cells[2].Value.ToString());
                        if (product != null)
                        {
                            //adv = InsertAdvertiser(sheet.Rows[i].Cells[3].Value.ToString());
                            InsertAdvertiserProduct(adv.ID, product.ID);
                        }
                        else
                        {
                            product = new Product();
                            product.ID = 1;
                            product.Name = sheet.Rows[i].Cells[2].Value.ToString();
                            product.IsDeleted = false;
                            product.ID = (int)ProductDA.Insert(product);
                            InsertAdvertiserProduct(adv.ID, product.ID);
                            //msg += (i + 1) + "\t" + sheet.Rows[i].Cells[0].Value.ToString() + "\t" + sheet.Rows[i].Cells[1].Value.ToString() + "\t" + sheet.Rows[i].Cells[2].Value.ToString() + "\t" + sheet.Rows[i].Cells[3].Value.ToString() + "\r\n";
                            //continue;
                        }
                    }
                    //}
                    var brand = BrandDA.SelectByNameAndProIDAndAdvID(sheet.Rows[i].Cells[0].Value.ToString(), product.ID, adv.ID);
                    if (brand == null)
                    {
                        brand = InsertBrand(sheet.Rows[i].Cells[0].Value.ToString(), product.ID, adv.ID);
                    }
                    var model = ModelDA.SelectByNameAndBrandID(sheet.Rows[i].Cells[1].Value.ToString(), brand.ID);
                    if (model == null)
                    {
                        InsertModel(sheet.Rows[i].Cells[1].Value.ToString(), brand.ID);
                    }
                    msg += i.ToString() + "\r\n";
                }
                Response.ContentType = "text/plain"; // Set the file content type to text
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "utf-8"; // Remove the charset from the Content-Type header.
                this.EnableViewState = false; //Turn off the view state.

                Response.AppendHeader("Content-Disposition", "attachment; filename=FileName.txt");
                Response.ContentType = "application/octet-stream";
                Response.Write(msg); // Write the contents of file to client
                Response.Flush();
                Response.End();
            }
        }


        Brand InsertBrand(string name, int productID, int advID)
        {
            var brand = new Brand();
            brand.ID = 1;
            brand.Name = name;
            brand.IsDeleted = false;
            brand.ProductID = productID;
            brand.AdvertiserID = advID;
            brand.ID = (int)BrandDA.Insert(brand);
            return brand;
        }

        void InsertModel(string name, int brandID)
        {
            var model = new Model();
            model.ID = 1;
            model.Name = name;
            model.IsDeleted = false;
            model.BrandID = brandID;
            ModelDA.Insert(model);
        }

        void InsertProduct(string name)
        {
            var product = new Product();
            product.ID = 1;
            product.Name = name;
            product.IsDeleted = false;
            ProductDA.Insert(product);

        }
        bool InsertAdvertiserProduct(int advertiserID, int productID)
        {
            if (AdvertiserProductDA.SelectByAdvIDAndProID(advertiserID, productID) != null)
            {
                return false;
            }
            var advpro = new AdvertiserProduct();
            advpro.ID = 1;
            advpro.AdvertiserID = advertiserID;
            advpro.ProductID = productID;
            AdvertiserProductDA.Insert(advpro);
            return true;
        }
        Advertiser InsertAdvertiser(string name)
        {
            var adv = new Advertiser();
            adv.ID = 1;
            adv.Name = name;
            adv.IsDeleted = false;
            adv.ID = (int)AdvertiserDA.Insert(adv);
            return adv;
        }

        bool CheckAdvertiser(string name)
        {
            var adv = AdvertiserDA.SelectByName(name);
            if (adv != null)
            {
                return true;
            }
            return false;
        }

        bool CheckProduct(string name)
        {
            var product = ProductDA.SelectByName(name);
            if (product != null)
            {
                return true;
            }
            return false;
        }

        //bool CheckBrand(string name)
        //{
        //    var brand = BrandDA.SelectByName(name);
        //    if (brand != null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        //bool CheckModel(string name)
        //{
        //    var model = ModelDA.SelectByName(name);
        //    if (model != null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}
    }
}