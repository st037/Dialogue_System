// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Dialogue_System : ModuleRules
{
	public Dialogue_System(ReadOnlyTargetRules Target) : base(Target)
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
			"Dialogue_System",
			"Dialogue_System/Variant_Platforming",
			"Dialogue_System/Variant_Platforming/Animation",
			"Dialogue_System/Variant_Combat",
			"Dialogue_System/Variant_Combat/AI",
			"Dialogue_System/Variant_Combat/Animation",
			"Dialogue_System/Variant_Combat/Gameplay",
			"Dialogue_System/Variant_Combat/Interfaces",
			"Dialogue_System/Variant_Combat/UI",
			"Dialogue_System/Variant_SideScrolling",
			"Dialogue_System/Variant_SideScrolling/AI",
			"Dialogue_System/Variant_SideScrolling/Gameplay",
			"Dialogue_System/Variant_SideScrolling/Interfaces",
			"Dialogue_System/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
