using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
using System.Web.UI.HtmlControls;

namespace AdMonitorData
{
    public partial class SectorPage : System.Web.UI.Page
    {
        Data.Sector sector;
        protected long id;
        protected string msgerror = "", msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request["id"]))
                {

                    if (long.TryParse(Request["id"], out id))
                    {
                        sector = SectorDA.SelectByID(id);
                        if (sector != null)
                        {
                            txtname.Text = sector.Name;
                            if (sector.IsDeleted == true)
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
                            //null
                        }
                    }
                }

            }
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            sector = new Data.Sector();
            sector.ID = 1;
            if (ValidateData())
            {
                SectorDA.Insert(sector);
                msg = "Add sector successful!";
                LinqDataSource1.DataBind();
                rGrid.DataBind();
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
                sector = SectorDA.SelectByID(int.Parse(Request["id"]));
                if (sector != null)
                {
                    if (ValidateData())
                    {
                        SectorDA.Update(sector);
                        msg = "Update successful!";
                        LinqDataSource1.DataBind();
                        rGrid.DataBind();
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
        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of sector!";
                return false;
            }
            sector.Name = txtname.Text;
            sector.IsDeleted = cbxDelete.Checked;
            return true;
        }
    }
}