using Terraria.ModLoader;

namespace UtilitySlots
{
	public class UtilitySlots : Mod
	{
		public const int SlotCount = 10;

		public override void Load()
		{
			for (int i = 0; i < SlotCount; i++)
				AddContent(new NicheSlot(i));
		}

		public override void PostSetupContent() => NicheRules.Build();

		public override void Unload() => NicheRules.Unload();
	}
}
