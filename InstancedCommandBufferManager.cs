using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001466 RID: 5222
	public class InstancedCommandBufferManager
	{
		// Token: 0x060076C5 RID: 30405 RVA: 0x0029C63C File Offset: 0x0029A83C
		public void OnCameraEnabled(Camera camera)
		{
		}

		// Token: 0x060076C6 RID: 30406 RVA: 0x0029C640 File Offset: 0x0029A840
		public void OnCameraDisabled(Camera camera)
		{
		}

		// Token: 0x060076C7 RID: 30407 RVA: 0x0029C644 File Offset: 0x0029A844
		public void UpdateCameraHook()
		{
		}

		// Token: 0x0400704E RID: 28750
		private CommandBuffer normalCommandBuffer;

		// Token: 0x0400704F RID: 28751
		private CommandBuffer shadowCommandBuffer;
	}
}
