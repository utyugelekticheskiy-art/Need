
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Newtonsoft.Json;
//дохрена библиотек:\

namespace Need
{
    internal partial class Start
    {
        #region ВАЖНЫЕ ОБЪЕКТЫ
        Label labelfortarget = new() { X = 20, Y = 25, Width = Dim.Auto(), Height = 2 };
        Sensor sensor = new() { X = 0, Y = 0 };
        MyLabel label5 = new() { X = 77, Y = 20, Height = Dim.Auto(), perenosString = 78 };

        #endregion










        static readonly Dictionary<string, List<string>> _SymbolsDATA = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(File.ReadAllText("Symbols.json"))!;
        public Dictionary<string, byte[]> _BytesForDataChar { get; set; } = [];
        string targetChar = _SymbolsDATA["0"][0];//Берём первый символ
        List<string> _TargetsCharsData = [];
        event Action<string>? TargetCharChanged;
        string _TargetChar
        {
            get => targetChar;
            set
            {
                if (targetChar != value)
                {
                    targetChar = value;
                    TargetCharChanged?.Invoke(targetChar);
                }
            }
        }

        SettingsForJson settings = new();//параметры настроек

        public void App()
        {
            //Создание моего окошка:)
            var app = Application.Create();
            app.Init();
            var win = new Window()
            {
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(),
                BorderStyle = LineStyle.Heavy
            };

            InitializeLines(win);
            InitializeLabels(win);
            InitializeMyLabels(win);
            //Добавление матрицы
            win.Add(sensor);

            InitializeSettings(win);
            InitializeButtons(win);

            
            GetCache();





            TargetCharChanged += (s) =>
            {
                labelfortarget.Text = s;
                labelfortarget.SetNeedsDraw();
                sensor.Reset();
                if (!_BytesForDataChar.TryGetValue(targetChar, out var _)) return;
                sensor.SetBytes(_BytesForDataChar[targetChar], settings.LeftRight, settings.TopBottom);
                sensor.SetNeedsDraw();
            };


            app.Run(win);
            app.Dispose();

        }
    }
}
