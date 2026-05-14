using System;
using Network;
using SilentOrbit.ProtocolBuffers;
using UnityEngine;

// Token: 0x0200128C RID: 4748
public static class NetworkWriteEx
{
	// Token: 0x06006F15 RID: 28437 RVA: 0x002769A8 File Offset: 0x00274BA8
	public static void WriteObject<T>(this NetWrite write, T obj)
	{
		if (typeof(T) == typeof(Vector3))
		{
			Vector3 vector = GenericsUtil.Cast<T, Vector3>(obj);
			write.Vector3(vector);
			return;
		}
		if (typeof(T) == typeof(Vector4))
		{
			Vector4 vector2 = GenericsUtil.Cast<T, Vector4>(obj);
			write.Vector4(vector2);
			return;
		}
		if (typeof(T) == typeof(Ray))
		{
			Ray ray = GenericsUtil.Cast<T, Ray>(obj);
			write.Ray(ray);
			return;
		}
		if (typeof(T) == typeof(float))
		{
			write.Float(GenericsUtil.Cast<T, float>(obj));
			return;
		}
		if (typeof(T) == typeof(short))
		{
			write.Int16(GenericsUtil.Cast<T, short>(obj));
			return;
		}
		if (typeof(T) == typeof(ushort))
		{
			write.UInt16(GenericsUtil.Cast<T, ushort>(obj));
			return;
		}
		if (typeof(T) == typeof(int))
		{
			write.Int32(GenericsUtil.Cast<T, int>(obj));
			return;
		}
		if (typeof(T) == typeof(uint))
		{
			write.UInt32(GenericsUtil.Cast<T, uint>(obj));
			return;
		}
		if (typeof(T) == typeof(byte[]))
		{
			write.Bytes(GenericsUtil.Cast<T, byte[]>(obj));
			return;
		}
		if (typeof(T) == typeof(long))
		{
			write.Int64(GenericsUtil.Cast<T, long>(obj));
			return;
		}
		if (typeof(T) == typeof(ulong))
		{
			write.UInt64(GenericsUtil.Cast<T, ulong>(obj));
			return;
		}
		if (typeof(T) == typeof(string))
		{
			write.String(GenericsUtil.Cast<T, string>(obj), false);
			return;
		}
		if (typeof(T) == typeof(sbyte))
		{
			write.Int8(GenericsUtil.Cast<T, sbyte>(obj));
			return;
		}
		if (typeof(T) == typeof(byte))
		{
			write.UInt8(GenericsUtil.Cast<T, byte>(obj));
			return;
		}
		if (typeof(T) == typeof(bool))
		{
			write.Bool(GenericsUtil.Cast<T, bool>(obj));
			return;
		}
		if (typeof(T) == typeof(Color))
		{
			Color color = GenericsUtil.Cast<T, Color>(obj);
			write.Color(color);
			return;
		}
		if (typeof(T) == typeof(Color32))
		{
			Color32 color2 = GenericsUtil.Cast<T, Color32>(obj);
			write.Color32(color2);
			return;
		}
		if (typeof(T) == typeof(NetworkableId))
		{
			write.EntityID(GenericsUtil.Cast<T, NetworkableId>(obj));
			return;
		}
		if (typeof(T) == typeof(ItemContainerId))
		{
			write.ItemContainerID(GenericsUtil.Cast<T, ItemContainerId>(obj));
			return;
		}
		if (typeof(T) == typeof(ItemId))
		{
			write.ItemID(GenericsUtil.Cast<T, ItemId>(obj));
			return;
		}
		if (typeof(T) == typeof(global::BaseEntity))
		{
			global::BaseEntity baseEntity = GenericsUtil.Cast<T, global::BaseEntity>(obj);
			write.EntityID((baseEntity != null && baseEntity.net != null) ? baseEntity.net.ID : NetworkableId.EmptyId);
			return;
		}
		if (typeof(T) == typeof(global::BasePlayer))
		{
			global::BasePlayer basePlayer = GenericsUtil.Cast<T, global::BasePlayer>(obj);
			ulong val = (basePlayer != null && basePlayer.net != null) ? basePlayer.userID.Get() : ulong.MaxValue;
			write.UInt64(val);
			return;
		}
		IProto proto = obj as IProto;
		if (proto != null)
		{
			write.Proto<IProto>(proto);
			return;
		}
		string str = "NetworkData.Write - no handler to write ";
		T t = obj;
		string str2 = (t != null) ? t.ToString() : null;
		string str3 = " -> ";
		Type type = obj.GetType();
		Debug.LogError(str + str2 + str3 + ((type != null) ? type.ToString() : null));
	}

	// Token: 0x06006F16 RID: 28438 RVA: 0x00276DE8 File Offset: 0x00274FE8
	public static void Player(this NetWrite write, global::BasePlayer player)
	{
		ulong val = (player != null && player.net != null) ? player.userID.Get() : ulong.MaxValue;
		write.UInt64(val);
	}

	// Token: 0x06006F17 RID: 28439 RVA: 0x00276E20 File Offset: 0x00275020
	public static void Entity(this NetWrite write, global::BaseEntity ent)
	{
		NetworkableId id = (ent != null && ent.net != null) ? ent.net.ID : NetworkableId.EmptyId;
		write.EntityID(id);
	}
}
