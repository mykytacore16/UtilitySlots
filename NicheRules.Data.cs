// Vanilla accessory classification for the niche slots.
// Items are stored by their internal (code) name, so names of items that do not exist yet in the
// installed Terraria version (for example 1.4.5 items) are simply skipped now and start working
// automatically after tModLoader updates. To change a verdict, move the name between the two lists.
// Modded accessories are forbidden unless allowed in the mod config (ItemRules).
namespace UtilitySlots
{
	public static partial class NicheRules
	{
		/// <summary>Vanilla accessories allowed in the niche slots.</summary>
		public static readonly string[] AllowedVanilla = {
		// --- Info accessories ---
		"CopperWatch", "SilverWatch", "GoldWatch", "DepthMeter", "Compass", "GPS", "TinWatch", "TungstenWatch",
		"PlatinumWatch", "FishFinder", "WeatherRadio", "Radar", "TallyCounter", "Sextant", "Stopwatch", "MetalDetector",
		"LifeformAnalyzer", "DPSMeter", "FishermansGuide", "GoblinTech", "REK", "PDA",
		// --- Water: swimming / breathing / light ---
		"Flipper", "DivingGear", "NeptunesShell", "JellyfishNecklace", "JellyfishDivingGear", "ArcticDivingGear",
		"FloatingTube",
		// --- Building / mining ---
		"Toolbelt", "Toolbox", "BrickLayer", "ExtendoGrip", "PaintSprayer", "PortableCementMixer", "LaserRuler",
		"ArchitectGizmoPack", "CordageGuide", "MechanicalLens", "ActuationAccessory", "AncientChisel", "PortableStool",
		"SpectreGoggles", "TreasureMagnet", "HandOfCreation",
		// --- Fishing ---
		"HighTestFishingLine", "AnglerEarring", "TackleBox", "AnglerTackleBag", "LavaFishingHook", "LavaproofTackleBag",
		"FishingBobber", "FishingBobberGlowingStar", "FishingBobberGlowingLava", "FishingBobberGlowingKrypton",
		"FishingBobberGlowingXenon", "FishingBobberGlowingArgon", "FishingBobberGlowingViolet",
		"FishingBobberGlowingRainbow",
		// --- Coins / shops ---
		"DiscountCard", "LuckyCoin", "GoldRing", "CoinRing", "GreedyRing",
		// --- Environment: fire blocks / lava / cold ---
		"ObsidianSkull", "LavaCharm", "ObsidianRose", "HandWarmer", "LavaSkull", "MoltenSkullRose", "ObsidianSkullRose",
		"MoltenCharm",
		// --- Niche walking (no run speed) ---
		"WaterWalkingBoots", "ObsidianWaterWalkingBoots", "LavaWaders", "IceSkates", "FlowerBoots",
		// --- Misc niche / fun ---
		"GuideVoodooDoll", "MusicBox", "ClothierVoodooDoll", "GolfBall", "GolfBallDyedBlack", "GolfBallDyedBlue",
		"GolfBallDyedBrown", "GolfBallDyedCyan", "GolfBallDyedGreen", "GolfBallDyedLimeGreen", "GolfBallDyedOrange",
		"GolfBallDyedPink", "GolfBallDyedPurple", "GolfBallDyedRed", "GolfBallDyedSkyBlue", "GolfBallDyedTeal",
		"GolfBallDyedViolet", "GolfBallDyedYellow", "ShimmerCloak", "JimsDroneVisor",
		// --- Music boxes ---
		"MusicBoxOverworldDay", "MusicBoxEerie", "MusicBoxNight", "MusicBoxTitle", "MusicBoxUnderground", "MusicBoxBoss1",
		"MusicBoxJungle", "MusicBoxCorruption", "MusicBoxUndergroundCorruption", "MusicBoxTheHallow", "MusicBoxBoss2",
		"MusicBoxUndergroundHallow", "MusicBoxBoss3", "MusicBoxSnow", "MusicBoxSpace", "MusicBoxCrimson", "MusicBoxBoss4",
		"MusicBoxAltOverworldDay", "MusicBoxRain", "MusicBoxIce", "MusicBoxDesert", "MusicBoxOcean", "MusicBoxDungeon",
		"MusicBoxPlantera", "MusicBoxBoss5", "MusicBoxTemple", "MusicBoxEclipse", "MusicBoxMushrooms", "MusicBoxPumpkinMoon",
		"MusicBoxAltUnderground", "MusicBoxFrostMoon", "MusicBoxUndergroundCrimson", "MusicBoxLunarBoss", "MusicBoxMartians",
		"MusicBoxPirates", "MusicBoxHell", "MusicBoxTowers", "MusicBoxGoblins", "MusicBoxSandstorm", "MusicBoxDD2",
		"MusicBoxOceanAlt", "MusicBoxSlimeRain", "MusicBoxSpaceAlt", "MusicBoxTownDay", "MusicBoxTownNight",
		"MusicBoxWindyDay", "MusicBoxDayRemix", "MusicBoxTitleAlt", "MusicBoxStorm", "MusicBoxGraveyard",
		"MusicBoxUndergroundJungle", "MusicBoxJungleNight", "MusicBoxQueenSlime", "MusicBoxEmpressOfLight",
		"MusicBoxDukeFishron", "MusicBoxMorningRain", "MusicBoxConsoleTitle", "MusicBoxUndergroundDesert", "MusicBoxOWRain",
		"MusicBoxOWDay", "MusicBoxOWNight", "MusicBoxOWUnderground", "MusicBoxOWDesert", "MusicBoxOWOcean",
		"MusicBoxOWMushroom", "MusicBoxOWDungeon", "MusicBoxOWSpace", "MusicBoxOWUnderworld", "MusicBoxOWSnow",
		"MusicBoxOWCorruption", "MusicBoxOWUndergroundCorruption", "MusicBoxOWCrimson", "MusicBoxOWUndergroundCrimson",
		"MusicBoxOWUndergroundSnow", "MusicBoxOWUndergroundHallow", "MusicBoxOWBloodMoon", "MusicBoxOWBoss2",
		"MusicBoxOWBoss1", "MusicBoxOWInvasion", "MusicBoxOWTowers", "MusicBoxOWMoonLord", "MusicBoxOWPlantera",
		"MusicBoxOWJungle", "MusicBoxOWWallOfFlesh", "MusicBoxOWHallow", "MusicBoxCredits", "MusicBoxDeerclops",
		"MusicBoxShimmer", "MusicBoxQueenBee", "MusicBoxTwins", "MusicBoxKingSlime", "MusicBoxQueenBeeAlt",
		"MusicBoxLunaticCultist", "MusicBoxSkeletronPrime", "MusicBoxDestroyer", "MusicBoxEaterOfWorlds", "MusicBoxTorchGod",
		"MusicBoxTorchGodAlt", "MusicBoxSkeletron", "MusicBoxRainbowBoulder", "MusicBoxSilence",
		// --- Vanity (no effect) ---
		"JungleRose", "WhoopieCushion", "AngelHalo", "DiamondRing", "CrimsonCloak", "MysteriousCape", "RedCape",
		"WinterCape", "GingerBeard", "VortexMonolith", "NebulaMonolith", "StardustMonolith", "SolarMonolith",
		"Yoraiz0rDarkness", "PartyBundleOfBalloonsAccessory", "PartyBalloonAnimal", "LeinforsAccessory", "BloodMoonMonolith",
		"VoidMonolith", "UnicornHornHat", "HunterCloak", "CritterShampoo", "DogTail", "FoxTail", "LizardTail", "BunnyTail",
		"FlameWakerBoots", "RainbowCursor", "RoyalScepter", "GlassSlipper", "PrinceCape", "WilsonBeardShort",
		"WilsonBeardLong", "WilsonBeardMagnificent", "DontStarveShaderItem", "EchoMonolith", "ShimmerMonolith",
		"PlayerVoiceCowbellItem", "PlayerVoiceChickenFeetItem", "PlayerVoiceFrogItem", "PlayerVoiceGoatItem",
		"PlayerVoiceRetroItem", "PlayerVoiceCatItem", "PlayerVoiceDogItem", "PlayerVoiceTurkeyItem", "PlayerVoiceGoblinItem",
		"PlayerVoiceCrowItem", "PlayerVoiceBalloonItem", "PlayerVoiceUndeadItem", "PlayerVoiceVampireItem",
		"PlayerVoiceFairyItem", "ChickenBonesRobe", "WeldingMask", "CRTMonolith", "RetroMonolith", "ChippysHeadband",
		"NoirMonolith", "LunasCloak",
		};

		/// <summary>Vanilla accessories that stay forbidden (combat, movement, flight, popular). Reference only:
		/// anything not in AllowedVanilla is forbidden anyway, this list just makes moving items easy.</summary>
		public static readonly string[] ForbiddenVanilla = {
		"BandofRegeneration", "CloudinaBottle", "HermesBoots", "BandofStarpower", "RocketBoots", "CobaltShield",
		"LuckyHorseshoe", "ShinyRedBalloon", "FeralClaws", "AnkletoftheWind", "Shackle", "NaturesGift", "Aglet",
		"ObsidianHorseshoe", "ObsidianShield", "CloudinaBalloon", "SpectreBoots", "MoonCharm", "SorcererEmblem",
		"WarriorEmblem", "RangerEmblem", "DemonWings", "AngelWings", "StarCloak", "PhilosophersStone", "TitanGlove",
		"CrossNecklace", "ManaFlower", "RedsWings", "Jetpack", "ButterflyWings", "FairyWings", "HarpyWings", "BoneWings",
		"FlameWings", "FrozenWings", "GhostWings", "SandstorminaBottle", "CharmofMyths", "MoonShell", "StarVeil",
		"AdhesiveBandage", "ArmorPolish", "Bezoar", "Blindfold", "FastClock", "Megaphone", "Nazar", "Vitamins", "TrifoldMap",
		"PowerGlove", "LightningBoots", "SunStone", "MoonStone", "ArmorBracing", "MedicatedBandage", "ThePlan",
		"CountercurseMantra", "FlyingCarpet", "AvengerEmblem", "MechanicalGlove", "PaladinsShield", "SteampunkWings",
		"ClimbingClaws", "BlackBelt", "ShoeSpikes", "TigerClimbingGear", "Tabi", "ManaRegenerationBand",
		"SandstorminaBalloon", "MasterNinjaGear", "BlizzardinaBottle", "GravityGlobe", "HoneyComb", "PygmyNecklace",
		"LeafWings", "BlizzardinaBalloon", "BundleofBalloons", "BatWings", "HerculesBeetle", "BeeCloak", "EyeoftheGolem",
		"HoneyBalloon", "BlueHorseshoeBalloon", "WhiteHorseshoeBalloon", "YellowHorseshoeBalloon", "FrozenTurtleShell",
		"PanicNecklace", "RifleScope", "DestroyerEmblem", "MagicQuiver", "MagmaStone", "FireGauntlet", "BeeWings",
		"SweetheartNecklace", "FlurryBoots", "DTownsWings", "WillsWings", "CrownosWings", "CenxsWings", "MagicCuffs",
		"AnkhCharm", "AnkhShield", "FartinaJar", "TatteredFairyWings", "SpookyWings", "NecromanticScroll", "SniperScope",
		"FrostsparkBoots", "FartInABalloon", "PapyrusScarab", "CelestialStone", "Hoverboard", "FestiveWings",
		"CelestialMagnet", "CelestialEmblem", "CelestialCuffs", "BeetleWings", "FrogLeg", "FinWings", "FishronWings",
		"MothronWings", "SummonerEmblem", "PutridScent", "FleshKnuckles", "RoyalGel", "EoCShield", "CelestialShell",
		"SailfishBoots", "TsunamiInABottle", "SharkToothNecklace", "BrainOfConfusion", "WormScarf", "BalloonPufferfish",
		"BejeweledValkyrieWing", "SharkronBalloon", "BoneGlove", "BalloonHorseshoeFart", "BalloonHorseshoeHoney",
		"BalloonHorseshoeSharkron", "RedString", "OrangeString", "YellowString", "LimeString", "GreenString", "TealString",
		"CyanString", "SkyBlueString", "BlueString", "PurpleString", "VioletString", "PinkString", "BrownString",
		"WhiteString", "RainbowString", "BlackString", "BlackCounterweight", "BlueCounterweight", "GreenCounterweight",
		"PurpleCounterweight", "RedCounterweight", "YellowCounterweight", "HiveBackpack", "YoYoGlove", "SporeSac",
		"ShinyStone", "YoyoBag", "WingsSolar", "WingsVortex", "WingsNebula", "WingsStardust", "Yoraiz0rWings", "JimsWings",
		"SkiphsWings", "LokisWings", "PocketMirror", "ApprenticeScarf", "SquireShield", "HuntressBuckler", "MonkBelt",
		"BetsyWings", "ArkhalisWings", "LeinforsWings", "AmphibianBoots", "ArcaneFlower", "BerserkerGlove", "FairyBoots",
		"FrogFlipper", "FrogGear", "FrogWebbing", "FrozenShield", "HeroShield", "MagnetFlower", "ManaCloak", "MoltenQuiver",
		"ReconScope", "StalkersQuiver", "StingerNecklace", "SandBoots", "GhostarsWings", "SafemanWings",
		"FoodBarbarianWings", "GroxTheGreatWings", "RainbowWings", "HellfireTreads", "LongRainbowTrailWings",
		"CreativeWings", "VolatileGelatin", "EmpressFlightBooster", "TerrasparkBoots", "BoneHelm", "Magiluminescence",
		"HorseshoeBundle", "ReflectiveShades", "DeadCellsRamRune", "MagicString", "MagicYoyoBag", "StressBall",
		"StrungCounterweight", "ChickenBonesWings", "ChippysWings", "HeroicisWings", "KazzymodusWings", "LunasWings",
		"SilverBracer", "SnakeBand", "MobiusStrip", "WickedArmlet", "SharpBarb", "OuroborosRing", "TwilightGrasp",
		"PoisonBarb", "HarpyCharm", "SnappingStone", "AmmoCycler4", "AmmoCyclerFullInv", "TimerCrit", "HeavySling",
		"ScoutSling", "TemplarSling", "RoyalGuardHarness", "Pyroclast", "ArmletOfRuin", "SeraphNecklace", "PhoenixQuiver",
		"WickedClaws", "SilverShield", "SweetBarb", "CatalystBand", "DruidicSerpentCloak", "CrossedHeartNecklace",
		"RestorationShield", "MysticArtsSash", "AmmoCyclerRandom", "AmmoCyclerNoCycle",
		};
	}
}
