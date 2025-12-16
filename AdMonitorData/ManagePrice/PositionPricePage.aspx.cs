using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class PositionPricePage : System.Web.UI.Page
    {
        Data.Position position;
        Data.PositionPrice positionPrice;
        protected long id;
        protected long price;
        protected string msgerror = "", msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            InputData_rcbxSite();
            if (!IsPostBack)
            {
                txtDateModifyPrice.Date = DateTime.Now;
                if (rcbxSite.Items.Count > 0)
                {
                    InputDataTypePage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                    if (rcbxTypePage.Items.Count > 0)
                    {
                        InputDataPosition(int.Parse(rcbxTypePage.Items[0].Value.ToString()));
                    }
                }
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (long.TryParse(Request["id"], out id))
                    {
                        positionPrice = PositionPriceDA.SelectByID(id);
                        if (positionPrice != null)
                        {
                            txtprice.Text = positionPrice.Price.ToString();
                            int typepageID = Convert.ToInt32(positionPrice.Position.TypePageID);
                            AdMonitorData.Data.TypePage typepage = TypePageDA.SelectByID(typepageID);
                            Site site = SiteDA.SelectByID(Convert.ToInt32(typepage.SiteID));
                            InputDataPosition(typepageID);
                            rcbxSite.SelectedItem = null;
                            rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(site.ID.ToString());
                            txtDateModifyPrice.Text = positionPrice.DateModify.Value.ToString("dd/MM/yyyy");
                            InputDataTypePage(site.ID);
                            if (rcbxTypePage.Items.Count > 0)
                            {
                                rcbxTypePage.SelectedItem = rcbxTypePage.Items.FindByValue(typepageID.ToString());
                                //rcbxTypePage.Text = typepage.Name;
                                rcbxPosition.SelectedItem =rcbxPosition.Items.FindByValue(positionPrice.PositionID.ToString());
                                //rcbxPosition.Text = positionPrice.Position.Name;
                                InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
                            }
                            if (positionPrice.IsDeleted == true)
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
                else
                {
                    if (rcbxTypePage.Items.Count > 0)
                    {
                        InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(rcbxTypePage.SelectedItem.Value.ToString()))
                {
                    InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
                    //rcbxSite.SelectedValue = sitecb;

                }
            }
        }
        void InputData_rcbxSite()
        {
            var sitecollect = SiteDA.SelectAll();
            rcbxSite.DataSource = sitecollect;
            rcbxSite.ValueField = "ID";
            rcbxSite.TextField = "Name";
            rcbxSite.DataBind();
            //if (rcbxSite.Items.Count > 0)
            //{
            //    rcbxSite.SelectedValue = rcbxSite.Items[0].Value;
            //}
        }

        void InputDataTypePage(int siteID)
        {
            rcbxTypePage.SelectedItem = null;
            var typepageCollect = TypePageDA.SelectByTypePageID(siteID);
            rcbxTypePage.DataSource = typepageCollect;
            rcbxTypePage.TextField = "Name";
            rcbxTypePage.ValueField = "ID";
            rcbxTypePage.DataBind();
            if (rcbxTypePage.Items.Count > 0)
            {
                rcbxTypePage.SelectedItem = rcbxTypePage.Items[0];
            }
        }

        void InputDataPosition(int typepageID)
        {
            rcbxPosition.SelectedItem = null;
            var positionCollect = PositionDA.SelectByTypePageID(typepageID);
            rcbxPosition.DataSource = positionCollect;
            rcbxPosition.TextField = "Name";
            rcbxPosition.ValueField = "ID";
            rcbxPosition.DataBind();
            if (rcbxPosition.Items.Count > 0)
            {
                rcbxPosition.SelectedItem = rcbxPosition.Items[0];
            }
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxSite"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(sitecb))
        //        {
        //            rcbxSite.SelectedValue = sitecb;
        //        }
        //    }
        //    if (Request["ctl00$MainContent$rcbxTypePage"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(typepagecb))
        //        {
        //            rcbxTypePage.SelectedValue = typepagecb;

        //        }
        //    }
        //    if (Request["ctl00$MainContent$rcbxPosition"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(positioncb))
        //        {
        //            rcbxPosition.SelectedValue = positioncb;
        //        }
        //    }
        //}

        bool ValidateData()
        {
            if (rcbxSite.Value == null)
            {
                msgerror = "Error! You must enter the name of site or site not exist!";
                return false;
            }
            //position.SiteID = int.Parse(rcbxSite.SelectedValue);
            if (rcbxTypePage.Value == null)
            {
                msgerror = "Error! You must enter the name of type page or page not exist!";
                return false;
            }
            //position.TypePageID = int.Parse(rcbxTypePage.SelectedValue);
            //if (string.IsNullOrEmpty(txtDateModifyPrice.Text))
            //{
            //    msgerror = "Error! You must enter the date of position price!";
            //    return false;
            //}
            long price;
            if (string.IsNullOrEmpty(txtprice.Text) || !long.TryParse(txtprice.Text, out price))
            {
                msgerror = "Error! You must enter the price of position or price do not match!";
                return false;
            }
            positionPrice.Price = price;
            if (string.IsNullOrEmpty(txtDateModifyPrice.Text))
            {
                msgerror = "Error! Date do not match!";
                return false;
            } 

            DateTime dateModifyPrice = new DateTime();
            dateModifyPrice = DateTime.ParseExact(txtDateModifyPrice.Text, "dd/MM/yyyy", null);
            positionPrice.DateModify = dateModifyPrice;


            positionPrice.PositionID = int.Parse(rcbxPosition.SelectedItem.Value.ToString());
            positionPrice.IsDeleted = cbxDelete.Checked;
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            positionPrice = new Data.PositionPrice();
            positionPrice.ID = 1;
            if (ValidateData())
            {
                PositionPriceDA.Insert(positionPrice);
                msg = "Add position price successful!";
                position = PositionDA.SelectByID(int.Parse(rcbxPosition.SelectedItem.Value.ToString()));
                InputGridView(position.TypePageID.Value);
            }
            else
            {
                //error
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                positionPrice = PositionPriceDA.SelectByID(int.Parse(Request["id"]));
                if (positionPrice != null)
                {
                    if (ValidateData())
                    {
                        PositionPriceDA.Update(positionPrice);
                        msg = "Update successful!";
                        position = PositionDA.SelectByID(int.Parse(rcbxPosition.SelectedItem.Value.ToString()));
                        InputGridView(position.TypePageID.Value);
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

        void InputGridView(int typePageID)
        {
            var PositionCollect = PositionPriceDA.SelectByTypePageID(typePageID);
            rGrid.DataSource = PositionCollect;
            rGrid.DataBind();
        }


        protected void rcbxSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            InputGridView(0);
            if (!string.IsNullOrEmpty(rcbxSite.SelectedItem.Value.ToString()))
            {
                InputDataTypePage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                if (rcbxTypePage.Items.Count > 0)
                {
                    InputDataPosition(int.Parse(rcbxTypePage.Items[0].Value.ToString()));
                    InputGridView(int.Parse(rcbxTypePage.Items[0].Value.ToString()));
                    //rcbxTypePage.ClearSelection();
                    //rcbxTypePage.SelectedValue = rcbxTypePage.Items[0].Value;
                }
            }
        }

        protected void rcbxTypePage_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int typePageID = 0;
            //int.TryParse(rcbxTypePage.SelectedValue, out typePageID);
            if (!string.IsNullOrEmpty(rcbxTypePage.SelectedItem.Value.ToString()))
            {
                InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
                InputDataPosition(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
            }
        }


        //protected void Button1_Click(object sender, EventArgs e)
        //{
        //    DateTime dte = DateTime.ParseExact("01/05/2012", "dd/MM/yyyy", null);
        //    PositionCollection positioncollect = PositionDA.SelectAll();
        //    if (positioncollect.Count > 0)
        //    {
        //        foreach (Position positiontemp in positioncollect)
        //        {
        //            PositionPrice positionprice = new PositionPrice();
        //            positionprice.DateModify = dte;
        //            positionprice.PositionID = positiontemp.ID;
        //            positionprice.Price = positiontemp.Price;
        //            positionprice.IsDeleted = positiontemp.IsDeleted;
        //            PositionPriceDA.Insert(positionprice);
        //        }
        //    }
        //}
    }
}