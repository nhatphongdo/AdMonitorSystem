using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdMonitor.Data;
using System.Web.Security;

namespace AdMonitorReport.Account
{
	public partial class Login : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		protected void LoginButton_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(Username.Text))
			{
				ScriptManager.RegisterStartupScript(this, this.GetType(), "showError", "<script type='text/javascript'>showErrorMessage('Username is missing');</script>", false);
				Username.IsValid = false;
			}
			else if (string.IsNullOrEmpty(Password.Text))
			{
				ScriptManager.RegisterStartupScript(this, this.GetType(), "showError", "<script type='text/javascript'>showErrorMessage('Password is missing');</script>", false);
				Password.IsValid = false;
			}
			else
			{
				if (Membership.ValidateUser(Username.Text, Password.Text))
				{
				    FormsAuthentication.SetAuthCookie(Username.Text, false);

                    Response.Redirect(string.IsNullOrEmpty(Request["ReturnUrl"]) ? "/" : Request["ReturnUrl"]);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, this.GetType(), "showError", "<script type='text/javascript'>showErrorMessage('Username and password do not match');</script>", false);
					Password.Focus();
				}
			}
		}
	}
}
