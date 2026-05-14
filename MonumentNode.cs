using System;
using UnityEngine;

// Token: 0x02000E04 RID: 3588
public class MonumentNode : MonoBehaviour
{
	// Token: 0x0600632E RID: 25390 RVA: 0x002321B4 File Offset: 0x002303B4
	protected void Awake()
	{
		if (!(SingletonComponent<global::WorldSetup>.Instance == null))
		{
			if (SingletonComponent<global::WorldSetup>.Instance.MonumentNodes == null)
			{
				Debug.LogError("WorldSetup.Instance.MonumentNodes is null.", this);
				return;
			}
			SingletonComponent<global::WorldSetup>.Instance.MonumentNodes.Add(this);
		}
	}

	// Token: 0x0600632F RID: 25391 RVA: 0x002321EC File Offset: 0x002303EC
	public void Process(ref uint seed)
	{
		if (global::World.Networked)
		{
			global::World.Spawn("Monument", "assets/bundled/prefabs/autospawn/" + this.ResourceFolder + "/");
			return;
		}
		global::Prefab<global::MonumentInfo>[] array = global::Prefab.Load<global::MonumentInfo>("assets/bundled/prefabs/autospawn/" + this.ResourceFolder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			return;
		}
		global::Prefab<global::MonumentInfo> random = array.GetRandom(ref seed);
		float height = global::TerrainMeta.HeightMap.GetHeight(base.transform.position);
		Vector3 position = new Vector3(base.transform.position.x, height, base.transform.position.z);
		Quaternion localRotation = random.Object.transform.localRotation;
		Vector3 localScale = random.Object.transform.localScale;
		random.ApplyDecorComponents(ref position, ref localRotation, ref localScale);
		global::World.AddPrefab("Monument", random, position, localRotation, localScale);
	}

	// Token: 0x04005190 RID: 20880
	public string ResourceFolder = string.Empty;
}
