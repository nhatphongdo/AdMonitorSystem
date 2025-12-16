
using System;
using System.Collections.Generic;

namespace AdMonitor.Parser
{
    public abstract class Parser
    {
        private string _rootFolder;
        public string RootFolder
        {
            get
            {
                return _rootFolder;
            }
        }

        private Dictionary<string, List<Advertising>> _advertisings;
        public Dictionary<string, List<Advertising>> Advertisings
        {
            get
            {
                return _advertisings;
            }
        }

        private Crawler _crawler;
        public Crawler Crawler
        {
            get
            {
                return _crawler;
            }
        }

        public Parser(Crawler crawler)
            : this(crawler, string.Empty)
        {
        }

        public Parser(Crawler crawler, string rootFolder)
        {
            _crawler = crawler;
            _rootFolder = rootFolder;
            if (!_rootFolder.EndsWith("\\"))
            {
                _rootFolder += "\\";
            }

            _advertisings = new Dictionary<string, List<Advertising>>();
        }

        public abstract void Parse();

        public string[] GetTokenText(string content, string startToken, string endToken = "", bool includeToken = true, int startIndex = 0, bool ignoreCase = true)
        {
            var result = new List<string>();

            if (endToken == string.Empty)
            {
                endToken = startToken;
            }

            var index = startIndex;
            var endIndex = 0;
            while (index < content.Length)
            {
                index = content.IndexOf(startToken, index, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

                if (index == -1)
                {
                    break;
                }

                endIndex = content.IndexOf(endToken, index + startToken.Length, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

                if (endIndex == -1)
                {
                    index += startToken.Length;
                    continue;
                }

                if (includeToken)
                {
                    result.Add(content.Substring(index, endIndex + endToken.Length - index));
                }
                else
                {
                    result.Add(content.Substring(index + startToken.Length, endIndex - index - startToken.Length));
                }
                index = endIndex + endToken.Length;
            }

            return result.ToArray();
        }

        public string GetAttribute(string tag, string name, bool ignoreCase = true)
        {
            var index = tag.IndexOf(name, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
            if (index == -1)
            {
                return string.Empty;
            }

            index = tag.IndexOf('=', index + name.Length);
            if (index == -1)
            {
                return string.Empty;
            }
            ++index;

            var result = string.Empty;
            var quote = ' ';
            while (index < tag.Length)
            {
                if (quote == ' ' && char.IsSeparator(tag, index))
                {
                    // Ignore separator (space, tab, etc.) at the beginning
                    ++index;
                    continue;
                }

                if (quote == ' ')
                {
                    // Assign the quote character
                    quote = tag[index];
                    ++index;
                    continue;
                }

                if (tag[index] != quote || (tag[index] == quote && tag[index - 1] == '\\'))
                {
                    // Concatenate to result while the current character is not end quote
                    result += tag[index];
                    ++index;
                }
                else if (tag[index] == quote)
                {
                    break;
                }
            }

            return result;
        }

        public string Trim(string content, string delim, bool ignoreCase = true)
        {
            while (content.StartsWith(delim, ignoreCase, System.Globalization.CultureInfo.CurrentCulture))
            {
                content = content.Remove(0, delim.Length);
            }

            while (content.EndsWith(delim, ignoreCase, System.Globalization.CultureInfo.CurrentCulture))
            {
                content = content.Substring(0, content.Length - delim.Length);
            }

            return content;
        }
    }
}
