using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Development.Attributes;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02001273 RID: 4723
[Development.Attributes.ResetStaticFields]
public abstract class PrefabAttribute : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x17000893 RID: 2195
	// (get) Token: 0x06006EB7 RID: 28343 RVA: 0x002754A8 File Offset: 0x002736A8
	public bool isClient
	{
		get
		{
			return !this.isServer;
		}
	}

	// Token: 0x17000894 RID: 2196
	// (get) Token: 0x06006EB8 RID: 28344 RVA: 0x002754B4 File Offset: 0x002736B4
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06006EB9 RID: 28345 RVA: 0x002754B8 File Offset: 0x002736B8
	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.fullName = name;
		this.hierachyName = base.transform.GetRecursiveName("");
		this.prefabID = global::StringPool.Get(name);
		this.instanceID = base.GetInstanceID();
		this.worldPosition = base.transform.position;
		this.worldRotation = base.transform.rotation;
		this.worldForward = base.transform.forward;
		this.localPosition = base.transform.localPosition;
		this.localScale = base.transform.localScale;
		this.localRotation = base.transform.localRotation;
		if (serverside)
		{
			this.prefabAttribute = global::PrefabAttribute.server;
			this.gameManager = global::GameManager.server;
			this.isServer = true;
		}
		this.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		if (!bundling)
		{
			if (serverside)
			{
				global::PrefabAttribute.server.Add(this.prefabID, this);
			}
			preProcess.RemoveComponent(this);
			preProcess.NominateForDeletion(base.gameObject);
		}
	}

	// Token: 0x06006EBA RID: 28346 RVA: 0x002755BC File Offset: 0x002737BC
	protected virtual void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x06006EBB RID: 28347
	protected abstract Type GetIndexedType();

	// Token: 0x06006EBC RID: 28348 RVA: 0x002755C0 File Offset: 0x002737C0
	public static bool operator ==(global::PrefabAttribute x, global::PrefabAttribute y)
	{
		return global::PrefabAttribute.ComparePrefabAttribute(x, y);
	}

	// Token: 0x06006EBD RID: 28349 RVA: 0x002755CC File Offset: 0x002737CC
	public static bool operator !=(global::PrefabAttribute x, global::PrefabAttribute y)
	{
		return !global::PrefabAttribute.ComparePrefabAttribute(x, y);
	}

	// Token: 0x06006EBE RID: 28350 RVA: 0x002755D8 File Offset: 0x002737D8
	public override bool Equals(object o)
	{
		global::PrefabAttribute prefabAttribute = o as global::PrefabAttribute;
		return prefabAttribute != null && global::PrefabAttribute.ComparePrefabAttribute(this, prefabAttribute);
	}

	// Token: 0x06006EBF RID: 28351 RVA: 0x002755F8 File Offset: 0x002737F8
	public override int GetHashCode()
	{
		if (this.hierachyName == null)
		{
			return base.GetHashCode();
		}
		return this.hierachyName.GetHashCode();
	}

	// Token: 0x06006EC0 RID: 28352 RVA: 0x00275614 File Offset: 0x00273814
	public static implicit operator bool(global::PrefabAttribute exists)
	{
		return exists != null;
	}

	// Token: 0x06006EC1 RID: 28353 RVA: 0x0027561C File Offset: 0x0027381C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool ComparePrefabAttribute(global::PrefabAttribute x, global::PrefabAttribute y)
	{
		bool flag = x == null;
		bool flag2 = y == null;
		return (flag && flag2) || (!flag && !flag2 && x.instanceID == y.instanceID);
	}

	// Token: 0x06006EC2 RID: 28354 RVA: 0x00275654 File Offset: 0x00273854
	public override string ToString()
	{
		if (this == null)
		{
			return "null";
		}
		return this.hierachyName;
	}

	// Token: 0x04006829 RID: 26665
	[NonSerialized]
	public Vector3 worldPosition;

	// Token: 0x0400682A RID: 26666
	[NonSerialized]
	public Quaternion worldRotation;

	// Token: 0x0400682B RID: 26667
	[NonSerialized]
	public Vector3 worldForward;

	// Token: 0x0400682C RID: 26668
	[NonSerialized]
	public Vector3 localPosition;

	// Token: 0x0400682D RID: 26669
	[NonSerialized]
	public Vector3 localScale;

	// Token: 0x0400682E RID: 26670
	[NonSerialized]
	public Quaternion localRotation;

	// Token: 0x0400682F RID: 26671
	[NonSerialized]
	public string fullName;

	// Token: 0x04006830 RID: 26672
	[NonSerialized]
	public string hierachyName;

	// Token: 0x04006831 RID: 26673
	[NonSerialized]
	public uint prefabID;

	// Token: 0x04006832 RID: 26674
	[NonSerialized]
	public int instanceID;

	// Token: 0x04006833 RID: 26675
	[NonSerialized]
	public global::PrefabAttribute.Library prefabAttribute;

	// Token: 0x04006834 RID: 26676
	[NonSerialized]
	public global::GameManager gameManager;

	// Token: 0x04006835 RID: 26677
	[NonSerialized]
	public bool isServer;

	// Token: 0x04006836 RID: 26678
	public static global::PrefabAttribute.Library server = new global::PrefabAttribute.Library(false, true);

	// Token: 0x02001274 RID: 4724
	public class AttributeCollection
	{
		// Token: 0x06006EC5 RID: 28357 RVA: 0x00275680 File Offset: 0x00273880
		internal List<global::PrefabAttribute> Find(Type t)
		{
			List<global::PrefabAttribute> list;
			if (this.attributes.TryGetValue(t, out list))
			{
				return list;
			}
			list = new List<global::PrefabAttribute>();
			this.attributes.Add(t, list);
			return list;
		}

		// Token: 0x06006EC6 RID: 28358 RVA: 0x002756B4 File Offset: 0x002738B4
		public T[] Find<T>()
		{
			if (this.cache == null)
			{
				this.cache = new Dictionary<Type, object>();
			}
			object obj;
			if (this.cache.TryGetValue(typeof(T), out obj))
			{
				return (T[])obj;
			}
			obj = this.Find(typeof(T)).Cast<T>().ToArray<T>();
			this.cache.Add(typeof(T), obj);
			return (T[])obj;
		}

		// Token: 0x06006EC7 RID: 28359 RVA: 0x0027572C File Offset: 0x0027392C
		public void Add(global::PrefabAttribute attribute)
		{
			List<global::PrefabAttribute> list = this.Find(attribute.GetIndexedType());
			Assert.IsTrue(!list.Contains(attribute), "AttributeCollection.Add: Adding twice to list");
			list.Add(attribute);
			this.cache = null;
		}

		// Token: 0x04006837 RID: 26679
		private Dictionary<Type, List<global::PrefabAttribute>> attributes = new Dictionary<Type, List<global::PrefabAttribute>>();

		// Token: 0x04006838 RID: 26680
		private Dictionary<Type, object> cache = new Dictionary<Type, object>();
	}

	// Token: 0x02001275 RID: 4725
	public class Library
	{
		// Token: 0x06006EC9 RID: 28361 RVA: 0x0027577C File Offset: 0x0027397C
		public Library(bool clientside, bool serverside)
		{
			this.clientside = clientside;
			this.serverside = serverside;
		}

		// Token: 0x06006ECA RID: 28362 RVA: 0x002757A0 File Offset: 0x002739A0
		public global::PrefabAttribute.AttributeCollection Find(uint prefabID, bool warmup = true)
		{
			global::PrefabAttribute.AttributeCollection attributeCollection;
			if (this.prefabs.TryGetValue(prefabID, out attributeCollection))
			{
				return attributeCollection;
			}
			attributeCollection = new global::PrefabAttribute.AttributeCollection();
			this.prefabs.Add(prefabID, attributeCollection);
			if (warmup && (!this.clientside || this.serverside))
			{
				if (!this.clientside && this.serverside)
				{
					global::GameManager.server.FindPrefab(prefabID);
				}
				else if (this.clientside)
				{
					bool flag = this.serverside;
				}
			}
			return attributeCollection;
		}

		// Token: 0x06006ECB RID: 28363 RVA: 0x00275814 File Offset: 0x00273A14
		public T Find<T>(uint prefabID) where T : global::PrefabAttribute
		{
			T[] array = this.Find(prefabID, true).Find<T>();
			if (array.Length == 0)
			{
				return default(T);
			}
			return array[0];
		}

		// Token: 0x06006ECC RID: 28364 RVA: 0x00275844 File Offset: 0x00273A44
		public bool Find<T>(uint prefabID, out T result) where T : global::PrefabAttribute
		{
			result = default(T);
			T[] array = this.Find(prefabID, true).Find<T>();
			if (array.Length == 0)
			{
				return false;
			}
			result = array[0];
			return true;
		}

		// Token: 0x06006ECD RID: 28365 RVA: 0x0027587C File Offset: 0x00273A7C
		public T[] FindAll<T>(uint prefabID) where T : global::PrefabAttribute
		{
			return this.Find(prefabID, true).Find<T>();
		}

		// Token: 0x06006ECE RID: 28366 RVA: 0x0027588C File Offset: 0x00273A8C
		public void Add(uint prefabID, global::PrefabAttribute attribute)
		{
			this.Find(prefabID, false).Add(attribute);
		}

		// Token: 0x06006ECF RID: 28367 RVA: 0x0027589C File Offset: 0x00273A9C
		public void Invalidate(uint prefabID)
		{
			this.prefabs.Remove(prefabID);
		}

		// Token: 0x06006ED0 RID: 28368 RVA: 0x002758AC File Offset: 0x00273AAC
		public void InvalidateAll()
		{
			this.prefabs.Clear();
		}

		// Token: 0x04006839 RID: 26681
		public bool clientside;

		// Token: 0x0400683A RID: 26682
		public bool serverside;

		// Token: 0x0400683B RID: 26683
		public Dictionary<uint, global::PrefabAttribute.AttributeCollection> prefabs = new Dictionary<uint, global::PrefabAttribute.AttributeCollection>();
	}
}
