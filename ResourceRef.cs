using System;
using UnityEngine;

// Token: 0x020012EB RID: 4843
[Serializable]
public class ResourceRef<T> where T : UnityEngine.Object
{
	// Token: 0x170008C8 RID: 2248
	// (get) Token: 0x060070F3 RID: 28915 RVA: 0x0027F864 File Offset: 0x0027DA64
	public bool isValid
	{
		get
		{
			return !string.IsNullOrEmpty(this.guid);
		}
	}

	// Token: 0x060070F4 RID: 28916 RVA: 0x0027F874 File Offset: 0x0027DA74
	public virtual T Get()
	{
		if (this._cachedObject == null)
		{
			this._cachedObject = (global::GameManifest.GUIDToObject(this.guid) as T);
		}
		return this._cachedObject;
	}

	// Token: 0x170008C9 RID: 2249
	// (get) Token: 0x060070F5 RID: 28917 RVA: 0x0027F8AC File Offset: 0x0027DAAC
	public string resourcePath
	{
		get
		{
			return global::GameManifest.GUIDToPath(this.guid);
		}
	}

	// Token: 0x170008CA RID: 2250
	// (get) Token: 0x060070F6 RID: 28918 RVA: 0x0027F8BC File Offset: 0x0027DABC
	public uint resourceID
	{
		get
		{
			return global::StringPool.Get(this.resourcePath);
		}
	}

	// Token: 0x04006949 RID: 26953
	public string guid;

	// Token: 0x0400694A RID: 26954
	protected T _cachedObject;
}
