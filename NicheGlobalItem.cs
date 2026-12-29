using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UtilitySlots
{
	/// <summary>Adds a tooltip line to accessories that may go into the niche slots.</summary>
	public class NicheGlobalItem : GlobalItem
	{
		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.accessory;

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			var config = ModContent.GetInstance<UtilitySlotsConfig>();
			if (config != null && !config.ShowTooltip)
				return;
			if (!NicheRules.IsAllowed(item))
				return;

			tooltips.Add(new TooltipLine(Mod, "NicheAllowed", Language.GetTextValue("Mods.UtilitySlots.Tooltip.Allowed")) {
				OverrideColor = new Color(110, 210, 150)
			});
		}
	}
}
