using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200144F RID: 5199
	public static class InstancedPrefabConverter
	{
		// Token: 0x06007636 RID: 30262 RVA: 0x00299AA8 File Offset: 0x00297CA8
		private static InstancedMeshCategory GetMeshCategory(string prefabPath)
		{
			if (prefabPath.StartsWith("assets/prefabs/building core"))
			{
				return InstancedMeshCategory.BuildingBlock;
			}
			if (prefabPath.StartsWith("assets/bundled/prefabs/autospawn/"))
			{
				return InstancedMeshCategory.Cliff;
			}
			return InstancedMeshCategory.Other;
		}

		// Token: 0x06007637 RID: 30263 RVA: 0x00299ACC File Offset: 0x00297CCC
		public static InstancedPrefabConfig ExtractInstancedRenderers(GameObject prefab, uint prefabId, IEnumerable<global::InstancedMeshFilter> instancedFilters)
		{
			InstancedPrefabConfig instancedPrefabConfig = new InstancedPrefabConfig(prefabId);
			string text = global::StringPool.Get(prefabId);
			(from x in instancedFilters
			select x.RendererLOD into x
			where x != null
			select x).ToArray<global::RendererLOD>();
			(from x in instancedFilters
			select x.MeshRenderer into x
			where x != null
			select x).ToArray<MeshRenderer>();
			(from x in instancedFilters
			select x.MeshLOD into x
			where x != null
			select x).ToArray<global::MeshLOD>();
			foreach (Transform transform in prefab.transform.GetAllChildren())
			{
				if (transform.name == "reflection" && !transform.gameObject.activeSelf)
				{
					Debug.Log("Reflection probe in " + text);
				}
			}
			InstancedMeshCategory meshCategory = InstancedPrefabConverter.GetMeshCategory(text);
			foreach (global::InstancedMeshFilter instancedMeshFilter in instancedFilters)
			{
				InstancedMeshConfig instancedMeshConfig = new InstancedMeshConfig
				{
					states = new List<InstancedLODState>()
				};
				instancedPrefabConfig.Meshes.Add(instancedMeshConfig);
				instancedMeshFilter.Config = instancedMeshConfig;
				float num = 2500f;
				if (instancedMeshFilter.MeshRenderer != null)
				{
					MeshRenderer meshRenderer = instancedMeshFilter.MeshRenderer;
					if (!(meshRenderer == null))
					{
						InstancedLODState item = new InstancedLODState(meshRenderer.transform.localToWorldMatrix, meshRenderer, 0f, num, 0, 1, meshCategory);
						instancedMeshConfig.states.Add(item);
					}
				}
				else if (instancedMeshFilter.MeshLOD != null)
				{
					global::MeshLOD.State[] array = (from x in instancedMeshFilter.MeshLOD.States
					orderby x.distance
					select x).ToArray<global::MeshLOD.State>();
					for (int i = 0; i < array.Length; i++)
					{
						global::MeshLOD.State state = array[i];
						MeshRenderer component = instancedMeshFilter.MeshLOD.GetComponent<MeshRenderer>();
						if (!(component == null))
						{
							Matrix4x4 localToWorldMatrix = component.transform.localToWorldMatrix;
							global::MeshLOD.State state2 = array.ElementAtOrDefault(i + 1);
							float minDistance = (i == 0) ? 0f : state.distance;
							float maxDistance = (state2 != null) ? state2.distance : num;
							InstancedLODState item = new InstancedLODState(localToWorldMatrix, component, minDistance, maxDistance, i, array.Length, meshCategory);
							instancedMeshConfig.states.Add(item);
						}
					}
				}
				else if (instancedMeshFilter.RendererLOD != null)
				{
					global::RendererLOD.State[] array2 = (from x in instancedMeshFilter.RendererLOD.States
					orderby x.distance
					select x).ToArray<global::RendererLOD.State>();
					for (int j = 0; j < array2.Length; j++)
					{
						global::RendererLOD.State state3 = array2[j];
						MeshRenderer meshRenderer2 = state3.renderer as MeshRenderer;
						if (!(meshRenderer2 == null))
						{
							Matrix4x4 localToWorldMatrix2 = meshRenderer2.transform.localToWorldMatrix;
							global::RendererLOD.State state4 = array2.ElementAtOrDefault(j + 1);
							float minDistance2 = (j == 0) ? 0f : state3.distance;
							float maxDistance2 = (state4 != null) ? state4.distance : num;
							InstancedLODState item = new InstancedLODState(localToWorldMatrix2, meshRenderer2, minDistance2, maxDistance2, j, array2.Length, meshCategory);
							instancedMeshConfig.states.Add(item);
						}
					}
				}
			}
			return instancedPrefabConfig;
		}
	}
}
