using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

//работает - не трогаем
namespace Need
{
    internal class MyLabel : View
    { 
        //Label с поддержкой мыши... 
        private string Target = "";
        public byte perenosstring {get; set;}
        public event Action<string>? TargetChanget;
        public MyLabel()
        {
            CanFocus = true;
            Width = Dim.Auto(DimAutoStyle.Text);
            Height = Dim.Auto(DimAutoStyle.Text);
        }
        protected override bool OnMouseEvent(Mouse mouse)
        {
            if (mouse.Flags.HasFlag(MouseFlags.LeftButtonReleased))
            {
                mouse.Handled = true;
                int index = mouse.Position.Value.X + (perenosstring * mouse.Position.Value.Y);
                
                if(index < Text.Length)
                {
                    Target = Text[index].ToString();
                    if(Target != " ")
                        TargetChanget?.Invoke(Target);
                }
            }
            return base.OnMouseEvent(mouse);
        }
        
    }
}
