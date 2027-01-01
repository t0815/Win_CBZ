using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Win_CBZ.Helper
{
    internal class HtmlSelectorHelper
    {
        private static HtmlSelectorHelper instance;

        private static readonly Regex TokenRegex = new Regex(
            @"(?<combinator>\s*[>+~]\s*|\s+)|(?<attr>\[[^\]]*\])|(?<id>#[a-zA-Z0-9_-]+)|(?<class>\.[a-zA-Z0-9_-]+)|(?<pseudo>:[a-zA-Z-]+(?:\([^)]*\))?)|(?<tag>[a-zA-Z*][a-zA-Z0-9_-]*)",
            RegexOptions.Compiled);

        private static readonly Regex AttributeRegex = new Regex(
            @"^\[\s*(?<name>[a-zA-Z_:][a-zA-Z0-9_.:-]*)\s*(?:(?<op>[~|^$*]?=)\s*(?:""(?<dval>[^""]*)""|'(?<sval>[^']*)'|(?<uval>[^\]]*?))\s*)?\]$",
            RegexOptions.Compiled);

        private static readonly Regex PseudoWithArgRegex = new Regex(
            @"^:(?<name>[a-zA-Z-]+)(?:\((?<arg>[^)]*)\))?$",
            RegexOptions.Compiled);

        public static HtmlSelectorHelper GetInstance()
        {
            instance ??= new HtmlSelectorHelper();

            return instance;
        }

        private HtmlSelectorHelper()
        {
        }

        public string CssSelectorToXPath(string cssSelector)
        {
            if (string.IsNullOrWhiteSpace(cssSelector))
            {
                return string.Empty;
            }

            List<string> groups = SplitSelectorGroups(cssSelector);
            List<string> xpathParts = new List<string>();

            foreach (string group in groups)
            {
                string trimmed = group.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    xpathParts.Add(ConvertSingleSelector(trimmed));
                }
            }

            return string.Join(" | ", xpathParts);
        }

        private static List<string> SplitSelectorGroups(string selector)
        {
            List<string> parts = new List<string>();
            StringBuilder current = new StringBuilder();
            int bracketDepth = 0;
            int parenDepth = 0;
            char quote = '\0';

            foreach (char c in selector)
            {
                if (quote != '\0')
                {
                    current.Append(c);
                    if (c == quote)
                    {
                        quote = '\0';
                    }
                    continue;
                }

                if (c == '\'' || c == '"')
                {
                    quote = c;
                    current.Append(c);
                }
                else if (c == '[')
                {
                    bracketDepth++;
                    current.Append(c);
                }
                else if (c == ']' && bracketDepth > 0)
                {
                    bracketDepth--;
                    current.Append(c);
                }
                else if (c == '(')
                {
                    parenDepth++;
                    current.Append(c);
                }
                else if (c == ')' && parenDepth > 0)
                {
                    parenDepth--;
                    current.Append(c);
                }
                else if (c == ',' && bracketDepth == 0 && parenDepth == 0)
                {
                    parts.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            parts.Add(current.ToString());
            return parts;
        }

        private static string ConvertSingleSelector(string selector)
        {
            StringBuilder xpath = new StringBuilder();
            string pendingCombinator = "//";
            string tag = null;
            List<string> predicates = new List<string>();

            void FlushSegment()
            {
                if (tag == null && predicates.Count == 0)
                {
                    return;
                }

                string element = string.IsNullOrEmpty(tag) ? "*" : tag;

                if (pendingCombinator == "+")
                {
                    xpath.Append("/following-sibling::*[1]");
                    if (element != "*")
                    {
                        predicates.Insert(0, $"self::{element}");
                    }
                }
                else if (pendingCombinator == "~")
                {
                    xpath.Append($"/following-sibling::{element}");
                }
                else
                {
                    xpath.Append(pendingCombinator);
                    xpath.Append(element);
                }

                foreach (string predicate in predicates)
                {
                    xpath.Append('[').Append(predicate).Append(']');
                }

                tag = null;
                predicates.Clear();
            }

            foreach (Match match in TokenRegex.Matches(selector))
            {
                if (match.Groups["combinator"].Success)
                {
                    FlushSegment();
                    string comb = match.Groups["combinator"].Value.Trim();
                    pendingCombinator = comb switch
                    {
                        ">" => "/",
                        "+" => "+",
                        "~" => "~",
                        _ => "//"
                    };
                }
                else if (match.Groups["tag"].Success)
                {
                    tag = match.Groups["tag"].Value;
                }
                else if (match.Groups["id"].Success)
                {
                    string id = match.Groups["id"].Value.Substring(1);
                    predicates.Add($"@id={EscapeXPathString(id)}");
                }
                else if (match.Groups["class"].Success)
                {
                    string className = match.Groups["class"].Value.Substring(1);
                    predicates.Add($"contains(concat(' ', normalize-space(@class), ' '), {EscapeXPathString($" {className} ")})");
                }
                else if (match.Groups["attr"].Success)
                {
                    string attrPredicate = ConvertAttribute(match.Groups["attr"].Value);
                    if (!string.IsNullOrEmpty(attrPredicate))
                    {
                        predicates.Add(attrPredicate);
                    }
                }
                else if (match.Groups["pseudo"].Success)
                {
                    string pseudoPredicate = ConvertPseudoClass(match.Groups["pseudo"].Value);
                    if (!string.IsNullOrEmpty(pseudoPredicate))
                    {
                        predicates.Add(pseudoPredicate);
                    }
                }
            }

            FlushSegment();

            return xpath.ToString();
        }

        private static string ConvertAttribute(string attributeSelector)
        {
            Match match = AttributeRegex.Match(attributeSelector);
            if (!match.Success)
            {
                return null;
            }

            string name = match.Groups["name"].Value;
            if (!match.Groups["op"].Success)
            {
                return $"@{name}";
            }

            string op = match.Groups["op"].Value;
            string value = match.Groups["dval"].Success
                ? match.Groups["dval"].Value
                : match.Groups["sval"].Success
                    ? match.Groups["sval"].Value
                    : match.Groups["uval"].Value.Trim();

            string escaped = EscapeXPathString(value);

            return op switch
            {
                "=" => $"@{name}={escaped}",
                "^=" => $"starts-with(@{name}, {escaped})",
                "$=" => $"substring(@{name}, string-length(@{name}) - string-length({escaped}) + 1)={escaped}",
                "*=" => $"contains(@{name}, {escaped})",
                "~=" => $"contains(concat(' ', normalize-space(@{name}), ' '), {EscapeXPathString($" {value} ")})",
                "|=" => $"@{name}={escaped} or starts-with(@{name}, {EscapeXPathString($"{value}-")})",
                _ => null
            };
        }

        private static string ConvertPseudoClass(string pseudoSelector)
        {
            Match match = PseudoWithArgRegex.Match(pseudoSelector);
            if (!match.Success)
            {
                return null;
            }

            string name = match.Groups["name"].Value.ToLowerInvariant();
            string arg = match.Groups["arg"].Value.Trim().ToLowerInvariant();

            switch (name)
            {
                case "first-child":
                    return "not(preceding-sibling::*)";

                case "last-child":
                    return "not(following-sibling::*)";

                case "only-child":
                    return "not(preceding-sibling::*) and not(following-sibling::*)";

                case "nth-child":
                    if (arg == "odd")
                    {
                        return "(count(preceding-sibling::*) + 1) mod 2 = 1";
                    }
                    if (arg == "even")
                    {
                        return "(count(preceding-sibling::*) + 1) mod 2 = 0";
                    }
                    if (int.TryParse(arg, out int index))
                    {
                        return $"count(preceding-sibling::*) + 1 = {index}";
                    }
                    return null;

                default:
                    return null;
            }
        }

        private static string EscapeXPathString(string value)
        {
            if (!value.Contains('\''))
            {
                return $"'{value}'";
            }

            if (!value.Contains('"'))
            {
                return $"\"{value}\"";
            }

            string[] parts = value.Split('\'');
            return "concat(" + string.Join(", \"'\", ", parts.Select(p => $"'{p}'")) + ")";
        }
    }
}

