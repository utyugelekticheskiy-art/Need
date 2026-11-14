
using System.Collections.ObjectModel;
using System.Data;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Newtonsoft.Json;
using System.Drawing;
using System.Linq;
//дохрена библиотек:\

namespace Need
{
    internal class Start
    {
        public static readonly Dictionary<string, List<string>> _SymbolsDATA = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(File.ReadAllText("Symbols.json"));
        public static Dictionary<string, byte[]> _BytesForDataChar = [];
        private string targetChar = _SymbolsDATA["0"][0];//Берём первый символ
        public List<string> _TargetsCharsData = [];
        public event Action<string>? TargetCharChanged;
        public string _TargetChar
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
        public bool LeftRight = true;
        public bool TopBottom = true;

        public void App()
        {
            //Создание моего окошка:)
            var app = Application.Create();
            app.Init();
            var win = new Window()
            {
                X = 0,
                Y = 0,
                Width =  Dim.Fill(),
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
                X = 75,
                Y = 0,
                Width = 0,
                Height = Dim.Fill(),
            };
            win.Add(line2);

            #endregion
            
            #region СТРОКИ

            Label labelfortarget = new()
            {
                X = 60,
                Y = 20,
                Width = Dim.Auto(),
                Height = 2,
                Text = _TargetChar.ToString()
            };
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
            win.Add(labelForRussian );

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
                X = 77,
                Y = 1,
                perenosString = 255,
                strings = _SymbolsDATA["0"].ToArray()
            };
            label1.TargetChanged += (s) => _TargetChar = s;
            win.Add(label1);
            #endregion

            #region СТРОКА ДЛЯ АНГЛ БУКВ
            MyLabel label3 = new()
            {
                X = 77,
                Y = 8,
                perenosString = 25,
                strings = _SymbolsDATA["1"].ToArray()
            };
            label3.TargetChanged += (s) => _TargetChar = s;
            win.Add(label3);
            #endregion

            #region СТРОКА ДЛЯ РУССКИХ БУКВ
            MyLabel label2 = new()
            {
                X = 77,
                Y = 4,
                perenosString = 32,
                strings = _SymbolsDATA["2"].ToArray()
            };
            label2.TargetChanged += (s) => _TargetChar = s;
            win.Add(label2);
            #endregion

            #region СТРОКА ДЛЯ ОПИСАННЫХ СИМВОЛОВ

            MyLabel label5 = new()
            {
                X = 77,
                Y = 20,
                Height = Dim.Auto(),
                perenosString = 78
            };
            label5.TargetChanged += (s) => _TargetChar = s;
                
            win.Add(label5);

            #endregion
            #endregion

            #region НАСТРОЙКИ

            //Настройки(не реализовано)
            DropDownList settingsTopBottom = new()
            {
                X = 50,
                Y = 8,
                Width = 13,
                Height = 1,
                Text = "Top 🡪 Bottom"
            };
            ObservableCollection<string> stringsTopBottom = ["Top 🡪 Bottom", "Bottom 🡪 Top"];
            settingsTopBottom.Source = new ListWrapper<string>(stringsTopBottom);
            settingsTopBottom.TextChanged += (sender, e) =>
            {
                if(sender is DropDownList list)
                    TopBottom = list.Text == stringsTopBottom[0];
                sensor.SetNeedsDraw();
            };
            win.Add(settingsTopBottom);

            DropDownList settingsLeftRight = new()
            {
                X = 50,
                Y = 11,
                Width = 13,
                Height = 1,
                Text = "Left 🡪 Right"
            };
            ObservableCollection<string> stringsLeftRight = ["Left 🡪 Right", "Right 🡪 Left"];
            settingsLeftRight.Source = new ListWrapper<string>(stringsLeftRight);

            settingsLeftRight.TextChanged += (sender, e) =>
            {
                if(sender is DropDownList list)
                    LeftRight = list.Text == stringsLeftRight[0];
                sensor.SetNeedsDraw();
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
                    int index = _SymbolsDATA[$"{i}"].IndexOf(_TargetChar);
                    if(index != -1)
                    {
                        if(_SymbolsDATA[$"{i}"].Count() - 1 != index)
                            _TargetChar = _SymbolsDATA[$"{i}"][index += 1];
                        else if(i != 2)
                            _TargetChar = _SymbolsDATA[$"{i += 1}"][0];
                        break;
                    }
                }
            };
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
            Back.Accepting += (sender, e) =>
            {
                for(byte i = 0; i != 3; i++)
                {
                    int index = _SymbolsDATA[$"{i}"].IndexOf(_TargetChar);
                    if(index != -1)
                    {
                        if(0 != index)
                            _TargetChar = _SymbolsDATA[$"{i}"][index -= 1];
                        else if(i != 0)
                            _TargetChar = _SymbolsDATA[$"{i -= 1}"].Last();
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
                Y = 4,
                Width = 10,
                Height = 2,
            };
            Save.Accepting += (sender, e) => 
            {
                if(!_BytesForDataChar.ContainsKey(_TargetChar))
                    _BytesForDataChar[_TargetChar] = new byte[8];
                sensor.GetBytes(_BytesForDataChar[_TargetChar]);
                var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText("Cache.json"));
                cache[_TargetChar] = _BytesForDataChar[_TargetChar];
                File.WriteAllText("Cache.json", JsonConvert.SerializeObject(cache, Formatting.Indented));

                if (!_TargetsCharsData.Contains(_TargetChar))
                {
                    _TargetsCharsData.Add(_TargetChar);
                    label5.strings = _TargetsCharsData.OrderBy(s => s).ToArray();
                    label5.SetNeedsDraw();
                }
            };
            win.Add(Save);

            Button UnSave = new()
            {
                Text = "UNSAVE",
                X = 64,
                Y = 4,
                Width = 11,
                Height = 2,
            };
            UnSave.Accepting += (sender, e) => 
            {
                if (_TargetsCharsData.Contains(_TargetChar) && _BytesForDataChar.ContainsKey(_TargetChar))
                {
                    _TargetsCharsData.Remove(_TargetChar);
                    _BytesForDataChar.Remove(_TargetChar);
                    sensor.Reset();
                    label5.strings = _TargetsCharsData.OrderBy(s => s).ToArray();
                    label5.SetNeedsDraw();
                }
            };
            win.Add(UnSave);

            Button ImportCache = new()
            {
                Text = "ImportCache",
                X = 52,
                Y = 6,
                Width = 15,
                Height = 2,
            };
            ImportCache.Accepting += (sender, e) =>
            {
                var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText("Cache.json"));
                _BytesForDataChar = cache;
                label5.strings = cache.Keys.ToArray();
                _TargetsCharsData = cache.Keys.ToList();
                label5.SetNeedsDraw();
                sensor.SetNeedsDraw();
            };
            win.Add(ImportCache);
            
            #endregion

            TargetCharChanged += (s) =>
            {
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
                sensor.Reset();
                if(!_BytesForDataChar.TryGetValue(targetChar, out var _)) return;
                sensor.SetBytes(_BytesForDataChar[targetChar], LeftRight, TopBottom);
                sensor.SetNeedsDraw();
            };
            app.Run(win);
            app.Dispose();

        }
    }
}
