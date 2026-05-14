using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000F02 RID: 3842
public class InstancedScheduler : SingletonComponent<global::InstancedScheduler>
{
	// Token: 0x04005548 RID: 21832
	public ComputeShader CullShader;

	// Token: 0x04005549 RID: 21833
	public ComputeShader SimplePostCullShader;

	// Token: 0x0400554A RID: 21834
	public ComputeShader ClearBufferShader;

	// Token: 0x0400554B RID: 21835
	public ComputeShader WriteIndirectArgsShader;

	// Token: 0x0400554C RID: 21836
	public ComputeShader CopyMeshShader;

	// Token: 0x0400554D RID: 21837
	public global::ConstructionSkin_ColourLookup ContainerColorLookup;

	// Token: 0x0400554E RID: 21838
	public List<global::BuildingGrade> coloredSkins;
}
