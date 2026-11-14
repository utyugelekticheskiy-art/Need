using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

//работает - не трогаем
namespace Need
{
    internal class MyLabel : View
    { 
        //Label с поддержкой мыши... 
        public byte perenosString {get; set;}

        private string[] _strings = Array.Empty<string>();
        public string[] strings {get => _strings; set
            {
                _strings = value ?? Array.Empty<string>();
                Text = "";
                for(byte i = 0; i < _strings.Length; i++)
                    Text += _strings[i] + (i == perenosString ? "\n" : " ");
            }
        }
        public event Action<string>? TargetChanged;
        
        public MyLabel()
        {
            CanFocus = true;
            Height = Dim.Auto(DimAutoStyle.Text);
            Width = Dim.Auto(DimAutoStyle.Text);
        }
        protected override bool OnMouseEvent(Mouse mouse)
        {
            if (mouse.Flags.HasFlag(MouseFlags.LeftButtonReleased))
            {
                mouse.Handled = true;
                int index = mouse.Position.Value.X / 2 + mouse.Position.Value.Y * (perenosString + 1);
                
                if(mouse.Position.Value.X < Text.Length)
                {
                    TargetChanged?.Invoke(strings[index]);
                }
            }
            return base.OnMouseEvent(mouse);
        }
    }
}
