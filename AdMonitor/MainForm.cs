using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Timers;
using System.Windows.Forms;

namespace AdMonitor
{
    public partial class MainForm : Form
    {
        private readonly System.Drawing.Font NormalFont = new Font("Tahoma", 10, FontStyle.Regular);
        private readonly System.Drawing.Font BoldFont = new Font("Tahoma", 10, FontStyle.Bold);

        private const int LineLength = 70;

        private static int _indexKey = 0, _indexPage = 0;
        private static List<string> _listKey = new List<string>();

        private static Dictionary<string, List<Page>> _pageCollect = new Dictionary<string, List<Page>>();

        public MainForm()
        {
            InitializeComponent();

            richTextResult.Font = NormalFont;
        }

        protected void AppendText(string text, System.Drawing.Font font = null)
        {
            AppendText(text, System.Drawing.Color.Black, font);
        }

        protected void AppendText(string text, System.Drawing.Color color, System.Drawing.Font font = null)
        {
            var start = richTextResult.TextLength;
            richTextResult.AppendText(text);
            var end = richTextResult.TextLength;

            richTextResult.Select(start, end - start);
            if (font != null)
            {
                richTextResult.SelectionFont = font;
            }

            richTextResult.SelectionColor = color;
            richTextResult.SelectionLength = 0;
        }

        protected void AppendTextLine(string text, System.Drawing.Font font = null)
        {
            AppendText(text + "\n", System.Drawing.Color.Black, font);
        }

        protected void AppendTextLine(string text, System.Drawing.Color color, System.Drawing.Font font = null)
        {
            AppendText(text + "\n", color, font);
        }

        public void GetBanner()
        {
            if (_indexKey >= _listKey.Count)
            {
                return;
            }

            if (_indexPage >= _pageCollect[_listKey[_indexKey]].Count)
            {
                _indexKey += 1;
                _indexPage = 0;
            }
            if (_indexKey >= _listKey.Count)
            {
                _indexKey = 0;
                _indexPage = 0;
                _listKey = new List<string>();
                _pageCollect = new Dictionary<string, List<Page>>();
                return;
            }

            AppendText("\tStart processing Page: ");
            AppendTextLine("\t" + _pageCollect[_listKey[_indexKey]][_indexPage].Name, BoldFont);

            var runner = new FormRunItem(_pageCollect[_listKey[_indexKey]][_indexPage], _listKey[_indexKey]);
            runner.FormClosed += RunnerFormClosed;
            runner.Show();
        }

        protected void RunnerFormClosed(object sender, FormClosedEventArgs e)
        {
            AppendText("\tFinish processing Page: ");
            AppendTextLine("\t" + _pageCollect[_listKey[_indexKey]][_indexPage].Name, BoldFont);
            ++_indexPage;
            GetBanner();
        }

        private void MainFormLoad(object sender, EventArgs e)
        {
            StartProcess();
        }

        private void StartProcess()
        {
            // Load current running tasks
            var context = new AdMonitorDataContext();
            var startDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Month, 0, 0, 0, 0);
            var endDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Month, 23, 59, 59, 999);

            var histories =
                context.Histories.Where(h => h.RunTime >= startDay && h.RunTime <= endDay).GroupBy(h => h.Site).ToList();

            // Get the list of sites
            var siteIds = context.Sites.Where(s => s.IsDeleted != true && s.Parser != null).Select(s => s.ID);
            var notRunSites = new List<int>();
            notRunSites.AddRange(siteIds);
            foreach (var history in histories)
            {
                notRunSites.Remove(history.Key);
            }

            if (notRunSites.Count == 0)
            {
                // All sites are run, so we will pick up some sites with the least running
                notRunSites.AddRange(siteIds);
                var minRuns = histories.Min(h => h.Count());
                foreach (var history in histories)
                {
                    if (history.Count() == minRuns)
                    {
                        continue;
                    }

                    notRunSites.Remove(history.Key);
                }
            }

            // HACK: Set specific site for testing
            notRunSites.Clear();
            notRunSites.Add(3);

            // Pick 1 site randomly
            if (notRunSites.Count > 0)
            {
                var random = new Random((int)(DateTime.Now.Ticks / 1000));
                var index = random.Next(0, notRunSites.Count);

                var site = context.Sites.FirstOrDefault(s => s.ID == notRunSites[index]);

                if (site == null)
                {
                    AppendTextLine(new string('-', LineLength));
                    AppendTextLine(string.Format("This site ({0}) does not exists", notRunSites[index]));
                    AppendTextLine(@"Ready to start another process within next 5 minutes");
                    AppendTextLine(new string('-', LineLength));

                    // Restart after 5 minutes
                    timer1.Start();
                    return;
                }

                // Save to historical list
                var history = new History
                {
                    RunTime = DateTime.Now,
                    Site = notRunSites[index],
                    IP = null,
                    CallerID = null
                };
                context.Histories.InsertOnSubmit(history);
                context.SubmitChanges();

                try
                {
                    AppendText(@"Start processing Site: ");
                    AppendTextLine(site.Name, BoldFont);

                    _indexKey = 0;
                    _indexPage = 0;
                    _listKey.Clear();
                    _pageCollect.Clear();

                    //test 
                    site = context.Sites.FirstOrDefault(s=>s.ID == 3);

                    var listPage = PageDA.SelectBySiteID(3);//PageDA.SelectBySiteID(notRunSites[index]);

                    if (listPage != null && listPage.Count > 0)
                    {
                        var key = site.Link.Replace("/", "").Substring(5).ToLower();
                        _listKey.Add(key);

                        foreach (var page in listPage)
                        {
                            page.WebSite = site;
                        }

                        _pageCollect.Add(key, listPage);
                    }

                    GetBanner();

                    history.IsSuccess = true;

                    AppendText(@"Finish processing Site: ");
                    AppendTextLine(site.Name, BoldFont);
                    AppendTextLine(new string('-', LineLength));
                }
                catch (Exception exc)
                {
                    // Catch error and save to history and/or log
                    history.IsSuccess = false;
                    history.Message = exc.StackTrace;

                    AppendText(@"Finish processing Site: ");
                    AppendTextLine(site.Name, BoldFont);
                    AppendTextLine(new string('-', LineLength));
                }
                finally
                {
                    context.SubmitChanges();
                }

                // Start another process after 5 minutes
                //AppendTextLine(new string('-', LineLength));
                //AppendTextLine(@"Ready to start another process within next 5 minutes");
                //AppendTextLine(new string('-', LineLength));
                //timer1.Start();
            }
            else
            {
                AppendTextLine(new string('-', LineLength));
                AppendTextLine(@"Cannot find any site to start");
                AppendTextLine(new string('-', LineLength));
            }
        }

        private void Timer1Tick(object sender, EventArgs e)
        {
            StartProcess();
            timer1.Stop();
        }
    }
}