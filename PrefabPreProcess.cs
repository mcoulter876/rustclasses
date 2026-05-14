using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.BurstCloth;
using Rust.UI;
using TMPro;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;
using VLB;

// Token: 0x02000B1A RID: 2842
public class PrefabPreProcess : IPrefabProcessor
{
	// Token: 0x0600562F RID: 22063 RVA: 0x001E9740 File Offset: 0x001E7940
	public PrefabPreProcess(bool clientside, bool serverside, bool bundling = false)
	{
		this.isClientside = clientside;
		this.isServerside = serverside;
		this.isBundling = bundling;
	}

	// Token: 0x06005630 RID: 22064 RVA: 0x001E9790 File Offset: 0x001E7990
	public GameObject Find(string strPrefab)
	{
		GameObject gameObject;
		if (!this.prefabList.TryGetValue(strPrefab, out gameObject))
		{
			return null;
		}
		if (gameObject == null)
		{
			this.prefabList.Remove(strPrefab);
			return null;
		}
		return gameObject;
	}

	// Token: 0x06005631 RID: 22065 RVA: 0x001E97C8 File Offset: 0x001E79C8
	public bool NeedsProcessing(GameObject go, global::PreProcessPrefabOptions options)
	{
		if (go.CompareTag("NoPreProcessing"))
		{
			return false;
		}
		if (options.PreProcess && this.HasComponents<IPrefabPreProcess>(go.transform))
		{
			return true;
		}
		if (options.PostProcess && this.HasComponents<IPrefabPostProcess>(go.transform))
		{
			return true;
		}
		if (options.StripComponents && this.HasComponents<IEditorComponent>(go.transform))
		{
			return true;
		}
		if (!this.isClientside)
		{
			if (options.StripComponents && global::PrefabPreProcess.clientsideOnlyTypes.Any((Type type) => this.HasComponents(go.transform, type)))
			{
				return true;
			}
			if (options.StripComponents && this.HasComponents<IClientComponentEx>(go.transform))
			{
				return true;
			}
		}
		if (!this.isServerside)
		{
			if (options.StripComponents && global::PrefabPreProcess.serversideOnlyTypes.Any((Type type) => this.HasComponents(go.transform, type)))
			{
				return true;
			}
			if (options.StripComponents && this.HasComponents<IServerComponentEx>(go.transform))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005632 RID: 22066 RVA: 0x001E98E4 File Offset: 0x001E7AE4
	public void ProcessObject(string name, GameObject go, global::PreProcessPrefabOptions options)
	{
		global::StringPool.Get(name);
		global::StripEmptyChildren stripEmptyChildren;
		bool flag = go.TryGetComponent<global::StripEmptyChildren>(out stripEmptyChildren) && ConVar.Render.IsInstancingEnabled;
		if (options.StripComponents)
		{
			if (!this.isClientside)
			{
				foreach (Type t in global::PrefabPreProcess.clientsideOnlyTypes)
				{
					this.DestroyComponents(t, go, this.isClientside, this.isServerside);
				}
				foreach (IClientComponentEx clientComponentEx in this.FindIComponents<IClientComponentEx>(go.transform))
				{
					clientComponentEx.PreClientComponentCull(this);
				}
			}
			if (!this.isServerside)
			{
				foreach (Type t2 in global::PrefabPreProcess.serversideOnlyTypes)
				{
					this.DestroyComponents(t2, go, this.isClientside, this.isServerside);
				}
				foreach (IServerComponentEx serverComponentEx in this.FindIComponents<IServerComponentEx>(go.transform))
				{
					serverComponentEx.PreServerComponentCull(this);
				}
			}
			this.DestroyComponents(typeof(IEditorComponent), go, this.isClientside, this.isServerside);
		}
		if (options.ResetLocalTransform)
		{
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
		}
		List<Transform> list = this.FindComponents<Transform>(go.transform);
		list.Reverse();
		if (options.UpdateMeshCooking)
		{
			MeshColliderCookingOptions meshColliderCookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.WeldColocatedVertices;
			MeshColliderCookingOptions cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.WeldColocatedVertices | MeshColliderCookingOptions.UseFastMidphase;
			MeshColliderCookingOptions meshColliderCookingOptions2 = (MeshColliderCookingOptions)(-1);
			foreach (MeshCollider meshCollider in this.FindComponents<MeshCollider>(go.transform))
			{
				if (meshCollider.cookingOptions == meshColliderCookingOptions || meshCollider.cookingOptions == meshColliderCookingOptions2)
				{
					meshCollider.cookingOptions = cookingOptions;
				}
			}
		}
		if (options.DisableInstancingOnParticleSystems)
		{
			foreach (ParticleSystemRenderer particleSystemRenderer in this.FindComponents<ParticleSystemRenderer>(go.transform))
			{
				if (!(particleSystemRenderer == null))
				{
					particleSystemRenderer.enableGPUInstancing = false;
				}
			}
		}
		if (options.PreProcess)
		{
			foreach (IPrefabPreProcess prefabPreProcess in this.FindIComponents<IPrefabPreProcess>(go.transform))
			{
				if (!this.isBundling || prefabPreProcess.CanRunDuringBundling)
				{
					prefabPreProcess.PreProcess(this, go, name, this.isServerside, this.isClientside, this.isBundling);
					this.MarkPropertiesDirty((UnityEngine.Object)prefabPreProcess);
				}
			}
			if (this.isClientside && !this.isServerside)
			{
				this.RemoveChildEntities(go);
			}
		}
		if (options.StripEmptyChildren)
		{
			foreach (Transform transform in list)
			{
				if (transform && transform.gameObject)
				{
					if (this.isServerside && transform.gameObject.CompareTag("Server Cull"))
					{
						this.RemoveComponents(transform.gameObject);
						this.NominateForDeletion(transform.gameObject);
					}
					if (this.isClientside)
					{
						bool flag2 = transform.gameObject.CompareTag("Client Cull");
						global::BaseEntity baseEntity;
						bool flag3 = transform != go.transform && transform.gameObject.TryGetComponent<global::BaseEntity>(out baseEntity);
						if (flag2 || flag3)
						{
							this.RemoveComponents(transform.gameObject);
							this.NominateForDeletion(transform.gameObject);
						}
						else if (flag)
						{
							this.NominateForDeletion(transform.gameObject);
						}
					}
				}
			}
		}
		this.RunCleanupQueue(go);
		if (options.PostProcess)
		{
			foreach (IPrefabPostProcess prefabPostProcess in this.FindIComponents<IPrefabPostProcess>(go.transform))
			{
				prefabPostProcess.PostProcess(this, go, name, this.isServerside, this.isClientside, this.isBundling);
			}
		}
	}

	// Token: 0x06005633 RID: 22067 RVA: 0x001E9D58 File Offset: 0x001E7F58
	public void Process(string name, GameObject go, bool forceInPlace = false)
	{
		global::PreProcessPrefabOptions assetSceneRuntime = global::PreProcessPrefabOptions.AssetSceneRuntime;
		GameObject gameObject = go;
		if (!UnityEngine.Application.isPlaying)
		{
			return;
		}
		if (gameObject.CompareTag("NoPreProcessing"))
		{
			return;
		}
		bool flag = global::PrefabPreProcess.<Process>g__PrefabNeedsCopy|11_0(gameObject);
		bool flag2 = this.NeedsProcessing(gameObject, assetSceneRuntime);
		if (!forceInPlace && flag && flag2)
		{
			GameObject gameObject2;
			Transform parent = this.TryGetHierarchyGroup(out gameObject2) ? gameObject2.transform : null;
			go = Instantiate.GameObject(gameObject, parent);
			go.name = gameObject.name;
		}
		if (flag2)
		{
			this.ProcessObject(name, go, assetSceneRuntime);
		}
		if (!forceInPlace)
		{
			this.AddPrefab(name, go);
		}
	}

	// Token: 0x06005634 RID: 22068 RVA: 0x001E9DE0 File Offset: 0x001E7FE0
	public void Invalidate(string name)
	{
		GameObject gameObject;
		if (this.prefabList.TryGetValue(name, out gameObject))
		{
			this.prefabList.Remove(name);
			if (gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject, true);
			}
		}
	}

	// Token: 0x06005635 RID: 22069 RVA: 0x001E9E1C File Offset: 0x001E801C
	public void InvalidateAll()
	{
		foreach (KeyValuePair<string, GameObject> keyValuePair in this.prefabList)
		{
			string text;
			GameObject gameObject;
			keyValuePair.Deconstruct(out text, out gameObject);
			GameObject gameObject2 = gameObject;
			if (gameObject2 != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject2, true);
			}
		}
		this.prefabList.Clear();
	}

	// Token: 0x06005636 RID: 22070 RVA: 0x001E9E94 File Offset: 0x001E8094
	private void RemoveChildEntities(GameObject go)
	{
		if (go.GetComponent<global::BaseNetworkable>() == null)
		{
			return;
		}
		foreach (global::BaseNetworkable baseNetworkable in go.GetComponentsInChildren<global::BaseNetworkable>())
		{
			if (!(baseNetworkable.gameObject == go))
			{
				UnityEngine.Object.DestroyImmediate(baseNetworkable.gameObject, true);
			}
		}
	}

	// Token: 0x06005637 RID: 22071 RVA: 0x001E9EE4 File Offset: 0x001E80E4
	private bool TryGetHierarchyGroup(out GameObject obj)
	{
		if (this.isBundling || !UnityEngine.Application.isPlaying)
		{
			obj = null;
			return false;
		}
		if (this.parentObject == null)
		{
			string name = (this.isClientside && this.isServerside) ? "PrefabPreProcess - Generic" : (this.isServerside ? "PrefabPreProcess - Server" : "PrefabPreProcess - Client");
			this.parentObject = new GameObject(name);
			this.parentObject.SetActive(false);
			UnityEngine.Object.DontDestroyOnLoad(this.parentObject);
		}
		obj = this.parentObject;
		return true;
	}

	// Token: 0x06005638 RID: 22072 RVA: 0x001E9F6C File Offset: 0x001E816C
	public void AddPrefab(string name, GameObject go)
	{
		go.SetActive(false);
		this.prefabList.Add(name, go);
	}

	// Token: 0x06005639 RID: 22073 RVA: 0x001E9F84 File Offset: 0x001E8184
	private void DestroyComponents(Type t, GameObject go, bool client, bool server)
	{
		List<Component> list = new List<Component>();
		this.FindComponents(go.transform, list, t);
		list.Reverse();
		foreach (Component component in list)
		{
			global::RealmedRemove realmedRemove;
			if (!component.TryGetComponent<global::RealmedRemove>(out realmedRemove) || realmedRemove.ShouldDelete(component, client, server))
			{
				if (!component.gameObject.CompareTag("persist"))
				{
					this.NominateForDeletion(component.gameObject);
				}
				UnityEngine.Object.DestroyImmediate(component, true);
			}
		}
	}

	// Token: 0x0600563A RID: 22074 RVA: 0x001EA020 File Offset: 0x001E8220
	private bool ShouldExclude(Transform transform)
	{
		global::BaseEntity baseEntity;
		return transform.TryGetComponent<global::BaseEntity>(out baseEntity);
	}

	// Token: 0x0600563B RID: 22075 RVA: 0x001EA03C File Offset: 0x001E823C
	private void GatherExcludedTransf(Transform root, HashSet<Transform> excludeSet)
	{
		List<global::BaseEntity> list = new List<global::BaseEntity>();
		root.GetComponentsInChildren<global::BaseEntity>(true, list);
		int i = 0;
		if (list.Count > 0 && list[0].transform == root)
		{
			i = 1;
		}
		while (i < list.Count)
		{
			global::PrefabPreProcess.<GatherExcludedTransf>g__ExcludeChildHierarchy|19_0(list[i].transform, excludeSet);
			i++;
		}
	}

	// Token: 0x0600563C RID: 22076 RVA: 0x001EA09C File Offset: 0x001E829C
	private bool HasComponents<T>(Transform transform)
	{
		T t;
		if (transform.TryGetComponent<T>(out t))
		{
			return true;
		}
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (!this.ShouldExclude(transform2) && this.HasComponents<T>(transform2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600563D RID: 22077 RVA: 0x001EA114 File Offset: 0x001E8314
	private bool HasComponents(Transform transform, Type t)
	{
		Component component;
		if (transform.TryGetComponent(t, out component))
		{
			return true;
		}
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (!this.ShouldExclude(transform2) && this.HasComponents(transform2, t))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600563E RID: 22078 RVA: 0x001EA18C File Offset: 0x001E838C
	public List<T> FindComponents<T>(Transform transform) where T : Component
	{
		List<T> list = new List<T>();
		this.FindComponents<T>(transform, list);
		return list;
	}

	// Token: 0x0600563F RID: 22079 RVA: 0x001EA1A8 File Offset: 0x001E83A8
	public void FindComponents<T>(Transform transform, List<T> list) where T : Component
	{
		List<T> list2 = new List<T>();
		transform.GetComponentsInChildren<T>(true, list2);
		HashSet<Transform> hashSet = new HashSet<Transform>();
		this.GatherExcludedTransf(transform, hashSet);
		try
		{
			foreach (T t in list2)
			{
				Transform transform2 = t.transform;
				if (!hashSet.Contains(transform2))
				{
					list.Add(t);
				}
			}
		}
		catch
		{
			throw;
		}
	}

	// Token: 0x06005640 RID: 22080 RVA: 0x001EA23C File Offset: 0x001E843C
	public List<T> FindIComponents<T>(Transform transform)
	{
		List<T> list = new List<T>();
		this.FindIComponents<T>(transform, list);
		return list;
	}

	// Token: 0x06005641 RID: 22081 RVA: 0x001EA258 File Offset: 0x001E8458
	public void FindIComponents<T>(Transform transform, List<T> list)
	{
		list.AddRange(transform.GetComponents<T>());
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (!this.ShouldExclude(transform2))
			{
				this.FindIComponents<T>(transform2, list);
			}
		}
	}

	// Token: 0x06005642 RID: 22082 RVA: 0x001EA2C4 File Offset: 0x001E84C4
	public List<Component> FindComponents(Transform transform, Type t)
	{
		List<Component> list = new List<Component>();
		this.FindComponents(transform, list, t);
		return list;
	}

	// Token: 0x06005643 RID: 22083 RVA: 0x001EA2E4 File Offset: 0x001E84E4
	public void FindComponents(Transform transform, List<Component> list, Type t)
	{
		Component[] componentsInChildren = transform.GetComponentsInChildren(t, true);
		HashSet<Transform> hashSet = new HashSet<Transform>();
		this.GatherExcludedTransf(transform, hashSet);
		foreach (Component component in componentsInChildren)
		{
			Transform transform2 = component.transform;
			if (!hashSet.Contains(transform2))
			{
				list.Add(component);
			}
		}
	}

	// Token: 0x06005644 RID: 22084 RVA: 0x001EA334 File Offset: 0x001E8534
	public void RemoveComponent(Component c)
	{
		if (c == null)
		{
			return;
		}
		this.destroyList.Add(c);
	}

	// Token: 0x06005645 RID: 22085 RVA: 0x001EA34C File Offset: 0x001E854C
	public void RemoveComponents(GameObject gameObj)
	{
		foreach (Component component in gameObj.GetComponents<Component>())
		{
			if (!(component is Transform))
			{
				this.destroyList.Add(component);
			}
		}
	}

	// Token: 0x06005646 RID: 22086 RVA: 0x001EA388 File Offset: 0x001E8588
	public void NominateForDeletion(GameObject gameObj)
	{
		this.cleanupList.Add(gameObj);
	}

	// Token: 0x06005647 RID: 22087 RVA: 0x001EA398 File Offset: 0x001E8598
	public void MarkPropertiesDirty(UnityEngine.Object obj)
	{
	}

	// Token: 0x06005648 RID: 22088 RVA: 0x001EA39C File Offset: 0x001E859C
	public void RunCleanupQueue(GameObject rootGo)
	{
		foreach (Component obj in this.destroyList)
		{
			UnityEngine.Object.DestroyImmediate(obj, true);
		}
		this.destroyList.Clear();
		foreach (GameObject gameObject in this.cleanupList)
		{
			if (gameObject != rootGo)
			{
				this.DoCleanup(gameObject);
			}
		}
		this.cleanupList.Clear();
	}

	// Token: 0x06005649 RID: 22089 RVA: 0x001EA44C File Offset: 0x001E864C
	public void DoCleanup(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		if (go.GetComponentsInChildren<Component>(true).Length > 1)
		{
			return;
		}
		UnityEngine.Object.DestroyImmediate(go, true);
	}

	// Token: 0x0600564B RID: 22091 RVA: 0x001EA708 File Offset: 0x001E8908
	[CompilerGenerated]
	internal static bool <Process>g__PrefabNeedsCopy|11_0(GameObject obj)
	{
		global::Wearable wearable;
		return obj.TryGetComponent<global::Wearable>(out wearable) && !wearable.disableRigStripping;
	}

	// Token: 0x0600564C RID: 22092 RVA: 0x001EA72C File Offset: 0x001E892C
	[CompilerGenerated]
	internal static void <GatherExcludedTransf>g__ExcludeChildHierarchy|19_0(Transform transf, HashSet<Transform> set)
	{
		set.Add(transf);
		foreach (object obj in transf)
		{
			global::PrefabPreProcess.<GatherExcludedTransf>g__ExcludeChildHierarchy|19_0((Transform)obj, set);
		}
	}

	// Token: 0x04004479 RID: 17529
	public static Type[] clientsideOnlyTypes = new Type[]
	{
		typeof(IClientComponent),
		typeof(SkeletonSkinLod),
		typeof(SkeletonSkin),
		typeof(ImageEffectLayer),
		typeof(global::NGSS_Directional),
		typeof(VLB.VolumetricDustParticles),
		typeof(VLB.VolumetricLightBeam),
		typeof(Cloth),
		typeof(TextMeshPro),
		typeof(MeshFilter),
		typeof(Renderer),
		typeof(AudioLowPassFilter),
		typeof(AudioSource),
		typeof(AudioListener),
		typeof(ParticleSystemRenderer),
		typeof(ParticleSystem),
		typeof(global::ParticleEmitFromParentObject),
		typeof(global::ImpostorShadows),
		typeof(Light),
		typeof(LODGroup),
		typeof(Animator),
		typeof(global::AnimationEvents),
		typeof(global::PlayerVoiceSpeaker),
		typeof(global::VoiceProcessor),
		typeof(global::PlayerVoiceRecorder),
		typeof(ParticleScaler),
		typeof(PostEffectsBase),
		typeof(TOD_ImageEffect),
		typeof(TOD_Scattering),
		typeof(TOD_Rays),
		typeof(UnityEngine.Tree),
		typeof(Projector),
		typeof(HttpImage),
		typeof(EventTrigger),
		typeof(StandaloneInputModule),
		typeof(UIBehaviour),
		typeof(Canvas),
		typeof(CanvasRenderer),
		typeof(CanvasGroup),
		typeof(GraphicRaycaster),
		typeof(BurstClothConstraint)
	};

	// Token: 0x0400447A RID: 17530
	public static Type[] serversideOnlyTypes = new Type[]
	{
		typeof(IServerComponent),
		typeof(NavMeshLink),
		typeof(NavMeshSurface),
		typeof(NavMeshObstacle),
		typeof(NavMeshModifierVolume)
	};

	// Token: 0x0400447B RID: 17531
	public bool isClientside;

	// Token: 0x0400447C RID: 17532
	public bool isServerside;

	// Token: 0x0400447D RID: 17533
	public bool isBundling;

	// Token: 0x0400447E RID: 17534
	public Dictionary<string, GameObject> prefabList = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x0400447F RID: 17535
	private GameObject parentObject;

	// Token: 0x04004480 RID: 17536
	public List<Component> destroyList = new List<Component>();

	// Token: 0x04004481 RID: 17537
	public List<GameObject> cleanupList = new List<GameObject>();
}
