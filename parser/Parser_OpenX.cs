using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace AdMonitor.Parser
{
    public class Parser_OpenX : Parser
    {
        public Parser_OpenX(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        public override void Parse()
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
                        if (node.GetAttributeValue("class", string.Empty).ToLower().Contains("_adszone"))
                        {
                            var id = node.GetAttributeValue("name", string.Empty).ToLower();
                            if (id.StartsWith("_zone_"))
                            {
                                id = id.Substring(6);
                            }

                            var adsLink = adsRootLink + "?zoneid=" + id + "&cb=123456789&loc=http://mp3.zing.vn";
                            scriptContent = Crawler.GetPage(adsLink);

                            var adsIdx = scriptContent.IndexOf("new FlashObject");
                            if (adsIdx >= 0)
                            {
                                var adsInfo = scriptContent.Substring(scriptContent.IndexOf('(', adsIdx) + 1, scriptContent.IndexOf(')', adsIdx) - scriptContent.IndexOf('(', adsIdx) - 1);
                                adsInfo = adsInfo.Replace("\\'", "");
                                var adsInfos = adsInfo.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                                var advertising = new Advertising();
                                var name = (new Guid()).ToString();
                                advertising.Name = name;
                                advertising.Width = int.Parse(adsInfos[2]);
                                advertising.Height = int.Parse(adsInfos[3]);
                                advertising.Path = adsInfos[0];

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
