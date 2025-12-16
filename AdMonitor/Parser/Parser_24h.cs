using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace AdMonitor.Parser
{
    public class Parser_24h : Parser
    {
        public Parser_24h(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        public override void Parse()
        {
            var fullname = RootFolder;

            if (Crawler.Url.Substring(7).LastIndexOf("/") > 0 && Crawler.Url.LastIndexOf("/") != Crawler.Url.Length - 1)
           {
                fullname += Crawler.Url.Substring(Crawler.Url.LastIndexOf("/") + 1);
            }
            else
            {
                fullname += "default.html";
            }

            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            // There are various options, set as needed
            htmlDoc.OptionFixNestedTags = true;
            //fullname = fullname.Replace("\\", "/");
            //Stream reader = WebRequest.Create("http://"+fullname).GetResponse().GetResponseStream();
            // filePath is a path to a file containing the html
            htmlDoc.Load(fullname);

            // Use:  htmlDoc.LoadXML(xmlString);  to load from a string
            

            if (htmlDoc.DocumentNode != null)
            {
                var htmlcollect = htmlDoc.DocumentNode.SelectNodes("//script");
                
                foreach (var bodyNode in htmlcollect)
                {
                    if (bodyNode.InnerHtml.ToLower().IndexOf("new banner") > -1)
                    {
                        var content = bodyNode.InnerHtml;
                        content = content.Substring(content.ToLower().IndexOf("var")).Replace("\n", "");
                        var listitem = content.Split(';');
                        string name = "", temp = "", tempfile = "";
                        var objectitem = new List<string>();
                        var value = new List<List<string>>();

                        foreach (var item in listitem)
                        {
                            if (item.ToLower().IndexOf("var") == -1 && item.ToLower().IndexOf(".add") > -1)
                            {
                                temp = item.Substring(0, item.IndexOf("."));
                                var arrvalue = item.Substring(item.IndexOf("("), item.LastIndexOf(")") - item.IndexOf("(")).Split(',');

                                if (arrvalue.Length > 0 && (arrvalue[0].ToLower().IndexOf("flash") > -1 || arrvalue[0].ToLower().IndexOf("image") > -1))
                                {
                                    tempfile = arrvalue[1].Replace("\"", "").Trim();
                                    if (tempfile[tempfile.Length - 1] == '/')
                                    {
                                        tempfile += arrvalue[8].Replace("\"", "").Replace("'", "").Trim();
                                    }
                                    if (Advertisings.ContainsKey(temp))
                                    {
                                        Advertisings[temp].Add(new Advertising()
                                            {
                                                Name = temp,
                                                Path = tempfile
                                            });
                                    }
                                    else
                                    {
                                        var advertising = new Advertising();
                                        advertising.Name = temp;
                                        advertising.Path = tempfile;
                                        Advertisings.Add(temp, new List<Advertising>() { advertising });
                                    }
                                    
                                }
                                else if (arrvalue.Length > 0 && arrvalue[0].ToLower().IndexOf("text") > -1)
                                {
                                    // Load content from another page
                                    tempfile = arrvalue[1].Replace("\"", "").Trim();
                                    content = Crawler.GetPage(Crawler.BuildLink(Crawler.Url, tempfile));
                                    if (content.ToLower().Contains("<script"))
                                    {
                                        if (content.ToLower().IndexOf("src=") == -1 || content.IndexOf(">") - content.ToLower().IndexOf("src=") - 4 <= 0)
                                        {
                                            continue;
                                        }

                                        var scriptFile = content.Substring(content.ToLower().IndexOf("src=") + 4, content.IndexOf(">") - content.ToLower().IndexOf("src=") - 4).Trim('"');
                                        content = Crawler.GetPage(Crawler.BuildLink(Crawler.Url, scriptFile));
                                        var lines = content.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                        foreach (var line in lines)
                                        {
                                            if (line.ToLower().Contains("embed"))
                                            {
                                                var index = line.ToLower().IndexOf("src=\"");
                                                var src = line.Substring(index + 5, line.ToLower().IndexOf('"', index + 5) - index - 5);
                                                index = line.ToLower().IndexOf("width=\"");
                                                var width = line.Substring(index + 7, line.ToLower().IndexOf('"', index + 7) - index - 7);
                                                index = line.ToLower().IndexOf("height=\"");
                                                var height = line.Substring(index + 8, line.ToLower().IndexOf('"', index + 8) - index - 8);

                                                var advertising = new Advertising();
                                                advertising.Name = name;
                                                advertising.Path = src;
                                                advertising.Width = int.Parse(width);
                                                advertising.Height = int.Parse(height);

                                                if (Advertisings.ContainsKey(name))
                                                {
                                                    Advertisings[name].Add(advertising);
                                                }
                                                else
                                                {
                                                    Advertisings.Add(name, new List<Advertising>() { advertising });
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
