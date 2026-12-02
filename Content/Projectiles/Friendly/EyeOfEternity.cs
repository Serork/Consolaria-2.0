using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class EyeOfEternity : ModProjectile {
        private float glowRotation;

        private bool laserAttack = false;
        private bool scytheAttack = false;

        private int laserCount;
        private Vector2 Velocity;

        private bool _init;

        private float _shootGlow, _starRotation;

        public override void SendExtraAI(BinaryWriter writer) {
            writer.Write(laserAttack);
            writer.Write(scytheAttack);
        }

        public override void ReceiveExtraAI(BinaryReader reader) {
            laserAttack = reader.ReadBoolean();
            scytheAttack = reader.ReadBoolean();
        }

        public override void SetStaticDefaults() {
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI) {
            //behindNPCs.Add(index);
        }

        public override void SetDefaults() {
            Projectile.CloneDefaults(317);
            Projectile.aiStyle = 62;

            int width = 36; int height = 32;
            Projectile.Size = new Vector2(width, height);

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.penetrate = -1;
            }
            else {
                Projectile.penetrate = -1;
            }
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;

            Projectile.friendly = true;
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.tileCollide = false;
            }
            Projectile.ignoreWater = true;  
            Projectile.minionSlots = 1;

            Projectile.manualDirectionChange = true;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.extraUpdates = 2;
            }

            //Projectile.hide = true;
        }

        public override void AI() {
            if (!_init) {
                Projectile.localAI[2] = _shootGlow = 1.5f;

                _init = true;
            }

            _shootGlow = Helper.Approach(_shootGlow, 0f, 1 / 60f * 1f);
            Projectile.localAI[2] = Helper.Approach(Projectile.localAI[2], _shootGlow, 0.125f);

            Projectile.spriteDirection = -1;

            if (Projectile.velocity.X != 0f) {
                Projectile.spriteDirection = Projectile.direction = MathF.Sign(Projectile.velocity.X);
            }

            Lighting.AddLight(Projectile.Center, new Color(175, 85, 255).ToVector3() * (0.5f + Projectile.localAI[2] * 0.5f));
            Player owner = Main.player[Projectile.owner];
            if (!CheckActive(owner)) return;

            Shoot();

            if (Projectile.numUpdates == 1 || !EternalHorror.CanEternalHorrorExistInAWorld) {
                glowRotation += 0.05f * Projectile.spriteDirection;
            }

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.velocity *= 0.95f;
            }

            Projectile.Center += Vector2.UnitY.RotatedBy((Main.GlobalTimeWrappedHourly + Projectile.identity) * 5f) * 0.1f;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.rotation = Projectile.velocity.X * 0.125f;
            }
        }

        private bool CheckActive(Player owner) {
            if (owner.dead || !owner.active) {
                owner.ClearBuff(ModContent.BuffType<Buffs.EyeOfEternity>());
                return false;
            }
            if (owner.HasBuff(ModContent.BuffType<Buffs.EyeOfEternity>())) Projectile.timeLeft = 2;
            return true;
        }

        private void Shoot() {
            Projectile.localAI[0]++;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.localAI[0] -= 0.5f;
            }

            float NearestNPCDist = 600;
            int NearestNPC = -1;
            foreach (NPC npc in Main.npc) {
                if (!npc.active) continue;
                if (npc.friendly || npc.lifeMax <= 5 || npc.type == NPCID.TargetDummy) continue;
                if (NearestNPCDist == -1 || npc.Distance(Projectile.Center) < NearestNPCDist && Collision.CanHitLine(Projectile.Center, 2, 2, npc.Center, 2, 2)) {
                    NearestNPCDist = npc.Distance(Projectile.Center);
                    NearestNPC = npc.whoAmI;
                }
            }
            if (NearestNPC == -1) {
                scytheAttack = false;
                laserAttack = false;

                Projectile.localAI[0] = 0f;

                return;
            }

            Projectile.spriteDirection = Projectile.direction = -MathF.Sign(Projectile.Center.X - Main.npc[NearestNPC].Center.X);

            float shootSpeed = 8f;
            if (!scytheAttack && !laserAttack && Projectile.localAI[0] % 90 == 0) {
                Velocity = Helper.VelocityToPoint(new Vector2(Projectile.Center.X, Projectile.Center.Y + 12), Main.npc[NearestNPC].Center, shootSpeed);
                if (Projectile.IsOwnerLocal()) {
                    if (EternalHorror.CanEternalHorrorExistInAWorld) {
                        //else laserAttack = true;
                        laserAttack = true;
                    }
                    else {
                        if (Main.rand.NextBool(4)) scytheAttack = true;
                        else laserAttack = true;
                    }
                    Projectile.netUpdate = true;
                }

                _starRotation = Utils.AngleLerp(_starRotation, MathHelper.TwoPi * Main.rand.NextFloat(), 0.25f);
                Projectile.localAI[0] = 0f;
            }
            if (scytheAttack) {
                _shootGlow = 1.5f;

                if (Projectile.IsOwnerLocal()) {
                    for (int i = 0; i < 5; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Velocity + new Vector2(0, -16).RotatedBy(Math.PI * 2f * (4 - i) / 4), Velocity * 0.5f, (ushort)ModContent.ProjectileType<EternalScythe>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
                SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
                Projectile.velocity -= Velocity * 0.5f;
                scytheAttack = false;
            }
            if (laserAttack) {
                if (Projectile.localAI[0] % 6 == 0) {
                    _shootGlow = 1.5f;

                    if (Projectile.IsOwnerLocal()) {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Velocity, Velocity.RotatedByRandom(Math.PI * 0.05f),
                            EternalHorror.CanEternalHorrorExistInAWorld ? (ushort)ModContent.ProjectileType<EternalLaser_Remade>() : (ushort)ModContent.ProjectileType<EternalLaser>(), (int)(Projectile.damage * 1.3f), Projectile.knockBack * 0.25f, Projectile.owner);
                    }
                    SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.2f, Pitch = 0.5f }, Projectile.Center);
                    if (laserCount++ > 3) {
                        laserCount = 0;
                        laserAttack = false;
                    }
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity) {
            if (Projectile.velocity.X != oldVelocity.X) Projectile.tileCollide = false;
            if (Projectile.velocity.Y != oldVelocity.Y) Projectile.tileCollide = false;
            return false;
        }

        public override bool? CanCutTiles()
            => false;

        public override bool MinionContactDamage()
            => false;

        public override void PostDraw(Color lightColor) {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/EyeOfEternity_Glow");
            Vector2 origin = new Vector2(Projectile.width * 0.5f, Projectile.height * 0.5f);
            spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, lightColor, glowRotation, origin, 1f, SpriteEffects.FlipHorizontally, 0f);

            Projectile proj = Projectile;
            //int num450 = 150;
            //int num451 = 30;
            //float num452 = Utils.Remap(proj.ai[0], num450, num450 - num451, 0f, 1f);
            //if (proj.ai[0] < (float)(num450 - num451)) {
            //    num452 = Utils.Remap(proj.ai[0], num450 - num451, num450 - num451 - 10, 1f, 0f);
            //}
            float starOpacity = Helper.Clamp01(Projectile.localAI[2]);
            for (int i = 0; i < 2; i++) {
                DrawPrettyStarSparkle(starOpacity, SpriteEffects.None, Projectile.Center - Main.screenPosition + new Vector2(proj.spriteDirection * 2, 0f).RotatedBy(proj.rotation),
                    Microsoft.Xna.Framework.Color.White, new Color(175, 85, 255), starOpacity, 0f, 1f, 1f, 1.2f, _starRotation, Vector2.One, Vector2.One);
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/EyeOfEternity_Pulse");

            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            SpriteEffects effects = SpriteEffects.None;

            effects = Projectile.spriteDirection.ToSpriteEffects();

            Color color2 = new Color(175, 85, 255, 0);
            //color2 *= 1f + Projectile.localAI[2];
            Vector2 pulseOffset = new Vector2(3, 0).RotatedBy(Math.PI * 2f * (Projectile.localAI[0] * 0.25f / 16 / 2 + 0.5) * Projectile.spriteDirection) * (1f + Projectile.localAI[2] * 1f);
            Vector2 drawPos = Projectile.position - Main.screenPosition + drawOrigin;

            Main.spriteBatch.Draw(texture, drawPos + pulseOffset, null, color2, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0f);
            Main.spriteBatch.Draw(texture, drawPos - pulseOffset, null, color2, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0f);
            pulseOffset = pulseOffset.RotatedBy(Math.PI * 2f / 4) * 0.5f;
            Main.spriteBatch.Draw(texture, drawPos + pulseOffset, null, color2, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0f);
            Main.spriteBatch.Draw(texture, drawPos - pulseOffset, null, color2, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0f);

            return true;
        }

        private static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawpos, Microsoft.Xna.Framework.Color drawColor, Microsoft.Xna.Framework.Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness) {
            Texture2D value = TextureAssets.Extra[98].Value;
            Microsoft.Xna.Framework.Color color = shineColor * opacity * 0.5f;
            color.A = 0;
            Vector2 origin = value.Size() / 2f;
            Microsoft.Xna.Framework.Color color2 = drawColor * 0.5f;
            float num = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 vector = new Vector2(fatness.X * 0.5f, scale.X) * num;
            Vector2 vector2 = new Vector2(fatness.Y * 0.5f, scale.Y) * num;
            color *= num;
            color2 *= num;
            Main.EntitySpriteDraw(value, drawpos, null, color, (float)Math.PI / 2f + rotation, origin, vector, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color, 0f + rotation, origin, vector2, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, (float)Math.PI / 2f + rotation, origin, vector * 0.6f, dir);
            Main.EntitySpriteDraw(value, drawpos, null, color2, 0f + rotation, origin, vector2 * 0.6f, dir);
        }
    }
}