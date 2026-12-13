using System;

namespace tinos2_legacy_edition.Applications.Utilities.Nano
{
    internal static class NanoRenderer
    {
        private const int LineNumberWidth = 5;

        public static void Render(
            string filename,
            NanoBuffer buffer,
            int cursorX,
            int cursorY,
            ref int firstVisibleLine,
            string statusMessage,
            string savedText)
        {
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;

            if (width < LineNumberWidth + 1 || height < 4)
            {
                Console.Write("Nano requires a larger console.");
                return;
            }

            int editorHeight = height - 3;
            int textWidth = width - LineNumberWidth;

            if (cursorY < firstVisibleLine)
            {
                firstVisibleLine = cursorY;
            }
            else if (cursorY >= firstVisibleLine + editorHeight)
            {
                firstVisibleLine = cursorY - editorHeight + 1;
            }

            string title = " Nano - " + filename;
            if (buffer.GetText() != savedText)
            {
                title += " [Modified]";
            }

            WriteRow(0, FitToWidth(title, width), width);

            int horizontalOffset = Math.Max(0, cursorX - textWidth + 1);
            for (int row = 0; row < editorHeight; row++)
            {
                int lineIndex = firstVisibleLine + row;
                string text = "";

                if (lineIndex < buffer.LineCount)
                {
                    string line = buffer.GetLine(lineIndex);
                    string visibleText = horizontalOffset < line.Length
                        ? line.Substring(horizontalOffset, Math.Min(textWidth, line.Length - horizontalOffset))
                        : "";
                    text = (lineIndex + 1).ToString().PadLeft(LineNumberWidth - 1) + " " + visibleText;
                }

                WriteRow(row + 1, FitToWidth(text, width), width);
            }

            int statusRow = height - 2;
            string status = statusMessage.Length > 0
                ? statusMessage
                : " Ln " + (cursorY + 1) + ", Col " + (cursorX + 1);
            WriteRow(statusRow, FitToWidth(status, width), width);
            WriteRow(height - 1, FitToWidth(" ^S Save  ^Q Quit  ^C Line count  Esc Quit", width), width);

            int screenX = LineNumberWidth + cursorX - horizontalOffset;
            int screenY = cursorY - firstVisibleLine + 1;
            Console.SetCursorPosition(Math.Min(screenX, width - 1), Math.Min(screenY, statusRow - 1));
        }

        private static string FitToWidth(string text, int width)
        {
            return text.Length > width ? text.Substring(0, width) : text;
        }

        private static void WriteRow(int row, string text, int width)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(text.PadRight(width));
        }
    }
}
