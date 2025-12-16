﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Gecko;
using System.IO;
using AdMonitor.Parser;
using System.Threading;
using System.Net;
using System.Security.Cryptography;

namespace AdMonitor
{
    public partial class FormRunItem : Form
    {
        public Page Page
        {
            get;
            private set;
        }

        private string _rootFolder;

        private const string AdsUrl1 = "http://180.148.142.152/AdImages/";
        private const string adsUrl2 = "http://180.148.142.152/Vals/";
        private Parser.Crawler _crawler;
        private Parser.Parser _parser;

        private List<Banner> _listBanner = new List<Banner>();

        private string saveLink = "http://mekongmedia.com.vn/Admonitor/Adfile/";

        private bool _runningResult = false;
        private int _countGooglepub = 0;
        public FormRunItem(Page page, string rootFolder)
        {
            InitializeComponent();
            Gecko.Xpcom.Initialize(Path.GetFullPath("xulrunner"));

            _rootFolder = rootFolder;
            if (!_rootFolder.EndsWith("\\"))
            {
                _rootFolder += "\\";
            }
            this.Page = page;
        }

        private void FormRunItem_Load(object sender, EventArgs e)
        {
            GetBanner();
        }

        protected void GetBanner()
        {
            _crawler = new Parser.Crawler(this.Page.Link, _rootFolder);
            _crawler.Crawl();

            if (this.Page.WebSite.Parser.ToLower().Contains("24h"))
            {
                _crawler.SavePage();
                _parser = new Parser.Parser_24h(_crawler, _rootFolder);
                _parser.Parse();
            }
            else if (this.Page.WebSite.Parser.ToLower().Contains(@"polyad"))
            {
                _parser = new Parser.Parser_PolyAd(_crawler, _rootFolder);
                _parser.Parse();
            }
            else if (this.Page.WebSite.Parser.ToLower().Contains(@"admicro"))
            {
                _parser = new Parser_AdMicro(_crawler, _rootFolder);
                _parser.Parse();
            }
            else if (this.Page.WebSite.Parser.ToLower().Contains(@"openx"))
            {

                _parser = new Parser_OpenX(_crawler, _rootFolder);
            }
            else if (this.Page.WebSite.Parser.ToLower().Contains(@"adnetwork"))
            {
                _parser = new Parser_AdNetwork(_crawler, _rootFolder);
            }
            else if (this.Page.WebSite.Parser.ToLower().Contains(@"googlepub"))
            {
                _parser = new Parser_GooglePub(_crawler, _rootFolder);
            }

            webBrowser.Navigate(this.Page.Link);
        }

        protected void InputToDatabase(string pageLink, int pageID, string path, string pageImage, bool isRichBanner, long codeReference)
        {
            try
            {
                var domain = saveLink + _crawler.DestinationFolder.Replace("\\", "");

                var filename = path.Substring(path.LastIndexOf("/"));
                if (!string.IsNullOrEmpty(filename))
                {
                    domain += "/Flash" + filename;
                    var checksum = GetChecksum(_crawler.DestinationFolder.Replace("\\", "") + "/Flash" + filename);
                    var banner = BannerDA.SelectByCheckSumAndPageID(checksum, pageID);
                    if (banner != null)
                    {
                        var dateBannerRun = DateBannerRunDA.SelectByBannerID(banner.ID, DateTime.Now);
                        if (dateBannerRun == null)
                        {
                            dateBannerRun = new DateBannerRun
                            {
                                BannerID = banner.ID,
                                Date = DateTime.Now
                            };
                            DateBannerRunDA.Insert(dateBannerRun);
                            if (banner.CampaignID != null)
                            {
                                var campaign = CampaignDA.SelectByID(banner.CampaignID.Value);
                                campaign.EndDate = DateTime.Now;
                                CampaignDA.Update(campaign);
                            }
                        }
                    }
                    else
                    {
                        banner = new Banner
                        {
                            PageID = pageID,
                            Source = domain,
                            IsDeleted = false,
                            IsRichBanner = isRichBanner,
                            PageImage = pageImage,
                            CodeReferenceID = codeReference == 0 ? null : new long?(codeReference)
                        };
                        //banner.Size =
                        if (domain.Substring(domain.LastIndexOf(".")) == ".swf")
                        {
                            var fileSWF = new SWFFileHeader(_crawler.DestinationFolder.Replace("\\", "") + "/Flash" + filename);
                            banner.Height = fileSWF.FrameSize.HeightInPixels;
                            banner.Width = fileSWF.FrameSize.WidthInPixels;
                        }
                        else
                        {
                            Image img = new Bitmap(_crawler.DestinationFolder.Replace("\\", "") + "/Flash" + filename);
                            banner.Height = img.Height;
                            banner.Width = img.Width;
                        }


                        if (domain.IndexOf(".swf") > 0)
                        {
                            banner.Type = "Flash";
                        }
                        else
                        {
                            banner.Type = "Image";
                        }
                        string filePath = _crawler.DestinationFolder.Replace("\\", "") + "/Flash" + filename;
                        //checksum = GetChecksum(filePath);
                        if (!string.IsNullOrEmpty(checksum))
                        {
                            banner.Checksum = checksum;
                        }
                        banner.CreateDate = DateTime.Now;
                        banner.ExpandRatio = 1;
                        banner.ID = BannerDA.Insert(banner);
                        var dateBannerRun = new DateBannerRun
                        {
                            Date = DateTime.Now,
                            BannerID = banner.ID
                        };
                        DateBannerRunDA.Insert(dateBannerRun);
                    }
                    _listBanner.Add(banner);
                }
            }
            catch (Exception ex)
            {
            }
        }

        protected string GetChecksum(string filePath)
        {
            try
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var sha = new SHA256Managed();
                    var checksum = sha.ComputeHash(stream);
                    return BitConverter.ToString(checksum).Replace("-", String.Empty);
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        protected void CaptureWebBrowser(string filePath)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(CaptureWebBrowser), filePath);
                return;
            }
            else
            {
                if (!_runningResult)
                {
                    _runningResult = true;

                    var w = ((webBrowser.Document.Body).Parent).ScrollWidth;
                    var h = ((webBrowser.Document.Body).Parent).ScrollHeight;

                    if (w == 0 || h == 0)
                    {
                        _runningResult = false;
                    }

                    if (_runningResult)
                    {
                        webBrowser.Width = w;
                        if (h > 10000)
                        {
                            webBrowser.Height = h / 2;
                            webBrowser.GetBitmap(0, 0, (uint)w, (uint)h / 2).Save(filePath, System.Drawing.Imaging.ImageFormat.Gif);
                        }
                        else
                        {
                            webBrowser.Height = h;
                            webBrowser.GetBitmap(0, 0, (uint)w, (uint)h).Save(filePath, System.Drawing.Imaging.ImageFormat.Gif);
                        }

                        var bitmap = new Bitmap(w, h);

                        

                        //_embedCollection = webBrowser.Document.GetElementsByTagName("embed");

                        //for (int i = 0; i < _embedCollection.Count; ++i)
                        //{
                        //    string src = _embedCollection[i].GetAttribute("src");
                        //    string bannerName = src.Substring(src.LastIndexOf("/"));
                        //    //if (name.ToLower() == bannerName.ToLower())
                        //    {
                        //        int Height = _embedCollection[i].BoundingClientRect.Height;
                        //        int Width = _embedCollection[i].BoundingClientRect.Width;
                        //        int X = _embedCollection[i].BoundingClientRect.Top;
                        //        int Y = _embedCollection[i].BoundingClientRect.Left;
                        //    }
                        //}
                        //webBrowser.DrawToBitmap(bitmap, new Rectangle(0, 0, w, h));

                        //bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                }
            }
        }

        private void GetSizeBanner()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(GetSizeBanner));
                return;
            }
            else
            {
                if (_listBanner.Count > 0)
                {
                    try
                    {
                        var embedCollection = webBrowser.Document.GetElementsByTagName("embed");
                        var imageCollection = webBrowser.Document.GetElementsByTagName("img");
                        int x = -1, y = -1, height = 0, width = 0;

                        foreach (var banner in _listBanner)
                        {
                            if (x == -1 && y == -1)
                            {
                                if (banner.Type.ToLower() == "image")
                                {
                                    for (int i = 0; i < imageCollection.Count; ++i)
                                    {
                                        var filename = banner.Source.Substring(banner.Source.LastIndexOf("/"));
                                        var srcname = imageCollection[i].GetAttribute("src");
                                        srcname = srcname.Substring(srcname.LastIndexOf("/"));
                                        if (filename.ToLower() == srcname.ToLower())
                                        {
                                            x = imageCollection[i].BoundingClientRect.X;
                                            y = imageCollection[i].BoundingClientRect.Y;
                                            //height = imageCollection[i].BoundingClientRect.Height;
                                            //width = imageCollection[i].BoundingClientRect.Width;
                                        }
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < embedCollection.Count; ++i)
                                    {
                                        var filename = banner.Source.Substring(banner.Source.LastIndexOf("/"));
                                        var srcname = embedCollection[i].GetAttribute("src");


                                        srcname = srcname.Substring(srcname.LastIndexOf("/"));
                                        if (filename.ToLower() == srcname.ToLower())
                                        {
                                            var parent = embedCollection[i].ParentElement;
                                            x = embedCollection[i].BoundingClientRect.X;
                                            y = embedCollection[i].BoundingClientRect.Y;
                                            //height = embedCollection[i].BoundingClientRect.Height;
                                            //width = embedCollection[i].BoundingClientRect.Width;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (x > -1 && y > -1)
                        {
                            foreach (var banner in _listBanner)
                            {
                                var upBanner = BannerDA.SelectByID(banner.ID);
                                //if (upBanner.Height == null || upBanner.Width == null)
                                //{
                                upBanner.X = x;
                                upBanner.Y = y;
                                //upBanner.Width = width;
                                //upBanner.Height = height;
                                BannerDA.Update(upBanner);
                                // }
                            }
                        }
                        _listBanner = new List<Banner>();
                    }
                    catch (Exception exs)
                    {
                    }
                }
            }
        }

        private void WebBrowserDocumentCompleted(object sender, EventArgs e)
        {
            if (webBrowser.Url.ToString().ToLower() == "about:blank")
            {
                return;
            }

            if (backgroundWorker1.IsBusy)
            {
                return;
            }

            backgroundWorker1.RunWorkerAsync();
            if (this.Page.WebSite.Parser.ToLower().Contains(@"googlepub"))
            {
                AddJSGetHidden(ref sender);
            }
            var file = webBrowser.Url.Segments[webBrowser.Url.Segments.Length - 1];
            file = file.Substring(0, file.IndexOf('?') == -1 ? file.Length : file.IndexOf('?'));
            if (file == string.Empty || file.IndexOf('/') > -1)
            {
                file = "index.html";
            }
            webBrowser.SaveDocument(Path.GetFullPath(_rootFolder + file), "text/html");

            if (this.Page.WebSite.Parser.ToLower() == @"adnetwork" || this.Page.WebSite.Parser.ToLower() == @"openx" || 
                this.Page.WebSite.Parser.ToLower().Contains(@"googlepub"))
            {
                _parser.Parse();
            }
        }
        void AddJSGetHidden(ref object sender)
        {

            GeckoWebBrowser gwb = (GeckoWebBrowser)sender;
            //find iframe hidden
            var scripts = gwb.Document.ActiveElement.GetElementsByTagName("script");
            string id = string.Empty, parentID = string.Empty;
            GeckoElement gejs = gwb.Document.CreateElement("script");
            gejs.SetAttribute("src", "http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js");
            gejs.SetAttribute("type", "text/javascript");
            //gwb.Document.Body.AppendChild(gejs);
            foreach (var script in scripts)
            {
                if (script.InnerHtml.Contains("googletag.display("))
                {
                    var iframes = script.Parent.GetElementsByTagName("iframe");
                    foreach (var iframe in iframes)
                    {
                        id = iframe.GetAttribute("id");
                        parentID = iframe.Parent.GetAttribute("id");
                        if ((!string.IsNullOrEmpty(id)) && id.Contains("__hidden__"))
                        {
                            GeckoElement ge = gwb.Document.CreateElement("script");
                            ge.SetAttribute("type", "text/javascript");
                            string s = "var content = '<div id=\"admonitor__hidden\">';";
                            s += "\n$('#" + parentID + " iframe').each(function(){";
                            s += "\nif($('head script', $(this).contents()).attr('src')!= undefined){";
                            s += "\ncontent += '<div id=\"hiddenscript\">'+ $('head script', $(this).contents()).attr('src') + '</div>';}";
                            s += "\n});";
                            s += "\ncontent += '</div>';";
                            s += "$('#" + parentID + "').append(content);";
                            ge.TextContent = s;
                            webBrowser.Document.Body.AppendChild(ge);
                            //string s = "var iFrame =  document.getElementById('myframe');var iFrameBody = iFrame.contentDocument.getElementsByTagName('body')[0];";
                            //s += "alert(iFrameBody.innerHTML);";
                            //ge.TextContent = s;
                            //webBrowser.Document.Body.AppendChild(ge);
                        }
                        else if (!string.IsNullOrEmpty(id))
                        {
                            GeckoElement ge = gwb.Document.CreateElement("script");
                            ge.SetAttribute("type", "text/javascript");
                            ge.TextContent = "$('#" + parentID + "').append($('body', $('#" + parentID + " iframe').contents()).html());";
                            webBrowser.Document.Body.AppendChild(ge);
                        }
                    }
                }

            }
            //end find iframe hidden

        }
        private void BackgroundWorker1DoWork(object sender, DoWorkEventArgs e)
        {
            if (_crawler != null)
            {
                var fullpath = string.Format("{0}PageImage_{1}.gif", _crawler.DestinationFolder, DateTime.Now.ToString("yyyyMMdd_HHmmss"));

                Thread.Sleep(5000);
                CaptureWebBrowser(fullpath);

                if (_runningResult)
                {
                    if (_parser != null)
                    {
                        foreach (var key in _parser.Advertisings.Keys)
                        {
                            foreach (var ads in _parser.Advertisings[key])
                            {
                                
                                    if (_crawler.DownloadFile(AdsUrl1, ads.Path, "Flash"))
                                    {
                                        if (!ads.IsNotInPage)
                                        {
                                            InputToDatabase(this.Page.Link, this.Page.ID, ads.Path, saveLink + fullpath.Replace("\\", "/"), ads.IsRichMedia, ads.ScriptReference);

                                        }
                                    }
                                    else if (_crawler.DownloadFile(adsUrl2, ads.Path, "Flash"))
                                    {
                                        if (!ads.IsNotInPage)
                                        {
                                            InputToDatabase(this.Page.Link, this.Page.ID, ads.Path, saveLink + fullpath.Replace("\\", "/"), ads.IsRichMedia, ads.ScriptReference);
                                        }
                                    }
                                
                            }
                            GetSizeBanner();
                        }

                    }
                }
                else
                {
                    // TODO: Log this issue
                }

                //count times run for site use googlepub
                ++_countGooglepub;
            }
        }

        private void BackgroundWorker1RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_runningResult)
            {
                if (this.Page.WebSite.Parser.ToLower().Contains("googlepub") && _countGooglepub < 10)
                {
                    webBrowser.Navigate(this.Page.Link);
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}