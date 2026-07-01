using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using CreatureManager;
using ServerSync;
using HarmonyLib;
using ItemManager;
using LocalizationManager;




namespace FerretStick
{
	[BepInPlugin(ModGUID, ModName, ModVersion)]
	public class FerretStick : BaseUnityPlugin
	{
		private const string ModName = "FerretStick";
		private const string ModVersion = "2.0.7";
		private const string ModGUID = "org.bepinex.plugins.ferretstick";

		private static readonly ConfigSync configSync = new(ModName) { DisplayName = ModName, CurrentVersion = ModVersion, MinimumRequiredVersion = ModVersion };

		private static ConfigEntry<Toggle> serverConfigLocked = null!;




        private ConfigEntry<T> config<T>(string group, string name, T value, ConfigDescription description, bool synchronizedSetting = true)
		{
			ConfigEntry<T> configEntry = Config.Bind(group, name, value, description);

			SyncedConfigEntry<T> syncedConfigEntry = configSync.AddConfigEntry(configEntry);
			syncedConfigEntry.SynchronizedConfig = synchronizedSetting;

			return configEntry;
		}

		private ConfigEntry<T> config<T>(string group, string name, T value, string description, bool synchronizedSetting = true) => config(group, name, value, new ConfigDescription(description), synchronizedSetting);

		private enum Toggle
		{
			On = 1,
			Off = 0
		}


		public void Awake()
		{
            Localizer.Load();

		    GameObject Ferretstick_Pro = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "Ferretstick_Pro");
            GameObject fx_ferret_death = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "fx_ferret_death");
            GameObject sfx_ferret_alerted = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_alerted");
            GameObject sfx_ferret_death = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_death");
            GameObject sfx_ferret_footstep_run = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_footstep_run");
            GameObject sfx_ferret_idle = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_idle");
            GameObject sfx_ferret_squeek = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_squeek");
            GameObject sfx_ferretstick_use = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferretstick_use");
            GameObject vfx_ferret_hearts = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "vfx_ferret_hearts");
            GameObject vfx_ferret_hit = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "vfx_ferret_hit");
            GameObject GB_Ferret_Spawn = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Ferret_Spawn");
            GameObject GB_Sable_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Sable_Ferret");
            GameObject GB_Champagne_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Champagne_Ferret");
            GameObject GB_Chocolate_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Chocolate_Ferret");
            GameObject GB_Albino_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Albino_Ferret");
            GameObject GB_Silver_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Silver_Ferret");
            GameObject GB_Milkmouth_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Milkmouth_Ferret");
            GameObject GB_Mistic_Ferret = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "GB_Mistic_Ferret");
            GameObject Ferret_AttackRoll = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "Ferret_AttackRoll");
            GameObject Ferret_Stink_Attack = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "Ferret_Stink_Attack");
            GameObject vfx_ferret_stink_attack = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "vfx_ferret_stink_attack");
            GameObject sfx_ferret_stink_attack = ItemManager.PrefabManager.RegisterPrefab("ferretstick", "sfx_ferret_stink_attack");

            Item GB_FerretStick = new("ferretstick", "GB_FerretStick");
            GB_FerretStick.Crafting.Add(CraftingTable.Workbench, 2);
            GB_FerretStick.RequiredItems.Add("Honey", 8);
            GB_FerretStick.RequiredItems.Add("Wisp", 2);
            GB_FerretStick.RequiredItems.Add("YggdrasilWood", 2);
            GB_FerretStick.RequiredUpgradeItems.Add("Honey", 6);
            GB_FerretStick.RequiredUpgradeItems.Add("Wisp", 1);
            GB_FerretStick.RequiredUpgradeItems.Add("YggdrasilWood", 2);
            GB_FerretStick.Configurable = Configurability.Full;
            GB_FerretStick.CraftAmount = 1;

            Creature GB_Wild_Albino_Ferret = new("ferretstick", "GB_Wild_Albino_Ferret")         
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Albino_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Albino_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Champagne_Ferret = new("ferretstick", "GB_Wild_Champagne_Ferret")        
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Champagne_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Champagne_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Chocolate_Ferret = new("ferretstick", "GB_Wild_Chocolate_Ferret")        
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Chocolate_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Chocolate_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Sable_Ferret = new("ferretstick", "GB_Wild_Sable_Ferret")          
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Sable_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Sable_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Milkmouth_Ferret = new("ferretstick", "GB_Wild_Milkmouth_Ferret")
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Milkmouth_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Milkmouth_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Silver_Ferret = new("ferretstick", "GB_Wild_Silver_Ferret")
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Silver_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Silver_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Creature GB_Wild_Mistic_Ferret = new("ferretstick", "GB_Wild_Mistic_Ferret")
            {
                Biome = Heightmap.Biome.None,
                CanSpawn = true,
                SpawnChance = 100,
                GroupSize = new Range(1, 2),
                Maximum = 1
            };
            GB_Wild_Mistic_Ferret.Drops["BoneFragments"].Amount = new Range(1, 2);
            GB_Wild_Mistic_Ferret.Drops["BoneFragments"].DropChance = 50f;

            Assembly assembly = Assembly.GetExecutingAssembly();
             Harmony harmony = new(ModGUID);
             harmony.PatchAll(assembly);

            }
		}

	}
