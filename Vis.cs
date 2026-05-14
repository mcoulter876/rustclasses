using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BA9 RID: 2985
public static class Vis
{
	// Token: 0x0600592A RID: 22826 RVA: 0x001F8724 File Offset: 0x001F6924
	private static void Buffer(Vector3 position, float radius, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(position, layerMask);
		int num = global::Vis.colCount;
		global::Vis.colCount = Physics.OverlapSphereNonAlloc(position, radius, global::Vis.colBuffer, layerMask, triggerInteraction);
		for (int i = global::Vis.colCount; i < num; i++)
		{
			global::Vis.colBuffer[i] = null;
		}
		if (global::Vis.colCount >= global::Vis.colBuffer.Length)
		{
			Debug.LogWarning("Vis query is exceeding collider buffer length.");
			global::Vis.colCount = global::Vis.colBuffer.Length;
		}
	}

	// Token: 0x0600592B RID: 22827 RVA: 0x001F8790 File Offset: 0x001F6990
	public static bool AnyColliders(Vector3 position, float radius, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
	{
		global::Vis.Buffer(position, radius, layerMask, triggerInteraction);
		return global::Vis.colCount > 0;
	}

	// Token: 0x0600592C RID: 22828 RVA: 0x001F87A4 File Offset: 0x001F69A4
	public static void Colliders<T>(Vector3 position, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Collider
	{
		global::Vis.Buffer(position, radius, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			T t = global::Vis.colBuffer[i] as T;
			if (!(t == null) && t.enabled)
			{
				list.Add(t);
			}
		}
	}

	// Token: 0x0600592D RID: 22829 RVA: 0x001F8800 File Offset: 0x001F6A00
	public static void Components<T>(Vector3 position, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Component
	{
		global::Vis.Buffer(position, radius, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				T component = collider.GetComponent<T>();
				if (!(component == null))
				{
					list.Add(component);
				}
			}
		}
	}

	// Token: 0x0600592E RID: 22830 RVA: 0x001F885C File Offset: 0x001F6A5C
	public static void Entities<T>(Vector3 position, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : class
	{
		global::Vis.Buffer(position, radius, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity == null))
				{
					T t = baseEntity as T;
					if (t == null && baseEntity.AlsoVisCheckParent)
					{
						t = (baseEntity.GetParentEntity() as T);
					}
					if (t != null && !global::Vis.hashSet.Contains(t))
					{
						global::Vis.hashSet.Add(t);
						list.Add(t);
					}
				}
			}
		}
	}

	// Token: 0x0600592F RID: 22831 RVA: 0x001F891C File Offset: 0x001F6B1C
	public static void EntityComponents<T>(Vector3 position, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : global::EntityComponentBase
	{
		global::Vis.Buffer(position, radius, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity == null) && !global::Vis.hashSet.Contains(baseEntity))
				{
					global::Vis.hashSet.Add(baseEntity);
					T component = baseEntity.GetComponent<T>();
					if (!(component == null))
					{
						list.Add(component);
					}
				}
			}
		}
	}

	// Token: 0x06005930 RID: 22832 RVA: 0x001F89AC File Offset: 0x001F6BAC
	private static void Buffer(OBB bounds, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(bounds.position, layerMask);
		int num = global::Vis.colCount;
		global::Vis.colCount = Physics.OverlapBoxNonAlloc(bounds.position, bounds.extents, global::Vis.colBuffer, bounds.rotation, layerMask, triggerInteraction);
		for (int i = global::Vis.colCount; i < num; i++)
		{
			global::Vis.colBuffer[i] = null;
		}
		if (global::Vis.colCount >= global::Vis.colBuffer.Length)
		{
			Debug.LogWarning("Vis query is exceeding collider buffer length.");
			global::Vis.colCount = global::Vis.colBuffer.Length;
		}
	}

	// Token: 0x06005931 RID: 22833 RVA: 0x001F8A2C File Offset: 0x001F6C2C
	public static void Colliders<T>(OBB bounds, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Collider
	{
		global::Vis.Buffer(bounds, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			T t = global::Vis.colBuffer[i] as T;
			if (!(t == null) && t.enabled)
			{
				list.Add(t);
			}
		}
	}

	// Token: 0x06005932 RID: 22834 RVA: 0x001F8A88 File Offset: 0x001F6C88
	public static void Components<T>(OBB bounds, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Component
	{
		global::Vis.Buffer(bounds, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				T component = collider.GetComponent<T>();
				if (!(component == null))
				{
					list.Add(component);
				}
			}
		}
	}

	// Token: 0x06005933 RID: 22835 RVA: 0x001F8AE4 File Offset: 0x001F6CE4
	public static void Entities<T>(OBB bounds, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : class
	{
		global::Vis.Buffer(bounds, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity == null))
				{
					T t = baseEntity as T;
					if (t == null && baseEntity.AlsoVisCheckParent)
					{
						t = (baseEntity.GetParentEntity() as T);
					}
					if (t != null && !global::Vis.hashSet.Contains(t))
					{
						global::Vis.hashSet.Add(t);
						list.Add(t);
					}
				}
			}
		}
	}

	// Token: 0x06005934 RID: 22836 RVA: 0x001F8BA4 File Offset: 0x001F6DA4
	public static void EntityComponents<T>(OBB bounds, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : global::EntityComponentBase
	{
		global::Vis.Buffer(bounds, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity == null) && !global::Vis.hashSet.Contains(baseEntity))
				{
					global::Vis.hashSet.Add(baseEntity);
					T component = baseEntity.GetComponent<T>();
					if (!(component == null))
					{
						list.Add(component);
					}
				}
			}
		}
	}

	// Token: 0x06005935 RID: 22837 RVA: 0x001F8C34 File Offset: 0x001F6E34
	private static void Buffer(Vector3 startPosition, Vector3 endPosition, float radius, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide)
	{
		layerMask = global::GamePhysics.HandleIgnoreCollision(startPosition, layerMask);
		int num = global::Vis.colCount;
		global::Vis.colCount = Physics.OverlapCapsuleNonAlloc(startPosition, endPosition, radius, global::Vis.colBuffer, layerMask, triggerInteraction);
		for (int i = global::Vis.colCount; i < num; i++)
		{
			global::Vis.colBuffer[i] = null;
		}
		if (global::Vis.colCount >= global::Vis.colBuffer.Length)
		{
			Debug.LogWarning("Vis query is exceeding collider buffer length.");
			global::Vis.colCount = global::Vis.colBuffer.Length;
		}
	}

	// Token: 0x06005936 RID: 22838 RVA: 0x001F8CA4 File Offset: 0x001F6EA4
	public static void Colliders<T>(Vector3 startPosition, Vector3 endPosition, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Collider
	{
		global::Vis.Buffer(startPosition, endPosition, radius, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			T t = global::Vis.colBuffer[i] as T;
			if (!(t == null) && t.enabled)
			{
				list.Add(t);
			}
		}
	}

	// Token: 0x06005937 RID: 22839 RVA: 0x001F8D04 File Offset: 0x001F6F04
	public static void Components<T>(Vector3 startPosition, Vector3 endPosition, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : Component
	{
		global::Vis.Buffer(startPosition, endPosition, radius, layerMask, triggerInteraction);
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				T component = collider.GetComponent<T>();
				if (!(component == null))
				{
					list.Add(component);
				}
			}
		}
	}

	// Token: 0x06005938 RID: 22840 RVA: 0x001F8D64 File Offset: 0x001F6F64
	public static void Entities<T>(Vector3 startPosition, Vector3 endPosition, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : class
	{
		global::Vis.Buffer(startPosition, endPosition, radius, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				T t = collider.ToBaseEntity(false) as T;
				if (t != null && !global::Vis.hashSet.Contains(t))
				{
					global::Vis.hashSet.Add(t);
					list.Add(t);
				}
			}
		}
	}

	// Token: 0x06005939 RID: 22841 RVA: 0x001F8DF4 File Offset: 0x001F6FF4
	public static void EntityComponents<T>(Vector3 startPosition, Vector3 endPosition, float radius, List<T> list, int layerMask = -1, QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide) where T : global::EntityComponentBase
	{
		global::Vis.Buffer(startPosition, endPosition, radius, layerMask, triggerInteraction);
		global::Vis.hashSet.Clear();
		for (int i = 0; i < global::Vis.colCount; i++)
		{
			Collider collider = global::Vis.colBuffer[i];
			if (!(collider == null) && collider.enabled)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity == null) && !global::Vis.hashSet.Contains(baseEntity))
				{
					global::Vis.hashSet.Add(baseEntity);
					T component = baseEntity.GetComponent<T>();
					if (!(component == null))
					{
						list.Add(component);
					}
				}
			}
		}
	}

	// Token: 0x040046B5 RID: 18101
	private static int colCount = 0;

	// Token: 0x040046B6 RID: 18102
	public static Collider[] colBuffer = new Collider[32768];

	// Token: 0x040046B7 RID: 18103
	private static HashSet<object> hashSet = new HashSet<object>();
}
