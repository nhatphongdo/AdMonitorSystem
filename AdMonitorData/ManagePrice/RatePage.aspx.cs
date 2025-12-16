using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class RatePage : System.Web.UI.Page
    {
        protected Rate rate;
        protected long id;
        protected long price;
        protected string msgerror = "", msg = "";
        protected string sitecb, typepagecb, positioncb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //InputData_rcbxSite();
            // InputData_rcbxTypePage();
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (long.TryParse(Request["id"], out id))
                    {
                        rate = RateDA.SelectByID(id);
                        if (rate != null)
                        {
                            rcbxForeignExchangeType.Text = rate.Type;
                            rcbxForeignExchangeType.Value = rate.Type;
                            txtvndprice.Text = rate.VND.ToString();
                            txtDateModifyRate.Value = rate.DateModify.Value.ToShortDateString();
                        }
                    }
                }
            }
            else
            {

            }
            InputGridview(); 
        }

        void InputGridview()
        {
            RateCollection rateCollection = RateDA.SelectAll();
            if (rateCollection.Count > 0)
            {
                rGrid.DataSource = rateCollection;
                rGrid.DataBind();
            }

        }

        bool ValidateData()
        {
            if (rcbxForeignExchangeType.Value == null)
            {
                msgerror = "Error! You must enter the name of Foreign Exchange Type or Foreign Exchange Type not exist!";
                return false;
            }
            long vndprice = 0;
            if (string.IsNullOrEmpty(txtvndprice.Text) || !long.TryParse(txtvndprice.Text, out vndprice))
            {
                msgerror = "Error! You must enter the name of VND price or price invalid!";
                return false;
            }
            if (string.IsNullOrEmpty(txtDateModifyRate.Text))
            {
                msgerror = "Error! Date do not match!";
                return false;
            }
            DateTime dateModifyRate = new DateTime();
            rate.Type = rcbxForeignExchangeType.Value.ToString();
            dateModifyRate = DateTime.ParseExact(txtDateModifyRate.Text, "dd/MM/yyyy", null);
            rate.VND = long.Parse(txtvndprice.Text);
            rate.DateModify = dateModifyRate;
           // float sd= (float)1 / rate.VND.Value;
            rate.ExchangeRate = Math.Round((float)1 / rate.VND.Value,6);
            rate.IsDeleted = cbxDelete.Checked;
            //float s = (float)rate.ExchangeRate.Value * rate.VND.Value;
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            rate = new Rate();
            if (ValidateData())
            {
                RateDA.Insert(rate);
                msg = "Add new rate successfull!";
                InputGridview();
            }
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                if (long.TryParse(Request["id"], out id))
                {
                    rate = RateDA.SelectByID(id);
                    if (rate != null)
                    {
                        if (ValidateData())
                        {
                            RateDA.Update(rate);
                            msg = "Update rate successfull!";
                            InputGridview();
                        }
                    }
                }
            }
        }
    }
}