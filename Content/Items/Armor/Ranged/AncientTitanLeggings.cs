using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Ranged {
    [AutoloadEquip(EquipType.Legs)]
    public class AncientTitanLeggings : ModItem {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<TitanLeggings>();
        }

        public override void SetDefaults() {
            int width = 22; int height = 18;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 13;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;
            }
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.18f;
            player.GetDamage(DamageClass.Ranged) += 0.1f;
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<AncientTitanLeggings>());
            //Helper.AfterItemSwap(type, Item.type);
        }
    }
}