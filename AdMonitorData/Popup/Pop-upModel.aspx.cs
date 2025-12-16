using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData.Popup
{
    public partial class Pop_upModel : System.Web.UI.Page
    {
        Data.Model model;
        protected long id;
        protected string msgerror = "", msg = "";
        protected string msgBrand = "";
        string branddcb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //branddcb = rcbxBrand.SelectedValue;
            InputData_rcbxBrand();
            if (!IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request["id"]))
                {

                    if (long.TryParse(Request["id"], out id))
                    {
                        model = ModelDA.SelectByID(id);
                        if (model != null)
                        {
                            txtname.Text = model.Name;
                            rcbxBrand.Value = model.BrandID.ToString();
                            rcbxBrand.Text = model.Brand.Name;
                            txtimage.Text = model.Image;
                            txtdesc.Text = model.Description;
                            if (model.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            else
                            {
                                cbxDelete.Checked = false;
                            }
                        }
                        else
                        {
                            //banner null
                        }
                    }
                }

            }
        }

        void InputData_rcbxBrand()
        {
            var brandcollect = BrandDA.SelectAll();
            rcbxBrand.DataSource = brandcollect;
            rcbxBrand.ValueField = "ID";
            rcbxBrand.TextField = "Name";
            rcbxBrand.DataBind();
        }

        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the model's name!";
                return false;
            }
            if (rcbxBrand.Value == null)
            {
                msgerror = "Error! You must enter the brand name or brand not exist";
                return false;
            }
            if (long.TryParse(Request["id"], out id))
            {
                model = new Model();
                model.ID = id;
            }
            model.BrandID = int.Parse(rcbxBrand.Value.ToString());
            model.Name = txtname.Text;
            model.Description = txtdesc.Text;
            model.IsDeleted = cbxDelete.Checked;
            return true;
        }
        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxBrand"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(branddcb))
        //        {
        //            rcbxBrand.SelectedValue = branddcb;
        //        }
        //    }
        //}


        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            model = new Data.Model();
            model.ID = 1;
            if (ValidateData())
            {
                ModelDA.Insert(model);
                msg = "Add model successful!";
                //LinqDataSource1.DataBind();
                //rGrid.Rebind();
            }
            else
            {
                //error
            }
        }

        //protected void editbutton_Click(object sender, EventArgs e)
        //{
        //    ReSelectCombobox();
        //    if (!string.IsNullOrEmpty(Request["id"]))
        //    {
        //        model = ModelDA.SelectByID(int.Parse(Request["id"]));
        //        if (model != null)
        //        {
        //            if (ValidateData())
        //            {
        //                ModelDA.Update(model);
        //                msg = "Update successful!";
        //                //LinqDataSource1.DataBind();
        //                //rGrid.Rebind();
        //            }
        //            else
        //            {
        //                //error
        //            }
        //        }
        //        else
        //        {
        //            //error
        //        }
        //    }
        //}
    }
}