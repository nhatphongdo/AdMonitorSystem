using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class PositionPage : System.Web.UI.Page
    {
        Data.Position position;
        protected long id, price;
        protected string msgerror = "", msg = "";
        int flag = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            InputData_rcbxSite();
            if (!IsPostBack)
            {
                if (rcbxSite.Items.Count > 0)
                {
                    InputDataTypePage(int.Parse(rcbxSite.SelectedItem.Value.ToString()));
                }
                if (!string.IsNullOrEmpty(Request["id"]))
                {

                    if (long.TryParse(Request["id"], out id))
                    {
                        flag = 1;
                        position = PositionDA.SelectByID(id);
                        if (position != null)
                        {
                            txtname.Text = position.Name;
                            txtshare.Text = position.Share.ToString();
                            txtprice.Text = position.Price.ToString();
                            txtSize.Text = position.Size;
                            int typepageID = Convert.ToInt32(position.TypePageID);
                            AdMonitorData.Data.TypePage typepage = TypePageDA.SelectByID(typepageID);
                            Site site = SiteDA.SelectByID(Convert.ToInt32(typepage.SiteID));
                            rcbxSite.SelectedItem = null;
                            rcbxSite.SelectedItem = rcbxSite.Items.FindByValue(site.ID.ToString());
                            InputDataTypePage(site.ID);
                            if (rcbxTypePage.Items.Count > 0)
                            {
                                rcbxTypePage.SelectedItem = rcbxTypePage.Items.FindByValue(typepageID.ToString());
                                InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
                            }
                            if (position.IsDeleted == true)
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

        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of position!";
                return false;
            }
            position.Name = txtname.Text;

            if (rcbxSite.Value == null)
            {
                msgerror = "Error! You must enter the name of site or site not exist!";
                return false;
            }
            position.SiteID = int.Parse(rcbxSite.SelectedItem.Value.ToString());
            if (rcbxTypePage.Value == null)
            {
                msgerror = "Error! You must enter the name of type page or page not exist!";
                return false;
            }
            position.TypePageID = int.Parse(rcbxTypePage.SelectedItem.Value.ToString());
            if (string.IsNullOrEmpty(txtSize.Text))
            {
                msgerror = "Error! You must enter the size of position!";
                return false;
            }
            position.Size = txtSize.Text;
            
            if (!string.IsNullOrEmpty(txtshare.Text))
            {
                position.Share = int.Parse(txtshare.Text);
            }
            else
            {
                position.Share = 1;
            }
            
            position.IsDeleted = cbxDelete.Checked;
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            position = new Data.Position();
            position.ID = 1;
            if (ValidateData())
            {
                if ((string.IsNullOrEmpty(txtprice.Text) || !long.TryParse(txtprice.Text, out price)) && flag == 1)
                {
                    msgerror = "Error! You must enter the price of position!";
                    return;
                }

                if (string.IsNullOrEmpty(txtDateModifyPrice.Text))
                {
                    msgerror = "Error! You must enter the date modify of position!";
                    return;
                }
                long positionID = PositionDA.Insert(position);
                if (positionID > 0)
                {
                    msg = "Add position successful!";
                    PositionPrice positionPrice = new PositionPrice();
                    positionPrice.DateModify = DateTime.ParseExact(txtDateModifyPrice.Text, "dd/MM/yyyy", null);
                    positionPrice.PositionID = Convert.ToInt32(positionID);
                    positionPrice.Price = price;
                    positionPrice.IsDeleted = position.IsDeleted;
                    PositionPriceDA.Insert(positionPrice);
                }
                InputGridView(position.TypePageID.Value);
            }
            else
            {
                //error
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                position = PositionDA.SelectByID(int.Parse(Request["id"]));
                if (position != null)
                {
                    if (ValidateData())
                    {
                       long positionID = PositionDA.Update(position);
                        msg = "Update successful!";
                        PositionPriceCollection positionpricecollection = PositionPriceDA.SelectByPositionID(positionID);
                        if (positionpricecollection.Count > 0)
                        {
                            foreach (PositionPrice positionPrice in positionpricecollection)
                            {
                                PositionPrice positionPri = PositionPriceDA.SelectByID(positionPrice.ID);
                                positionPri.IsDeleted = position.IsDeleted;
                                PositionPriceDA.Update(positionPri);
                            }
                        }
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

            var PositionCollect = PositionDA.SelectByTypePageID(typePageID);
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
                    InputGridView(int.Parse(rcbxTypePage.Items[0].Value.ToString()));
                }
            }
        }

        protected void rcbxTypePage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rcbxTypePage.SelectedItem.Value.ToString()))
            {
                InputGridView(int.Parse(rcbxTypePage.SelectedItem.Value.ToString()));
            }
        }
    }
}