using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.NativeMeshSimplification
{
	// Token: 0x020015E4 RID: 5604
	public class NativeMeshSimplifier : IDisposable
	{
		// Token: 0x06007C84 RID: 31876 RVA: 0x002BFFCC File Offset: 0x002BE1CC
		public NativeMeshSimplifier()
		{
			this._vertices = new NativeList<NativeMeshSimplifier.Vertex>(Allocator.Persistent);
			this._triangles = new NativeList<NativeMeshSimplifier.Triangle>(Allocator.Persistent);
			this._refs = new NativeList<NativeMeshSimplifier.Ref>(Allocator.Persistent);
		}

		// Token: 0x06007C85 RID: 31877 RVA: 0x002C0008 File Offset: 0x002BE208
		public void Dispose()
		{
			this._vertices.Dispose();
			this._triangles.Dispose();
			this._refs.Dispose();
		}

		// Token: 0x06007C86 RID: 31878 RVA: 0x002C002C File Offset: 0x002BE22C
		public JobHandle ScheduleMeshSimplify(float reductionModifier, NativeList<float3> verticesIn, NativeList<int> indicesIn, NativeList<float3> verticesOut, NativeList<int> indicesOut, JobHandle inputDeps)
		{
			inputDeps = new PopulateArraysJob
			{
				VerticesIn = verticesIn,
				VerticesOut = this._vertices,
				IndicesIn = indicesIn,
				TrianglesOut = this._triangles
			}.Schedule(inputDeps);
			inputDeps = new SimplifyMeshJob
			{
				MaxIterations = 128,
				Aggressiveness = 7,
				ReductionTarget = reductionModifier,
				Vertices = this._vertices,
				Triangles = this._triangles,
				Refs = this._refs
			}.Schedule(inputDeps);
			inputDeps = new CopyBackJob
			{
				DstVertices = verticesOut,
				DstIndices = indicesOut,
				SrcVertices = this._vertices,
				SrcTriangles = this._triangles
			}.Schedule(inputDeps);
			return inputDeps;
		}

		// Token: 0x04007783 RID: 30595
		private NativeList<NativeMeshSimplifier.Vertex> _vertices;

		// Token: 0x04007784 RID: 30596
		private NativeList<NativeMeshSimplifier.Triangle> _triangles;

		// Token: 0x04007785 RID: 30597
		private NativeList<NativeMeshSimplifier.Ref> _refs;

		// Token: 0x020015E5 RID: 5605
		internal struct Triangle
		{
			// Token: 0x04007786 RID: 30598
			public int3 vIndex;

			// Token: 0x04007787 RID: 30599
			public float3 n;

			// Token: 0x04007788 RID: 30600
			public float4 err;

			// Token: 0x04007789 RID: 30601
			public bool deleted;

			// Token: 0x0400778A RID: 30602
			public bool dirty;
		}

		// Token: 0x020015E6 RID: 5606
		internal struct Vertex
		{
			// Token: 0x0400778B RID: 30603
			public float3 p;

			// Token: 0x0400778C RID: 30604
			public NativeMeshSimplifier.SymmetricMatrix q;

			// Token: 0x0400778D RID: 30605
			public int tStart;

			// Token: 0x0400778E RID: 30606
			public int tCount;

			// Token: 0x0400778F RID: 30607
			public bool border;
		}

		// Token: 0x020015E7 RID: 5607
		internal struct Ref
		{
			// Token: 0x04007790 RID: 30608
			public int tId;

			// Token: 0x04007791 RID: 30609
			public int tVertex;
		}

		// Token: 0x020015E8 RID: 5608
		internal struct SymmetricMatrix
		{
			// Token: 0x06007C87 RID: 31879 RVA: 0x002C010C File Offset: 0x002BE30C
			private unsafe SymmetricMatrix(float m11, float m12, float m13, float m14, float m22, float m23, float m24, float m33, float m34, float m44)
			{
				this.m.FixedElementField = m11;
				*(ref this.m.FixedElementField + 4) = m12;
				*(ref this.m.FixedElementField + (IntPtr)2 * 4) = m13;
				*(ref this.m.FixedElementField + (IntPtr)3 * 4) = m14;
				*(ref this.m.FixedElementField + (IntPtr)4 * 4) = m22;
				*(ref this.m.FixedElementField + (IntPtr)5 * 4) = m23;
				*(ref this.m.FixedElementField + (IntPtr)6 * 4) = m24;
				*(ref this.m.FixedElementField + (IntPtr)7 * 4) = m33;
				*(ref this.m.FixedElementField + (IntPtr)8 * 4) = m34;
				*(ref this.m.FixedElementField + (IntPtr)9 * 4) = m44;
			}

			// Token: 0x06007C88 RID: 31880 RVA: 0x002C01D0 File Offset: 0x002BE3D0
			public static NativeMeshSimplifier.SymmetricMatrix Plane(float a, float b, float c, float d)
			{
				NativeMeshSimplifier.SymmetricMatrix result = default(NativeMeshSimplifier.SymmetricMatrix);
				result[0] = a * a;
				result[1] = a * b;
				result[2] = a * c;
				result[3] = a * d;
				result[4] = b * b;
				result[5] = b * c;
				result[6] = b * d;
				result[7] = c * c;
				result[8] = c * d;
				result[9] = d * d;
				return result;
			}

			// Token: 0x06007C89 RID: 31881 RVA: 0x002C0258 File Offset: 0x002BE458
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe float Det(int a11, int a12, int a13, int a21, int a22, int a23, int a31, int a32, int a33)
			{
				return math.determinant(new float3x3(*(ref this.m.FixedElementField + (IntPtr)a11 * 4), *(ref this.m.FixedElementField + (IntPtr)a12 * 4), *(ref this.m.FixedElementField + (IntPtr)a13 * 4), *(ref this.m.FixedElementField + (IntPtr)a21 * 4), *(ref this.m.FixedElementField + (IntPtr)a22 * 4), *(ref this.m.FixedElementField + (IntPtr)a23 * 4), *(ref this.m.FixedElementField + (IntPtr)a31 * 4), *(ref this.m.FixedElementField + (IntPtr)a32 * 4), *(ref this.m.FixedElementField + (IntPtr)a33 * 4)));
			}

			// Token: 0x06007C8A RID: 31882 RVA: 0x002C0310 File Offset: 0x002BE510
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public static NativeMeshSimplifier.SymmetricMatrix operator +(NativeMeshSimplifier.SymmetricMatrix m, NativeMeshSimplifier.SymmetricMatrix n)
			{
				return new NativeMeshSimplifier.SymmetricMatrix(m[0] + n[0], m[1] + n[1], m[2] + n[2], m[3] + n[3], m[4] + n[4], m[5] + n[5], m[6] + n[6], m[7] + n[7], m[8] + n[8], m[9] + n[9]);
			}

			// Token: 0x17000A48 RID: 2632
			public unsafe float this[int i]
			{
				get
				{
					return *(ref this.m.FixedElementField + (IntPtr)i * 4);
				}
				set
				{
					*(ref this.m.FixedElementField + (IntPtr)i * 4) = value;
				}
			}

			// Token: 0x06007C8D RID: 31885 RVA: 0x002C03F8 File Offset: 0x002BE5F8
			[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
			private void ArrayBoundsCheck(int i)
			{
				if (i < 0 || i > 9)
				{
					throw new IndexOutOfRangeException();
				}
			}

			// Token: 0x04007792 RID: 30610
			[FixedBuffer(typeof(float), 10)]
			private NativeMeshSimplifier.SymmetricMatrix.<m>e__FixedBuffer m;

			// Token: 0x020015E9 RID: 5609
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 40)]
			public struct <m>e__FixedBuffer
			{
				// Token: 0x04007793 RID: 30611
				public float FixedElementField;
			}
		}
	}
}
