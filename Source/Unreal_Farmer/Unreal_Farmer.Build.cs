// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Unreal_Farmer : ModuleRules
{
	public Unreal_Farmer(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Unreal_Farmer",
			"Unreal_Farmer/Variant_Platforming",
			"Unreal_Farmer/Variant_Platforming/Animation",
			"Unreal_Farmer/Variant_Combat",
			"Unreal_Farmer/Variant_Combat/AI",
			"Unreal_Farmer/Variant_Combat/Animation",
			"Unreal_Farmer/Variant_Combat/Gameplay",
			"Unreal_Farmer/Variant_Combat/Interfaces",
			"Unreal_Farmer/Variant_Combat/UI",
			"Unreal_Farmer/Variant_SideScrolling",
			"Unreal_Farmer/Variant_SideScrolling/AI",
			"Unreal_Farmer/Variant_SideScrolling/Gameplay",
			"Unreal_Farmer/Variant_SideScrolling/Interfaces",
			"Unreal_Farmer/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
