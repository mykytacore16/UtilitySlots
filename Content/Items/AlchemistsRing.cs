using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UtilitySlots.Content.Items
{
	/// <summary>Accessory: buffs from potions and flasks last 3 times longer. Counts as a niche item.</summary>
	[AutoloadEquip(EquipType.HandsOn)]
	public class AlchemistsRing : ModItem
	{
		public const int DurationMultiplier = 3;

		public override void SetStaticDefaults()
		{
			// The soul on the ring burns: 6 frames, everywhere the item is drawn (slots, crafting, on the ground).
			Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 6));
			ItemID.Sets.AnimatesAsSoul[Type] = true;
		}

		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 20;
			Item.accessory = true;
			Item.rare = ItemRarityID.Lime;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
		{
			// The ring is in the middle of a frame with empty space for the flame above it (and as much below, which keeps
			// it centered in slots), so the default drawing would leave it hanging above the ground.
			Texture2D texture = TextureAssets.Item[Type].Value;
			Rectangle frame = Main.itemAnimations[Type].GetFrame(texture);
			spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, alphaColor, rotation, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
			return false;
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
			=> player.GetModPlayer<PotionDurationPlayer>().LongerPotions = true;

		public override void UpdateVisibleAccessory(Player player, bool hideVisual)
		{
			if (!hideVisual)
				player.GetModPlayer<RingFlamePlayer>().RingVisible = true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.ChlorophyteBar, 10)
				.AddIngredient(ItemID.Sapphire, 4)
				.AddIngredient(ItemID.Ectoplasm, 1)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class PotionDurationPlayer : ModPlayer
	{
		public bool LongerPotions;

		public override void ResetEffects() => LongerPotions = false;
	}

	/// <summary>
	/// Multiplies the duration of buffs that come from drinking potions (and flasks), whether drunk by hand or with Quick Buff.
	/// A buff counts as "from a potion" when its type and duration match a consumable potion item.
	/// </summary>
	public class PotionDurationSystem : ModSystem
	{
		private static Dictionary<int, HashSet<int>> potionBuffTimes;

		public override void Load() => On_Player.AddBuff += AddBuffHook;

		public override void Unload() => potionBuffTimes = null;

		public override void PostSetupContent()
		{
			potionBuffTimes = new Dictionary<int, HashSet<int>>();
			for (int type = 1; type < ItemLoader.ItemCount; type++) {
				Item item = ContentSamples.ItemsByType[type];
				if (item == null || !item.consumable || item.buffType <= 0 || item.buffTime <= 0)
					continue;
				if (item.useStyle != ItemUseStyleID.DrinkLiquid || ItemID.Sets.IsFood[type])
					continue;
				if (Main.debuff[item.buffType] || Main.lightPet[item.buffType] || Main.vanityPet[item.buffType])
					continue;
				if (!potionBuffTimes.TryGetValue(item.buffType, out var times))
					potionBuffTimes[item.buffType] = times = new HashSet<int>();
				times.Add(item.buffTime);
			}
		}

		private static void AddBuffHook(On_Player.orig_AddBuff orig, Player self, int type, int timeToAdd, bool quiet, bool foodHack)
		{
			if (self.whoAmI == Main.myPlayer && potionBuffTimes != null
				&& potionBuffTimes.TryGetValue(type, out var times) && times.Contains(timeToAdd)
				&& self.TryGetModPlayer(out PotionDurationPlayer mp) && mp.LongerPotions) {
				timeToAdd *= AlchemistsRing.DurationMultiplier;
			}
			orig(self, type, timeToAdd, quiet, foodHack);
		}
	}
}
