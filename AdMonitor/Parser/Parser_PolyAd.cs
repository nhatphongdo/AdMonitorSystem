using System.Collections.Generic;
using System.IO;

namespace AdMonitor.Parser
{
    public class Parser_PolyAd : Parser
    {
        public Parser_PolyAd(Crawler crawler, string rootFolder)
            : base(crawler, rootFolder)
        {
        }

        public override void Parse()
        {
            if (File.Exists(RootFolder + "Val.js"))
            {
                var content = File.ReadAllText(RootFolder + "Val.js");

                var lines = content.Split(';');
                foreach (var line in lines)
                {
                    var tempLine = line.Trim();
                    if (tempLine.ToLower().StartsWith("var") && tempLine.Contains("="))
                    {
                        var name = tempLine.Substring(0, tempLine.IndexOf('='));

                        //tempLine = tempLine.Substring(tempLine.IndexOf('=') + 1).Replace("new Array", "");
                        tempLine = tempLine.Substring(tempLine.IndexOf('(') + 1, tempLine.LastIndexOf(')') - tempLine.IndexOf('(') - 1).Replace("new Array", "");

                        var value = new List<Advertising>();
                        var adsObject = new List<string>();
                        var startQuote = ' ';
                        var text = string.Empty;

                        var startBracket = true;
                        for (var i = 0; i < tempLine.Length; i++)
                        {
                            if (tempLine[i] == '(' && startBracket )
                            {
                                adsObject = new List<string>();
                                startBracket = false;

                            }
                            else if ((tempLine[i] == '\'' || tempLine[i] == '"') && startQuote != tempLine[i])
                            {
                                // Begining of a new field
                                startQuote = tempLine[i];
                            }
                            else if ((tempLine[i] == '\'' || tempLine[i] == '"') && startQuote == tempLine[i])
                            {
                                // End of a field
                                adsObject.Add(text.Trim());
                                text = string.Empty;
                                startQuote = ' ';

                                
                            }
                            else if (tempLine[i] == ')' && !startBracket && adsObject.Count > 0)
                            {
                                //if (adsObject.Count > 0)
                                //{

                                    var advertising = new Advertising();
                                    advertising.Name = name;
                                    advertising.Path = adsObject[0];
                                    value.Add(advertising);

                                    adsObject = new List<string>();

                                    startBracket = true;
                                //}

                            }
                            else if (tempLine[i] == ',' && startQuote == ' ')
                            {
                                // Have comma outside text / string
                                if (text.Trim() != string.Empty)
                                {
                                    adsObject.Add(text.Trim());
                                    text = string.Empty;
                                }
                            }
                            else
                            {
                                text += tempLine[i];
                            }
                        }

                        Advertisings.Add(name, value);
                    }
                }
            }
        }
    }
}

