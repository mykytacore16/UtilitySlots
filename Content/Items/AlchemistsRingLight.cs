using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Light;
using Terraria.ModLoader;

namespace UtilitySlots.Content.Items
{
	/// <summary>
	/// A small round glow around the character who wears the Alchemist's Ring: two blocks above the head and below the feet,
	/// three blocks to the sides (the character is taller than wide).
	/// An ordinary light source cannot be that small (even a faint one spreads over 20 blocks), so the glow is added
	/// to the finished light map, after the game has spread the light of all sources. The game renews that map only every
	/// fourth frame, which is too slow for such a small spot, so the glow is taken off and put on again every frame.
	/// </summary>
	public class AlchemistsRingLight : ModSystem
	{
		/// <summary>In blocks from the middle of the character; the last half block is almost dark.</summary>
		private const float Radius = 4f;

		private static readonly Vector3 Glow = new Vector3(0.2f, 0.46f, 0.62f);

		/// <summary>Brightness while the flame is weak (low health or the config).</summary>
		private const float WeakShare = 0.65f;

		/// <summary>Walls and blocks are redrawn a few frames later than they are lit: aim where the character will be by then.</summary>
		private const float TicksAhead = 2f;

		private static LightMap litMap;
		private static readonly List<(int x, int y, Vector3 light)> covered = new();

		private static FieldInfo lightMapField;
		private static FieldInfo lightAreaField;

		public override void Load()
		{
			if (Main.dedServ)
				return;
			const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			lightMapField = typeof(LightingEngine).GetField("_activeLightMap", flags);
			lightAreaField = typeof(LightingEngine).GetField("_activeProcessedArea", flags);
			if (lightMapField != null && lightAreaField != null)
				On_LightingEngine.ProcessArea += MoveGlow;
			else
				Mod.Logger.Warn("The light map was not found: the Alchemist's Ring will not glow");
		}

		public override void Unload()
		{
			lightMapField = null;
			lightAreaField = null;
			litMap = null;
			covered.Clear();
		}

		public override void PostUpdatePlayers()
		{
			// The Retro and Trippy lighting modes have no such light map: a faint ordinary light there.
			if (Main.dedServ || Lighting.UsingNewLighting)
				return;
			foreach (Player player in Main.ActivePlayers) {
				if (TryGetGlow(player, out Vector3 glow))
					Lighting.AddLight(player.Center, glow * 0.4f);
			}
		}

		private static void MoveGlow(On_LightingEngine.orig_ProcessArea orig, LightingEngine self, Rectangle screenArea)
		{
			orig(self, screenArea);

			// Take the glow of the previous frame off the map it was put on (newest first: the glows of two players may overlap).
			for (int i = covered.Count - 1; i >= 0; i--)
				litMap[covered[i].x, covered[i].y] = covered[i].light;
			covered.Clear();
			litMap = null;
			if (Main.gameMenu)
				return;

			Rectangle area = default;
			foreach (Player player in Main.ActivePlayers) {
				if (!TryGetGlow(player, out Vector3 glow))
					continue;
				if (litMap == null) {
					litMap = (LightMap)lightMapField.GetValue(self);
					area = (Rectangle)lightAreaField.GetValue(self);
				}

				Vector2 center = (player.Center + player.velocity * TicksAhead) / 16f;
				int left = Math.Max((int)(center.X - Radius), area.Left), right = Math.Min((int)(center.X + Radius), area.Right - 1);
				int top = Math.Max((int)(center.Y - Radius), area.Top), bottom = Math.Min((int)(center.Y + Radius), area.Bottom - 1);
				for (int x = left; x <= right; x++) {
					for (int y = top; y <= bottom; y++) {
						float distance = Vector2.Distance(center, new Vector2(x + 0.5f, y + 0.5f)) / Radius;
						if (distance >= 1f)
							continue;
						int mapX = x - area.X, mapY = y - area.Y;
						Vector3 light = litMap[mapX, mapY];
						covered.Add((mapX, mapY, light));
						// The brighter of the two: in a lit place the ring changes nothing.
						float fade = 1f - distance * distance;
						litMap[mapX, mapY] = Vector3.Max(light, glow * (fade * fade));
					}
				}
			}
		}

		private static bool TryGetGlow(Player player, out Vector3 glow)
		{
			glow = Glow;
			if (player.dead || player.invis || !player.TryGetModPlayer(out RingFlamePlayer flame) || !flame.RingVisible)
				return false;
			if (AlchemistsRingFlame.IsWeak(player))
				glow *= WeakShare;
			return true;
		}
	}
}
