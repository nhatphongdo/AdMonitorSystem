<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowImage.aspx.cs" Inherits="AdMonitorData.ShowImage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <div style="">
        <div style="float: left; position: relative">
            <img src="<%=banner.PageImage%>" style="position: relative" />
        </div>
        <div style="left: <%=banner.X%>px; top: <%=banner.Y%>px; position: absolute;
             width: <%=banner.X == null? 0:banner.Width %>px; height: <%=banner.Y == null? 0:banner.Height%>px; border: 4px dotted red">
        </div>
        </div>
</body>
</html>
