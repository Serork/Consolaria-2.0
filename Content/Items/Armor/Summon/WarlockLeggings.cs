using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Summon {
    [AutoloadEquip(EquipType.Legs)]
    public class WarlockLeggings : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;

            ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientWarlockLeggings>();
        }

        public override void SetDefaults() {
            int width = 22; int height = 18;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 8;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;
            }
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.15f;
            player.maxMinions += 1;

            player.GetDamage(DamageClass.Summon) += 0.2f;
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<WarlockLeggings>());
            //Helper.AfterItemSwap(type, Item.type);
        }
    }
}