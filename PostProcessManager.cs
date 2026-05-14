using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Assertions;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001581 RID: 5505
	public sealed class PostProcessManager
	{
		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06007AFD RID: 31485 RVA: 0x002B6978 File Offset: 0x002B4B78
		public static PostProcessManager instance
		{
			get
			{
				if (PostProcessManager.s_Instance == null)
				{
					PostProcessManager.s_Instance = new PostProcessManager();
				}
				return PostProcessManager.s_Instance;
			}
		}

		// Token: 0x06007AFE RID: 31486 RVA: 0x002B6990 File Offset: 0x002B4B90
		private PostProcessManager()
		{
			this.m_SortedVolumes = new Dictionary<int, List<PostProcessVolume>>();
			this.m_Volumes = new List<PostProcessVolume>();
			this.m_SortNeeded = new Dictionary<int, bool>();
			this.m_BaseSettings = new List<PostProcessEffectSettings>();
			this.settingsTypes = new Dictionary<Type, PostProcessAttribute>();
			this.ReloadBaseTypes();
		}

		// Token: 0x06007AFF RID: 31487 RVA: 0x002B69E0 File Offset: 0x002B4BE0
		private void CleanBaseTypes()
		{
			this.settingsTypes.Clear();
			foreach (PostProcessEffectSettings obj in this.m_BaseSettings)
			{
				RuntimeUtilities.Destroy(obj);
			}
			this.m_BaseSettings.Clear();
		}

		// Token: 0x06007B00 RID: 31488 RVA: 0x002B6A48 File Offset: 0x002B4C48
		private void ReloadBaseTypes()
		{
			this.CleanBaseTypes();
			foreach (Type type in from t in RuntimeUtilities.GetAllAssemblyTypes()
			where t.IsSubclassOf(typeof(PostProcessEffectSettings)) && t.IsDefined(typeof(PostProcessAttribute), false) && !t.IsAbstract
			select t)
			{
				this.settingsTypes.Add(type, type.GetAttribute<PostProcessAttribute>());
				PostProcessEffectSettings postProcessEffectSettings = (PostProcessEffectSettings)ScriptableObject.CreateInstance(type);
				postProcessEffectSettings.SetAllOverridesTo(true, false);
				this.m_BaseSettings.Add(postProcessEffectSettings);
			}
		}

		// Token: 0x06007B01 RID: 31489 RVA: 0x002B6AEC File Offset: 0x002B4CEC
		public void GetActiveVolumes(PostProcessLayer layer, List<PostProcessVolume> results, bool skipDisabled = true, bool skipZeroWeight = true)
		{
			int value = layer.volumeLayer.value;
			Transform volumeTrigger = layer.volumeTrigger;
			bool flag = volumeTrigger == null;
			Vector3 vector = flag ? Vector3.zero : volumeTrigger.position;
			foreach (PostProcessVolume postProcessVolume in this.GrabVolumes(value))
			{
				if ((!skipDisabled || postProcessVolume.enabled) && !(postProcessVolume.profileRef == null) && (!skipZeroWeight || postProcessVolume.weight > 0f))
				{
					if (postProcessVolume.isGlobal)
					{
						results.Add(postProcessVolume);
					}
					else if (!flag)
					{
						OBB obb = new OBB(postProcessVolume.transform, postProcessVolume.bounds);
						float sqrMagnitude = ((obb.ClosestPoint(vector) - vector) / 2f).sqrMagnitude;
						float num = postProcessVolume.blendDistance * postProcessVolume.blendDistance;
						if (sqrMagnitude <= num)
						{
							results.Add(postProcessVolume);
						}
					}
				}
			}
		}

		// Token: 0x06007B02 RID: 31490 RVA: 0x002B6C0C File Offset: 0x002B4E0C
		public PostProcessVolume GetHighestPriorityVolume(PostProcessLayer layer)
		{
			if (layer == null)
			{
				throw new ArgumentNullException("layer");
			}
			return this.GetHighestPriorityVolume(layer.volumeLayer);
		}

		// Token: 0x06007B03 RID: 31491 RVA: 0x002B6C30 File Offset: 0x002B4E30
		public PostProcessVolume GetHighestPriorityVolume(LayerMask mask)
		{
			float num = float.NegativeInfinity;
			PostProcessVolume result = null;
			List<PostProcessVolume> list;
			if (this.m_SortedVolumes.TryGetValue(mask, out list))
			{
				foreach (PostProcessVolume postProcessVolume in list)
				{
					if (postProcessVolume.priority > num)
					{
						num = postProcessVolume.priority;
						result = postProcessVolume;
					}
				}
			}
			return result;
		}

		// Token: 0x06007B04 RID: 31492 RVA: 0x002B6CAC File Offset: 0x002B4EAC
		public PostProcessVolume QuickVolume(int layer, float priority, params PostProcessEffectSettings[] settings)
		{
			PostProcessVolume postProcessVolume = new GameObject
			{
				name = "Quick Volume",
				layer = layer,
				hideFlags = HideFlags.HideAndDontSave
			}.AddComponent<PostProcessVolume>();
			postProcessVolume.priority = priority;
			postProcessVolume.isGlobal = true;
			PostProcessProfile profile = postProcessVolume.profile;
			foreach (PostProcessEffectSettings postProcessEffectSettings in settings)
			{
				Assert.IsNotNull<PostProcessEffectSettings>(postProcessEffectSettings, "Trying to create a volume with null effects");
				profile.AddSettings(postProcessEffectSettings);
			}
			return postProcessVolume;
		}

		// Token: 0x06007B05 RID: 31493 RVA: 0x002B6D20 File Offset: 0x002B4F20
		internal void SetLayerDirty(int layer)
		{
			Assert.IsTrue(layer >= 0 && layer <= 32, "Invalid layer bit");
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				int key = keyValuePair.Key;
				if ((key & 1 << layer) != 0)
				{
					this.m_SortNeeded[key] = true;
				}
			}
		}

		// Token: 0x06007B06 RID: 31494 RVA: 0x002B6DA4 File Offset: 0x002B4FA4
		internal void UpdateVolumeLayer(PostProcessVolume volume, int prevLayer, int newLayer)
		{
			Assert.IsTrue(prevLayer >= 0 && prevLayer <= 32, "Invalid layer bit");
			this.Unregister(volume, prevLayer);
			this.Register(volume, newLayer);
		}

		// Token: 0x06007B07 RID: 31495 RVA: 0x002B6DD0 File Offset: 0x002B4FD0
		private void Register(PostProcessVolume volume, int layer)
		{
			this.m_Volumes.Add(volume);
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				if ((keyValuePair.Key & 1 << layer) != 0)
				{
					keyValuePair.Value.Add(volume);
				}
			}
			this.SetLayerDirty(layer);
		}

		// Token: 0x06007B08 RID: 31496 RVA: 0x002B6E4C File Offset: 0x002B504C
		internal void Register(PostProcessVolume volume)
		{
			int layer = volume.gameObject.layer;
			this.Register(volume, layer);
		}

		// Token: 0x06007B09 RID: 31497 RVA: 0x002B6E70 File Offset: 0x002B5070
		private void Unregister(PostProcessVolume volume, int layer)
		{
			this.m_Volumes.Remove(volume);
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				if ((keyValuePair.Key & 1 << layer) != 0)
				{
					keyValuePair.Value.Remove(volume);
				}
			}
		}

		// Token: 0x06007B0A RID: 31498 RVA: 0x002B6EE8 File Offset: 0x002B50E8
		internal void Unregister(PostProcessVolume volume)
		{
			int layer = volume.gameObject.layer;
			this.Unregister(volume, layer);
		}

		// Token: 0x06007B0B RID: 31499 RVA: 0x002B6F0C File Offset: 0x002B510C
		private void ReplaceData(PostProcessLayer postProcessLayer)
		{
			foreach (PostProcessEffectSettings postProcessEffectSettings in this.m_BaseSettings)
			{
				PostProcessEffectSettings settings = postProcessLayer.GetBundle(postProcessEffectSettings.GetType()).settings;
				int count = postProcessEffectSettings.parameters.Count;
				for (int i = 0; i < count; i++)
				{
					settings.parameters[i].SetValue(postProcessEffectSettings.parameters[i]);
				}
			}
		}

		// Token: 0x06007B0C RID: 31500 RVA: 0x002B6FA8 File Offset: 0x002B51A8
		internal void UpdateSettings(PostProcessLayer postProcessLayer, Camera camera)
		{
			this.ReplaceData(postProcessLayer);
			int value = postProcessLayer.volumeLayer.value;
			Transform volumeTrigger = postProcessLayer.volumeTrigger;
			bool flag = volumeTrigger == null;
			Vector3 vector = flag ? Vector3.zero : volumeTrigger.position;
			foreach (PostProcessVolume postProcessVolume in this.GrabVolumes(value))
			{
				if (postProcessVolume.enabled && !(postProcessVolume.profileRef == null) && postProcessVolume.weight > 0f)
				{
					List<PostProcessEffectSettings> settings = postProcessVolume.profileRef.settings;
					if (postProcessVolume.isGlobal)
					{
						postProcessLayer.OverrideSettings(settings, Mathf.Clamp01(postProcessVolume.weight));
					}
					else if (!flag)
					{
						OBB obb = new OBB(postProcessVolume.transform, postProcessVolume.bounds);
						float sqrMagnitude = ((obb.ClosestPoint(vector) - vector) / 2f).sqrMagnitude;
						float num = postProcessVolume.blendDistance * postProcessVolume.blendDistance;
						if (sqrMagnitude <= num)
						{
							float num2 = 1f;
							if (num > 0f)
							{
								num2 = 1f - sqrMagnitude / num;
							}
							postProcessLayer.OverrideSettings(settings, num2 * Mathf.Clamp01(postProcessVolume.weight));
						}
					}
				}
			}
		}

		// Token: 0x06007B0D RID: 31501 RVA: 0x002B712C File Offset: 0x002B532C
		private List<PostProcessVolume> GrabVolumes(LayerMask mask)
		{
			List<PostProcessVolume> list;
			if (!this.m_SortedVolumes.TryGetValue(mask, out list))
			{
				list = new List<PostProcessVolume>();
				foreach (PostProcessVolume postProcessVolume in this.m_Volumes)
				{
					if ((mask & 1 << postProcessVolume.gameObject.layer) != 0)
					{
						list.Add(postProcessVolume);
						this.m_SortNeeded[mask] = true;
					}
				}
				this.m_SortedVolumes.Add(mask, list);
			}
			bool flag;
			if (this.m_SortNeeded.TryGetValue(mask, out flag) && flag)
			{
				this.m_SortNeeded[mask] = false;
				PostProcessManager.SortByPriority(list);
			}
			return list;
		}

		// Token: 0x06007B0E RID: 31502 RVA: 0x002B7208 File Offset: 0x002B5408
		private static void SortByPriority(List<PostProcessVolume> volumes)
		{
			Assert.IsNotNull<List<PostProcessVolume>>(volumes, "Trying to sort volumes of non-initialized layer");
			for (int i = 1; i < volumes.Count; i++)
			{
				PostProcessVolume postProcessVolume = volumes[i];
				int num = i - 1;
				while (num >= 0 && volumes[num].priority > postProcessVolume.priority)
				{
					volumes[num + 1] = volumes[num];
					num--;
				}
				volumes[num + 1] = postProcessVolume;
			}
		}

		// Token: 0x06007B0F RID: 31503 RVA: 0x002B7278 File Offset: 0x002B5478
		private static bool IsVolumeRenderedByCamera(PostProcessVolume volume, Camera camera)
		{
			return true;
		}

		// Token: 0x04007545 RID: 30021
		private static PostProcessManager s_Instance;

		// Token: 0x04007546 RID: 30022
		private const int k_MaxLayerCount = 32;

		// Token: 0x04007547 RID: 30023
		private readonly Dictionary<int, List<PostProcessVolume>> m_SortedVolumes;

		// Token: 0x04007548 RID: 30024
		private readonly List<PostProcessVolume> m_Volumes;

		// Token: 0x04007549 RID: 30025
		private readonly Dictionary<int, bool> m_SortNeeded;

		// Token: 0x0400754A RID: 30026
		private readonly List<PostProcessEffectSettings> m_BaseSettings;

		// Token: 0x0400754B RID: 30027
		public readonly Dictionary<Type, PostProcessAttribute> settingsTypes;
	}
}
