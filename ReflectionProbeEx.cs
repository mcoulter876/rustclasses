using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000F13 RID: 3859
[ExecuteInEditMode]
public class ReflectionProbeEx : MonoBehaviour
{
	// Token: 0x06006614 RID: 26132 RVA: 0x0024AE20 File Offset: 0x00249020
	private void CreateMeshes()
	{
		if (this.blitMesh == null)
		{
			this.blitMesh = global::ReflectionProbeEx.CreateBlitMesh();
		}
		if (this.skyboxMesh == null)
		{
			this.skyboxMesh = global::ReflectionProbeEx.CreateSkyboxMesh();
		}
	}

	// Token: 0x06006615 RID: 26133 RVA: 0x0024AE54 File Offset: 0x00249054
	private void DestroyMeshes()
	{
		if (this.blitMesh != null)
		{
			UnityEngine.Object.DestroyImmediate(this.blitMesh);
			this.blitMesh = null;
		}
		if (this.skyboxMesh != null)
		{
			UnityEngine.Object.DestroyImmediate(this.skyboxMesh);
			this.skyboxMesh = null;
		}
	}

	// Token: 0x06006616 RID: 26134 RVA: 0x0024AEA4 File Offset: 0x002490A4
	private static Mesh CreateBlitMesh()
	{
		return new Mesh
		{
			vertices = new Vector3[]
			{
				new Vector3(-1f, -1f, 0f),
				new Vector3(-1f, 1f, 0f),
				new Vector3(1f, 1f, 0f),
				new Vector3(1f, -1f, 0f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			},
			triangles = new int[]
			{
				0,
				1,
				2,
				0,
				2,
				3
			}
		};
	}

	// Token: 0x06006617 RID: 26135 RVA: 0x0024AFAC File Offset: 0x002491AC
	private static global::ReflectionProbeEx.CubemapSkyboxVertex SubDivVert(global::ReflectionProbeEx.CubemapSkyboxVertex v1, global::ReflectionProbeEx.CubemapSkyboxVertex v2)
	{
		Vector3 a = new Vector3(v1.x, v1.y, v1.z);
		Vector3 b = new Vector3(v2.x, v2.y, v2.z);
		Vector3 vector = Vector3.Normalize(Vector3.Lerp(a, b, 0.5f));
		global::ReflectionProbeEx.CubemapSkyboxVertex result;
		result.x = (result.tu = vector.x);
		result.y = (result.tv = vector.y);
		result.z = (result.tw = vector.z);
		result.color = Color.white;
		return result;
	}

	// Token: 0x06006618 RID: 26136 RVA: 0x0024B04C File Offset: 0x0024924C
	private static void Subdivide(List<global::ReflectionProbeEx.CubemapSkyboxVertex> destArray, global::ReflectionProbeEx.CubemapSkyboxVertex v1, global::ReflectionProbeEx.CubemapSkyboxVertex v2, global::ReflectionProbeEx.CubemapSkyboxVertex v3)
	{
		global::ReflectionProbeEx.CubemapSkyboxVertex item = global::ReflectionProbeEx.SubDivVert(v1, v2);
		global::ReflectionProbeEx.CubemapSkyboxVertex item2 = global::ReflectionProbeEx.SubDivVert(v2, v3);
		global::ReflectionProbeEx.CubemapSkyboxVertex item3 = global::ReflectionProbeEx.SubDivVert(v1, v3);
		destArray.Add(v1);
		destArray.Add(item);
		destArray.Add(item3);
		destArray.Add(item);
		destArray.Add(v2);
		destArray.Add(item2);
		destArray.Add(item2);
		destArray.Add(item3);
		destArray.Add(item);
		destArray.Add(v3);
		destArray.Add(item3);
		destArray.Add(item2);
	}

	// Token: 0x06006619 RID: 26137 RVA: 0x0024B0C8 File Offset: 0x002492C8
	private static void SubdivideYOnly(List<global::ReflectionProbeEx.CubemapSkyboxVertex> destArray, global::ReflectionProbeEx.CubemapSkyboxVertex v1, global::ReflectionProbeEx.CubemapSkyboxVertex v2, global::ReflectionProbeEx.CubemapSkyboxVertex v3)
	{
		float num = Mathf.Abs(v2.y - v1.y);
		float num2 = Mathf.Abs(v2.y - v3.y);
		float num3 = Mathf.Abs(v3.y - v1.y);
		global::ReflectionProbeEx.CubemapSkyboxVertex cubemapSkyboxVertex;
		global::ReflectionProbeEx.CubemapSkyboxVertex cubemapSkyboxVertex2;
		global::ReflectionProbeEx.CubemapSkyboxVertex cubemapSkyboxVertex3;
		if (num < num2 && num < num3)
		{
			cubemapSkyboxVertex = v3;
			cubemapSkyboxVertex2 = v1;
			cubemapSkyboxVertex3 = v2;
		}
		else if (num2 < num && num2 < num3)
		{
			cubemapSkyboxVertex = v1;
			cubemapSkyboxVertex2 = v2;
			cubemapSkyboxVertex3 = v3;
		}
		else
		{
			cubemapSkyboxVertex = v2;
			cubemapSkyboxVertex2 = v3;
			cubemapSkyboxVertex3 = v1;
		}
		global::ReflectionProbeEx.CubemapSkyboxVertex cubemapSkyboxVertex4 = global::ReflectionProbeEx.SubDivVert(cubemapSkyboxVertex, cubemapSkyboxVertex2);
		global::ReflectionProbeEx.CubemapSkyboxVertex cubemapSkyboxVertex5 = global::ReflectionProbeEx.SubDivVert(cubemapSkyboxVertex, cubemapSkyboxVertex3);
		destArray.Add(cubemapSkyboxVertex);
		destArray.Add(cubemapSkyboxVertex4);
		destArray.Add(cubemapSkyboxVertex5);
		Vector3 vector = new Vector3(cubemapSkyboxVertex5.x - cubemapSkyboxVertex2.x, cubemapSkyboxVertex5.y - cubemapSkyboxVertex2.y, cubemapSkyboxVertex5.z - cubemapSkyboxVertex2.z);
		Vector3 vector2 = new Vector3(cubemapSkyboxVertex4.x - cubemapSkyboxVertex3.x, cubemapSkyboxVertex4.y - cubemapSkyboxVertex3.y, cubemapSkyboxVertex4.z - cubemapSkyboxVertex3.z);
		if (vector.x * vector.x + vector.y * vector.y + vector.z * vector.z > vector2.x * vector2.x + vector2.y * vector2.y + vector2.z * vector2.z)
		{
			destArray.Add(cubemapSkyboxVertex4);
			destArray.Add(cubemapSkyboxVertex2);
			destArray.Add(cubemapSkyboxVertex3);
			destArray.Add(cubemapSkyboxVertex5);
			destArray.Add(cubemapSkyboxVertex4);
			destArray.Add(cubemapSkyboxVertex3);
			return;
		}
		destArray.Add(cubemapSkyboxVertex5);
		destArray.Add(cubemapSkyboxVertex4);
		destArray.Add(cubemapSkyboxVertex2);
		destArray.Add(cubemapSkyboxVertex5);
		destArray.Add(cubemapSkyboxVertex2);
		destArray.Add(cubemapSkyboxVertex3);
	}

	// Token: 0x0600661A RID: 26138 RVA: 0x0024B290 File Offset: 0x00249490
	private static Mesh CreateSkyboxMesh()
	{
		List<global::ReflectionProbeEx.CubemapSkyboxVertex> list = new List<global::ReflectionProbeEx.CubemapSkyboxVertex>();
		for (int i = 0; i < 24; i++)
		{
			global::ReflectionProbeEx.CubemapSkyboxVertex item = default(global::ReflectionProbeEx.CubemapSkyboxVertex);
			Vector3 vector = Vector3.Normalize(new Vector3(global::ReflectionProbeEx.octaVerts[i * 3], global::ReflectionProbeEx.octaVerts[i * 3 + 1], global::ReflectionProbeEx.octaVerts[i * 3 + 2]));
			item.x = (item.tu = vector.x);
			item.y = (item.tv = vector.y);
			item.z = (item.tw = vector.z);
			item.color = Color.white;
			list.Add(item);
		}
		for (int j = 0; j < 3; j++)
		{
			List<global::ReflectionProbeEx.CubemapSkyboxVertex> list2 = new List<global::ReflectionProbeEx.CubemapSkyboxVertex>(list.Count);
			list2.AddRange(list);
			int count = list2.Count;
			list.Clear();
			list.Capacity = count * 4;
			for (int k = 0; k < count; k += 3)
			{
				global::ReflectionProbeEx.Subdivide(list, list2[k], list2[k + 1], list2[k + 2]);
			}
		}
		for (int l = 0; l < 2; l++)
		{
			List<global::ReflectionProbeEx.CubemapSkyboxVertex> list3 = new List<global::ReflectionProbeEx.CubemapSkyboxVertex>(list.Count);
			list3.AddRange(list);
			int count2 = list3.Count;
			float num = Mathf.Pow(0.5f, (float)l + 1f);
			list.Clear();
			list.Capacity = count2 * 4;
			for (int m = 0; m < count2; m += 3)
			{
				if (Mathf.Max(Mathf.Max(Mathf.Abs(list3[m].y), Mathf.Abs(list3[m + 1].y)), Mathf.Abs(list3[m + 2].y)) > num)
				{
					list.Add(list3[m]);
					list.Add(list3[m + 1]);
					list.Add(list3[m + 2]);
				}
				else
				{
					global::ReflectionProbeEx.SubdivideYOnly(list, list3[m], list3[m + 1], list3[m + 2]);
				}
			}
		}
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[list.Count];
		Vector2[] array2 = new Vector2[list.Count];
		int[] array3 = new int[list.Count];
		for (int n = 0; n < list.Count; n++)
		{
			array[n] = new Vector3(list[n].x, list[n].y, list[n].z);
			array2[n] = new Vector3(list[n].tu, list[n].tv);
			array3[n] = n;
		}
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.triangles = array3;
		return mesh;
	}

	// Token: 0x0600661B RID: 26139 RVA: 0x0024B598 File Offset: 0x00249798
	private bool InitializeCubemapFaceMatrices()
	{
		GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
		if (graphicsDeviceType != GraphicsDeviceType.Direct3D11)
		{
			switch (graphicsDeviceType)
			{
			case GraphicsDeviceType.Metal:
				this.platformCubemapFaceMatrices = global::ReflectionProbeEx.cubemapFaceMatricesD3D11;
				goto IL_75;
			case GraphicsDeviceType.OpenGLCore:
				this.platformCubemapFaceMatrices = global::ReflectionProbeEx.cubemapFaceMatrices;
				goto IL_75;
			case GraphicsDeviceType.Direct3D12:
				this.platformCubemapFaceMatrices = global::ReflectionProbeEx.cubemapFaceMatricesD3D11;
				goto IL_75;
			case GraphicsDeviceType.Vulkan:
				this.platformCubemapFaceMatrices = global::ReflectionProbeEx.cubemapFaceMatricesD3D11;
				goto IL_75;
			}
			this.platformCubemapFaceMatrices = null;
		}
		else
		{
			this.platformCubemapFaceMatrices = global::ReflectionProbeEx.cubemapFaceMatricesD3D11;
		}
		IL_75:
		if (this.platformCubemapFaceMatrices == null)
		{
			Debug.LogError("[ReflectionProbeEx] Initialization failed. No cubemap ortho basis defined for " + SystemInfo.graphicsDeviceType.ToString());
			return false;
		}
		return true;
	}

	// Token: 0x0600661C RID: 26140 RVA: 0x0024B648 File Offset: 0x00249848
	private int FastLog2(int value)
	{
		value |= value >> 1;
		value |= value >> 2;
		value |= value >> 4;
		value |= value >> 8;
		value |= value >> 16;
		return global::ReflectionProbeEx.tab32[(int)((uint)((long)value * 130329821L) >> 27)];
	}

	// Token: 0x0600661D RID: 26141 RVA: 0x0024B684 File Offset: 0x00249884
	private uint ReverseBits(uint bits)
	{
		bits = (bits << 16 | bits >> 16);
		bits = ((bits & 16711935U) << 8 | (bits & 4278255360U) >> 8);
		bits = ((bits & 252645135U) << 4 | (bits & 4042322160U) >> 4);
		bits = ((bits & 858993459U) << 2 | (bits & 3435973836U) >> 2);
		bits = ((bits & 1431655765U) << 1 | (bits & 2863311530U) >> 1);
		return bits;
	}

	// Token: 0x0600661E RID: 26142 RVA: 0x0024B6F4 File Offset: 0x002498F4
	private void SafeCreateMaterial(ref Material mat, Shader shader)
	{
		if (mat == null)
		{
			mat = new Material(shader);
		}
	}

	// Token: 0x0600661F RID: 26143 RVA: 0x0024B708 File Offset: 0x00249908
	private void SafeCreateMaterial(ref Material mat, string shaderName)
	{
		if (mat == null)
		{
			this.SafeCreateMaterial(ref mat, Shader.Find(shaderName));
		}
	}

	// Token: 0x06006620 RID: 26144 RVA: 0x0024B724 File Offset: 0x00249924
	private void SafeCreateCubeRT(ref RenderTexture rt, string name, int size, int depth, bool mips, TextureDimension dim, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Linear)
	{
		if (rt == null || !rt.IsCreated())
		{
			this.SafeDestroy<RenderTexture>(ref rt);
			rt = new RenderTexture(size, size, depth, format, readWrite)
			{
				hideFlags = HideFlags.DontSave
			};
			rt.name = name;
			rt.dimension = dim;
			if (dim == TextureDimension.Tex2DArray)
			{
				rt.volumeDepth = 6;
			}
			rt.useMipMap = mips;
			rt.autoGenerateMips = false;
			rt.filterMode = filter;
			rt.anisoLevel = 0;
			rt.Create();
		}
	}

	// Token: 0x06006621 RID: 26145 RVA: 0x0024B7AC File Offset: 0x002499AC
	private void SafeCreateCB(ref CommandBuffer cb, string name)
	{
		if (cb == null)
		{
			cb = new CommandBuffer();
			cb.name = name;
		}
	}

	// Token: 0x06006622 RID: 26146 RVA: 0x0024B7C4 File Offset: 0x002499C4
	private void SafeDestroy<T>(ref T obj) where T : UnityEngine.Object
	{
		if (obj != null)
		{
			UnityEngine.Object.DestroyImmediate(obj);
			obj = default(T);
		}
	}

	// Token: 0x06006623 RID: 26147 RVA: 0x0024B7F0 File Offset: 0x002499F0
	private void SafeDispose<T>(ref T obj) where T : IDisposable
	{
		if (obj != null)
		{
			obj.Dispose();
			obj = default(T);
		}
	}

	// Token: 0x0400557C RID: 21884
	public ReflectionProbeRefreshMode refreshMode = ReflectionProbeRefreshMode.EveryFrame;

	// Token: 0x0400557D RID: 21885
	public bool timeSlicing;

	// Token: 0x0400557E RID: 21886
	public int resolution = 128;

	// Token: 0x0400557F RID: 21887
	[global::InspectorName("HDR")]
	public bool hdr = true;

	// Token: 0x04005580 RID: 21888
	public float shadowDistance;

	// Token: 0x04005581 RID: 21889
	public ReflectionProbeClearFlags clearFlags = ReflectionProbeClearFlags.Skybox;

	// Token: 0x04005582 RID: 21890
	public Color background = new Color(0.192f, 0.301f, 0.474f);

	// Token: 0x04005583 RID: 21891
	public float nearClip = 0.3f;

	// Token: 0x04005584 RID: 21892
	public float farClip = 1000f;

	// Token: 0x04005585 RID: 21893
	public Transform attachToTarget;

	// Token: 0x04005586 RID: 21894
	public Light directionalLight;

	// Token: 0x04005587 RID: 21895
	public float textureMipBias = 2f;

	// Token: 0x04005588 RID: 21896
	public bool highPrecision;

	// Token: 0x04005589 RID: 21897
	public bool enableShadows;

	// Token: 0x0400558A RID: 21898
	public global::ReflectionProbeEx.ConvolutionQuality convolutionQuality;

	// Token: 0x0400558B RID: 21899
	public List<global::ReflectionProbeEx.RenderListEntry> staticRenderList = new List<global::ReflectionProbeEx.RenderListEntry>();

	// Token: 0x0400558C RID: 21900
	public Cubemap reflectionCubemap;

	// Token: 0x0400558D RID: 21901
	public float reflectionIntensity = 1f;

	// Token: 0x0400558E RID: 21902
	private Mesh blitMesh;

	// Token: 0x0400558F RID: 21903
	private Mesh skyboxMesh;

	// Token: 0x04005590 RID: 21904
	private static float[] octaVerts = new float[]
	{
		0f,
		1f,
		0f,
		0f,
		0f,
		-1f,
		1f,
		0f,
		0f,
		0f,
		1f,
		0f,
		1f,
		0f,
		0f,
		0f,
		0f,
		1f,
		0f,
		1f,
		0f,
		0f,
		0f,
		1f,
		-1f,
		0f,
		0f,
		0f,
		1f,
		0f,
		-1f,
		0f,
		0f,
		0f,
		0f,
		-1f,
		0f,
		-1f,
		0f,
		1f,
		0f,
		0f,
		0f,
		0f,
		-1f,
		0f,
		-1f,
		0f,
		0f,
		0f,
		1f,
		1f,
		0f,
		0f,
		0f,
		-1f,
		0f,
		-1f,
		0f,
		0f,
		0f,
		0f,
		1f,
		0f,
		-1f,
		0f,
		0f,
		0f,
		-1f,
		-1f,
		0f,
		0f
	};

	// Token: 0x04005591 RID: 21905
	private static readonly global::ReflectionProbeEx.CubemapFaceMatrices[] cubemapFaceMatrices = new global::ReflectionProbeEx.CubemapFaceMatrices[]
	{
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, -1f), new Vector3(0f, -1f, 0f), new Vector3(-1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, 1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, -1f, 0f), new Vector3(0f, 0f, -1f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(-1f, 0f, 0f), new Vector3(0f, -1f, 0f), new Vector3(0f, 0f, 1f))
	};

	// Token: 0x04005592 RID: 21906
	private static readonly global::ReflectionProbeEx.CubemapFaceMatrices[] cubemapFaceMatricesD3D11 = new global::ReflectionProbeEx.CubemapFaceMatrices[]
	{
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, -1f), new Vector3(0f, 1f, 0f), new Vector3(-1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, -1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, -1f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(-1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f))
	};

	// Token: 0x04005593 RID: 21907
	private static readonly global::ReflectionProbeEx.CubemapFaceMatrices[] shadowCubemapFaceMatrices = new global::ReflectionProbeEx.CubemapFaceMatrices[]
	{
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f), new Vector3(-1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(0f, 0f, -1f), new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, -1f, 0f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(1f, 0f, 0f), new Vector3(0f, -1f, 0f), new Vector3(0f, 0f, 1f)),
		new global::ReflectionProbeEx.CubemapFaceMatrices(new Vector3(-1f, 0f, 0f), new Vector3(0f, -1f, 0f), new Vector3(0f, 0f, -1f))
	};

	// Token: 0x04005594 RID: 21908
	private global::ReflectionProbeEx.CubemapFaceMatrices[] platformCubemapFaceMatrices;

	// Token: 0x04005595 RID: 21909
	private static readonly int[] tab32 = new int[]
	{
		0,
		9,
		1,
		10,
		13,
		21,
		2,
		29,
		11,
		14,
		16,
		18,
		22,
		25,
		3,
		30,
		8,
		12,
		20,
		28,
		15,
		17,
		24,
		7,
		19,
		27,
		23,
		6,
		26,
		5,
		4,
		31
	};

	// Token: 0x02000F14 RID: 3860
	[Serializable]
	public enum ConvolutionQuality
	{
		// Token: 0x04005597 RID: 21911
		Lowest,
		// Token: 0x04005598 RID: 21912
		Low,
		// Token: 0x04005599 RID: 21913
		Medium,
		// Token: 0x0400559A RID: 21914
		High,
		// Token: 0x0400559B RID: 21915
		VeryHigh
	}

	// Token: 0x02000F15 RID: 3861
	[Serializable]
	public struct RenderListEntry
	{
		// Token: 0x06006626 RID: 26150 RVA: 0x0024BE04 File Offset: 0x0024A004
		public RenderListEntry(Renderer renderer, bool alwaysEnabled)
		{
			this.renderer = renderer;
			this.alwaysEnabled = alwaysEnabled;
		}

		// Token: 0x0400559C RID: 21916
		public Renderer renderer;

		// Token: 0x0400559D RID: 21917
		public bool alwaysEnabled;
	}

	// Token: 0x02000F16 RID: 3862
	private struct CubemapSkyboxVertex
	{
		// Token: 0x0400559E RID: 21918
		public float x;

		// Token: 0x0400559F RID: 21919
		public float y;

		// Token: 0x040055A0 RID: 21920
		public float z;

		// Token: 0x040055A1 RID: 21921
		public Color color;

		// Token: 0x040055A2 RID: 21922
		public float tu;

		// Token: 0x040055A3 RID: 21923
		public float tv;

		// Token: 0x040055A4 RID: 21924
		public float tw;
	}

	// Token: 0x02000F17 RID: 3863
	private struct CubemapFaceMatrices
	{
		// Token: 0x06006627 RID: 26151 RVA: 0x0024BE14 File Offset: 0x0024A014
		public CubemapFaceMatrices(Vector3 x, Vector3 y, Vector3 z)
		{
			this.worldToView = Matrix4x4.identity;
			this.worldToView[0, 0] = x[0];
			this.worldToView[0, 1] = x[1];
			this.worldToView[0, 2] = x[2];
			this.worldToView[1, 0] = y[0];
			this.worldToView[1, 1] = y[1];
			this.worldToView[1, 2] = y[2];
			this.worldToView[2, 0] = z[0];
			this.worldToView[2, 1] = z[1];
			this.worldToView[2, 2] = z[2];
			this.viewToWorld = this.worldToView.inverse;
		}

		// Token: 0x040055A5 RID: 21925
		public Matrix4x4 worldToView;

		// Token: 0x040055A6 RID: 21926
		public Matrix4x4 viewToWorld;
	}
}
