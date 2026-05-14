using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000B6E RID: 2926
public class TriggerBase : global::BaseMonoBehaviour
{
	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x060057F2 RID: 22514 RVA: 0x001F22BC File Offset: 0x001F04BC
	// (set) Token: 0x060057F3 RID: 22515 RVA: 0x001F22C4 File Offset: 0x001F04C4
	public LayerMask InterestLayers
	{
		get
		{
			return this.interestLayers;
		}
		set
		{
			this.interestLayers = value;
			this.UpdateExcludeLayers();
		}
	}

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x060057F4 RID: 22516 RVA: 0x001F22D4 File Offset: 0x001F04D4
	public bool HasAnyContents
	{
		get
		{
			return !this.contents.IsNullOrEmpty<GameObject>();
		}
	}

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x060057F5 RID: 22517 RVA: 0x001F22E4 File Offset: 0x001F04E4
	public bool HasAnyEntityContents
	{
		get
		{
			return !this.entityContents.IsNullOrEmpty<global::BaseEntity>();
		}
	}

	// Token: 0x060057F6 RID: 22518 RVA: 0x001F22F4 File Offset: 0x001F04F4
	protected virtual void Awake()
	{
		global::TriggerBase._allTriggerBase.Add(this);
		this.UpdateExcludeLayers();
	}

	// Token: 0x060057F7 RID: 22519 RVA: 0x001F2308 File Offset: 0x001F0508
	private void UpdateExcludeLayers()
	{
		if (!global::TriggerBase.UseExcludeLayers)
		{
			return;
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		base.gameObject.GetComponentsInChildren<Collider>(list);
		int num = ~this.interestLayers;
		foreach (Collider collider in list)
		{
			if (collider.isTrigger)
			{
				Collider collider2 = collider;
				collider2.excludeLayers |= num;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x060057F8 RID: 22520 RVA: 0x001F23A0 File Offset: 0x001F05A0
	// (set) Token: 0x060057F9 RID: 22521 RVA: 0x001F23A8 File Offset: 0x001F05A8
	[ServerVar]
	[ClientVar]
	public static bool UseExcludeLayers
	{
		get
		{
			return global::TriggerBase._useExcludeLayers;
		}
		set
		{
			if (global::TriggerBase._useExcludeLayers != value)
			{
				if (global::TriggerBase._useExcludeLayers)
				{
					global::TriggerBase.ClearExcludeLayers();
				}
				if (!global::TriggerBase._useExcludeLayers)
				{
					global::TriggerBase.SetExcludeLayers();
				}
			}
			global::TriggerBase._useExcludeLayers = value;
		}
	}

	// Token: 0x060057FA RID: 22522 RVA: 0x001F23D0 File Offset: 0x001F05D0
	[ServerVar]
	public static void ClearExcludeLayers()
	{
		Debug.Log(string.Format("Clearing ExcludeLayers for {0} triggers", global::TriggerBase._allTriggerBase.Count));
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		foreach (global::TriggerBase triggerBase in global::TriggerBase._allTriggerBase)
		{
			if (!(triggerBase == null))
			{
				triggerBase.gameObject.GetComponentsInChildren<Collider>(list);
				foreach (Collider collider in list)
				{
					if (collider.isTrigger)
					{
						collider.excludeLayers = 0;
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x060057FB RID: 22523 RVA: 0x001F24A8 File Offset: 0x001F06A8
	[ServerVar]
	public static void SetExcludeLayers()
	{
		Debug.Log(string.Format("Setting ExcludeLayers for {0} triggers", global::TriggerBase._allTriggerBase.Count));
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		foreach (global::TriggerBase triggerBase in global::TriggerBase._allTriggerBase)
		{
			if (!(triggerBase == null))
			{
				triggerBase.gameObject.GetComponentsInChildren<Collider>(list);
				int intVal = ~triggerBase.interestLayers;
				foreach (Collider collider in list)
				{
					if (collider.isTrigger)
					{
						collider.excludeLayers = intVal;
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x060057FC RID: 22524 RVA: 0x001F2590 File Offset: 0x001F0790
	public virtual GameObject InterestedInObject(GameObject obj)
	{
		int num = 1 << obj.layer;
		if ((this.interestLayers.value & num) != num)
		{
			return null;
		}
		return obj;
	}

	// Token: 0x060057FD RID: 22525 RVA: 0x001F25BC File Offset: 0x001F07BC
	internal virtual GameObject InterestedInObjectExitOnly(GameObject obj)
	{
		return this.InterestedInObject(obj);
	}

	// Token: 0x060057FE RID: 22526 RVA: 0x001F25C8 File Offset: 0x001F07C8
	internal virtual GameObject InterestedInObjectEnterOnly(GameObject obj)
	{
		return this.InterestedInObject(obj);
	}

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x060057FF RID: 22527 RVA: 0x001F25D4 File Offset: 0x001F07D4
	// (set) Token: 0x06005800 RID: 22528 RVA: 0x001F25DC File Offset: 0x001F07DC
	private protected bool IsBeingDisabled { protected get; private set; }

	// Token: 0x06005801 RID: 22529 RVA: 0x001F25E8 File Offset: 0x001F07E8
	protected virtual void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		if (this.contents == null)
		{
			return;
		}
		this.IsBeingDisabled = true;
		foreach (GameObject targetObj in this.contents.ToArray<GameObject>())
		{
			this.OnTriggerExitImpl(targetObj);
		}
		this.IsBeingDisabled = false;
		this.contents = null;
	}

	// Token: 0x06005802 RID: 22530 RVA: 0x001F2640 File Offset: 0x001F0840
	public virtual void OnEntityEnter(global::BaseEntity ent)
	{
		if (ent == null)
		{
			return;
		}
		if (this.entityContents == null)
		{
			this.entityContents = new HashSet<global::BaseEntity>();
		}
		if (Interface.CallHook("OnEntityEnter", this, ent) != null)
		{
			return;
		}
		this.entityContents.Add(ent);
		Action<global::BaseNetworkable> onEntityEnterTrigger = this.OnEntityEnterTrigger;
		if (onEntityEnterTrigger == null)
		{
			return;
		}
		onEntityEnterTrigger(ent);
	}

	// Token: 0x06005803 RID: 22531 RVA: 0x001F2698 File Offset: 0x001F0898
	public virtual void OnEntityLeave(global::BaseEntity ent)
	{
		if (this.entityContents == null)
		{
			return;
		}
		if (Interface.CallHook("OnEntityLeave", this, ent) != null)
		{
			return;
		}
		this.entityContents.Remove(ent);
		Action<global::BaseNetworkable> onEntityLeaveTrigger = this.OnEntityLeaveTrigger;
		if (onEntityLeaveTrigger == null)
		{
			return;
		}
		onEntityLeaveTrigger(ent);
	}

	// Token: 0x06005804 RID: 22532 RVA: 0x001F26D4 File Offset: 0x001F08D4
	public virtual void OnObjectAdded(GameObject obj, Collider col)
	{
		if (obj == null)
		{
			return;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity)
		{
			baseEntity.EnterTrigger(this);
			this.OnEntityEnter(baseEntity);
		}
	}

	// Token: 0x06005805 RID: 22533 RVA: 0x001F270C File Offset: 0x001F090C
	public virtual void OnObjectRemoved(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(true);
		if (baseEntity)
		{
			bool flag = false;
			foreach (GameObject gameObject in this.contents)
			{
				if (gameObject == null)
				{
					Debug.LogWarning("Trigger " + this.ToString() + " contains null object.");
				}
				else if (gameObject.ToBaseEntity(true) == baseEntity)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				baseEntity.LeaveTrigger(this);
				this.OnEntityLeave(baseEntity);
			}
		}
	}

	// Token: 0x06005806 RID: 22534 RVA: 0x001F27C0 File Offset: 0x001F09C0
	public void RemoveInvalidEntities()
	{
		if (this.entityContents.IsNullOrEmpty<global::BaseEntity>())
		{
			return;
		}
		Collider component = base.GetComponent<Collider>();
		if (component == null)
		{
			return;
		}
		Bounds bounds = component.bounds;
		bounds.Expand(1f);
		List<global::BaseEntity> list = null;
		foreach (global::BaseEntity baseEntity in this.entityContents)
		{
			if (baseEntity == null)
			{
				if (ConVar.Debugging.checktriggers)
				{
					Debug.LogWarning("Trigger " + this.ToString() + " contains destroyed entity.");
				}
				if (list == null)
				{
					list = Facepunch.Pool.Get<List<global::BaseEntity>>();
				}
				list.Add(baseEntity);
			}
			else if (!bounds.Contains(baseEntity.ClosestPoint(base.transform.position)))
			{
				if (ConVar.Debugging.checktriggers)
				{
					Debug.LogWarning("Trigger " + this.ToString() + " contains entity that is too far away: " + baseEntity.ToString());
				}
				if (list == null)
				{
					list = Facepunch.Pool.Get<List<global::BaseEntity>>();
				}
				list.Add(baseEntity);
			}
		}
		if (list != null)
		{
			foreach (global::BaseEntity ent in list)
			{
				this.RemoveEntity(ent);
			}
			Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}
	}

	// Token: 0x06005807 RID: 22535 RVA: 0x001F2924 File Offset: 0x001F0B24
	public bool CheckEntity(global::BaseEntity ent)
	{
		if (ent == null)
		{
			return true;
		}
		Collider component = base.GetComponent<Collider>();
		if (component == null)
		{
			return true;
		}
		Bounds bounds = component.bounds;
		bounds.Expand(1f);
		return bounds.Contains(ent.ClosestPoint(base.transform.position));
	}

	// Token: 0x06005808 RID: 22536 RVA: 0x001F297C File Offset: 0x001F0B7C
	public virtual void OnObjects()
	{
	}

	// Token: 0x06005809 RID: 22537 RVA: 0x001F2980 File Offset: 0x001F0B80
	public virtual void OnEmpty()
	{
		this.contents = null;
		this.entityContents = null;
	}

	// Token: 0x0600580A RID: 22538 RVA: 0x001F2990 File Offset: 0x001F0B90
	public void RemoveObject(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		Collider component = obj.GetComponent<Collider>();
		if (component == null)
		{
			return;
		}
		this.OnTriggerExit(component);
	}

	// Token: 0x0600580B RID: 22539 RVA: 0x001F29C0 File Offset: 0x001F0BC0
	public void RemoveEntity(global::BaseEntity ent)
	{
		if (this == null || this.contents == null || ent == null)
		{
			return;
		}
		List<GameObject> list = Facepunch.Pool.Get<List<GameObject>>();
		foreach (GameObject gameObject in this.contents)
		{
			if (gameObject != null && gameObject.ToBaseEntity(true) == ent)
			{
				list.Add(gameObject);
			}
		}
		foreach (GameObject targetObj in list)
		{
			this.OnTriggerExitImpl(targetObj);
		}
		Facepunch.Pool.FreeUnmanaged<GameObject>(ref list);
	}

	// Token: 0x0600580C RID: 22540 RVA: 0x001F2A94 File Offset: 0x001F0C94
	public void OnTriggerEnter(Collider collider)
	{
		if (this == null)
		{
			return;
		}
		if (!base.enabled)
		{
			return;
		}
		using (TimeWarning.New("TriggerBase.OnTriggerEnter", 0))
		{
			GameObject gameObject = this.InterestedInObjectEnterOnly(collider.gameObject);
			if (gameObject == null)
			{
				return;
			}
			if (this.contents == null)
			{
				this.contents = new HashSet<GameObject>();
			}
			if (this.contents.Contains(gameObject))
			{
				return;
			}
			bool count = this.contents.Count != 0;
			this.contents.Add(gameObject);
			this.OnObjectAdded(gameObject, collider);
			if (!count && this.contents.Count == 1)
			{
				this.OnObjects();
			}
		}
		if (ConVar.Debugging.checktriggers)
		{
			this.RemoveInvalidEntities();
		}
	}

	// Token: 0x0600580D RID: 22541 RVA: 0x001F2B5C File Offset: 0x001F0D5C
	internal virtual bool SkipOnTriggerExit(Collider collider)
	{
		return false;
	}

	// Token: 0x0600580E RID: 22542 RVA: 0x001F2B60 File Offset: 0x001F0D60
	public void OnTriggerExit(Collider collider)
	{
		if (this == null)
		{
			return;
		}
		if (collider == null)
		{
			return;
		}
		if (this.SkipOnTriggerExit(collider))
		{
			return;
		}
		GameObject gameObject = this.InterestedInObjectExitOnly(collider.gameObject);
		if (gameObject == null)
		{
			return;
		}
		this.OnTriggerExitImpl(gameObject);
		if (ConVar.Debugging.checktriggers)
		{
			this.RemoveInvalidEntities();
		}
	}

	// Token: 0x0600580F RID: 22543 RVA: 0x001F2BB8 File Offset: 0x001F0DB8
	public void OnTriggerExitImpl(GameObject targetObj)
	{
		if (this.contents == null)
		{
			return;
		}
		if (!this.contents.Contains(targetObj))
		{
			return;
		}
		this.contents.Remove(targetObj);
		this.OnObjectRemoved(targetObj);
		if (this.contents == null || this.contents.Count == 0)
		{
			this.OnEmpty();
		}
	}

	// Token: 0x040045E1 RID: 17889
	[SerializeField]
	private LayerMask interestLayers;

	// Token: 0x040045E2 RID: 17890
	[NonSerialized]
	public HashSet<GameObject> contents;

	// Token: 0x040045E3 RID: 17891
	[NonSerialized]
	public HashSet<global::BaseEntity> entityContents;

	// Token: 0x040045E4 RID: 17892
	public Action<global::BaseNetworkable> OnEntityEnterTrigger;

	// Token: 0x040045E5 RID: 17893
	public Action<global::BaseNetworkable> OnEntityLeaveTrigger;

	// Token: 0x040045E6 RID: 17894
	private static bool _useExcludeLayers;

	// Token: 0x040045E7 RID: 17895
	private static readonly List<global::TriggerBase> _allTriggerBase = new List<global::TriggerBase>();
}
