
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
        public static Dictionary<string, bool[,]> _BoolsForDataChar = [];
        private string targetChar = _SymbolsDATA["0"][0];//Берём первый символ
        public event Action<string>? TargetCharChanged;
        public string _targetChar
        {
            get => targetChar;
            set
            {
                if(targetChar != value)
                {
                    targetChar = value;
                    TargetCharChanged?.Invoke(targetChar);
                }
            }
        } 
        public bool LeftRight;
        public bool TopBottom;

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
            
            #region ЛИНИИ(УКРАШЕНИЕ)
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

            #endregion
            
            #region СТРОКИ

            Label labelfortarget = new()
            {
                X = 52,
                Y = 20,
                Width = Dim.Auto(),
                Height = 2,
                Text = _targetChar.ToString()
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
                Y = 3,
                Width = 7,
                Height = 1,
                Text = "ENGLISH"
            };
            win.Add(labelForEnglish);

            Label labelForRussian = new()
            {
                X = 65,
                Y = 7,
                Width = 7,
                Height = 1,
                Text = "RUSSIAN"
            };
            win.Add(labelForRussian );

            Label _ = new()
            {
                X = 65,
                Y = 20,
                Width = 7,
                Height = 1,
                Text = "_"
            };
            win.Add(_);

            #endregion
            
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
                _targetChar = s;
            };
            for (byte i = 0; i < _SymbolsDATA["0"].Count; i++)
                label1.Text += _SymbolsDATA["0"][i] + " ";
            win.Add(label1);
            #endregion

            #region ТАБЛИЦА ДЛЯ АНГЛ БУКВ
            MyLabel label2 = new()
            {
                X = 65,
                Y = 4,
                Width = Dim.Fill(),
                Height = Dim.Auto(),
                Text = "",
                perenosstring = 53
            };
            label2.TargetChanget += (s) => 
            {
                _targetChar = s;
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
                Y = 8,
                Width = Dim.Fill(),
                Height = Dim.Auto(),
                Text = "",
                perenosstring = 66
            };
            label3.TargetChanget += (s) => 
            {
                _targetChar = s;
            };
            for(byte i = 0; i < _SymbolsDATA["2"].Count; i++)
                label3.Text += _SymbolsDATA["2"][i] + " ";
            win.Add(label3);
            #endregion

            #endregion

            #region НАСТРОЙКИ

            //Настройки(не реализовано)
            DropDownList settingsTopBottom = new()
            {
                X = 50,
                Y = 8,
                Width = 14,
                Height = 1,
                Text = "TopBottom"
            };
            ObservableCollection<string> stringsTopBottom = ["Top 🡪 Bottom", "Bottom 🡪 Top"];
            settingsTopBottom.Source = new ListWrapper<string>(stringsTopBottom);
            settingsTopBottom.TextChanged += (sender, e) =>
            {
                if(sender is DropDownList list)
                    TopBottom = list.Text == stringsTopBottom[0];
            };
            win.Add(settingsTopBottom);

            DropDownList settingsLeftRight = new()
            {
                X = 50,
                Y = 11,
                Width = 13,
                Height = 1,
                Text = "LeftRight"
            };
            ObservableCollection<string> stringsLeftRight = ["Left 🡪 Right", "Right 🡪 Left"];
            settingsLeftRight.Source = new ListWrapper<string>(stringsLeftRight);

            settingsLeftRight.TextChanged += (sender, e) =>
            {
                if(sender is DropDownList list)
                    LeftRight = list.Text == stringsLeftRight[0];
            };
            win.Add(settingsLeftRight);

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
                    int index = _SymbolsDATA[$"{i}"].IndexOf(_targetChar);
                    if(index != -1)
                    {
                        if(_SymbolsDATA[$"{i}"].Count() - 1 != index)
                            _targetChar = _SymbolsDATA[$"{i}"][index += 1];
                        else if(i != 2)
                            _targetChar = _SymbolsDATA[$"{i += 1}"][0];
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
                    int index = _SymbolsDATA[$"{i}"].IndexOf(_targetChar);
                    if(index != -1)
                    {
                        if(0 != index)
                            _targetChar = _SymbolsDATA[$"{i}"][index -= 1];
                        else if(i != 0)
                            _targetChar = _SymbolsDATA[$"{i -= 1}"].Last();
                        break;
                    }
                }
            };
            win.Add(Back);

            //Сохранить описание символа в словарь(кнопка)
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
                if(!_BoolsForDataChar.ContainsKey(_targetChar))
                    _BoolsForDataChar[_targetChar] = new bool[8, 8];
                sensor.GetBools(_BoolsForDataChar[_targetChar]);
            };
            win.Add(Save);

            
            #endregion

            TargetCharChanged += (s) =>
            {
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
                sensor.Reset();
                if(!_BoolsForDataChar.TryGetValue(targetChar, out var _)) return;
                sensor.SetBools(_BoolsForDataChar[targetChar], LeftRight, TopBottom);
                sensor.SetNeedsDraw();
            };
            app.Run(win);
            app.Dispose();

        }
    }
}
