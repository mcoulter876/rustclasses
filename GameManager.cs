using System;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000AAC RID: 2732
public class GameManager
{
	// Token: 0x060054FC RID: 21756 RVA: 0x001E45B8 File Offset: 0x001E27B8
	public void Reset()
	{
		this.pool.Clear(null);
	}

	// Token: 0x060054FD RID: 21757 RVA: 0x001E45C8 File Offset: 0x001E27C8
	public GameManager(bool clientside, bool serverside)
	{
		this.Clientside = clientside;
		this.Serverside = serverside;
		this.preProcessed = new global::PrefabPreProcess(clientside, serverside, false);
		this.pool = new global::PrefabPoolCollection(clientside);
	}

	// Token: 0x060054FE RID: 21758 RVA: 0x001E45F8 File Offset: 0x001E27F8
	public GameObject FindPrefab(uint prefabID)
	{
		string text = global::StringPool.Get(prefabID);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return this.FindPrefab(text);
	}

	// Token: 0x060054FF RID: 21759 RVA: 0x001E4620 File Offset: 0x001E2820
	public GameObject FindPrefab(global::BaseEntity ent)
	{
		if (ent == null)
		{
			return null;
		}
		return this.FindPrefab(ent.PrefabName);
	}

	// Token: 0x06005500 RID: 21760 RVA: 0x001E463C File Offset: 0x001E283C
	public GameObject FindPrefab(string strPrefab)
	{
		GameObject gameObject = this.preProcessed.Find(strPrefab);
		if (gameObject != null)
		{
			return gameObject;
		}
		gameObject = FileSystem.LoadPrefab(strPrefab);
		if (gameObject == null)
		{
			return null;
		}
		try
		{
			this.preProcessed.Process(strPrefab, gameObject, false);
		}
		catch
		{
			Debug.LogError("Failed to preprocess prefab: " + strPrefab);
			throw;
		}
		GameObject gameObject2 = this.preProcessed.Find(strPrefab);
		if (!(gameObject2 != null))
		{
			return gameObject;
		}
		return gameObject2;
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x001E46C0 File Offset: 0x001E28C0
	public GameObject CreatePrefab(string strPrefab, Vector3 pos, Quaternion rot, Vector3 scale, bool active = true)
	{
		GameObject gameObject = this.Instantiate(strPrefab, pos, rot);
		if (gameObject)
		{
			gameObject.transform.localScale = scale;
			if (active)
			{
				gameObject.AwakeFromInstantiate();
			}
		}
		return gameObject;
	}

	// Token: 0x06005502 RID: 21762 RVA: 0x001E46F8 File Offset: 0x001E28F8
	public GameObject CreatePrefab(string strPrefab, Vector3 pos, Quaternion rot, bool active = true)
	{
		GameObject gameObject = this.Instantiate(strPrefab, pos, rot);
		if (gameObject && active)
		{
			gameObject.AwakeFromInstantiate();
		}
		return gameObject;
	}

	// Token: 0x06005503 RID: 21763 RVA: 0x001E4724 File Offset: 0x001E2924
	public GameObject CreatePrefab(string strPrefab, bool active = true)
	{
		GameObject gameObject = this.Instantiate(strPrefab, Vector3.zero, Quaternion.identity);
		if (gameObject && active)
		{
			gameObject.AwakeFromInstantiate();
		}
		return gameObject;
	}

	// Token: 0x06005504 RID: 21764 RVA: 0x001E4758 File Offset: 0x001E2958
	public GameObject CreatePrefab(string strPrefab, Transform parent, bool active = true, bool resetScale = true)
	{
		GameObject gameObject = this.Instantiate(strPrefab, parent.position, parent.rotation);
		if (gameObject)
		{
			gameObject.transform.SetParent(parent, false);
			gameObject.Identity(resetScale);
			if (active)
			{
				gameObject.AwakeFromInstantiate();
			}
		}
		return gameObject;
	}

	// Token: 0x06005505 RID: 21765 RVA: 0x001E47A0 File Offset: 0x001E29A0
	public global::BaseEntity CreateEntity(string strPrefab, Vector3 pos = default(Vector3), Quaternion rot = default(Quaternion), bool startActive = true)
	{
		if (string.IsNullOrEmpty(strPrefab))
		{
			return null;
		}
		GameObject gameObject = this.CreatePrefab(strPrefab, pos, rot, startActive);
		if (gameObject == null)
		{
			return null;
		}
		global::BaseEntity component = gameObject.GetComponent<global::BaseEntity>();
		if (component == null)
		{
			Debug.LogError("CreateEntity called on a prefab that isn't an entity! " + strPrefab);
			UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		if (component.CompareTag("CannotBeCreated"))
		{
			Debug.LogWarning("CreateEntity called on a prefab that has the CannotBeCreated tag set. " + strPrefab);
			UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		return component;
	}

	// Token: 0x06005506 RID: 21766 RVA: 0x001E481C File Offset: 0x001E2A1C
	private GameObject Instantiate(string strPrefab, Vector3 pos, Quaternion rot)
	{
		if (!strPrefab.IsLower())
		{
			Debug.LogWarning("Converting prefab name to lowercase: " + strPrefab);
			strPrefab = strPrefab.ToLower();
		}
		GameObject gameObject = this.FindPrefab(strPrefab);
		if (!gameObject)
		{
			Debug.LogError("Couldn't find prefab \"" + strPrefab + "\"");
			return null;
		}
		GameObject gameObject2 = this.pool.Pop(global::StringPool.Get(strPrefab), pos, rot);
		if (gameObject2 == null)
		{
			gameObject2 = Facepunch.Instantiate.GameObject(gameObject, pos, rot);
			gameObject2.name = strPrefab;
		}
		else
		{
			gameObject2.transform.localScale = gameObject.transform.localScale;
		}
		if (!this.Clientside && this.Serverside && gameObject2.transform.parent == null && UnityEngine.Application.isPlaying)
		{
			Scene entityScene = Rust.Server.EntityScene;
			if (!entityScene.IsValid() || !entityScene.isLoaded)
			{
				global::GameManager.Destroy(gameObject2, 0f);
				return null;
			}
			SceneManager.MoveGameObjectToScene(gameObject2, entityScene);
		}
		return gameObject2;
	}

	// Token: 0x06005507 RID: 21767 RVA: 0x001E490C File Offset: 0x001E2B0C
	public static void Destroy(Component component, float delay = 0f)
	{
		if ((component as global::BaseEntity).IsValid())
		{
			Debug.LogError("Trying to destroy an entity without killing it first: " + component.name);
		}
		UnityEngine.Object.Destroy(component, delay);
	}

	// Token: 0x06005508 RID: 21768 RVA: 0x001E4938 File Offset: 0x001E2B38
	public static void Destroy(GameObject instance, float delay = 0f)
	{
		if (!instance)
		{
			return;
		}
		if (instance.GetComponent<global::BaseEntity>().IsValid())
		{
			Debug.LogError("Trying to destroy an entity without killing it first: " + instance.name);
		}
		UnityEngine.Object.Destroy(instance, delay);
	}

	// Token: 0x06005509 RID: 21769 RVA: 0x001E496C File Offset: 0x001E2B6C
	public static void DestroyImmediate(Component component, bool allowDestroyingAssets = false)
	{
		if ((component as global::BaseEntity).IsValid())
		{
			Debug.LogError("Trying to destroy an entity without killing it first: " + component.name);
		}
		UnityEngine.Object.DestroyImmediate(component, allowDestroyingAssets);
	}

	// Token: 0x0600550A RID: 21770 RVA: 0x001E4998 File Offset: 0x001E2B98
	public static void DestroyImmediate(GameObject instance, bool allowDestroyingAssets = false)
	{
		if (instance.GetComponent<global::BaseEntity>().IsValid())
		{
			Debug.LogError("Trying to destroy an entity without killing it first: " + instance.name);
		}
		UnityEngine.Object.DestroyImmediate(instance, allowDestroyingAssets);
	}

	// Token: 0x0600550B RID: 21771 RVA: 0x001E49C4 File Offset: 0x001E2BC4
	public void Retire(GameObject instance)
	{
		if (!instance)
		{
			return;
		}
		using (TimeWarning.New("GameManager.Retire", 0))
		{
			if (instance.GetComponent<global::BaseEntity>().IsValid())
			{
				Debug.LogError("Trying to retire an entity without killing it first: " + instance.name);
			}
			if (!Rust.Application.isUnloadingWorld && global::LevelManager.isLoaded && ConVar.Pool.enabled && instance.SupportsPooling())
			{
				this.pool.Push(instance);
			}
			else
			{
				UnityEngine.Object.Destroy(instance);
			}
		}
	}

	// Token: 0x040042D6 RID: 17110
	public static global::GameManager server = new global::GameManager(false, true);

	// Token: 0x040042D7 RID: 17111
	public global::PrefabPreProcess preProcessed;

	// Token: 0x040042D8 RID: 17112
	public global::PrefabPoolCollection pool;

	// Token: 0x040042D9 RID: 17113
	public bool Clientside;

	// Token: 0x040042DA RID: 17114
	public bool Serverside;

	// Token: 0x040042DB RID: 17115
	public const bool InUnitTest = false;
}
