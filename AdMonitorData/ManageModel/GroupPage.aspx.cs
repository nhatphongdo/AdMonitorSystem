using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;
namespace AdMonitorData
{
    public partial class GroupPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected string msgSector = "";
        protected Sector sector;
        protected Group group;
        protected int id;
        protected string sectorcb;
        protected void Page_Load(object sender, EventArgs e)
        {
            //sectorcb = rcbxSector.SelectedItem.Value.ToString();
            InputDatarcbxSector();
            rGrid.EnableRowsCache = false;
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {

                        group = GroupDA.SelectByID(id);
                        if (group != null)
                        {
                            txtname.Text = group.Name;
                            sector = SectorDA.SelectByID(Convert.ToInt32(group.SectorID));
                            rcbxSector.SelectedItem = rcbxSector.Items.FindByValue(group.SectorID.ToString());
                            if (group.IsDeleted == true)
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
        void InputDatarcbxSector()
        {
            var sectorcollect = SectorDA.SelectAll();
            rcbxSector.DataSource = sectorcollect;
            rcbxSector.ValueField = "ID";
            rcbxSector.TextField = "Name";
            rcbxSector.DataBind();

            
        }

        bool ValidateData()
        {

            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of group!";
                return false;
            }
            group.Name = txtname.Text;
            group.IsDeleted = cbxDelete.Checked;
            if (rcbxSector.Value == null)
            {
                msgerror = "Error! You must enter the name of sector or sector name not exist!";
                return false;
            }
            group.SectorID = int.Parse(rcbxSector.SelectedItem.Value.ToString());
            return true;
        }

        //void ReSelectCombobox()
        //{
        //    if (Request["ctl00$MainContent$rcbxSector"] != null)
        //    {
        //        if (!string.IsNullOrEmpty(sectorcb))
        //        {
        //            rcbxSector.SelectedItem = rcbxSector.Items.FindByValue(sectorcb);
        //        }
        //    }
        //}

        protected void addbutton_Click(object sender, EventArgs e)
        {
            //ReSelectCombobox();
            group = new Data.Group();
            group.ID = 1;  
            if (ValidateData())
            {
                GroupDA.Insert(group);
                msg = "Add group successful!";
                LinqDataSource1.DataBind();
                rGrid.DataBind();
            }
            else
            {
                //error
            }
        }

        protected void LoadData()
        {
            var data = GroupDA.SelectAllSector();
            rGrid.DataSource = data;
            rGrid.DataBind();
        }

        protected void editbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["id"]))
            {
                //ReSelectCombobox();

                group = GroupDA.SelectByID(int.Parse(Request["id"]));
                if (group != null)
                {
                    if (ValidateData())
                    {
                        GroupDA.Update(group);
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
    }
}