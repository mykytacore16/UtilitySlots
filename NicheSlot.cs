using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UtilitySlots
{
	/// <summary>
	/// One of the 10 niche accessory slots. Shared between all loadouts (HasEquipmentLoadoutSupport = false);
	/// tModLoader saves and syncs these slots in multiplayer by itself.
	/// Only the functional slot is used and only the accessory's own effect is applied:
	/// no prefix bonuses, no defense.
	/// </summary>
	[Autoload(false)]
	public class NicheSlot : ModAccessorySlot
	{
		private readonly int index;

		public NicheSlot(int index) => this.index = index;

		public override string Name => "NicheSlot" + index;

		public override bool HasEquipmentLoadoutSupport => false;

		public override Vector2? CustomLocation => NicheUI.SlotPosition(index);

		public override string FunctionalBackgroundTexture => FunctionalItem.IsAir ? NicheUI.SlotEmptyTexturePath : NicheUI.SlotTexturePath;

		public override bool DrawVanitySlot => false;
		public override bool DrawDyeSlot => false;

		public override bool IsHidden() => !NicheUI.PanelOpen;

		public override bool IsEnabled() => true;

		public override bool CanAcceptItem(Item checkItem, AccessorySlotType context)
		{
			if (context != AccessorySlotType.FunctionalSlot)
				return false;
			return NicheRules.IsAllowed(checkItem);
		}

		public override void ApplyEquipEffects()
		{
			Item item = FunctionalItem;
			if (item == null || item.IsAir || !item.accessory)
				return;

			// The local player follows the local list + config. Other players (and the server) trust what the
			// owner put in the slot, so their effects match what the owner sees.
			if (Player.whoAmI == Main.myPlayer && !NicheRules.IsAllowed(item))
				return;

			// GrantArmorBenefits also turns on info accessories (watch, radar, ...), mechanical display accessories
			// and some item-specific effects, so it is kept; only the defense it adds is taken back.
			// Deliberately skipped: Player.GrantPrefixBenefits (reforge stats).
			Player.GrantArmorBenefits(item);
			Player.statDefense -= item.defense;
			Player.ApplyEquipFunctional(item, HideVisuals);
			// Modded items that work while in the inventory.
			ItemLoader.UpdateInventory(item, Player);
		}

		public override void BackgroundDrawColor(AccessorySlotType context, ref Color color)
		{
			if (IsForbidden(FunctionalItem))
				color = Color.Lerp(color, new Color(200, 60, 60), 0.6f);
		}

		public override void PostDraw(AccessorySlotType context, Item item, Vector2 position, bool isHovered)
		{
			if (IsForbidden(item))
				NicheUI.DrawSlotOutline(position, new Color(230, 70, 70));
			else if (isHovered)
				NicheUI.DrawSlotOutline(position, NicheUI.Gold);
		}

		private static bool IsForbidden(Item item) => item != null && !item.IsAir && !NicheRules.IsAllowed(item);

		public override void OnMouseHover(AccessorySlotType context)
		{
			Item item = FunctionalItem;
			if (item == null || item.IsAir)
				Main.hoverItemName = Language.GetTextValue("Mods.UtilitySlots.UI.EmptySlot");
		}
	}
}
