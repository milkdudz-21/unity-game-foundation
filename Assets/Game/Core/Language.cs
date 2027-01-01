using System;
using System.Collections.Generic;
using System.Globalization;

namespace Foundation.Core
{
    public interface IPreference { string Locale { get; set; } }

    public sealed class Language
    {
        readonly Dictionary<string,string> english = new Dictionary<string,string>();
        readonly IPreference preference;
        public string Id { get; private set; }
        public bool Rtl => Id == "ar-XB";
        public event Action Changed;
        public CultureInfo Culture => CultureInfo.GetCultureInfo(Rtl ? "ar-SA" : "en-US");

        public Language(string table, IPreference preference)
        {
            this.preference = preference;
            foreach (string line in table.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var fields = line.TrimEnd('\r').Split('|');
                english.Add(fields[0], fields[1]);
            }
            Select(preference.Locale);
        }

        public void Select(string locale)
        {
            Id = locale == "en-XA" || locale == "ar-XB" ? locale : "en-US";
            preference.Locale = Id;
            Changed?.Invoke();
        }

        public string Text(string key, params object[] values)
        {
            if (key == null || !english.TryGetValue(key, out var pattern))
                pattern = english["common.unavailable"];
            var text = string.Format(Culture, pattern, values);
            if (Rtl) return "\u2067" + text + "\u2069";
            return Id == "en-XA" ? "［" + text.Replace("a","áá").Replace("e","ëë") + " — " + text + "］" : text;
        }

        // The only shipping locale is English. Category keys keep grammar out of game rules.
        public string Count(string key, int number) =>
            Text(key + (Math.Abs((long)number) == 1 ? ".one" : ".other"), number);
        public string Variant(string key, string option) =>
            Text(english.ContainsKey(key+"."+option) ? key+"."+option : key+".other");
    }
}
