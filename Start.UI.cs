using Terminal.Gui.Drawing;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace Need
{
    internal partial class Start
    {
        public void InitializeLines(Window win)
        {
            Line line1 = new()
            {
                Style = LineStyle.Heavy,
                Orientation = Orientation.Vertical,
                X = 48,
                Y = 0,
                Width = 0,
                Height = Dim.Fill(),
            };
            win.Add(line1);
            Line line2 = new()
            {
                Style = LineStyle.Heavy,
                Orientation = Orientation.Vertical,
                X = 75,
                Y = 0,
                Width = 0,
                Height = Dim.Fill(),
            };
            win.Add(line2);
        }

        public void InitializeLabels(Window win)
        {
            labelfortarget.Text = _TargetChar;
            win.Add(labelfortarget);

            Label labelfornumbers = new()
            {
                X = 77,
                Y = 0,
                Width = 7,
                Height = 1,
                Text = "NUMBERS"
            };
            win.Add(labelfornumbers);

            Label labelForRussian = new()
            {
                X = 77,
                Y = 3,
                Width = 7,
                Height = 1,
                Text = "RUSSIAN"
            };
            win.Add(labelForRussian);

            Label labelForEnglish = new()
            {
                X = 77,
                Y = 7,
                Width = 7,
                Height = 1,
                Text = "ENGLISH"
            };
            win.Add(labelForEnglish);

            Label _ = new()
            {
                X = 77,
                Y = 13,
                Width = 7,
                Height = 1,
                Text = "_"
            };
            win.Add(_);
        }

        public void InitializeMyLabels(Window win)
        {
            MyLabel label1 = new()
            {
                X = 77,
                Y = 1,
                perenosString = 255,
                strings = _SymbolsDATA["0"].ToArray()
            };
            label1.TargetChanged += SetTargetChar;
            win.Add(label1);

            MyLabel label3 = new()
            {
                X = 77,
                Y = 8,
                perenosString = 25,
                strings = _SymbolsDATA["1"].ToArray()
            };
            label3.TargetChanged += SetTargetChar;
            win.Add(label3);

            MyLabel label2 = new()
            {
                X = 77,
                Y = 4,
                perenosString = 32,
                strings = _SymbolsDATA["2"].ToArray()
            };
            label2.TargetChanged += SetTargetChar;
            win.Add(label2);


            label5.TargetChanged += SetTargetChar;

            win.Add(label5);
        }

        public void InitializeSettings(Window win)
        {
            ObservableCollection<string> stringsTopBottom = ["Top 🡪 Bottom", "Bottom 🡪 Top"];
            DropDownList settingsTopBottom = new()
            {
                X = 52,
                Y = 14,
                Width = 13,
                Height = 1,
                Value = stringsTopBottom[0],
                Source = new ListWrapper<string>(stringsTopBottom)
            };
            settingsTopBottom.ValueChanged += (sender, e) => settings.TopBottom = settingsTopBottom.Value == stringsTopBottom[0];
            win.Add(settingsTopBottom);

            ObservableCollection<string> stringsLeftRight = ["Left 🡪 Right", "Right 🡪 Left"];
            DropDownList settingsLeftRight = new()
            {
                X = 52,
                Y = 17,
                Width = 13,
                Height = 1,
                Value = stringsLeftRight[0],
                Source = new ListWrapper<string>(stringsLeftRight)
            };
            settingsLeftRight.ValueChanged += (sender, e) => settings.LeftRight = settingsLeftRight.Value == stringsLeftRight[0];
            win.Add(settingsLeftRight);

            ObservableCollection<string> stringsLanguage = ["C#", "C++", "Python"];
            DropDownList settingsLanguage = new()
            {
                X = 52,
                Y = 20,
                Width = 13,
                Height = 1,
                Value = stringsLanguage[0],
                Source = new ListWrapper<string>(stringsLanguage)
            };
            settingsLanguage.ValueChanged += (sender, e) => settings.Language = settingsLanguage.Value;
            win.Add(settingsLanguage);

            ObservableCollection<string> stringsRowsColumns = ["By Columns", "By Rows"];
            DropDownList settingsRowsColumns = new()
            {
                X = 52,
                Y = 24,
                Width = 13,
                Height = 1,
                Value = stringsRowsColumns[0],
                Source = new ListWrapper<string>(stringsRowsColumns)
            };
            settingsRowsColumns.ValueChanged += (sender, e) => settings.RowsColumns = settingsRowsColumns.Value == stringsRowsColumns[0];
            win.Add(settingsRowsColumns);
        }

        public void InitializeButtons(Window win)
        {
            Button Reset = new()
            {
                Text = "RESET",
                X = 52,
                Y = 0,
                Width = 10,
                Height = 2,
            };
            Reset.Accepting += (sender, e) => sensor.Reset();
            win.Add(Reset);

            //Кнопка следущий(выбирает следущий символ из json файла)
            Button Next = new()
            {
                Text = "NEXT",
                X = 52,
                Y = 2,
                Width = 10,
                Height = 2,
            };
            Next.Accepting += (sender, e) => SetNextChar();

            win.Add(Next);

            //Кнопка назад(выбирает предедущий символ из json файла)
            Button Back = new()
            {
                Text = "BACK",
                X = 64,
                Y = 2,
                Width = 10,
                Height = 2,
            };
            Back.Accepting += (sender, e) => SetBackChar();
            win.Add(Back);

            //Сохранить описание символа в кеш(кнопка)
            Button Save = new()
            {
                Text = "SAVE",
                X = 52,
                Y = 4,
                Width = 10,
                Height = 2,
            };
            Save.Accepting += (sender, e) => SaveBytesChar();

            win.Add(Save);

            Button UnSave = new()
            {
                Text = "UNSAVE",
                X = 64,
                Y = 4,
                Width = 11,
                Height = 2,
            };
            UnSave.Accepting += (sender, e) => UnSaveBytesChar();

            win.Add(UnSave);
            
            Button Export = new()
            {
                Text = "EXPORT FONT",
                X = 52,
                Y = 6,
                Width = 16,
                Height = 2,
            };
            Export.Accepting += (sender, e) => ExportFont(settings);
            win.Add(Export);
        }

        






    }
}