using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200144B RID: 5195
	public static class ComputeBufferEx
	{
		// Token: 0x0600761E RID: 30238 RVA: 0x002997FC File Offset: 0x002979FC
		public static void SetBuffer<[IsUnmanaged] T>(this ComputeShader shader, int kernel, int name, GPUBuffer<T> buffer) where T : struct, ValueType
		{
			shader.SetBuffer(kernel, name, buffer.Buffer);
		}
	}
}
