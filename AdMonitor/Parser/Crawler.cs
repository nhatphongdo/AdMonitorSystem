using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace AdMonitor.Parser
{
	public class Crawler
	{
		#region Variables
		private string _url;
		public string Url
		{
			get
			{
				return _url;
			}
		}
        private string _outPutPath;
        public string OutPutPath
        {
            get { return _outPutPath; }
        }
		private string _destinationFolder;
		public string DestinationFolder
		{
			get
			{
				return _destinationFolder;
			}
		}
		#endregion

		public Crawler(string url, string destinationFolder = "Temp")
		{
			_url = url;
			_destinationFolder = destinationFolder + (destinationFolder.EndsWith("\\") ? "" : "\\");
			if (!Directory.Exists(_destinationFolder))
			{
				Directory.CreateDirectory(_destinationFolder);
			}
		}

		public bool Crawl()
		{
			// Get the page
			var content = GetPage(_url);
			//File.WriteAllText(_destinationFolder + "index.html", content);

			ExtractFiles(content);
			return false;
		}

		public string GetPage(string url)
		{
            try
            {
				// Open a connection
				var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(url);

				// You can also specify additional header values like 
				// the user agent or the referer
				//webRequestObject.UserAgent = ".NET Framework/2.0";
				//webRequestObject.Referer = "http://www.example.com/";
				webRequestObject.AutomaticDecompression = DecompressionMethods.GZip;
				webRequestObject.AllowAutoRedirect = true;

				// Request response
				var response = webRequestObject.GetResponse();

				// Open data stream
				var webStream = response.GetResponseStream();

				var ms = new MemoryStream();

				var buffer = new byte[1024];
				var read = webStream.Read(buffer, 0, buffer.Length);

				while (read > 0)
				{
					ms.Write(buffer, 0, read);
					read = webStream.Read(buffer, 0, buffer.Length);
				}

				var pageContent = System.Text.Encoding.UTF8.GetString(ms.ToArray());

				// Cleanup
				webStream.Close();
				response.Close();

				return pageContent;
            }
            catch (Exception exc)
            {
                return string.Empty;
            }
		}

		public string GetDirectory(string subFolder = "")
		{
			subFolder = subFolder.Trim('\\') + "\\";
			return Path.GetFullPath(_destinationFolder + subFolder);
		}

		public bool DownloadFile(string url, string subFolder = "")
		{
            try
            {
				subFolder = subFolder.Trim('\\') + "\\";
				var uri = new Uri(url);

				// Open a connection
				var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(url);

				// You can also specify additional header values like 
				// the user agent or the referer
				//webRequestObject.UserAgent = ".NET Framework/2.0";
				//webRequestObject.Referer = "http://www.example.com/";
                webRequestObject.AutomaticDecompression = DecompressionMethods.GZip;
                webRequestObject.AllowAutoRedirect = true;

				// Request response
				var response = webRequestObject.GetResponse();

				// Open data stream
				var webStream = response.GetResponseStream();

				// Create output stream
				if (!Directory.Exists(_destinationFolder + subFolder))
				{
					Directory.CreateDirectory(_destinationFolder + subFolder);
				}
                if (url.Contains("googlesyndication"))
                {
                    if (uri.Segments[uri.Segments.Length - 1].LastIndexOf(".") == -1)
                    {
                        Regex re = new Regex(@"(.*?)googlesyndication(.*?)id(.*?)");
                        //string p = DateTime.Now.ToString("ddMMyy_hhmmss");

                        if (re.Match(url).Success)
                        {
                            _outPutPath = _destinationFolder + subFolder + uri.Segments[uri.Segments.Length - 1] + uri.Query.Substring(uri.Query.LastIndexOf("=")+1) + ".swf";
                        }
                        else
                        {
                            _outPutPath = _destinationFolder + subFolder + uri.Segments[uri.Segments.Length - 1] + ".gif";
                            var img = System.Drawing.Image.FromStream(webStream);
                            img.Save(_outPutPath, System.Drawing.Imaging.ImageFormat.Gif);
                            return true;
                        }
                    }
                    else
                    {
                        _outPutPath = _destinationFolder + subFolder + uri.Segments[uri.Segments.Length - 1].Replace("%20", " ");
                    }
                }
                else
                {
                    _outPutPath = _destinationFolder + subFolder + uri.Segments[uri.Segments.Length - 1].Replace("%20", " ");
                }
                   var outputStream = new FileStream(_outPutPath, FileMode.Create);
                   var buffer = new byte[1024];
                   var count = webStream.Read(buffer, 0, 1024);
                
                   while (count > 0)
                   {
                       outputStream.Write(buffer, 0, count);
                       count = webStream.Read(buffer, 0, 1024);
                   }

                   // Cleanup
                   outputStream.Close();
                   webStream.Close();
                   response.Close();

                }
                catch (Exception ex)
                {
                }            
                //outputStream.Name = outputStream.Name.Replace("%20", " ");
                
				return true;
            //}
            //catch (Exception exc)
            //{
            //    return false;
            //}
		}
        public bool DownloadAndRenameFile(string url, string outName, string subFolder = "")
        {
            try
            {
                subFolder = subFolder.Trim('\\') + "\\";
                var uri = new Uri(url);

                // Open a connection
                var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(url);

                // You can also specify additional header values like 
                // the user agent or the referer
                //webRequestObject.UserAgent = ".NET Framework/2.0";
                //webRequestObject.Referer = "http://www.example.com/";
                webRequestObject.AutomaticDecompression = DecompressionMethods.GZip;
                webRequestObject.AllowAutoRedirect = true;

                // Request response
                var response = webRequestObject.GetResponse();

                // Open data stream
                var webStream = response.GetResponseStream();

                // Create output stream
                if (!Directory.Exists(_destinationFolder + subFolder))
                {
                    Directory.CreateDirectory(_destinationFolder + subFolder);
                }
                var outputStream = new FileStream(_destinationFolder + subFolder + outName, FileMode.Create);
                var buffer = new byte[1024];
                var count = webStream.Read(buffer, 0, 1024);
                while (count > 0)
                {
                    outputStream.Write(buffer, 0, count);
                    count = webStream.Read(buffer, 0, 1024);
                }

                // Cleanup
                outputStream.Close();
                webStream.Close();
                response.Close();

            }
            catch (Exception ex)
            {
            }
            //outputStream.Name = outputStream.Name.Replace("%20", " ");

            return true;
            //}
            //catch (Exception exc)
            //{
            //    return false;
            //}
        }

		public bool DownloadFile(string baseUrl, string resource, string subFolder = "")
		{
			return DownloadFile(BuildLink(baseUrl, resource), subFolder);
		}

		public string BuildLink(string sourceUrl, string resource)
		{
			if (resource.Contains(":"))
			{
				return resource;
			}

			var baseUrl = new Uri(sourceUrl);
			if (baseUrl.IsFile)
			{
				return sourceUrl.Substring(0, sourceUrl.IndexOf(baseUrl.PathAndQuery)) + resource.Trim('/');
			}
			else
			{
				return sourceUrl.Trim('/') + "/" + resource.Trim('/');
			}
		}

		protected List<string> ExtractFiles(string content)
		{
			var files = new List<string>();

			var document = new HtmlDocument();
			document.LoadHtml(content);
			var nodes = document.DocumentNode.SelectNodes("//script");
			foreach (var node in nodes)
			{
				var src = node.GetAttributeValue("src", string.Empty);
				if (src == string.Empty)
				{
					continue;
				}

				var parts = src.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

				if (parts.Length == 0)
				{
					continue;
				}

				var scriptContent = GetPage(BuildLink(_url, src));

				var fileName = parts[parts.Length - 1];
				fileName = fileName.Replace("&", "");
				fileName = fileName.Replace("=", "");
				fileName = fileName.Replace("?", "");
				fileName = fileName.Replace(";", "");
				if (fileName.Length > 200)
				{
					fileName = fileName.Substring(200);
				}

				File.WriteAllText(_destinationFolder + fileName, scriptContent);
				files.Add(fileName);
			}

			return files;
		}

		public bool SavePage(string subFolder = "")
		{
            //try
            //{
				if (!string.IsNullOrEmpty(subFolder))
				{
					subFolder = subFolder.Trim('\\') + "\\";
				}
				var uri = new Uri(_url);

				// Open a connection
				var webRequestObject = (HttpWebRequest)HttpWebRequest.Create(_url);                
				// You can also specify additional header values like 
				// the user agent or the referer
				//webRequestObject.UserAgent = ".NET Framework/2.0";
				//webRequestObject.Referer = "http://www.example.com/";
                webRequestObject.AutomaticDecompression = DecompressionMethods.GZip;
                webRequestObject.AllowAutoRedirect = true;
                
				// Request response
				var response = webRequestObject.GetResponse();

				// Open data stream
				var webStream = response.GetResponseStream();

				// Create output stream
				if (!Directory.Exists(_destinationFolder + subFolder))
				{
					Directory.CreateDirectory(_destinationFolder + subFolder);
				}

				var folder = _destinationFolder + subFolder;
				if (uri.Segments[uri.Segments.Length - 1] == "/")
				{
					folder += "default.html";
				}
				else
				{
					folder += uri.Segments[uri.Segments.Length - 1];
				}

				var outputStream = new FileStream(folder, FileMode.Create);

				var buffer = new byte[1024];
				var count = webStream.Read(buffer, 0, 1024);
				while (count > 0)
				{
					outputStream.Write(buffer, 0, count);
					count = webStream.Read(buffer, 0, 1024);
				}

				// Cleanup
				outputStream.Close();
				webStream.Close();
				response.Close();

				return true;
            //}
            //catch (Exception exc)
            //{
            //    return false;
            //}
		}
	}
}
