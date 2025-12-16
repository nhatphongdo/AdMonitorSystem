using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace AdMonitor.Parser
{
    public class Parser_AdMicro : Parser
    {
        public Parser_AdMicro(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        public override void Parse()
        {
             var listFile = Directory.GetFiles(RootFolder, "*.ads");
            foreach (var filePath in listFile)
            {
                var name = filePath.Remove(0, RootFolder.Length);

                var content = File.ReadAllText(filePath);

                var scripts = GetTokenText(content, "<script", "</script>");

                foreach (var script in scripts)
                {
                    var scriptSrc = GetAttribute(script, "src");
                    content = Crawler.GetPage(scriptSrc);

                    //content = content.Replace("\\\"", "\"");
                    //content = content.Replace(@"\\", @"\");
                    content = content.Replace("\\/", "/");

                    content = content.Substring(content.IndexOf("addBanners", System.StringComparison.OrdinalIgnoreCase) + "addBanners".Length + 1);
                    content = content.Substring(0, content.LastIndexOf("});", System.StringComparison.OrdinalIgnoreCase) + 1);

                    JObject jsonObject;
                    try
                    {
                        jsonObject = JObject.Parse(content);
                    }
                    catch (Exception exc)
                    {
                        continue;
                    }

                    // Create new code reference
                    var context = new AdMonitorDataContext();
                    var codeReference = new CodeReference()
                                            {
                                                CodeBlock = content,
                                                CreatedTime = DateTime.Now,
                                                Url = this.Crawler.Url.ToLower()
                                            };
                    context.CodeReferences.InsertOnSubmit(codeReference);
                    context.SubmitChanges();

                    foreach (var banner in jsonObject.Children())
                    {
                        if (!banner.First["src"].ToString().ToLower().EndsWith(".swf"))
                        {
                            continue;
                        }

                        var width = 0;
                        var height = 0;
                        int.TryParse(banner.First["width"].ToString(), out width);
                        int.TryParse(banner.First["height"].ToString(), out height);

                        var isInSite = false;
                        var terms = banner.First["terms"];
                        if (terms.Type == JTokenType.Null)
                        {
                            // Does not apply filter condition here
                            isInSite = true;
                        }
                        else
                        {
                            foreach (var term in terms)
                            {
                                // TODO: Process other kind of term here
                                foreach (var data in term["data"])
                                {
                                    var dataCondition = false;

                                    var dataList = data.Type == JTokenType.Object ? new JArray(data) : data;

                                    foreach (var condition in dataList)
                                    {
                                        #region Process current condition

                                        bool currentCondition;
                                        if (condition["type"].ToString().ToLower() == "site:pageurl")
                                        {
                                            // TODO: Process all other logics
                                            switch (condition["logic"].ToString())
                                            {
                                                case "=~":
                                                    currentCondition =
                                                        this.Crawler.Url.ToLower().Contains(
                                                            condition["data"].ToString().ToLower());
                                                    break;
                                                case "!~":
                                                    currentCondition =
                                                        !this.Crawler.Url.ToLower().Contains(
                                                            condition["data"].ToString().ToLower());
                                                    break;
                                                case "==":
                                                    currentCondition = this.Crawler.Url.ToLower() ==
                                                                       condition["data"].ToString().ToLower();
                                                    break;
                                                case "!=":
                                                    currentCondition = this.Crawler.Url.ToLower() !=
                                                                       condition["data"].ToString().ToLower();
                                                    break;
                                                case "=x":
                                                    // Regular expression
                                                    currentCondition = true;
                                                    break;
                                                case "!x":
                                                    // Regular expression
                                                    currentCondition = true;
                                                    break;
                                                default:
                                                    currentCondition = true;
                                                    break;
                                            }

                                            switch (condition["join"].ToString().ToLower())
                                            {
                                                case "or":
                                                    if (data.Type == JTokenType.Object)
                                                    {
                                                        dataCondition = currentCondition;
                                                    }
                                                    else
                                                    {
                                                        dataCondition = dataCondition | currentCondition;
                                                    }
                                                    break;
                                                case "and":
                                                    if (data.Type == JTokenType.Object)
                                                    {
                                                        dataCondition = currentCondition;
                                                    }
                                                    else
                                                    {
                                                        dataCondition = dataCondition & currentCondition;
                                                    }
                                                    break;
                                                default:
                                                    dataCondition = currentCondition;
                                                    break;
                                            }
                                        }

                                        #endregion
                                    }

                                    isInSite = isInSite | dataCondition;
                                }
                            }
                        }                        

                        var advertising = new Advertising
                                              {
                                                  Name = name,
                                                  Path = banner.First["src"].ToString().Trim('"').Replace("\\/", "/"),
                                                  Width = width,
                                                  Height = height,
                                                  ScriptReference = codeReference.ID
                                              };
                        if (!isInSite)
                        {
                            advertising.IsNotInPage = true;
                        }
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
