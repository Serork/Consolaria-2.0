using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using System;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Summon {
    [AutoloadEquip(EquipType.Head)]
    public class WarlockHood : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public static LocalizedText SetBonusText {
            get; private set;
        }

        public override void SetStaticDefaults() {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientWarlockHood>();
            SetBonusText = this.GetLocalization("SetBonus");
        }

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 6;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;
            }
        }

        public override void UpdateEquip(Player player) {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.2f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
           => (body.type == ModContent.ItemType<WarlockRobe>() || body.type == ModContent.ItemType<AncientWarlockRobe>())
           && (legs.type == ModContent.ItemType<WarlockLeggings>() || legs.type == ModContent.ItemType<AncientWarlockLeggings>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawOutlines = true;
                player.armorEffectDrawShadow = true;
            }
            else {
                player.armorEffectDrawShadow = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = SetBonusText.ToString();
            player.GetModPlayer<WarlockPlayer>().necroHealing = true;
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<WarlockHood>());
            //Helper.AfterItemSwap(type, Item.type);
        }

        public override void Load() {
            On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
            On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
        }

        private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
            int num4 = 3;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockHood), EquipType.Head) ||
                self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockHood), EquipType.Head)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockRobe), EquipType.Body) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockRobe), EquipType.Body)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);

                    b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorLegs = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockLeggings), EquipType.Legs) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockLeggings), EquipType.Legs)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorLegs = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }
            }

            orig(ref self);
        }

        private void On_Player_UpdateArmorLights(On_Player.orig_UpdateArmorLights orig, Player self) {
            orig(self);

            if (self.vortexStealthActive)
                return;

            if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }

            Vector3 color = new Color(137, 89, 166).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
            float num = 0f;
            float num2 = 0f;
            float num3 = 0f;
            if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockHood), EquipType.Head) ||
                self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockHood), EquipType.Head)) {
                num = color.X;
                num2 = color.Y;
                num3 = color.Z;
            }

            float num4 = 0f;
            float num5 = 0f;
            float num6 = 0f;
            if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockRobe), EquipType.Body) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockRobe), EquipType.Body)) {
                num4 = color.X;
                num5 = color.Y;
                num6 = color.Z;
            }

            float num7 = 0f;
            float num8 = 0f;
            float num9 = 0f;
            if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(WarlockLeggings), EquipType.Legs) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientWarlockLeggings), EquipType.Legs)) {
                num7 = color.X;
                num8 = color.Y;
                num9 = color.Z;
            }

            if (num != 0f || num2 != 0f || num3 != 0f) {
                float num10 = 1f;
                if (num == num4 && num2 == num5 && num3 == num6)
                    num10 += 0.5f;

                if (num == num7 && num2 == num8 && num3 == num9)
                    num10 += 0.5f;

                Vector2 spinningpoint = new Vector2(self.width / 2 + 8 * self.direction, 2f);
                if (self.fullRotation != 0f)
                    spinningpoint = spinningpoint.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i = (int)(self.position.X + spinningpoint.X) / 16;
                int j = (int)(self.position.Y + spinningpoint.Y) / 16;
                Lighting.AddLight(i, j, num * num10, num2 * num10, num3 * num10);
            }

            if (num4 != 0f || num5 != 0f || num6 != 0f) {
                float num11 = 1f;
                if (num4 == num && num5 == num2 && num6 == num3)
                    num11 += 0.5f;

                if (num4 == num7 && num5 == num8 && num6 == num9)
                    num11 += 0.5f;

                Vector2 spinningpoint2 = new Vector2(self.width / 2 + 8, self.height / 2);
                if (self.fullRotation != 0f)
                    spinningpoint2 = spinningpoint2.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i2 = (int)(self.position.X + spinningpoint2.X) / 16;
                int j2 = (int)(self.position.Y + spinningpoint2.Y) / 16;
                Lighting.AddLight(i2, j2, num4 * num11, num5 * num11, num6 * num11);
            }

            if (num7 != 0f || num8 != 0f || num9 != 0f) {
                float num12 = 1f;
                if (num7 == num4 && num8 == num5 && num9 == num6)
                    num12 += 0.5f;

                if (num7 == num && num8 == num2 && num9 == num3)
                    num12 += 0.5f;

                Vector2 spinningpoint3 = new Vector2(self.width / 2 + 8 * self.direction, (float)self.height * 0.75f);
                if (self.fullRotation != 0f)
                    spinningpoint3 = spinningpoint3.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i3 = (int)(self.position.X + spinningpoint3.X) / 16;
                int j3 = (int)(self.position.Y + spinningpoint3.Y) / 16;
                Lighting.AddLight(i3, j3, num7 * num12, num8 * num12, num9 * num12);
            }
        }
    }

    internal class WarlockPlayer : ModPlayer {
        public bool necroHealing;
        private int healingTimer;
        private readonly int healingTimerLimit = 180;

        public override void Initialize()
            => healingTimer = healingTimerLimit;

        public override void ResetEffects()
            => necroHealing = false;

        public override void PostUpdateEquips() {
            if (!necroHealing) return;
            if (healingTimer > 0)
                healingTimer--;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)/* tModPorter If you don't need the Projectile, consider using OnHitNPC instead */ {
            if (target.type == NPCID.TargetDummy || Player.moonLeech || !necroHealing)
                return;

            if (healingTimer == 0 && target.life <= 0 &&
                (proj.minion || proj.DamageType == DamageClass.Summon)) {
                int helLife = Player.statLifeMax / 20;
                if (Main.netMode != NetmodeID.Server) {
                    float _dustCountMax = 45;
                    int _dustCount = 0;
                    while (_dustCount < _dustCountMax) {
                        Vector2 vector = Vector2.UnitX * 0f;
                        vector += -Vector2.UnitY.RotatedBy(_dustCount * (7f / _dustCountMax), default) * new Vector2(26f, 26f);
                        vector = vector.RotatedBy(proj.velocity.ToRotation(), default);
                        int _dust = Dust.NewDust(proj.Center, 0, 0, DustID.Shadowflame, 0f, 0f, 100, Color.DarkViolet, 1.3f);
                        Main.dust[_dust].noGravity = true;
                        Main.dust[_dust].position = proj.Center + vector;
                        Main.dust[_dust].velocity = proj.velocity * 0f + vector.SafeNormalize(Vector2.UnitY) * 0.75f;
                        int _dustCountMax2 = _dustCount;
                        _dustCount = _dustCountMax2 + 1;
                    }
                    for (int i = 0; i < 12; i++) {
                        int dust2 = Dust.NewDust(proj.Center, 0, 0, DustID.RainbowMk2, 0, 0, 75, Main.rand.NextBool(2) ? new Color(180, 90, 90, 120) : new Color(150, 70, 180, 120), Main.rand.NextFloat(0.9f, 1.8f));
                        Main.dust[dust2].position = proj.Center + new Vector2(0, -30).RotatedByRandom(Math.PI * 2f);
                        Main.dust[dust2].velocity = Vector2.Normalize(Main.dust[dust2].position - proj.Center) * -2.5f;
                        Main.dust[dust2].fadeIn = 2f;
                        Main.dust[dust2].noGravity = true;
                        Main.dust[dust2].noLightEmittence = true;

                        int dust3 = Dust.NewDust(Player.MountedCenter, 0, 0, DustID.RainbowMk2, 0, 0, 75, Main.rand.NextBool(2) ? new Color(180, 90, 90, 120) : new Color(150, 70, 180, 120), Main.rand.NextFloat(0.9f, 1.8f));
                        Main.dust[dust3].position = Player.GetPlayerCorePoint() + new Vector2(0, -30).RotatedByRandom(Math.PI * 2f);
                        Main.dust[dust3].velocity = Vector2.Normalize(Main.dust[dust3].position - Player.MountedCenter) * -2.5f;
                        Main.dust[dust3].fadeIn = 2f;
                        Main.dust[dust3].noGravity = true;
                        Main.dust[dust3].noLightEmittence = true;
                    }
                }
                SoundEngine.PlaySound(SoundID.NPCDeath55, proj.position);
                Player.statLife += helLife;
                Player.HealEffect(helLife);
                NetMessage.SendData(MessageID.SpiritHeal, -1, -1, null, proj.owner, helLife);
                healingTimer = healingTimerLimit;
            }
        }
    }
}