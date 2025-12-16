using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class ProductPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "", msgGroup = "";
        protected Product product;
        protected Sector sector;
        protected int id;
        protected ProductCollection productCollect;
        string groupidcb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //groupidcb = rcbxGroup.SelectedValue;
            rGrid.EnableRowsCache = false;
            InputDatarcbxGroup();
            if (!IsPostBack)
            {


                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        product = ProductDA.SelectByID(id);
                        if (product != null)
                        {
                            txtname.Text = product.Name;
                            if (product.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            else
                            {
                                cbxDelete.Checked = false;
                            }
                            rcbxGroup.SelectedItem = rcbxGroup.Items.FindByValue(product.GroupID.ToString());
                        }
                        else
                        {
                            //banner null
                        }
                    }
                }
            }
        }

        void InputDatarcbxGroup()
        {

            var groupcollect = GroupDA.SelectAll();
            rcbxGroup.DataSource = groupcollect;
            rcbxGroup.ValueField = "ID";
            rcbxGroup.TextField = "Name";
            rcbxGroup.DataBind();
        }

        bool ValidateData()
        {

            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of product!";
                return false;
            }
            product.Name = txtname.Text;
            product.IsDeleted = cbxDelete.Checked;
            if (rcbxGroup.Value == null)
            {
                msgerror = "Error! You must enter the name of group or group not exist!";
                return false;
            }
            product.GroupID = int.Parse(rcbxGroup.SelectedItem.Value.ToString());
            return true;
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxGroup"] != null)
        //    {
        //        //string value = rcbxGroup.FindItemByText(Request["ctl00$MainContent$rcbxGroup"]).Value;
        //        if (!string.IsNullOrEmpty(groupidcb))
        //        {
        //            rcbxGroup.SelectedValue = groupidcb;
        //        }
        //    }
        //}

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            product = new Data.Product();
            product.ID = 1;
            if (ValidateData())
            {
                var productID = ProductDA.Insert(product);
                msg = "Add product successful!";
                BindDataGrid();
            }
            else
            {
                //error
            }
        }

        void BindDataGrid()
        {
            LinqDataSource1.DataBind();
            rGrid.DataBind();
        }
        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                //ReSelectCombobox();
                product = ProductDA.SelectByID(int.Parse(Request["id"]));
                if (product != null)
                {
                    if (ValidateData())
                    {
                        ProductDA.Update(product);
                        msg = "Update successful!";
                        BindDataGrid();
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
    }
}