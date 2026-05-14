using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001452 RID: 5202
	internal static class InstancingUtil
	{
		// Token: 0x06007642 RID: 30274 RVA: 0x00299F50 File Offset: 0x00298150
		public static float MB(int bytes)
		{
			return (float)Math.Round((double)((float)(bytes / 100000) / 10f), 1);
		}

		// Token: 0x06007643 RID: 30275 RVA: 0x00299F68 File Offset: 0x00298168
		public static StringBuilder MemoryUsage(this StringBuilder builder, string name, ComputeBuffer buffer)
		{
			builder.AppendLine(string.Format("[ComputeBuffer] {0} {1} | {2}MB", name, buffer.count, InstancingUtil.MB(buffer.count * buffer.stride)));
			return builder;
		}

		// Token: 0x06007644 RID: 30276 RVA: 0x00299FA0 File Offset: 0x002981A0
		public static StringBuilder MemoryUsage(this StringBuilder builder, string name, GraphicsBuffer buffer)
		{
			builder.AppendLine(string.Format("[ComputeBuffer] {0} {1} | {2}MB", name, buffer.count, InstancingUtil.MB(buffer.count * buffer.stride)));
			return builder;
		}

		// Token: 0x06007645 RID: 30277 RVA: 0x00299FD8 File Offset: 0x002981D8
		public static StringBuilder MemoryUsage<[IsUnmanaged] T>(this StringBuilder builder, string name, NativeArray<T> array, int count = -1) where T : struct, ValueType
		{
			int num = Marshal.SizeOf<T>();
			builder.AppendLine(string.Format("[NativeArray] {0}{1} Capacity: {2} | {3}MB", new object[]
			{
				name,
				(count >= 0) ? (" Count: " + count.ToString()) : "",
				array.Length,
				InstancingUtil.MB(array.Length * num)
			}));
			return builder;
		}

		// Token: 0x06007646 RID: 30278 RVA: 0x0029A04C File Offset: 0x0029824C
		public static StringBuilder MemoryUsage<T>(this StringBuilder builder, string name, ICollection<T> array)
		{
			Type left = array.GetType().IsGenericType ? array.GetType() : array.GetType().GetGenericTypeDefinition();
			string arg = "Collection";
			if (left == typeof(Dictionary<, >))
			{
				arg = "Dictionary";
			}
			else if (left == typeof(List<>))
			{
				arg = "List";
			}
			else if (left == typeof(HashSet<>))
			{
				arg = "HashSet";
			}
			else if (left == typeof(Array))
			{
				arg = "Array";
			}
			int count = array.Count;
			builder.AppendLine(string.Format("[{0}] {1} Size: {2}", arg, name, count));
			return builder;
		}

		// Token: 0x06007647 RID: 30279 RVA: 0x0029A108 File Offset: 0x00298308
		public static int GetIterationCount(int count, int threads)
		{
			return count / threads + ((count % threads == 0) ? 0 : 1);
		}

		// Token: 0x04006FC6 RID: 28614
		public static readonly int PositionBufferProperty = Shader.PropertyToID("_PositionBuffer");

		// Token: 0x04006FC7 RID: 28615
		public static readonly int RenderBufferProperty = Shader.PropertyToID("_PostCullBuffer");

		// Token: 0x04006FC8 RID: 28616
		public static readonly int IndirectExtraArgProperty = Shader.PropertyToID("_IndirectExtraArgsBuffer");

		// Token: 0x04006FC9 RID: 28617
		public static readonly int Param_MeshOverrideBuffer = Shader.PropertyToID("_MeshOverrideBuffer");

		// Token: 0x04006FCA RID: 28618
		public static readonly int Param_RenderSliceIndexes = Shader.PropertyToID("_RenderSliceIndexes");

		// Token: 0x04006FCB RID: 28619
		public static readonly int DrawCallIndexProperty = Shader.PropertyToID("_DrawCallIndex");

		// Token: 0x04006FCC RID: 28620
		public static readonly int Param_RendererIndex = Shader.PropertyToID("_RendererIndex");

		// Token: 0x04006FCD RID: 28621
		public static readonly int Param_Verticies = Shader.PropertyToID("_Verticies");

		// Token: 0x04006FCE RID: 28622
		public static readonly int Param_Triangles = Shader.PropertyToID("_Triangles");

		// Token: 0x04006FCF RID: 28623
		public static readonly GlobalKeyword Keyword_Rust_Procedural_Rendering = GlobalKeyword.Create("RUST_PROCEDURAL_INSTANCING");

		// Token: 0x04006FD0 RID: 28624
		public const int CullingGPUThreads = 1024;
	}
}
