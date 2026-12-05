using Consolaria.Content.Items.Armor.Ranged;

using Microsoft.Xna.Framework;

using System;
using System.Collections.Generic;

using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.ModLoader;

namespace Consolaria {
    public class BodyGlowmask : ModPlayer {
        private static Dictionary<int, Func<Color>> BodyColor { get; set; }

        public static void RegisterData(int bodySlot, Func<Color> color) {
            if (!BodyColor.ContainsKey(bodySlot))
                BodyColor.Add(bodySlot, color);
        }

        public override void Load()
            => BodyColor = new Dictionary<int, Func<Color>>();

        public override void Unload()
            => BodyColor = null;

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo) {
            var drawPlayer = drawInfo.drawPlayer;

            if (!BodyColor.TryGetValue(drawPlayer.body, out Func<Color> color))
                return;

            Color color2 = color();

            TitanPlayer modPlayer = drawPlayer.GetModPlayer<TitanPlayer>();

            if (drawPlayer.body == EquipLoader.GetEquipSlot(Mod, nameof(TitanMail), EquipType.Body) 
                //&&
                //drawPlayer.GetModPlayer<TitanPlayer>().titanPower2
                ) {
                float shadow = drawInfo.shadow;
                color = () => { return Color.Lerp(color2, drawPlayer.GetImmuneAlphaPure(Color.Lerp(color2, Color.Black, 0.75f), shadow), modPlayer.titanBlastTimer / (float)modPlayer.titanBlastTimerLimit); };
                if (drawPlayer.GetModPlayer<TitanPlayer>().titanPower2) {
                    color = () => { return Color.Lerp(color2, drawPlayer.GetImmuneAlphaPure(Color.Transparent, shadow), 1f); };
                }
            }
            drawInfo.bodyGlowColor = drawInfo.drawPlayer.GetImmuneAlphaPure(color(), drawInfo.shadow);
            drawInfo.armGlowColor = drawInfo.drawPlayer.GetImmuneAlphaPure(color(), drawInfo.shadow);
        }
    }
}
