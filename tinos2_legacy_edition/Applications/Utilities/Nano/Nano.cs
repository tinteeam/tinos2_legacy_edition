using System;

namespace tinos2_legacy_edition.Applications.Utilities.Nano
{
    public class Nano
    {
        private readonly NanoBuffer buffer = new NanoBuffer();
        private int cursorX;
        private int cursorY;
        private int firstVisibleLine;
        private bool running = true;
        private string filename;
        private string savedText = "";
        private string statusMessage = "";

        public static void Edit(string fileName = null)
        {
            new Nano().Run(fileName);
        }

        private void Run(string fileName)
        {
            filename = NanoFileIO.NormalizeFilename(fileName);
            Console.Clear();
            LoadFile();

            while (running)
            {
                NanoRenderer.Render(
                    filename,
                    buffer,
                    cursorX,
                    cursorY,
                    ref firstVisibleLine,
                    statusMessage,
                    savedText);
                HandleInput();
            }

            Console.Clear();
        }

        private void HandleInput()
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            statusMessage = "";

            if ((key.Modifiers & ConsoleModifiers.Control) != 0)
            {
                switch (key.Key)
                {
                    case ConsoleKey.S:
                    case ConsoleKey.O:
                        SaveFile();
                        break;
                    case ConsoleKey.Q:
                    case ConsoleKey.X:
                        running = false;
                        break;
                    case ConsoleKey.L:
                        LoadFile();
                        break;
                    case ConsoleKey.C:
                        statusMessage = "Lines: " + buffer.LineCount + ". Press any key...";
                        NanoRenderer.Render(
                            filename,
                            buffer,
                            cursorX,
                            cursorY,
                            ref firstVisibleLine,
                            statusMessage,
                            savedText);
                        Console.ReadKey(true);
                        statusMessage = "";
                        break;
                }

                return;
            }

            NanoInput.HandleKey(buffer, ref cursorX, ref cursorY, key);
        }

        private void SaveFile()
        {
            string text = buffer.GetText();
            if (NanoFileIO.TrySave(filename, text, out string message))
            {
                savedText = text;
            }

            statusMessage = message;
        }

        private void LoadFile()
        {
            if (NanoFileIO.TryLoad(filename, buffer, out string message))
            {
                cursorX = 0;
                cursorY = 0;
                firstVisibleLine = 0;
                savedText = buffer.GetText();
            }
            else
            {
                savedText = buffer.GetText();
            }

            statusMessage = message;
        }
    }
}
