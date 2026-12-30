using StardewModdingAPI;

namespace CustomSpeed
{
    public sealed class ModConfig
    {
        /// <summary>是否启用加速</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>额外移速加成（原版咖啡为 +1，大地图建议 2.0 ~ 3.5）</summary>
        public float ExtraSpeed { get; set; } = 2.5f;

        /// <summary>开关加速快捷键（默认 F5）</summary>
        public SButton ToggleKey { get; set; } = SButton.F5;

        /// <summary>加速快捷键（默认 ] 键）</summary>
        public SButton SpeedUpKey { get; set; } = SButton.OemCloseBrackets;

        /// <summary>减速快捷键（默认 [ 键）</summary>
        public SButton SpeedDownKey { get; set; } = SButton.OemOpenBrackets;
    }
}