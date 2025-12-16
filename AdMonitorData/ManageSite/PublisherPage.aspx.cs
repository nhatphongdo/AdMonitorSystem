using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitorData.Data;

namespace AdMonitorData
{
    public partial class PublisherPage : System.Web.UI.Page
    {
        protected string msg = "", msgerror = "";
        protected Publisher publisher;
        protected int id;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request["id"]))
                {
                    if (int.TryParse(Request["id"], out id))
                    {
                        publisher = PublisherDA.SelectByID(id);
                        if (publisher != null)
                        {
                            txtname.Text = publisher.Name;
                            txtdescription.Text = publisher.Description;
                            txtphone.Text = publisher.Phone;
                            txtaddress.Text = publisher.Address;
                            txtemail.Text = publisher.Email;
                            if (publisher.IsDeleted == true)
                            {
                                cbxDelete.Checked = true;
                            }
                            if (publisher.IsDeleted == false)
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

        bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtname.Text))
            {
                msgerror = "Error! You must enter the name of publisher!";
                return false;
            }
            publisher.Name = txtname.Text;
            publisher.Description = txtdescription.Text;
            publisher.Email = txtemail.Text;
            publisher.Phone = txtphone.Text;
            publisher.Address = txtaddress.Text;
            if (cbxDelete.Checked == true)
            {
                publisher.IsDeleted = true;
            }
            else
            {
                publisher.IsDeleted = false;
            }
            return true;
        }

        protected void addbutton_Click(object sender, EventArgs e)
        {
            publisher = new Data.Publisher();
            publisher.ID = 1;
            if (ValidateData())
            {
                PublisherDA.Insert(publisher);
                msg = "Add publisher successful!";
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
                publisher = PublisherDA.SelectByID(int.Parse(Request["id"]));
                if (publisher != null)
                {
                    if (ValidateData())
                    {
                        PublisherDA.Update(publisher);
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