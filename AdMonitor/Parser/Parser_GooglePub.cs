using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AdMonitor.Parser
{
    public class Parser_GooglePub : Parser
    {
        public Parser_GooglePub(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        /*public override void Parse()
        {
            var fullname = RootFolder;

            if (Crawler.Url.Substring(7).LastIndexOf("/") > 0 && Crawler.Url.LastIndexOf("/") != Crawler.Url.Length - 1)
            {
                fullname += Crawler.Url.Substring(Crawler.Url.LastIndexOf("/") + 1);
            }
            else
            {
                fullname += "index.html";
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
                var scripts = htmlDoc.DocumentNode.SelectNodes("//script");

                foreach (var script in scripts)
                {
                    if (script.InnerHtml.Contains("googletag.display("))
                    {
                        var obj = script.ParentNode.SelectSingleNode(script.ParentNode.XPath + "//object//object");
                        var name = script.ParentNode.Id;
                        if (obj != null)
                        {//is flash

                            if (obj.Attributes.Contains("data"))
                            {
                                var path = obj.Attributes["data"].Value;
                                int width = 0, height = 0;
                                if (obj.Attributes.Contains("width"))
                                {
                                    width = int.Parse(obj.Attributes["width"].Value);
                                }
                                if (obj.Attributes.Contains("height"))
                                {
                                    height = int.Parse(obj.Attributes["height"].Value);
                                }

                                var advertising = new Advertising();
                                advertising.Height = height;
                                advertising.Width = width;
                                advertising.Path = path;
                                if (Advertisings.ContainsKey(name))
                                {
                                    if (Advertisings[name].Find(a => a.Path == advertising.Path) == null)
                                    {
                                        Advertisings[name].Add(advertising);
                                    }
                                }
                                else
                                {
                                    Advertisings.Add(name, new List<Advertising>() { advertising });
                                }

                            }
                            obj = null;

                        }
                        else
                        {//is image
                            obj = script.ParentNode.SelectSingleNode(script.ParentNode.XPath + "//img");
                            if (obj != null)
                            {

                                if (obj.Attributes.Contains("src"))
                                {
                                    var path = obj.Attributes["src"].Value;
                                    int width = 0, height = 0;
                                    if (obj.Attributes.Contains("width"))
                                    {
                                        width = int.Parse(obj.Attributes["width"].Value);
                                    }
                                    if (obj.Attributes.Contains("height"))
                                    {
                                        height = int.Parse(obj.Attributes["height"].Value);
                                    }
                                    var advertising = new Advertising();
                                    advertising.Height = height;
                                    advertising.Width = width;
                                    advertising.Path = path;
                                    if (Advertisings.ContainsKey(name))
                                    {
                                        if (Advertisings[name].Find(a => a.Path == advertising.Path) == null)
                                        {
                                            Advertisings[name].Add(advertising);
                                        }
                                    }
                                    else
                                    {
                                        Advertisings.Add(name, new List<Advertising>() { advertising });
                                    }
                                }
                                obj = null;
                            }
                        }
                    }
                }
            }
            GC.Collect();
        }*/
        public override void Parse()
        {
            var fullname = RootFolder;

            if (Crawler.Url.Substring(7).LastIndexOf("/") > 0 && Crawler.Url.LastIndexOf("/") != Crawler.Url.Length - 1)
            {
                fullname += Crawler.Url.Substring(Crawler.Url.LastIndexOf("/") + 1);
            }
            else
            {
                fullname += "index.html";
            }

            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            // There are various options, set as needed
            htmlDoc.OptionFixNestedTags = true;
            
            //Stream reader = WebRequest.Create("http://"+fullname).GetResponse().GetResponseStream();
            // filePath is a path to a file containing the html
            htmlDoc.Load(fullname);
            if (htmlDoc.DocumentNode != null)
            {
                var scripts = htmlDoc.DocumentNode.SelectNodes("//div[@id='hiddenscript']");
                if (scripts != null)
                {
                    var hide_script = scripts[0].InnerHtml;
                    if (!string.IsNullOrEmpty(hide_script))
                    {
                        hide_script = hide_script.Replace("&amp;", "&");
                        var scriptString = Crawler.GetPage(hide_script);
                        
                        if (!string.IsNullOrEmpty(scriptString))
                        {
                            GetBannerFromScript(scriptString, htmlDoc);
                        }
                    }
                }
            }
        }

        private void GetBannerFromScript(string scriptString, HtmlAgilityPack.HtmlDocument htmlDoc)
        {
            Regex re = new Regex("[{]\"(.*?):[{](.*?)(([}][}],)|([}][}](.)[)]))");
            var bannerString = string.Empty;
            int index = 0;
            string position = string.Empty;
            if(re.Match(scriptString).Success){
                foreach (Match item in re.Matches(scriptString))
                {
                    bannerString = item.Groups[0].Value;//.Substring(2, item.Groups[0].Value.Length - 4);
                    bannerString = bannerString.Replace("\\x3d", "=").Replace("\\x22", "\"").Replace("\\\"", "\"");
                    index = bannerString.IndexOf(" data");
                    if (index >= 0)
                    {
                        position = GetBannerPosition(bannerString);
                        bannerString = bannerString.Substring(index + 7, bannerString.IndexOf("\" ", index + 10) - index - 7);
                    }
                    else
                    {
                        if (bannerString.IndexOf("img") >= 0)
                        {
                            index = bannerString.IndexOf(" src", bannerString.IndexOf("img"));
                            if (index >= 0)
                            {
                                position = GetBannerPosition(bannerString);
                                bannerString = bannerString.Substring(index + 6, bannerString.IndexOf("\" ", index + 10) - index - 6);
                            }
                        }
                    }
                    if (index >= 0)
                    {
                        if (SearchDisplay(position, htmlDoc))
                        {
                            var advertising = new Advertising();
                            
                            advertising.Path = bannerString;
                            if (Advertisings.ContainsKey(position))
                            {
                                if (Advertisings[position].Find(a => a.Path == advertising.Path) == null)
                                {
                                    Advertisings[position].Add(advertising);
                                }
                            }
                            else
                            {
                                Advertisings.Add(position, new List<Advertising>() { advertising });
                            }
                        }
                    }
                }
            }

        }

        private string GetBannerPosition(string bannerString)
        {
            string result = string.Empty;
            result = bannerString.Substring(2, bannerString.IndexOf(":") - 3);
            result = result.Substring(result.LastIndexOf("/") + 1);
            return result;
        }

        private bool SearchDisplay(string position, HtmlAgilityPack.HtmlDocument htmlDoc)
        {
            var scripts = htmlDoc.DocumentNode.SelectNodes("//script");
            string divID = string.Empty, currentPosition = string.Empty;
            Regex re = new Regex("googletag.display[(](.*?)[)]"), re2 = new Regex("GA_googleFillSlot[(](.*?)[)]");
            foreach (var script in scripts)
            {

                if (re.Match(script.InnerHtml).Success)
                {
                    foreach (Match item in re.Matches(script.InnerHtml))
                    {
                        divID = item.Groups[1].Value.Substring(1, item.Groups[1].Value.Length - 2);
                        currentPosition = GetPositionFromScript(divID, scripts);
                        if (currentPosition == position)
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    
                    if (re2.Match(script.InnerHtml).Success)
                    {
                        foreach (Match item in re2.Matches(script.InnerHtml))
                        {
                            if (item.Groups[1].Value.Substring(1, item.Groups[1].Value.Length - 2) == position)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false ;
        }

        private string GetPositionFromScript(string divID, HtmlAgilityPack.HtmlNodeCollection scripts)
        {
            Regex re = new Regex("googletag.defineSlot[(](.*?)[)]");
            string[] listValue;
            foreach (var script in scripts)
            {
                if (re.Match(script.InnerHtml).Success)
                {
                    foreach (Match item in re.Matches(script.InnerHtml))
                    {
                        listValue = item.Groups[1].Value.Replace("'", "").Replace("\"", "").Split(',');
                        if (listValue[3].Trim() == divID)
                        {
                            return listValue[0].Substring(listValue[0].LastIndexOf("/") + 1);
                        }
                    }
                }
            }
            return "";
        }

        
    }
}
