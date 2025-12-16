using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class EditAdvertiserProduct : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected int adid, id;
        protected Advertiser advertiser;
        protected AdvertiserProduct advpro;
        protected ProductCollection productCollect;
        protected AdvertiserProductCollection advProCollect;
        protected GroupCollection groupCollect;
        protected string groupcb, productcb;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (int.TryParse(Request["adid"], out adid))
            {
                advertiser = AdvertiserDA.SelectByID(adid);
                InputDataGridView(adid);
            }
            else
            {
                //Advertiser null
            }
            int.TryParse(Request["id"], out id);
            InputDropGroup();
            
            if (!IsPostBack)
            {
                if (id > 0)
                {
                    advpro = AdvertiserProductDA.SelectByID(id);
                    if (advpro != null)
                    {
                        var product = ProductDA.SelectByID(advpro.ProductID.Value);
                        if (product != null)
                        {
                            rcbxGroup.Value = product.GroupID.ToString();
                            rcbxProduct.Value = advpro.ProductID.ToString();
                            if (product.GroupID != null)
                            {
                                //InputProduct(int.Parse(rcbxGroup.SelectedValue));
                            }
                            else
                            {
                                literalnote.Text = "<br/>Product này chưa thuộc group nào <a href='ProductPage.aspx?id=" + product.ID + "' target='_blank'>Add Group</a>";

                            }
                        }
                    }
                    else
                    {
                        // advpro null
                    }
                }
            }

        }
        void InputProduct(int groupID = 0)
        {
            rcbxProduct.SelectedItem = null;
            if (groupID > 0)
            {
                productCollect = ProductDA.SelectByGroupID(groupID);
            }
            else
            {
                productCollect = ProductDA.SelectAll();
            }
            rcbxProduct.DataSource = productCollect;
            rcbxProduct.ValueField = "ID";
            rcbxProduct.TextField = "Name";
            rcbxProduct.DataBind();
        }

        void InputDropGroup()
        {
            var groupcollect = GroupDA.SelectAll();
            rcbxGroup.DataSource = groupcollect;
            rcbxGroup.ValueField = "ID";
            rcbxGroup.TextField = "Name";
            rcbxGroup.DataBind();
        }

        void InputDataGridView(int adid)
        {
            advProCollect = AdvertiserProductDA.SelectByAdvertiserID(adid);
            rGrid.DataSource = advProCollect;
            rGrid.DataBind();
        }

        bool ValidateData()
        {
            if (advertiser != null)
            {
                advpro.AdvertiserID = advertiser.ID;
            }
            else
            {
                msgerror = "Error! Advertiser is null!";
                return false;
            }
            if (rcbxGroup.Value == null)
            {
                msgerror = "Error! group is null or not exist!";
                return false;
            }
            int proID = 0;
            if (rcbxProduct.Value == null)
            {
                msgerror = "Error! Product is null or not exist!";
                return false;
            }
            if (int.TryParse(rcbxProduct.Value.ToString(), out proID))
            {
                advpro.ProductID = proID;
            }
            else
            {
                return false;
            }
            return true;
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxProduct"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(productcb))
        //        {
        //            rcbxProduct.Value = productcb;
        //        }
        //    }
        //    if (Request["ctl00$MainContent$rcbxGroup"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(groupcb))
        //        {
        //            rcbxGroup.Value = groupcb;
        //        }
        //    }
        //}
        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            advpro = new AdvertiserProduct();
            advpro.ID = 1;
            if (ValidateData())
            {
                AdvertiserProductDA.Insert(advpro);
                msg = "Add successfull!";
                InputDataGridView(adid);
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            if (advertiser != null)
            {
                advpro = AdvertiserProductDA.SelectByID(id);
                if (cbxDelete.Checked == true)
                {
                    AdvertiserProductDA.Delete(advpro);
                    InputDataGridView(adid);
                    msg = "Deleted successfull!";
                }
                else
                {
                    if (ValidateData())
                    {
                        AdvertiserProductDA.Update(advpro);
                        msg = "Update seccessfull!!";
                        InputDataGridView(adid);
                    }
                    else
                    {
                        msgerror = "AdvertiserProduct is null!";
                    }
                }
            }
        }

        protected void rcbxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rcbxGroup.Value.ToString()))
            {
                groupcb = rcbxGroup.Value.ToString();
                InputProduct(int.Parse(groupcb));
            }
        }
    }
}