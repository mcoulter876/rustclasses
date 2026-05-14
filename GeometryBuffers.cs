using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001454 RID: 5204
	public class GeometryBuffers
	{
		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x0600764D RID: 30285 RVA: 0x0029A244 File Offset: 0x00298444
		// (set) Token: 0x0600764E RID: 30286 RVA: 0x0029A24C File Offset: 0x0029844C
		public bool IsDirty { get; set; }

		// Token: 0x06007650 RID: 30288 RVA: 0x0029A26C File Offset: 0x0029846C
		public void Initialize(int meshCopyMode)
		{
			this._meshCopyMode = meshCopyMode;
			this.AllocateNativeMemory();
			this.ResetStreamPosition();
		}

		// Token: 0x06007651 RID: 30289 RVA: 0x0029A284 File Offset: 0x00298484
		private void ResetStreamPosition()
		{
			this.TriangleIndex = 0;
			this.VertexIndex = 0;
		}

		// Token: 0x06007652 RID: 30290 RVA: 0x0029A294 File Offset: 0x00298494
		public void Destroy()
		{
			this.FreeNativeMemory();
			this._meshes.Clear();
		}

		// Token: 0x06007653 RID: 30291 RVA: 0x0029A2A8 File Offset: 0x002984A8
		private void AllocateNativeMemory()
		{
			this.VertexBuffer = new GPUBuffer<GeometryBuffers.VertexData>(800000, GPUBuffer.Target.Structured);
			this.TriangleBuffer = new GPUBuffer<int>(3000000, GPUBuffer.Target.Structured);
		}

		// Token: 0x06007654 RID: 30292 RVA: 0x0029A2CC File Offset: 0x002984CC
		private void FreeNativeMemory()
		{
			GPUBuffer<GeometryBuffers.VertexData> vertexBuffer = this.VertexBuffer;
			if (vertexBuffer != null)
			{
				vertexBuffer.Dispose();
			}
			this.VertexBuffer = null;
			GPUBuffer<int> triangleBuffer = this.TriangleBuffer;
			if (triangleBuffer != null)
			{
				triangleBuffer.Dispose();
			}
			this.TriangleBuffer = null;
		}

		// Token: 0x06007655 RID: 30293 RVA: 0x0029A300 File Offset: 0x00298500
		public MultidrawMeshInfo[] CopyMesh(Mesh mesh)
		{
			MultidrawMeshInfo[] array;
			if (this._meshes.TryGetValue(mesh, out array))
			{
				return array;
			}
			array = this.CalculateSubmeshInfo(mesh);
			this._meshes.Add(mesh, array);
			if (this._meshCopyMode == 0)
			{
				this.CopyMeshViaCPU(mesh);
			}
			else
			{
				this.CopyMeshViaShader(mesh);
			}
			this.IsDirty = true;
			return array;
		}

		// Token: 0x06007656 RID: 30294 RVA: 0x0029A354 File Offset: 0x00298554
		private void CopyMeshViaShader(Mesh mesh)
		{
			mesh.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
			mesh.indexBufferTarget |= GraphicsBuffer.Target.Raw;
			int index = 0;
			GraphicsBuffer vertexBuffer = mesh.GetVertexBuffer(index);
			GraphicsBuffer indexBuffer = mesh.GetIndexBuffer();
			ComputeShader copyMeshShader = SingletonComponent<global::InstancedScheduler>.Instance.CopyMeshShader;
			int kernelIndex = copyMeshShader.FindKernel("CopyMeshKernel");
			int vertexCount = mesh.vertexCount;
			int num = 0;
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				num += (int)mesh.GetIndexCount(i);
			}
			copyMeshShader.SetInt("_Offset_Vertex", mesh.GetVertexAttributeOffset(VertexAttribute.Position));
			copyMeshShader.SetInt("_Offset_UV0", mesh.GetVertexAttributeOffset(VertexAttribute.TexCoord0));
			copyMeshShader.SetInt("_Offset_UV1", mesh.GetVertexAttributeOffset(VertexAttribute.TexCoord1));
			copyMeshShader.SetInt("_Offset_UV2", mesh.GetVertexAttributeOffset(VertexAttribute.TexCoord2));
			copyMeshShader.SetInt("_Offset_UV3", mesh.GetVertexAttributeOffset(VertexAttribute.TexCoord3));
			copyMeshShader.SetInt("_Offset_Normal", mesh.GetVertexAttributeOffset(VertexAttribute.Normal));
			copyMeshShader.SetInt("_Offset_Tangent", mesh.GetVertexAttributeOffset(VertexAttribute.Tangent));
			copyMeshShader.SetInt("_Offset_Color", mesh.GetVertexAttributeOffset(VertexAttribute.Color));
			copyMeshShader.SetBuffer(kernelIndex, "_Verts", mesh.GetVertexBuffer(index));
			copyMeshShader.SetBuffer(kernelIndex, "_Triangles", mesh.GetIndexBuffer());
			copyMeshShader.SetInt("_TriangleCount", num);
			copyMeshShader.SetInt("_VertexCount", vertexCount);
			copyMeshShader.SetInt("_VertexStride", mesh.GetVertexBufferStride(0));
			copyMeshShader.SetInt("_TriangleStride", (mesh.indexFormat == IndexFormat.UInt16) ? 2 : 4);
			copyMeshShader.SetInt("_OutputVertexIndex", this.VertexIndex);
			copyMeshShader.SetInt("_OutputTriangleIndex", this.TriangleIndex);
			copyMeshShader.SetBuffer(kernelIndex, "_Output", this.VertexBuffer.Buffer);
			copyMeshShader.SetBuffer(kernelIndex, "_OutputTriangles", this.TriangleBuffer.Buffer);
			this.VertexIndex += vertexCount;
			this.TriangleIndex += num;
			if (this.VertexBuffer.count < this.VertexIndex + 1 || this.TriangleBuffer.count < this.TriangleIndex + 1)
			{
				Debug.Log("Resizing multidraw geometry buffer");
				this.VertexBuffer.EnsureCapacity(this.VertexIndex + 1, true, 2f);
				this.TriangleBuffer.EnsureCapacity(this.TriangleIndex + 1, true, 2f);
				this.IsDirty = true;
			}
			int iterationCount = InstancingUtil.GetIterationCount(Mathf.Max(num, vertexCount), 1024);
			copyMeshShader.Dispatch(kernelIndex, iterationCount, 1, 1);
			vertexBuffer.Dispose();
			indexBuffer.Dispose();
		}

		// Token: 0x06007657 RID: 30295 RVA: 0x0029A5DC File Offset: 0x002987DC
		public void Rebuild()
		{
			this.ResetStreamPosition();
			foreach (Mesh mesh in this._meshes.Keys)
			{
				this.CopyMeshViaShader(mesh);
			}
		}

		// Token: 0x06007658 RID: 30296 RVA: 0x0029A63C File Offset: 0x0029883C
		private MultidrawMeshInfo[] CalculateSubmeshInfo(Mesh mesh)
		{
			MultidrawMeshInfo[] array = new MultidrawMeshInfo[mesh.subMeshCount];
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				SubMeshDescriptor subMesh = mesh.GetSubMesh(i);
				MultidrawMeshInfo multidrawMeshInfo = new MultidrawMeshInfo
				{
					IndexStart = this.TriangleIndex + subMesh.indexStart,
					VertexStart = this.VertexIndex + subMesh.baseVertex,
					VertexCount = subMesh.vertexCount
				};
				array[i] = multidrawMeshInfo;
			}
			return array;
		}

		// Token: 0x06007659 RID: 30297 RVA: 0x0029A6BC File Offset: 0x002988BC
		private void CopyMeshViaCPU(Mesh mesh)
		{
			global::MeshCache.Data data = global::MeshCache.Get(mesh);
			NativeArray<GeometryBuffers.VertexData> data2 = new NativeArray<GeometryBuffers.VertexData>(data.vertices.Length, Allocator.Temp, NativeArrayOptions.ClearMemory);
			for (int i = 0; i < data2.Length; i++)
			{
				GeometryBuffers.VertexData value = default(GeometryBuffers.VertexData);
				Vector3 vector = data.vertices[i];
				Vector2 vector2 = mesh.HasVertexAttribute(VertexAttribute.TexCoord0) ? data.uv[i] : Vector2.zero;
				Vector2 vector3 = mesh.HasVertexAttribute(VertexAttribute.TexCoord1) ? data.uv2[i] : Vector2.zero;
				Vector2 vector4 = mesh.HasVertexAttribute(VertexAttribute.TexCoord2) ? data.uv3[i] : Vector2.zero;
				Vector2 vector5 = mesh.HasVertexAttribute(VertexAttribute.TexCoord3) ? data.uv4[i] : Vector2.zero;
				Vector3 vector6 = mesh.HasVertexAttribute(VertexAttribute.Normal) ? data.normals[i] : Vector3.zero;
				Vector4 vector7 = mesh.HasVertexAttribute(VertexAttribute.Tangent) ? data.tangents[i] : Vector4.zero;
				Color32 color = mesh.HasVertexAttribute(VertexAttribute.Color) ? data.colors32[i] : new Color32(0, 0, 0, 0);
				value.Position = new float4(vector.x, vector.y, vector.z, 1f);
				value.UV01 = new float4(vector2.x, vector2.y, vector3.x, vector3.y);
				value.UV23 = new float4(vector4.x, vector4.y, vector5.x, vector5.y);
				value.Normal = new float4(vector6.x, vector6.y, vector6.z, 1f);
				value.Tangent = new float4(vector7.x, vector7.y, vector7.z, vector7.w);
				value.Color = new float4((float)color.r / 255f, (float)color.g / 255f, (float)color.b / 255f, (float)color.a / 255f);
				data2[i] = value;
			}
			this.VertexBuffer.EnsureCapacity(this.VertexIndex + data2.Length + 1, false, 2f);
			this.VertexBuffer.SetData(data2, 0, this.VertexIndex, data2.Length);
			this.VertexIndex += data2.Length;
			int[] triangles = data.triangles;
			this.TriangleBuffer.EnsureCapacity(this.TriangleIndex + triangles.Length + 1, false, 2f);
			this.TriangleBuffer.SetData(triangles, 0, this.TriangleIndex, triangles.Length);
			this.TriangleIndex += triangles.Length;
			data2.Dispose();
			this.IsDirty = true;
		}

		// Token: 0x0600765A RID: 30298 RVA: 0x0029A9A0 File Offset: 0x00298BA0
		public void PrintMemoryUsage(StringBuilder builder)
		{
			builder.AppendLine(string.Format("Vertex Buffer: {0} / {1}", this.VertexIndex, this.VertexBuffer.count));
			builder.AppendLine(string.Format("Triangle Buffer: {0} / {1}", this.TriangleIndex, this.TriangleBuffer.count));
			builder.AppendLine(string.Format("Meshes: {0}", this._meshes.Count));
		}

		// Token: 0x04006FD2 RID: 28626
		private int _meshCopyMode;

		// Token: 0x04006FD3 RID: 28627
		public GPUBuffer<GeometryBuffers.VertexData> VertexBuffer;

		// Token: 0x04006FD4 RID: 28628
		public GPUBuffer<int> TriangleBuffer;

		// Token: 0x04006FD5 RID: 28629
		private int VertexIndex;

		// Token: 0x04006FD6 RID: 28630
		private int TriangleIndex;

		// Token: 0x04006FD8 RID: 28632
		private Dictionary<Mesh, MultidrawMeshInfo[]> _meshes = new Dictionary<Mesh, MultidrawMeshInfo[]>();

		// Token: 0x02001455 RID: 5205
		[StructLayout(LayoutKind.Explicit, Size = 96)]
		public struct VertexData
		{
			// Token: 0x04006FD9 RID: 28633
			[FieldOffset(0)]
			public float4 Position;

			// Token: 0x04006FDA RID: 28634
			[FieldOffset(16)]
			public float4 UV01;

			// Token: 0x04006FDB RID: 28635
			[FieldOffset(32)]
			public float4 UV23;

			// Token: 0x04006FDC RID: 28636
			[FieldOffset(48)]
			public float4 Normal;

			// Token: 0x04006FDD RID: 28637
			[FieldOffset(64)]
			public float4 Tangent;

			// Token: 0x04006FDE RID: 28638
			[FieldOffset(80)]
			public float4 Color;
		}
	}
}
