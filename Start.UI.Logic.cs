
using System.Text;
using Newtonsoft.Json;

namespace Need
{
    internal partial class Start
    {
        public void SetTargetChar(string s) => _TargetChar = s;
        public void SetNextChar()
        {
            for (byte i = 0; i != 3; i++)
            {
                int index = _SymbolsDATA[$"{i}"].IndexOf(_TargetChar);
                if (index != -1)
                {
                    if (_SymbolsDATA[$"{i}"].Count() - 1 != index)
                        _TargetChar = _SymbolsDATA[$"{i}"][index += 1];
                    else if (i != 2)
                        _TargetChar = _SymbolsDATA[$"{i += 1}"][0];
                    break;
                }
            }
        }
        public void SetBackChar()
        {
            for (byte i = 0; i != 3; i++)
            {
                int index = _SymbolsDATA[$"{i}"].IndexOf(_TargetChar);
                if (index != -1)
                {
                    if (0 != index)
                        _TargetChar = _SymbolsDATA[$"{i}"][index -= 1];
                    else if (i != 0)
                        _TargetChar = _SymbolsDATA[$"{i -= 1}"].Last();
                    break;
                }
            }
        }
        public void SaveBytesChar()
        {
            if (!_BytesForDataChar.ContainsKey(_TargetChar))//Создаём массив если его не было
                _BytesForDataChar[_TargetChar] = new byte[8];

            sensor.GetBytes(_BytesForDataChar[_TargetChar]);
            var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText(@"Cache\Cache.json"));
            cache[_TargetChar] = _BytesForDataChar[_TargetChar];
            File.WriteAllText(@"Cache\Cache.json", JsonConvert.SerializeObject(cache, Formatting.Indented));

            if (!_TargetsCharsData.Contains(_TargetChar))
            {
                _TargetsCharsData.Add(_TargetChar);
                label5.strings = _TargetsCharsData.OrderBy(s => s).ToArray();
                label5.SetNeedsDraw();
            }
        }
        public void UnSaveBytesChar()
        {
            if (_TargetsCharsData.Contains(_TargetChar))
            {
                //Удаляем символ везде
                _TargetsCharsData.Remove(_TargetChar);
                _BytesForDataChar.Remove(_TargetChar);
                var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText(@"Cache\Cache.json"));
                cache.Remove(_TargetChar);
                File.WriteAllText(@"Cache\Cache.json", JsonConvert.SerializeObject(cache, Formatting.Indented));

                sensor.Reset();
                label5.strings = _TargetsCharsData.OrderBy(s => s).ToArray();
                label5.SetNeedsDraw();
            }
        }
        public void GetCache()
        {
            Directory.CreateDirectory("Cache");
            if (!File.Exists(@"Cache\Cache.json"))
                File.WriteAllText(@"Cache\Cache.json", "{}");
            if (!File.Exists(@"Cache\CacheSettings.json"))
                File.WriteAllText(@"Cache\CacheSettings.json", JsonConvert.SerializeObject(settings, Formatting.Indented));



            var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText(@"Cache\Cache.json")) ?? [];

            if (!(cache.Count == 0))
            {
                _BytesForDataChar = cache;
                label5.strings = [.. cache.Keys];
                _TargetsCharsData = [.. cache.Keys];
                sensor.SetBytes(_BytesForDataChar.GetValueOrDefault(_TargetChar)!);
                label5.SetNeedsDraw();
                sensor.SetNeedsDraw();
            }


            settings = JsonConvert.DeserializeObject<SettingsForJson>(File.ReadAllText(@"Cache\CacheSettings.json"))!;
            
        }
        
        public void ExportFont(SettingsForJson settings)
        {
            var cache = JsonConvert.DeserializeObject<Dictionary<string, byte[]>>(File.ReadAllText(@"Cache\Cache.json"));
            StringBuilder stringBuilder = new();
            string[] resultsStrings = new string[cache.Count];

            if (!settings.LeftRight)
            {
                for (int i = 0; i < cache.Count; i++)
                {
                    byte[] result = [.. cache.Values.ElementAt(i).Reverse()];
                    resultsStrings[i] = $"FontData['{cache.Keys.ElementAt(i)}'] = [{string.Join(", ", result.Select(b => $"0x{b:X2}"))}];";
                }
            }else if (!settings.TopBottom)
            {
                int[] res = new int[8];
                for (int i = 0; i < cache.Count; i++)
                {
                    byte[] bytes = cache.Values.ElementAt(i);
                    for(int n = 0; n < 8; n++)
                    {
                        for(int k = 0; k < 8; k++)
                        {
                            res[n] = res[n] << 1 | bytes[n] & 1;
                            bytes[n] >>= 1;
                        }
                    }
                    resultsStrings[i] = $"FontData['{cache.Keys.ElementAt(i)}'] = [{string.Join(", ", res.Select(b => $"0x{b:X2}"))}];";
                }
            }
            else
                for (int i = 0; i < cache.Count; i++)
                    resultsStrings[i] = $"FontData['{cache.Keys.ElementAt(i)}'] = [{string.Join(", ", cache.Values.ElementAt(i).Select(b => $"0x{b:X2}"))}];";
                

            stringBuilder.AppendLine("using Iot.Device.Ssd13xx;");
            stringBuilder.AppendLine("");
            stringBuilder.AppendLine("public class MyFont : IFont");
            stringBuilder.AppendLine("{");
            stringBuilder.AppendLine("    private static readonly byte[][] FontData = new byte[1105][];");
            stringBuilder.AppendLine("    public override byte Width => 8;");
            stringBuilder.AppendLine("    public override byte Height => 8;");
            stringBuilder.AppendLine("");
            stringBuilder.AppendLine("    static MyFont()");
            stringBuilder.AppendLine("    {");
            for (int i = 0; i < resultsStrings.Length; i++)
                stringBuilder.AppendLine(    resultsStrings[i]);
            
            stringBuilder.AppendLine("    }");
            stringBuilder.AppendLine("    public override byte[] this[char character]");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("        get");
            stringBuilder.AppendLine("        {");
            stringBuilder.AppendLine("            int code = character;");
            stringBuilder.AppendLine("            if (code < 0 || code > 1105)");
            stringBuilder.AppendLine("                return FontData[' '];");
            stringBuilder.AppendLine("            return FontData[code];");
            stringBuilder.AppendLine("        }");
            stringBuilder.AppendLine("    }");
            stringBuilder.AppendLine("}");
            
            File.WriteAllText(@"Fonts/MyFONT.cs", stringBuilder.ToString());
        }
    }
}