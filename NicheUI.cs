using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace UtilitySlots
{
	/// <summary>
	/// Draws the 4th button under the vanilla loadout buttons and the background of the niche slot panel.
	/// The slots themselves are drawn by tModLoader at <see cref="SlotPosition"/> (ModAccessorySlot.CustomLocation).
	/// </summary>
	public class NicheUI : ModSystem
	{
		/// <summary>Button icons (centered in a 32x32 box): NicheButton = panel closed (gray),
		/// NicheButton_HoverClosed = panel closed and hovered (gray, lighter), NicheButton_Active = panel open (yellow),
		/// NicheButton_Hover = outline drawn on top while hovered (may be larger than 32x32).</summary>
		public const string ButtonTexturePath = "UtilitySlots/Assets/NicheButton";
		public const string ButtonHoverClosedTexturePath = "UtilitySlots/Assets/NicheButton_HoverClosed";
		public const string ButtonActiveTexturePath = "UtilitySlots/Assets/NicheButton_Active";
		public const string ButtonHoverTexturePath = "UtilitySlots/Assets/NicheButton_Hover";

		/// <summary>Window art. NichePanel is a 9-slice: 16px sides and bottom, the top slice is the whole title bar.</summary>
		public const string PanelTexturePath = "UtilitySlots/Assets/NichePanel";
		public const string PanelGemTexturePath = "UtilitySlots/Assets/NichePanel_Gem";
		public const string SlotTexturePath = "UtilitySlots/Assets/NicheSlot";
		public const string SlotEmptyTexturePath = "UtilitySlots/Assets/NicheSlot_Empty";
		public const string SlotOutlineTexturePath = "UtilitySlots/Assets/NicheSlot_Outline";

		public static readonly Color Gold = new Color(255, 231, 69);

		private const int Columns = 2;
		private const int SlotStep = 50;
		private const int Padding = 14;
		private const int TitleHeight = 44;
		private const int TitleGap = 16;
		private const int PanelEdge = 16;

		public static bool PanelOpen;

		private static Asset<Texture2D> buttonTexture;
		private static Asset<Texture2D> buttonActiveTexture;
		private static Asset<Texture2D> buttonHoverTexture;
		private static Asset<Texture2D> buttonHoverClosedTexture;
		private static Asset<Texture2D> panelTexture;
		private static Asset<Texture2D> panelGemTexture;
		private static Asset<Texture2D> slotOutlineTexture;
		private static Rectangle panelRect;
		private static Vector2 slotOrigin;
		private static bool dragging;
		private static Vector2 dragGrab;

		public override void Load()
		{
			if (Main.dedServ)
				return;
			buttonTexture = ModContent.Request<Texture2D>(ButtonTexturePath);
			buttonActiveTexture = ModContent.Request<Texture2D>(ButtonActiveTexturePath);
			buttonHoverTexture = ModContent.Request<Texture2D>(ButtonHoverTexturePath);
			buttonHoverClosedTexture = ModContent.Request<Texture2D>(ButtonHoverClosedTexturePath);
			panelTexture = ModContent.Request<Texture2D>(PanelTexturePath);
			panelGemTexture = ModContent.Request<Texture2D>(PanelGemTexturePath);
			slotOutlineTexture = ModContent.Request<Texture2D>(SlotOutlineTexturePath);
			// Used by NicheSlot through tModLoader; requested here so they are loaded before the first draw.
			ModContent.Request<Texture2D>(SlotTexturePath);
			ModContent.Request<Texture2D>(SlotEmptyTexturePath);
			On_Main.DrawLoadoutButtons += DrawLoadoutButtonsHook;
		}

		public override void Unload()
		{
			buttonTexture = null;
			buttonActiveTexture = null;
			buttonHoverTexture = null;
			buttonHoverClosedTexture = null;
			panelTexture = null;
			panelGemTexture = null;
			slotOutlineTexture = null;
			PanelOpen = false;
		}

		public override void OnWorldUnload()
		{
			PanelOpen = false;
			dragging = false;
		}

		public static Vector2 SlotPosition(int index)
		{
			int col = index % Columns;
			int row = index / Columns;
			return slotOrigin + new Vector2(col * SlotStep, row * SlotStep);
		}

		private static void DrawLoadoutButtonsHook(On_Main.orig_DrawLoadoutButtons orig, int inventoryTop, bool demonHeartSlotAvailable, bool masterModeSlotAvailable)
		{
			orig(inventoryTop, demonHeartSlotAvailable, masterModeSlotAvailable);

			Player player = Main.LocalPlayer;

			// Same geometry as vanilla: buttons are 32x32, 4px apart, starting at (screenWidth - 40, inventoryTop).
			int x = Main.screenWidth - 58 + 14 + 4;
			Rectangle button = new Rectangle(x, inventoryTop + (32 + 4) * player.Loadouts.Length, 32, 32);
			DrawButton(player, button);

			// Default spot: left of the dye column of the accessory slots. The player can drag the panel by its title bar;
			// the drag is stored per character as an offset from the default spot.
			var panelPlayer = player.GetModPlayer<NichePanelPlayer>();
			int slotSize = (int)(TextureAssets.InventoryBack.Width() * Main.inventoryScale);
			int rows = (UtilitySlots.SlotCount + Columns - 1) / Columns;
			int width = Padding * 2 + SlotStep * (Columns - 1) + slotSize;
			int height = TitleHeight + TitleGap + SlotStep * (rows - 1) + slotSize + Padding;
			int right = Main.screenWidth - 64 - 28 - 47 * 2 - 50; // 50: leaves the PvP and team icons of multiplayer uncovered
			Vector2 defaultPos = new Vector2(right - width, inventoryTop);
			Point mouse = Main.MouseScreen.ToPoint();

			if (!PanelOpen)
				dragging = false;
			Rectangle titleBar = new Rectangle(panelRect.X, panelRect.Y, panelRect.Width, TitleHeight);
			if (PanelOpen && !dragging && titleBar.Contains(mouse) && Main.mouseLeft && Main.mouseLeftRelease && Main.mouseItem.IsAir) {
				dragging = true;
				dragGrab = Main.MouseScreen - panelRect.Location.ToVector2();
			}
			if (dragging) {
				if (Main.mouseLeft)
					panelPlayer.PanelOffset = Main.MouseScreen - dragGrab - defaultPos;
				else
					dragging = false;
			}
			if (PanelOpen && !dragging && titleBar.Contains(mouse) && Main.mouseRight && Main.mouseRightRelease)
				panelPlayer.PanelOffset = Vector2.Zero; // right click on the title: back to the default spot

			Vector2 pos = defaultPos + panelPlayer.PanelOffset;
			pos.X = MathHelper.Clamp(pos.X, 0, Math.Max(0, Main.screenWidth - width));
			pos.Y = MathHelper.Clamp(pos.Y, 0, Math.Max(0, Main.screenHeight - height));
			panelRect = new Rectangle((int)pos.X, (int)pos.Y, width, height);
			slotOrigin = new Vector2(panelRect.X + Padding, panelRect.Y + TitleHeight + TitleGap);

			if (!PanelOpen)
				return;

			titleBar = new Rectangle(panelRect.X, panelRect.Y, panelRect.Width, TitleHeight);
			bool titleHovered = titleBar.Contains(mouse) || dragging;
			DrawPanel(titleHovered);

			if (titleHovered && !Main.mouseText) {
				Main.instance.MouseText(Language.GetTextValue("Mods.UtilitySlots.UI.DragHint"), 0, 0);
				Main.mouseText = true;
			}
			if (dragging)
				player.mouseInterface = true;

			if (panelRect.Contains(Main.MouseScreen.ToPoint()))
				player.mouseInterface = true;
		}

		/// <summary>Window frame, title bar (lighter while it can be dragged), gem ornament and title.</summary>
		private static void DrawPanel(bool titleHovered)
		{
			Texture2D tex = panelTexture.Value;
			int[] srcX = { 0, PanelEdge, tex.Width - PanelEdge, tex.Width };
			int[] srcY = { 0, TitleHeight, tex.Height - PanelEdge, tex.Height };
			int[] dstX = { panelRect.Left, panelRect.Left + PanelEdge, panelRect.Right - PanelEdge, panelRect.Right };
			int[] dstY = { panelRect.Top, panelRect.Top + TitleHeight, panelRect.Bottom - PanelEdge, panelRect.Bottom };
			for (int row = 0; row < 3; row++) {
				for (int col = 0; col < 3; col++) {
					var src = new Rectangle(srcX[col], srcY[row], srcX[col + 1] - srcX[col], srcY[row + 1] - srcY[row]);
					var dst = new Rectangle(dstX[col], dstY[row], dstX[col + 1] - dstX[col], dstY[row + 1] - dstY[row]);
					Main.spriteBatch.Draw(tex, dst, src, Color.White);
				}
			}

			if (titleHovered) {
				var highlight = new Rectangle(panelRect.X + 4, panelRect.Y + 4, panelRect.Width - 8, TitleHeight - 10);
				Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, highlight, Color.White * 0.1f);
			}

			Texture2D gem = panelGemTexture.Value;
			Main.spriteBatch.Draw(gem, new Vector2(panelRect.X + panelRect.Width / 2 - gem.Width / 2, panelRect.Y + TitleHeight - 3 - gem.Height / 2), Color.White);

			// The title shrinks if a translation is too long for the window.
			string title = Language.GetTextValue("Mods.UtilitySlots.UI.PanelTitle");
			Vector2 size = FontAssets.MouseText.Value.MeasureString(title);
			float scale = Math.Min(0.8f, (panelRect.Width - 20) / size.X);
			Vector2 titlePos = new Vector2(panelRect.X + (panelRect.Width - size.X * scale) / 2f, panelRect.Y + 25 - size.Y * scale / 2f);
			Utils.DrawBorderString(Main.spriteBatch, title, titlePos, titleHovered ? Color.White : new Color(255, 244, 190), scale);
		}

		/// <summary>Outline over a slot: gold while hovered, red when the item inside is not allowed.</summary>
		public static void DrawSlotOutline(Vector2 position, Color color)
			=> Main.spriteBatch.Draw(slotOutlineTexture.Value, position, null, color, 0f, Vector2.Zero, Main.inventoryScale, SpriteEffects.None, 0f);

		private static void DrawButton(Player player, Rectangle button)
		{
			bool hovered = button.Contains(Main.MouseScreen.ToPoint());
			if (hovered) {
				player.mouseInterface = true;
				if (!Main.mouseText) {
					string key = PanelOpen ? "Mods.UtilitySlots.UI.ButtonClose" : "Mods.UtilitySlots.UI.ButtonOpen";
					Main.instance.MouseText(Language.GetTextValue(key), 0, 0);
					Main.mouseText = true;
				}
				if (Main.mouseLeft && Main.mouseLeftRelease) {
					PanelOpen = !PanelOpen;
					SoundEngine.PlaySound(SoundID.MenuTick);
				}
			}

			Texture2D tex = (PanelOpen ? buttonActiveTexture : hovered ? buttonHoverClosedTexture : buttonTexture).Value;
			Main.spriteBatch.Draw(tex, button.Center.ToVector2(), null, Color.White, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
			if (hovered) {
				Texture2D hover = buttonHoverTexture.Value;
				Main.spriteBatch.Draw(hover, button.Center.ToVector2(), null, Color.White, 0f, hover.Size() / 2f, 1f, SpriteEffects.None, 0f);
			}
		}
	}

	/// <summary>Remembers where the player dragged the niche slot panel (offset from its default spot).</summary>
	public class NichePanelPlayer : ModPlayer
	{
		public Vector2 PanelOffset;

		public override void SaveData(TagCompound tag)
		{
			if (PanelOffset != Vector2.Zero)
				tag["PanelOffset"] = PanelOffset;
		}

		public override void LoadData(TagCompound tag)
			=> PanelOffset = tag.ContainsKey("PanelOffset") ? tag.Get<Vector2>("PanelOffset") : Vector2.Zero;
	}
}
