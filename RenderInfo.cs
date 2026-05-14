using System;
using System.Collections.Generic;
using System.IO;
using Facepunch.Utility;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Rendering;

namespace Facepunch.Unity
{
	// Token: 0x0200160B RID: 5643
	public static class RenderInfo
	{
		// Token: 0x06007DD1 RID: 32209 RVA: 0x002C56D4 File Offset: 0x002C38D4
		public static void GenerateReport()
		{
			Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
			List<RenderInfo.RendererInstance> list = new List<RenderInfo.RendererInstance>();
			Renderer[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RenderInfo.RendererInstance item = RenderInfo.RendererInstance.From(array2[i]);
				list.Add(item);
			}
			string text = string.Format(Application.dataPath + "/../RenderInfo-{0:yyyy-MM-dd_hh-mm-ss-tt}.txt", DateTime.Now);
			string contents = JsonConvert.SerializeObject(list, Formatting.Indented);
			File.WriteAllText(text, contents);
			string text2 = Application.streamingAssetsPath + "/RenderInfo.exe";
			string text3 = "\"" + text + "\"";
			Debug.Log("Launching " + text2 + " " + text3);
			Os.StartProcess(text2, text3);
		}

		// Token: 0x0200160C RID: 5644
		public struct RendererInstance
		{
			// Token: 0x06007DD2 RID: 32210 RVA: 0x002C5788 File Offset: 0x002C3988
			public static RenderInfo.RendererInstance From(Renderer renderer)
			{
				RenderInfo.RendererInstance result = default(RenderInfo.RendererInstance);
				result.IsVisible = renderer.isVisible;
				result.CastShadows = (renderer.shadowCastingMode > ShadowCastingMode.Off);
				result.RecieveShadows = renderer.receiveShadows;
				result.Enabled = (renderer.enabled && renderer.gameObject.activeInHierarchy);
				result.Size = renderer.bounds.size.magnitude;
				result.Distance = Vector3.Distance(renderer.bounds.center, Camera.main.transform.position);
				result.MaterialCount = renderer.sharedMaterials.Length;
				result.RenderType = renderer.GetType().Name;
				global::BaseEntity baseEntity = renderer.gameObject.ToBaseEntity(false);
				if (baseEntity)
				{
					result.EntityName = baseEntity.PrefabName;
					if (baseEntity.net != null)
					{
						result.EntityId = baseEntity.net.ID.Value;
					}
				}
				else
				{
					result.ObjectName = renderer.transform.GetRecursiveName("");
				}
				if (renderer is MeshRenderer)
				{
					result.BoneCount = 0;
					MeshFilter component = renderer.GetComponent<MeshFilter>();
					if (component)
					{
						result.ReadMesh(component.sharedMesh);
					}
				}
				if (renderer is SkinnedMeshRenderer)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
					result.ReadMesh(skinnedMeshRenderer.sharedMesh);
					result.UpdateWhenOffscreen = skinnedMeshRenderer.updateWhenOffscreen;
				}
				if (renderer is ParticleSystemRenderer)
				{
					ParticleSystem component2 = renderer.GetComponent<ParticleSystem>();
					if (component2)
					{
						result.MeshName = component2.name;
						result.ParticleCount = component2.particleCount;
					}
				}
				return result;
			}

			// Token: 0x06007DD3 RID: 32211 RVA: 0x002C5938 File Offset: 0x002C3B38
			public void ReadMesh(UnityEngine.Mesh mesh)
			{
				if (mesh == null)
				{
					this.MeshName = "<NULL>";
					return;
				}
				this.VertexCount = mesh.vertexCount;
				this.SubMeshCount = mesh.subMeshCount;
				this.BlendShapeCount = mesh.blendShapeCount;
				this.MeshName = mesh.name;
			}

			// Token: 0x04007852 RID: 30802
			public bool IsVisible;

			// Token: 0x04007853 RID: 30803
			public bool CastShadows;

			// Token: 0x04007854 RID: 30804
			public bool Enabled;

			// Token: 0x04007855 RID: 30805
			public bool RecieveShadows;

			// Token: 0x04007856 RID: 30806
			public float Size;

			// Token: 0x04007857 RID: 30807
			public float Distance;

			// Token: 0x04007858 RID: 30808
			public int BoneCount;

			// Token: 0x04007859 RID: 30809
			public int MaterialCount;

			// Token: 0x0400785A RID: 30810
			public int VertexCount;

			// Token: 0x0400785B RID: 30811
			public int TriangleCount;

			// Token: 0x0400785C RID: 30812
			public int SubMeshCount;

			// Token: 0x0400785D RID: 30813
			public int BlendShapeCount;

			// Token: 0x0400785E RID: 30814
			public string RenderType;

			// Token: 0x0400785F RID: 30815
			public string MeshName;

			// Token: 0x04007860 RID: 30816
			public string ObjectName;

			// Token: 0x04007861 RID: 30817
			public string EntityName;

			// Token: 0x04007862 RID: 30818
			public ulong EntityId;

			// Token: 0x04007863 RID: 30819
			public bool UpdateWhenOffscreen;

			// Token: 0x04007864 RID: 30820
			public int ParticleCount;
		}
	}
}
