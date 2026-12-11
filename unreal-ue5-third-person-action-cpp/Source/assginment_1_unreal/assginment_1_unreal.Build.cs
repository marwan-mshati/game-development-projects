// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class assginment_1_unreal : ModuleRules
{
	public assginment_1_unreal(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "EnhancedInput" });
	}
}
