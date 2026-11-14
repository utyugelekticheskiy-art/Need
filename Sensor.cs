
using System.Collections;
using System.Diagnostics;
using System.Text;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
//работает - не трогаем
namespace Need
{
    internal class Sensor : View
    {
        private readonly string filledString = "██████";
        private readonly string airCenterString = "······";
        private readonly string airBorderedString = "------";
        private bool[,] sensors = new bool[8, 8];
        private string currenrString = "";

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
                    for (byte s = 0; s < 3; s++)
                    {
                        Move(x * 6, y * 3 + s);
                        currenrString = sensors[x, y] ? filledString : (s == 1 ? airCenterString : airBorderedString);
                        AddStr(currenrString);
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
                    sensors[x, y] = bools[x, y];
            }
        }

        public void SetBytes(byte[] bytes, bool LeftRight = true, bool TopBottom = true)
        {
            BitArray bitArray = new(bytes);
            for(byte y = 0; y < 8; y++)
            {
                for(byte x = 0; x < 8; x++)
                    sensors[x, y] = bitArray[x * 8 + y];
            }
        }

        public void GetBools(bool[,] bools)
        {
            for(byte y = 0; y < 8; y++)
            {
                for(byte x = 0; x < 8; x++)
                {
                    bools[x, y] = sensors[x, y];
                }
            }
        }

        public void GetBytes(byte[] bytes)
        {
            BitArray bitArray = new(sensors.Cast<bool>().ToArray());
            bitArray.CopyTo(bytes, 0);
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
