using System.Collections.Generic;

namespace tinos2_legacy_edition.Applications.Utilities.Nano
{
    internal sealed class NanoBuffer
    {
        private readonly List<string> lines = new List<string> { "" };

        public int LineCount
        {
            get { return lines.Count; }
        }

        public string GetLine(int index)
        {
            return lines[index];
        }

        public void SetLine(int index, string text)
        {
            lines[index] = text;
        }

        public void InsertLine(int index, string text)
        {
            lines.Insert(index, text);
        }

        public void RemoveLine(int index)
        {
            lines.RemoveAt(index);
        }

        public string GetText()
        {
            string text = "";
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0)
                {
                    text += "\n";
                }

                text += lines[i];
            }

            return text;
        }

        public void SetText(string text)
        {
            lines.Clear();
            if (string.IsNullOrEmpty(text))
            {
                lines.Add("");
                return;
            }

            text = text.Replace("\r\n", "\n").Replace('\r', '\n');
            lines.AddRange(text.Split('\n'));
        }
    }
}
