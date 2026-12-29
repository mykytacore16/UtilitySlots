using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace UtilitySlots.Content.Items
{
	/// <summary>
	/// The burning soul on the character's hand while the Alchemist's Ring is worn and not hidden.
	/// The ring itself is an ordinary HandsOn texture. The flame does not depend on it: it burns in every pose, also when
	/// clothes or another hand accessory cover the ring, is always upright and is not darkened by the lighting.
	/// </summary>
	public class AlchemistsRingFlame : PlayerDrawLayer
	{
		private const int FrameCount = 6;
		private const int Strengths = 2; // columns of both textures: the strong flame, the weak flame
		private const int FramesPerSecond = 10;
		private const int FlameWidth = 10;
		private const int FlameHeight = 16;
		private const int RootHeight = 4;
		private const int CellWidth = 40;
		private const int CellHeight = 56;

		/// <summary>Middle of the ring in every pose of the front arm: (column, row) in the 9x4 sheet -> pixel inside the cell.</summary>
		private static readonly Dictionary<Point, Vector2> HandPositions = new() {
			[new Point(2, 0)] = new Vector2(11, 39),
			[new Point(3, 0)] = new Vector2(9, 21),
			[new Point(4, 0)] = new Vector2(27, 23),
			[new Point(5, 0)] = new Vector2(27, 37),
			[new Point(6, 0)] = new Vector2(25, 41),
			[new Point(7, 0)] = new Vector2(11, 39),
			[new Point(2, 1)] = new Vector2(9, 21),
			[new Point(3, 1)] = new Vector2(15, 37),
			[new Point(4, 1)] = new Vector2(13, 37),
			[new Point(5, 1)] = new Vector2(17, 37),
			[new Point(6, 1)] = new Vector2(19, 37),
			[new Point(7, 1)] = new Vector2(11, 37),
			[new Point(7, 2)] = new Vector2(11, 35),
			[new Point(7, 3)] = new Vector2(11, 33),
		};

		private static Asset<Texture2D> flameTexture;
		private static Asset<Texture2D> tailTexture;

		public override void Load()
		{
			if (Main.dedServ)
				return;
			flameTexture = ModContent.Request<Texture2D>("UtilitySlots/Content/Items/AlchemistsRing_Flame");
			tailTexture = ModContent.Request<Texture2D>("UtilitySlots/Content/Items/AlchemistsRing_FlameTail");
		}

		public override void Unload()
		{
			flameTexture = null;
			tailTexture = null;
		}

		public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HandOnAcc);

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
			=> drawInfo.shadow == 0f && drawInfo.drawPlayer.TryGetModPlayer(out RingFlamePlayer flame) && flame.RingVisible;

		protected override void Draw(ref PlayerDrawSet drawInfo)
		{
			Player player = drawInfo.drawPlayer;
			var state = player.GetModPlayer<RingFlamePlayer>();
			// Top left corner of the body sprite, rounded exactly like the game does it. Everything below is measured from here,
			// so the flame shares the pixel grid of the character.
			Vector2 body = new Vector2(
				(int)(drawInfo.Position.X - Main.screenPosition.X - CellWidth / 2 + player.width / 2),
				(int)(drawInfo.Position.Y - Main.screenPosition.Y + player.height - CellHeight + 4f)) + player.bodyPosition;
			Vector2? hand = FindHand(ref drawInfo) - body;
			state.MoveFlame(hand);
			if (!state.HasFlame)
				return;

			bool upsideDown = drawInfo.playerEffect.HasFlag(SpriteEffects.FlipVertically);
			float opacity = drawInfo.colorArmorBody.A / 255f; // invisibility, blinking after a hit

			Color color = Color.White * opacity; // no half-transparent parts: the arm must not show through the fire
			int strength = IsWeak(player) ? 1 : 0;
			int frame = (int)(Main.GlobalTimeWrappedHourly * FramesPerSecond + player.whoAmI) % FrameCount;
			Vector2 flame = SnapToPixels(state.Tail(0), upsideDown);

			// On a fast move the fire leaves a short tail of shrinking sparks, so it flows from one point to the next.
			for (int age = RingFlamePlayer.TailLength; age >= 1; age--) {
				Vector2 spot = SnapToPixels(state.Tail(age), upsideDown);
				if (spot != SnapToPixels(state.Tail(age - 1), upsideDown))
					Add(ref drawInfo, tailTexture.Value, tailTexture.Frame(Strengths, RingFlamePlayer.TailLength, strength, age - 1), body + spot, color);
			}

			// The flame may lag behind the hand. Its root never leaves the ring: solid fire fills the way from the ring to the flame.
			if (hand.HasValue) {
				Rectangle root = flameTexture.Frame(Strengths, FrameCount, strength, frame);
				root.Y += FlameHeight - RootHeight;
				root.Height = RootHeight;
				Vector2 rootInFlame = new Vector2(0f, upsideDown ? 0f : FlameHeight - RootHeight);
				Vector2 start = SnapToPixels(hand.Value, upsideDown);
				Vector2 way = flame - start;
				int steps = (int)(Math.Max(Math.Abs(way.X), Math.Abs(way.Y)) / 2f);
				for (int i = 0; i <= steps; i++) {
					Vector2 spot = start + (steps == 0 ? Vector2.Zero : ToEven(way * i / steps));
					Add(ref drawInfo, flameTexture.Value, root, body + spot + rootInFlame, color);
				}
			}

			Add(ref drawInfo, flameTexture.Value, flameTexture.Frame(Strengths, FrameCount, strength, frame), body + flame, color);
		}

		/// <summary>The soul burns weaker while its owner has less than half of their health, or always if the config says so.</summary>
		public static bool IsWeak(Player player)
			=> player.statLife * 2 < player.statLifeMax2 || ModContent.GetInstance<UtilitySlotsConfig>().HandFlame == HandFlameStrength.Weak;

		/// <summary>
		/// Top left corner of the flame for this hand position. Character sprites are made of 2x2 blocks,
		/// so the flame may only stand on even offsets from the body, otherwise its pixels fall between the character's.
		/// </summary>
		private static Vector2 SnapToPixels(Vector2 hand, bool upsideDown)
		{
			// The flame stands on the stone, the band under it stays visible.
			return ToEven(hand + new Vector2(-FlameWidth / 2f, upsideDown ? 1f : -1f - FlameHeight));
		}

		private static Vector2 ToEven(Vector2 v) => new Vector2(MathF.Floor(v.X / 2f + 0.5f) * 2f, MathF.Floor(v.Y / 2f + 0.5f) * 2f);

		private static void Add(ref PlayerDrawSet drawInfo, Texture2D texture, Rectangle source, Vector2 corner, Color color)
			=> drawInfo.DrawDataCache.Add(new DrawData(texture, corner, source, color, 0f, Vector2.Zero, 1f, drawInfo.playerEffect, 0) {
				shader = drawInfo.cHandOn
			});

		/// <summary>Where the front hand is on the screen, or null if this pose has no known hand position.</summary>
		private static Vector2? FindHand(ref PlayerDrawSet drawInfo)
		{
			Rectangle cell = drawInfo.compFrontArmFrame;
			if (!HandPositions.TryGetValue(new Point(cell.X / CellWidth, cell.Y / CellHeight), out Vector2 inCell))
				return null;

			bool flipped = drawInfo.playerEffect.HasFlag(SpriteEffects.FlipHorizontally);
			bool upsideDown = drawInfo.playerEffect.HasFlag(SpriteEffects.FlipVertically);
			if (flipped)
				inCell.X = CellWidth - inCell.X;
			if (upsideDown)
				inCell.Y = CellHeight - inCell.Y;

			// Any drawn part of the arm (skin, sleeve, glove) has the exact place and rotation.
			List<DrawData> drawn = drawInfo.DrawDataCache;
			for (int i = drawn.Count - 1; i >= 0; i--) {
				if (drawn[i].sourceRect == cell)
					return drawn[i].position + (inCell - drawn[i].origin).RotatedBy(drawn[i].rotation);
			}

			// The arm is not drawn as a separate part: the same math the game uses for it.
			Player player = drawInfo.drawPlayer;
			Vector2 position = new Vector2(
				(int)(drawInfo.Position.X - Main.screenPosition.X + player.width / 2),
				(int)(drawInfo.Position.Y - Main.screenPosition.Y + player.height - CellHeight / 2 + 4f)) + player.bodyPosition;
			Vector2 bob = Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height] - new Vector2(0f, 2f);
			position += upsideDown ? -bob : bob;
			Vector2 shoulder = new Vector2(flipped ? 5f : -5f, 0f);
			return position + shoulder + (inCell - drawInfo.bodyVect - shoulder).RotatedBy(player.bodyRotation + drawInfo.compositeFrontArmRotation);
		}
	}

	/// <summary>Remembers where the flame is, so that it glides to the hand instead of jumping when the pose changes.</summary>
	public class RingFlamePlayer : ModPlayer
	{
		public const int TailLength = 5;

		/// <summary>Part of the way to the hand that is still left after one tick.</summary>
		private const float Remaining = 0.58f;

		/// <summary>The flame is never farther than this from the hand, or it would stretch into a beam on fast swings.</summary>
		private const float MaxDistance = 8f;

		public bool RingVisible;

		public bool HasFlame { get; private set; }

		private readonly Vector2[] tail = new Vector2[TailLength + 1];
		private uint lastTick;

		/// <summary>Hand position the flame has reached (relative to the corner of the body sprite) this many ticks ago; 0 is now.</summary>
		public Vector2 Tail(int age) => tail[age];

		public override void ResetEffects() => RingVisible = false;

		/// <summary>Called on every draw; the flame moves once per game tick, however often the player is drawn.</summary>
		public void MoveFlame(Vector2? target)
		{
			uint now = Main.GameUpdateCount;
			uint ticks = now - lastTick;
			lastTick = now;

			if (!HasFlame || Main.gameMenu || ticks > 15) {
				HasFlame = target.HasValue;
				Array.Fill(tail, target ?? Vector2.Zero);
				return;
			}
			for (uint i = 0; i < ticks; i++) {
				Array.Copy(tail, 0, tail, 1, TailLength);
				if (!target.HasValue)
					continue;
				Vector2 behind = (tail[0] - target.Value) * Remaining;
				if (behind.Length() > MaxDistance)
					behind *= MaxDistance / behind.Length();
				tail[0] = target.Value + behind;
			}
		}
	}
}
