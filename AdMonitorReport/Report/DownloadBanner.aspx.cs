using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdMonitorReport.Report
{
    public partial class DownloadBanner : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request["link"]))
            {
                var uri = new Uri(Request["link"]);
                var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(Request["link"]);
                var response = webRequestObject.GetResponse();
                var webStream = response.GetResponseStream();
                Response.AddHeader("Content-Disposition", "attachment; filename="+uri.Segments[uri.Segments.Length - 1]);
                var buffer = new byte[1024];
                var count = webStream.Read(buffer, 0, 1024);
                while (count > 0)
                {
                    Response.OutputStream.Write(buffer, 0, count);
                    count = webStream.Read(buffer, 0, 1024);
                }
                Response.Flush();
                webStream.Close();
                response.Close();
                Response.Close();
                Response.End();
            }
        }
    }
}