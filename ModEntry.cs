using System;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buffs;

namespace CustomSpeed
{
    public sealed class ModEntry : Mod
    {
        private ModConfig Config = null!;
        private string BuffId => $"{this.ModManifest.UniqueID}.SpeedBuff";

        public override void Entry(IModHelper helper)
        {
            this.Config = helper.ReadConfig<ModConfig>();

            helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.Player.Warped += this.OnWarped;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        }

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            this.RefreshSpeedBuff();
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            this.RefreshSpeedBuff();
        }

        private void OnWarped(object? sender, WarpedEventArgs e)
        {
            if (!e.IsLocalPlayer)
                return;

            // 防止矿洞晕倒或节日结束后 Buff 丢失
            if (this.Config.Enabled && this.Config.ExtraSpeed > 0f && !Game1.player.buffs.IsApplied(this.BuffId))
            {
                this.RefreshSpeedBuff();
            }
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || !Context.IsPlayerFree)
                return;

            if (e.Button == this.Config.ToggleKey)
            {
                this.Config.Enabled = !this.Config.Enabled;
                string status = this.Config.Enabled ? $"开启 (+{this.Config.ExtraSpeed:0.0})" : "关闭";
                this.SaveAndRefresh($"移动加速：{status}");
            }
            else if (e.Button == this.Config.SpeedUpKey)
            {
                this.Config.ExtraSpeed = MathF.Min(10.0f, this.Config.ExtraSpeed + 0.5f);
                this.Config.Enabled = true;
                this.SaveAndRefresh($"移速加成：+{this.Config.ExtraSpeed:0.0}");
            }
            else if (e.Button == this.Config.SpeedDownKey)
            {
                this.Config.ExtraSpeed = MathF.Max(0.0f, this.Config.ExtraSpeed - 0.5f);
                this.SaveAndRefresh($"移速加成：+{this.Config.ExtraSpeed:0.0}");
            }
        }

        private void SaveAndRefresh(string hudText)
        {
            this.Helper.WriteConfig(this.Config);
            this.RefreshSpeedBuff();
            Game1.addHUDMessage(new HUDMessage(hudText, HUDMessage.newQuest_type));
        }

        private void RefreshSpeedBuff()
        {
            if (!Context.IsWorldReady || Game1.player is null)
                return;

            Game1.player.buffs.Remove(this.BuffId);

            if (!this.Config.Enabled || this.Config.ExtraSpeed <= 0f)
                return;

            var speedBuff = new Buff(
                id: this.BuffId,
                duration: Buff.ENDLESS,
                effects: new BuffEffects
                {
                    Speed = { Value = this.Config.ExtraSpeed }
                }
            );

            Game1.player.applyBuff(speedBuff);
        }
    }
}