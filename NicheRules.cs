using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UtilitySlots
{
	/// <summary>
	/// Decides whether an item may go into (and work from) the niche slots.
	/// Vanilla verdicts live in NicheRules.Data.cs as internal names; the config can override any item.
	/// </summary>
	public static partial class NicheRules
	{
		private static HashSet<int> allowedVanillaIds;

		internal static void Build()
		{
			allowedVanillaIds = new HashSet<int>();
			foreach (string name in AllowedVanilla) {
				// Names missing in this Terraria version (e.g. 1.4.5 items) are skipped until the game has them.
				if (ItemID.Search.TryGetId(name, out int id))
					allowedVanillaIds.Add(id);
			}
		}

		internal static void Unload() => allowedVanillaIds = null;

		/// <summary>True if this item is allowed by the default list (ignores the config).</summary>
		public static bool IsAllowedByDefault(Item item)
		{
			if (item == null || item.IsAir || !item.accessory)
				return false;
			if (item.ModItem != null)
				return item.ModItem.Mod is UtilitySlots; // this mod's own items are niche; other mods: only via config
			return allowedVanillaIds != null && allowedVanillaIds.Contains(item.type);
		}

		/// <summary>True if this item may go into the niche slots for the local player (default list + config).</summary>
		public static bool IsAllowed(Item item)
		{
			if (item == null || item.IsAir || !item.accessory)
				return false;

			var config = ModContent.GetInstance<UtilitySlotsConfig>();
			if (config?.ItemRules != null) {
				foreach (var pair in config.ItemRules) {
					if (pair.Key != null && !pair.Key.IsUnloaded && pair.Key.Type == item.type)
						return pair.Value;
				}
			}
			return IsAllowedByDefault(item);
		}
	}
}
