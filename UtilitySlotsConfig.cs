using System.Collections.Generic;
using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace UtilitySlots
{
	/// <summary>Size of the fire on the hand of a character who wears the Alchemist's Ring.</summary>
	public enum HandFlameStrength
	{
		Strong,
		Weak
	}

	/// <summary>Per-user settings. Modded accessories are forbidden unless allowed here.</summary>
	public class UtilitySlotsConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		/// <summary>Per-item verdicts. On = allowed, off = forbidden. Overrides the built-in list (vanilla too).</summary>
		public Dictionary<ItemDefinition, bool> ItemRules = new();

		[DefaultValue(true)]
		public bool ShowTooltip = true;

		[DefaultValue(HandFlameStrength.Strong)]
		public HandFlameStrength HandFlame = HandFlameStrength.Strong;
	}
}
