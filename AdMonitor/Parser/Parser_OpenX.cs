using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;

namespace AdMonitor.Parser
{
    public class Parser_OpenX : Parser
    {
        public Parser_OpenX(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        void GetZoneIDZingNews()
        {
            string zoneID = string.Empty;
            var fullname = RootFolder;
            if (Crawler.Url.LastIndexOf("/") < Crawler.Url.Length - 1 && (Crawler.Url.LastIndexOf("/") <= 0 || Crawler.Url[Crawler.Url.LastIndexOf("/") - 1] != '/'))
            {
                var strlength = Crawler.Url.Length - 1 - Crawler.Url.LastIndexOf("/");
                if (Crawler.Url.IndexOf('?') > Crawler.Url.LastIndexOf("/"))
                {
                    strlength = Crawler.Url.IndexOf('?') - 1 - Crawler.Url.LastIndexOf("/");
                }
                fullname += Crawler.Url.Substring(Crawler.Url.LastIndexOf("/") + 1, strlength);
            }
            else
            {
                fullname += "index.html";
            }

            var htmlDoc = new HtmlAgilityPack.HtmlDocument();
            // There are various options, set as needed
            htmlDoc.OptionFixNestedTags = true;

            // filePath is a path to a file containing the html
            htmlDoc.Load(fullname);
            var listScript = htmlDoc.DocumentNode.SelectNodes("//script");
            string pageID = string.Empty, scriptStr = string.Empty;
            List<string> listFunctionName = new List<string>();
            Regex re;
            re = new Regex(@"vng_ads\.(.*?)\(\)");
            foreach (var script in listScript)
            {
                scriptStr = script.InnerText.Replace("\r\n", "").Replace("\t", "").Replace(" ", string.Empty).ToLower();
                if (scriptStr.Contains("zaconfig"))
                {
                    int o = scriptStr.IndexOf('{'), c = scriptStr.IndexOf('}');
                    var listItem = scriptStr.Substring(o + 1, c - o).Split(',');
                    foreach (var item in listItem)
                        if (item.Split(':')[0].Trim() == "pageid")
                            pageID = item.Split(':')[1].Replace("\'", "").Trim();

                }
                else
                {
                    if (re.Match(scriptStr).Success)
                    {
                        listFunctionName.Add(re.Match(scriptStr).Groups[1].Value);
                    }
                }
            }
            //End get pageID

            string[] listFile = Directory.GetFiles(RootFolder, "*.js");
            string fileName = "", scriptContent = "", tempPageID = string.Empty, adsRootLink = string.Empty;

            foreach (var file in listFile)
            {
                fileName = file.Substring(file.IndexOf("\\") + 1).ToLower();
                if (fileName == "vng_ads-2.27.js")
                {
                    scriptContent = System.IO.File.ReadAllText(RootFolder + fileName, Encoding.ASCII);
                    re = new Regex(@"(/\*.+\*/)");
                    scriptContent = re.Replace(scriptContent, "");
                    scriptContent = scriptContent.Replace("\n", string.Empty).Replace("\t", string.Empty).Replace(" ", string.Empty);
                    re = new Regex(@"'(.*?)':\{(.*?)\}");

                    if (Crawler.Url.ToLower().Contains("https://"))
                    {
                        var quoteIdx = scriptContent.IndexOf("location.protocol");
                        if (quoteIdx >= 0)
                        {
                            var startIdx = scriptContent.IndexOf('?', quoteIdx);
                            adsRootLink = scriptContent.Substring(startIdx + 2, scriptContent.IndexOf('"', startIdx + 2) - startIdx - 2);
                        }
                    }
                    else
                    {
                        var quoteIdx = scriptContent.IndexOf("location.protocol");
                        var startIdx = scriptContent.IndexOf('?', quoteIdx);
                        quoteIdx = scriptContent.IndexOf('"', startIdx + 2) + 2;
                        if (quoteIdx >= 0)
                        {
                            adsRootLink = scriptContent.Substring(quoteIdx + 1, scriptContent.IndexOf('"', quoteIdx + 1) - quoteIdx - 1);
                        }
                    }
                    var scriptBanner = string.Empty;
                    foreach (Match m in re.Matches(scriptContent))
                    {
                        tempPageID = m.Value.Substring(m.Value.IndexOf('\''), m.Value.IndexOf(':')).Replace("'", string.Empty);
                        if (tempPageID == pageID)
                        {
                            foreach (string functionName in listFunctionName)
                            {
                                int o = scriptContent.ToLower().IndexOf(functionName);
                                if (o > -1)
                                {
                                    var stringFunction = scriptContent.Substring(o, scriptContent.IndexOf("};", o) - o);
                                    var nameZoneID = stringFunction.Substring(stringFunction.IndexOf("\"") + 1, stringFunction.LastIndexOf("\"") - stringFunction.IndexOf("\"") - 1);
                                    o = m.Value.ToLower().IndexOf(nameZoneID.ToLower());
                                    if (o > -1)
                                    {
                                        int startStr = m.Value.IndexOf(':', o);
                                        zoneID = m.Value.Substring(startStr + 1, m.Value.IndexOf('\'', startStr + 2) - startStr - 1).Replace("'", "");
                                        GetBanner(adsRootLink, zoneID);
                                    }
                                }
                            }
                            break;
                        }
                    }

                }
            }
            
        }

        void GetBanner(string adsRootLink, string zoneID)
        {
            string scriptBanner = string.Empty;
            Regex re;
            var adsLink = adsRootLink + "?zoneid=" + zoneID;
            Advertising advertising = new Advertising();
            string name = string.Empty;
            for (int i = 0; i < 10; ++i)
            {
                scriptBanner = Crawler.GetPage(adsLink);

                var adsIdx = scriptBanner.IndexOf("new FlashObject");
                var adsRichIdx = scriptBanner.IndexOf("richmedia");
                if (adsIdx >= 0)
                {
                    var adsInfo = scriptBanner.Substring(scriptBanner.IndexOf('(', adsIdx) + 1, scriptBanner.IndexOf(')', adsIdx) - scriptBanner.IndexOf('(', adsIdx) - 1);
                    adsInfo = adsInfo.Replace("\\'", "");
                    var adsInfos = adsInfo.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    //advertising = new Advertising();
                    name = (new Guid()).ToString();
                    advertising.Name = name;
                    advertising.Width = int.Parse(adsInfos[2]);
                    advertising.Height = int.Parse(adsInfos[3]);
                    advertising.Path = adsInfos[0];
                    
                }
                else if (adsRichIdx >= 0)
                {
                    re = new Regex(@"script(.*?)/script");
                    foreach (Match script in re.Matches(scriptBanner))
                    {
                        adsIdx = script.Value.IndexOf("src");
                        if (adsIdx >= 0)
                        {
                            var scourceFile = script.Value.Substring(adsIdx + 6, script.Value.IndexOf("\"", adsIdx + 6) - adsIdx - 7);
                            scriptBanner = Crawler.GetPage(scourceFile);
                            if (!string.IsNullOrEmpty(scriptBanner))
                            {
                                int heightIdx = scriptBanner.IndexOf("var fullheight_banner"), widthIdx = scriptBanner.IndexOf("var fullwidth_banner"),
                                    standardIdx = scriptBanner.IndexOf("var banner_standard"), expandIdx = scriptBanner.IndexOf("var banner_expand");
                                if (standardIdx >= 0 && expandIdx >= 0)
                                {
                                    name = (new Guid()).ToString();
                                    advertising.Name = name;
                                    var idx = 0;
                                    int.TryParse(scriptBanner.Substring(scriptBanner.IndexOf("=", widthIdx) + 1, scriptBanner.IndexOf(";", widthIdx) - scriptBanner.IndexOf("=", widthIdx) - 1).Trim(), out idx);
                                    advertising.Width = idx;
                                    int.TryParse(scriptBanner.Substring(scriptBanner.IndexOf("=", heightIdx) + 1, scriptBanner.IndexOf(";", heightIdx) - scriptBanner.IndexOf("=", heightIdx) - 1).Trim(), out idx);
                                    advertising.Height = idx;
                                    var url = scriptBanner.Substring(scriptBanner.IndexOf("=", standardIdx) + 3, scriptBanner.IndexOf(";", standardIdx) - scriptBanner.IndexOf("\"", standardIdx) - 2);
                                    advertising.Path = url;
                                    //create name for file expand size 
                                    var saveName = url.Substring(url.LastIndexOf('/') + 1, url.LastIndexOf('.') - url.LastIndexOf('/') - 1) + "_expand." + url.Substring(url.LastIndexOf('.') + 1);
                                    Crawler.DownloadAndRenameFile(scriptBanner.Substring(scriptBanner.IndexOf("=", expandIdx) + 3, scriptBanner.IndexOf(";", expandIdx) - scriptBanner.IndexOf("\"", expandIdx) - 2), saveName, "Flash");
                                }
                            }
                        }
                    }
                }
                else
                {

                    //get banner image style
                    adsIdx = scriptBanner.IndexOf("img");
                    var startSub = 0;
                    string imgPath = string.Empty, scriptImg = string.Empty;
                    if (adsIdx > -1)
                    {
                        re = new Regex(@"img(.*?)>");
                        if (re.Match(scriptBanner).Success)
                        {
                            foreach (Match img in re.Matches(scriptBanner))
                            {
                                scriptImg = img.Value.Replace("'", "\"").Replace(" ", string.Empty);
                                startSub = scriptImg.IndexOf("src");

                                if (startSub > -1)
                                {
                                    imgPath = scriptImg.Substring(startSub + 6, scriptImg.IndexOf('"', startSub + 8) - startSub - 7);
                                    if (imgPath.IndexOf(".jpg") >= 0 || imgPath.IndexOf(".gif") >= 0 || imgPath.IndexOf(".png") >= 0)
                                    {
                                        //advertising = new Advertising();
                                        name = (new Guid()).ToString();
                                        startSub = scriptImg.IndexOf("width") + 5;
                                        advertising.Width = int.Parse(scriptImg.Substring(startSub + 3, scriptImg.IndexOf('"', startSub + 4) - startSub - 4));
                                        startSub = scriptImg.IndexOf("height") + 6;
                                        advertising.Height = int.Parse(scriptImg.Substring(startSub + 3, scriptImg.IndexOf('"', startSub + 4) - startSub - 4));
                                        advertising.Name = name;
                                        advertising.Path = imgPath;
                                        
                                    }
                                }
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(name))
                {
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
                    name = string.Empty;
                    advertising = new Advertising();
                }
            }
        }
        void GetOverPlayerBanner(string overPlayLink)
        {
            for (int i = 10; i > 0; --i)
            {
                var codeOverPlay = Crawler.GetPage(overPlayLink);
                Regex re = new Regex(@"<source>(.*?)</source>");
                Advertising adv;
                string name = string.Empty;
                foreach (Match item in re.Matches(codeOverPlay))
                {
                    adv = new Advertising();
                    name = (new Guid()).ToString();
                    adv.Name = name;
                    adv.Path = item.Groups[1].Value;
                    if (!string.IsNullOrEmpty(name))
                    {
                        if (Advertisings.ContainsKey(name))
                        {
                            if (Advertisings[name].Find(a => a.Path == adv.Path) == null)
                            {
                                Advertisings[name].Add(adv);
                            }
                        }
                        else
                        {
                            Advertisings.Add(name, new List<Advertising>() { adv });
                        }
                        name = string.Empty;
                        adv = new Advertising();
                    }
                }
            }
        }
        public override void Parse()
        {
            var w = new HtmlAgilityPack.HtmlWeb();

            var h = new HtmlAgilityPack.HtmlDocument();
            h = w.Load("http://tinhte.vn");
            //AdMonitor.Parser.Crawler c = new Crawler("http://tinhte.vn");
            //c.SavePage();
            //h.Load("temp\\default.html");
            var te = h.DocumentNode.Descendants("html");

            if (RootFolder.Contains("www.zing.vn"))
            {
                GetZoneIDZingNews();
            }
            else
            {
                string[] listFile = Directory.GetFiles(RootFolder, "*.js");

                string scriptContent = "", fileName = "";
                foreach (string item in listFile)
                {
                    fileName = item.Substring(item.IndexOf("\\") + 1);
                    scriptContent = System.IO.File.ReadAllText(RootFolder + fileName, Encoding.ASCII);

                    var adsRootLinks = string.Empty;
                    var adsRootLinkIdx = scriptContent.ToLower().IndexOf("_addzone");
                    if (adsRootLinkIdx >= 0)
                    {
                        adsRootLinkIdx = scriptContent.ToLower().IndexOf("location.protocol", adsRootLinkIdx);
                        if (adsRootLinkIdx >= 0)
                        {
                            adsRootLinkIdx = scriptContent.IndexOf("?", adsRootLinkIdx) + 1;
                            adsRootLinks = scriptContent.Substring(adsRootLinkIdx, scriptContent.IndexOf(")", adsRootLinkIdx + 1) - adsRootLinkIdx);
                        }
                    }

                    if (adsRootLinks == string.Empty)
                    {
                        continue;
                    }

                    var adsRootLink = string.Empty;

                    if (Crawler.Url.ToLower().Contains("https://"))
                    {
                        var quoteIdx = adsRootLinks.IndexOf('"');
                        if (quoteIdx >= 0)
                        {
                            adsRootLink = adsRootLinks.Substring(quoteIdx + 1, adsRootLinks.IndexOf('"', quoteIdx + 1) - quoteIdx - 1);
                        }
                    }
                    else
                    {
                        var quoteIdx = adsRootLinks.LastIndexOf("\"");
                        quoteIdx = adsRootLinks.LastIndexOf('\"', quoteIdx - 1);
                        if (quoteIdx >= 0)
                        {
                            adsRootLink = adsRootLinks.Substring(quoteIdx + 1, adsRootLinks.IndexOf('"', quoteIdx + 1) - quoteIdx - 1);
                        }
                    }

                    var fullname = RootFolder;
                    if (Crawler.Url.LastIndexOf("/") < Crawler.Url.Length - 1 && (Crawler.Url.LastIndexOf("/") <= 0 || Crawler.Url[Crawler.Url.LastIndexOf("/") - 1] != '/'))
                    {
                        var strlength = Crawler.Url.Length - 1 - Crawler.Url.LastIndexOf("/");
                        if (Crawler.Url.IndexOf('?') > Crawler.Url.LastIndexOf("/"))
                        {
                            strlength = Crawler.Url.IndexOf('?') - 1 - Crawler.Url.LastIndexOf("/");
                        }
                        fullname += Crawler.Url.Substring(Crawler.Url.LastIndexOf("/") + 1, strlength);
                    }
                    else
                    {
                        fullname += "index.html";
                    }

                    var htmlDoc = new HtmlAgilityPack.HtmlDocument();

                    // There are various options, set as needed
                    htmlDoc.OptionFixNestedTags = true;

                    // filePath is a path to a file containing the html
                    htmlDoc.Load(fullname);

                    // Use:  htmlDoc.LoadXML(xmlString);  to load from a string

                    if (htmlDoc.DocumentNode != null)
                    {
                        var adsNodes = htmlDoc.DocumentNode.Descendants("div");

                        foreach (var node in adsNodes)
                        {
                            if (node.GetAttributeValue("id", string.Empty).ToLower().Contains("_adszone"))
                            {
                                var id = node.GetAttributeValue("name", string.Empty).ToLower();
                                if (id.StartsWith("_zone_"))
                                {
                                    id = id.Substring(6);
                                }

                                GetBanner(adsRootLink, id);
                            }
                            else if (node.GetAttributeValue("id", string.Empty).ToLower().Contains("ad_"))
                            {
                                var id = node.GetAttributeValue("zoneid", string.Empty).ToLower();
                                if (!string.IsNullOrEmpty(id))
                                {
                                    GetBanner(adsRootLink, id);
                                }
                            }
                        }
                        var overPlayer = htmlDoc.DocumentNode.SelectNodes("//embed[@id=\"player\"]");
                        if (overPlayer != null)
                        {
                            string flashvars = string.Empty, overPlayLink = string.Empty;
                            int textAdIdx = 0;
                            foreach (var overItem in overPlayer)
                            {
                                flashvars = overItem.GetAttributeValue("flashvars", string.Empty).ToLower();
                                textAdIdx = flashvars.IndexOf("textad");
                                if (textAdIdx >= 0)
                                {
                                    if (flashvars.IndexOf(";", textAdIdx) >= 0)
                                    {
                                        overPlayLink = flashvars.Substring(textAdIdx + 7, flashvars.IndexOf(";", textAdIdx) - textAdIdx - 8);
                                    }
                                    else
                                    {
                                        overPlayLink = flashvars.Substring(textAdIdx + 7);

                                    }
                                    GetOverPlayerBanner(overPlayLink);
                                }
                            }
                        }
                        
                    }
                }
            }
        }
    }
}
