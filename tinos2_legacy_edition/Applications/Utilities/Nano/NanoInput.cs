using System;

namespace tinos2_legacy_edition.Applications.Utilities.Nano
{
    internal static class NanoInput
    {
        public static void HandleKey(
            NanoBuffer buffer,
            ref int cursorX,
            ref int cursorY,
            ConsoleKeyInfo key)
        {
            string currentLine = buffer.GetLine(cursorY);
            switch (key.Key)
            {
                case ConsoleKey.Backspace:
                    if (cursorX > 0)
                    {
                        buffer.SetLine(cursorY, currentLine.Remove(cursorX - 1, 1));
                        cursorX--;
                    }
                    else if (cursorY > 0)
                    {
                        cursorY--;
                        cursorX = buffer.GetLine(cursorY).Length;
                        buffer.SetLine(cursorY, buffer.GetLine(cursorY) + currentLine);
                        buffer.RemoveLine(cursorY + 1);
                    }
                    break;

                case ConsoleKey.Delete:
                    if (cursorX < currentLine.Length)
                    {
                        buffer.SetLine(cursorY, currentLine.Remove(cursorX, 1));
                    }
                    else if (cursorY < buffer.LineCount - 1)
                    {
                        buffer.SetLine(cursorY, currentLine + buffer.GetLine(cursorY + 1));
                        buffer.RemoveLine(cursorY + 1);
                    }
                    break;

                case ConsoleKey.Enter:
                    buffer.SetLine(cursorY, currentLine.Substring(0, cursorX));
                    buffer.InsertLine(cursorY + 1, currentLine.Substring(cursorX));
                    cursorY++;
                    cursorX = 0;
                    break;

                case ConsoleKey.LeftArrow:
                    if (cursorX > 0)
                    {
                        cursorX--;
                    }
                    else if (cursorY > 0)
                    {
                        cursorY--;
                        cursorX = buffer.GetLine(cursorY).Length;
                    }
                    break;

                case ConsoleKey.RightArrow:
                    if (cursorX < currentLine.Length)
                    {
                        cursorX++;
                    }
                    else if (cursorY < buffer.LineCount - 1)
                    {
                        cursorY++;
                        cursorX = 0;
                    }
                    break;

                case ConsoleKey.UpArrow:
                    if (cursorY > 0)
                    {
                        cursorY--;
                        cursorX = Math.Min(cursorX, buffer.GetLine(cursorY).Length);
                    }
                    break;

                case ConsoleKey.DownArrow:
                    if (cursorY < buffer.LineCount - 1)
                    {
                        cursorY++;
                        cursorX = Math.Min(cursorX, buffer.GetLine(cursorY).Length);
                    }
                    break;

                case ConsoleKey.Home:
                    cursorX = 0;
                    break;

                case ConsoleKey.End:
                    cursorX = currentLine.Length;
                    break;

                default:
                    if ((key.Modifiers & ConsoleModifiers.Alt) == 0 && !char.IsControl(key.KeyChar))
                    {
                        buffer.SetLine(cursorY, currentLine.Insert(cursorX, key.KeyChar.ToString()));
                        cursorX++;
                    }
                    break;
            }
        }
    }
}
