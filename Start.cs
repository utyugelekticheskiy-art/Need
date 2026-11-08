
using System.Collections.ObjectModel;
using System.Data;
using System.Text.Json;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using System.Drawing;
using System.Linq;
//дохрена библиотек:\

namespace Need
{
    internal class Start
    {

        public static string notforwork = File.ReadAllText("Symbols(CanBeModified).json");
        public static readonly Dictionary<string, List<string>> _SymbolsDATA = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(notforwork);
        public static Dictionary<string, bool[]> _BoolsForData;
        public string targetchar = _SymbolsDATA["0"][0]; //Берём первый символ так как json файл можно будет менять пользователю

        public void App()
        {
            //Создание моего окошка:)
            var app = Application.Create();
            app.Init();
            var win = new Window()
            {
                X = 0,
                Y = 0,
                Width = 133,
                Height = Dim.Fill(),
                BorderStyle = LineStyle.Heavy
            };

            #region ТО ЧТО МОНОЛИТ(ИЗМЕНЕНИЯ НЕ ТРЕБУЮТСЯ(НАВЕРНОЕ)
            //линия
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
                X = 64,
                Y = 0,
                Width = 0,
                Height = Dim.Fill(),
            };
            win.Add(line2);

            //Строка
            Label labelfortarget = new()
            {
                X = 52,
                Y = 20,
                Width = Dim.Auto(),
                Height = 2,
                Text = targetchar.ToString()
            };
            win.Add(labelfortarget);

            Label labelfornumbers = new()
            {
                X = 65,
                Y = 0,
                Width = 7,
                Height = 1,
                Text = "NUMBERS"
            };
            win.Add(labelfornumbers);

            Label labelForEnglish = new()
            {
                X = 65,
                Y = 0,
                Width = 7,
                Height = 1,
                Text = "English"
            };
            win.Add(labelForEnglish);

            Label labelForRussian = new()
            {
                X = 65,
                Y = 0,
                Width = 7,
                Height = 1,
                Text = "Russian"
            };
            win.Add(labelForRussian );

            Label _ = new()
            {
                X = 65,
                Y = 0,
                Width = 7,
                Height = 1,
                Text = "_"
            };
            win.Add(_);

            //Кастом
            Sensor sensor = new()
            {
                X = 0,
                Y = 0
            };
            win.Add(sensor);
            #endregion

            //Lab
            #region СТРОКИ С ПОДДЕРЖКОЙ МЫШИ

            #region СТРОКА ДЛЯ ЦИФР
            MyLabel label1 = new()
            {
                X = 65,
                Y = 1,
                Width = Dim.Fill(),
                Height = Dim.Auto(),
                Text = "",
            };
            label1.TargetChanget += (s) => 
            {
                targetchar = s;
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
            };
            for (byte i = 0; i < _SymbolsDATA["0"].Count; i++)
                label1.Text += _SymbolsDATA["0"][i] + " ";
            win.Add(label1);
            #endregion

            #region ТАБЛИЦА ДЛЯ АНГЛ БУКВ
            MyLabel label2 = new()
            {
                X = 65,
                Y = 3,
                Width = Dim.Fill(),
                Height = Dim.Auto(),
                Text = "",
                perenosstring = 53
            };
            label2.TargetChanget += (s) => 
            {
                targetchar = s;
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
            };
            for(byte i = 0; i < _SymbolsDATA["1"].Count; i++)
            {
                if(i == 26)
                    label2.Text += "\n";
                label2.Text += _SymbolsDATA["1"][i] + " ";
            }
            win.Add(label2);
            #endregion

            #region СТРОКА ДЛЯ РУССКИХ БУКВ
            MyLabel label3 = new()
            {
                X = 65,
                Y = 7,
                Width = Dim.Fill(),
                Height = Dim.Auto(),
                Text = "",
                perenosstring = 66
            };
            label3.TargetChanget += (s) => 
            {
                targetchar = s;
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
            };
            for(byte i = 0; i < _SymbolsDATA["2"].Count; i++)
                label3.Text += _SymbolsDATA["2"][i] + " ";
            win.Add(label3);
            #endregion

            #endregion


            #region ВСЁ ЧТО СВЯЗАНО С КНОПКАМИ
            //Кнопка reset(обнуляет сенсор)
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
            Next.Accepting += (sender, e) =>
            {
                for(byte i = 0; i != 3; i++)
                {
                    int index = _SymbolsDATA[$"{i}"].IndexOf(targetchar);
                    if(index != -1)
                    {
                        if(_SymbolsDATA[$"{i}"].Count() - 1 != index)
                            targetchar = _SymbolsDATA[$"{i}"][index += 1];
                        else if(i != 2)
                            targetchar = _SymbolsDATA[$"{i += 1}"][0];
                        labelfortarget.Text = targetchar;
                        labelfortarget.SetNeedsDraw();
                        break;
                    }
                }
            };
            win.Add(Next);

            //Кнопка назад(выбирает предедущий символ из json файла)
            Button Back = new()
            {
                Text = "BACK",
                X = 52,
                Y = 4,
                Width = 10,
                Height = 2,
            };
            Back.Accepting += (sender, e) =>
            {
                for(byte i = 0; i != 3; i++)
                {
                    int index = _SymbolsDATA[$"{i}"].IndexOf(targetchar);
                    if(index != -1)
                    {
                        if(0 != index)
                            targetchar = _SymbolsDATA[$"{i}"][index -= 1];
                        else if(i != 0)
                            targetchar = _SymbolsDATA[$"{i -= 1}"].Last();
                        labelfortarget.Text = targetchar;
                        labelfortarget.SetNeedsDraw();
                        break;
                    }
                }
            };
            win.Add(Back);

            //Сохранить описание символа в таблицу(кнопка)
            Button Save = new()
            {
                Text = "SAVE",
                X = 52,
                Y = 6,
                Width = 10,
                Height = 2,
            };
            Save.Accepting += (sender, e) => 
            {
                
                
            };
            win.Add(Save);

            //Настройки(не реализовано)
            DropDownList settings = new()
            {
                X = 52,
                Y = 10,
                Width = 10,
                Height = 1,
                Text = "SETTINGS",
            };
            ObservableCollection<string> strings = ["Value1", "Value2", "Value3"];
            settings.Source = new ListWrapper<string>(strings);
            win.Add(settings);
            #endregion

            app.Run(win);
            app.Dispose();

        }
    }
}
