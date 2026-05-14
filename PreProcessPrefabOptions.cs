using System;

// Token: 0x02000B19 RID: 2841
public struct PreProcessPrefabOptions
{
	// Token: 0x0600562E RID: 22062 RVA: 0x001E964C File Offset: 0x001E784C
	static PreProcessPrefabOptions()
	{
		global::PreProcessPrefabOptions.Default_NoResetPosition = global::PreProcessPrefabOptions.Default;
		global::PreProcessPrefabOptions.Default_NoResetPosition.ResetLocalTransform = false;
	}

	// Token: 0x0400446E RID: 17518
	public static readonly global::PreProcessPrefabOptions Default = new global::PreProcessPrefabOptions
	{
		ResetLocalTransform = true,
		StripComponents = true,
		StripEmptyChildren = true,
		PreProcess = true,
		PostProcess = true,
		UpdateMeshCooking = true,
		DisableInstancingOnParticleSystems = true
	};

	// Token: 0x0400446F RID: 17519
	public static readonly global::PreProcessPrefabOptions Default_NoResetPosition;

	// Token: 0x04004470 RID: 17520
	public static readonly global::PreProcessPrefabOptions AssetSceneBundling = new global::PreProcessPrefabOptions
	{
		ResetLocalTransform = true,
		StripComponents = true,
		StripEmptyChildren = true,
		PreProcess = true,
		PostProcess = false,
		UpdateMeshCooking = true,
		DisableInstancingOnParticleSystems = true
	};

	// Token: 0x04004471 RID: 17521
	public static readonly global::PreProcessPrefabOptions AssetSceneRuntime = new global::PreProcessPrefabOptions
	{
		ResetLocalTransform = false,
		StripComponents = false,
		StripEmptyChildren = false,
		PreProcess = true,
		PostProcess = true,
		UpdateMeshCooking = false,
		DisableInstancingOnParticleSystems = true
	};

	// Token: 0x04004472 RID: 17522
	public bool ResetLocalTransform;

	// Token: 0x04004473 RID: 17523
	public bool StripComponents;

	// Token: 0x04004474 RID: 17524
	public bool StripEmptyChildren;

	// Token: 0x04004475 RID: 17525
	public bool PreProcess;

	// Token: 0x04004476 RID: 17526
	public bool PostProcess;

	// Token: 0x04004477 RID: 17527
	public bool UpdateMeshCooking;

	// Token: 0x04004478 RID: 17528
	public bool DisableInstancingOnParticleSystems;
}
