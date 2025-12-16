using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class BrandPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected Brand brand;
        protected int id;
        protected int adid;
        protected string advertisercb, productcb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //advertisercb = rcbxAdvertiser.SelectedValue;
            //productcb = rcbxProduct.SelectedValue;
            rGrid.EnableRowsCache = false;
            InputData_rcbxAdvertiser();
            InputData_rcbxProduct();
            if (!string.IsNullOrEmpty(Request["adid"]))
            {
                int.TryParse(Request["adid"], out adid);
            }
            InputGridView();
            if (!IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {   
                        brand = BrandDA.SelectByID(id);
                        if (brand != null)
                        {
                            txtname.Text = brand.Name;
                            if (brand.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            else
                            {
                                cbxDelete.Checked = false;
                            }
                            rcbxAdvertiser.SelectedItem = rcbxAdvertiser.Items.FindByValue(brand.AdvertiserID.ToString());
                            //rcbxAdvertiser.Text = brand.Advertiser.Name;
                            rcbxProduct.SelectedItem = rcbxProduct.Items.FindByValue(brand.ProductID.ToString());
                            //rcbxProduct.Text = brand.Product.Name;

                        }
                        else
                        {
                            //banner null
                        }

                    }
                }
            }
        }

        void InputGridView()
        {
            BrandCollection brandcollect;
            if (adid > 0)
            {
                brandcollect = BrandDA.SelectAllWithAdvertiserID(adid);
            }
            else
            {
                brandcollect = BrandDA.SelectAll();
            }
            rGrid.DataSource = brandcollect;
            rGrid.DataBind();
        }

        void InputData_rcbxAdvertiser()
        {
            var sectorcollect = AdvertiserDA.SelectAll();
            rcbxAdvertiser.DataSource = sectorcollect;

            rcbxAdvertiser.ValueField = "ID";
            rcbxAdvertiser.TextField = "Name";
            rcbxAdvertiser.DataBind();
        }

        void InputData_rcbxProduct()
        {
            var productcollect = ProductDA.SelectAll();
            rcbxProduct.DataSource = productcollect;

            rcbxProduct.ValueField = "ID";
            rcbxProduct.TextField = "Name";
            rcbxProduct.DataBind();
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxAdvertiser"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(advertisercb))
        //        {
        //            rcbxAdvertiser.SelectedValue = advertisercb;
        //        }
        //    }
        //    if (Request["ctl00$MainContent$rcbxProduct"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(advertisercb))
        //        {
        //            rcbxProduct.SelectedValue = productcb;

        //        }
        //    }
        //}
        protected void editbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                brand = BrandDA.SelectByIDNotLoadWith(int.Parse(Request["id"]));
                if (brand != null)
                {
                    if (ValidateData())
                    {
                        BrandDA.Update(brand);
                        msg = "Update successful!";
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

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            brand = new Data.Brand();
            brand.ID = 1;
            if (ValidateData())
            {
                BrandDA.Insert(brand);
                msg = "Add brand successful!";
                InputGridView();
            }
            else
            {
                //error
            }
        }

        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of brand!";
                return false;
            }
            brand.Name = txtname.Text;

            if (rcbxAdvertiser.Value == null)
            {
                msgerror = "Error! You must enter the name of advertiser or advertiser not exist!";
                return false;
            }

            if (rcbxProduct.Value == null)
            {
                msgerror = "Error! You must enter the name of product or product not exist!";
                return false;
            }
            brand.AdvertiserID = int.Parse(rcbxAdvertiser.SelectedItem.Value.ToString());
            brand.ProductID = int.Parse(rcbxProduct.SelectedItem.Value.ToString());
            brand.IsDeleted = cbxDelete.Checked;
            return true;
        }
    }
}