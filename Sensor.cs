
using System.Diagnostics;
using System.Text;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
//работает - не трогаем
namespace Need
{
    internal class Sensor : View
    {
        private readonly Rune filledrune = new('█');
        private readonly Rune aircenterrune = new('·');
        private readonly Rune airborderedrune = new('-');
        private bool[,] sensors = new bool[8, 8];

        public Sensor()
        {
            CanFocus = true;
            Width = 48;
            Height = 24;
        }
        protected override bool OnDrawingContent(DrawContext? context)
        {
            for (byte y = 0; y < 8; y++)
            {
                for (byte x = 0; x < 8; x++)
                {
                    for (byte runa = 0; runa < 3; runa++)
                    {
                        Move(x * 6, y * 3 + runa);
                        Rune TrueRuna = sensors[x, y] ? filledrune : (runa == 1 ? aircenterrune : airborderedrune);
                        for (byte i = 0; i < 6; i++)
                            AddRune(TrueRuna);
                    }
                }
            }
            return true;
        }

        protected override bool OnMouseEvent(Mouse mouse)
        {
            if (mouse.Flags.HasFlag(MouseFlags.LeftButtonReleased))
            {
                mouse.Handled = true;
                sensors[mouse.Position.Value.X / 6, mouse.Position.Value.Y / 3] = !sensors[mouse.Position.Value.X / 6, mouse.Position.Value.Y / 3];
                SetNeedsDraw();
            }
            return base.OnMouseEvent(mouse);
        }

        public void SetBools(bool[,] bools, bool LeftRight = true, bool TopBottom = true)
        {
            for(byte y = 0; y < 8; y++)
            {
                for(byte x = 0; x < 8; x++)
                {
                    int indexX = LeftRight ? x : (7 - x);
                    int indexY = TopBottom ? y : (7 - y);
                    sensors[indexX, indexY] = bools[x, y];
                }
            }
        }

        public bool GetBools(byte x, byte y) => sensors[x, y];

        public bool[,] GetBools()
        {
            bool[,] bools = new bool[8, 8];
            for(byte y = 0; y < 8; y++)
            {
                for(byte x = 0; x < 8; x++)
                {
                    bools[x, y] = sensors[x, y];
                }
            }
            return bools;
        }

        public void Reset()
        {
            for (byte x = 0; x < 8; x++)
            {
                for (byte y = 0; y < 8; y++)
                    sensors[x, y] = false;
            }
            SetNeedsDraw();
        }
    }
}
