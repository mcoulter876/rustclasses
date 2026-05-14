using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200001F RID: 31
[ExecuteInEditMode]
public class BakeBallsToUV3FromUV2Islands : MonoBehaviour
{
	// Token: 0x06000094 RID: 148 RVA: 0x00003C14 File Offset: 0x00001E14
	[ContextMenu("Bake UV3 from UV2 islands")]
	public void Bake()
	{
		if (!this.meshFilter)
		{
			this.meshFilter = base.GetComponent<MeshFilter>();
		}
		if (!this.meshFilter || !this.meshFilter.sharedMesh)
		{
			Debug.LogError("No MeshFilter/sharedMesh.");
			return;
		}
		Mesh sharedMesh = this.meshFilter.sharedMesh;
		Mesh mesh = UnityEngine.Object.Instantiate<Mesh>(sharedMesh);
		mesh.name = sharedMesh.name + " (baked UV3)";
		Vector3[] vertices = mesh.vertices;
		Vector2[] uv = mesh.uv2;
		if (uv == null || uv.Length != vertices.Length)
		{
			Debug.LogError("Mesh needs UV2 for island grouping.");
			return;
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < vertices.Length; i++)
		{
			int key = Mathf.FloorToInt(uv[i].y + this.islandOffset + 0.0001f);
			List<int> list;
			if (!dictionary.TryGetValue(key, out list))
			{
				list = new List<int>();
				dictionary[key] = list;
			}
			list.Add(i);
		}
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		Dictionary<int, float> dictionary3 = new Dictionary<int, float>();
		foreach (KeyValuePair<int, List<int>> keyValuePair in dictionary)
		{
			List<int> value = keyValuePair.Value;
			Vector3 vector = Vector3.zero;
			foreach (int num in value)
			{
				vector += vertices[num];
			}
			vector /= (float)value.Count;
			float num2 = 0f;
			foreach (int num3 in value)
			{
				float num4 = Vector3.Distance(vertices[num3], vector);
				if (num4 > num2)
				{
					num2 = num4;
				}
			}
			dictionary2[keyValuePair.Key] = vector.y;
			dictionary3[keyValuePair.Key] = num2;
		}
		Dictionary<int, float> dictionary4 = new Dictionary<int, float>();
		float num5 = float.PositiveInfinity;
		float num6 = float.NegativeInfinity;
		float num7 = 0f;
		foreach (int key2 in dictionary.Keys)
		{
			float num8 = dictionary2[key2];
			float num9 = dictionary3[key2];
			global::BakeBallsToUV3FromUV2Islands.StoreMode storeMode = this.store;
			float num10;
			if (storeMode != global::BakeBallsToUV3FromUV2Islands.StoreMode.CenterY)
			{
				if (storeMode != global::BakeBallsToUV3FromUV2Islands.StoreMode.TopY)
				{
					num10 = num8 - num9;
				}
				else
				{
					num10 = num8 + num9;
				}
			}
			else
			{
				num10 = num8;
			}
			float num11 = num10;
			dictionary4[key2] = num11;
			if (num11 < num5)
			{
				num5 = num11;
			}
			if (num11 > num6)
			{
				num6 = num11;
			}
			if (num9 > num7)
			{
				num7 = num9;
			}
		}
		float num12 = Mathf.Max(1E-06f, num6 - num5);
		Vector2[] array = mesh.uv3;
		if (array == null || array.Length != vertices.Length)
		{
			array = new Vector2[vertices.Length];
		}
		foreach (KeyValuePair<int, List<int>> keyValuePair2 in dictionary)
		{
			float num13 = dictionary4[keyValuePair2.Key];
			if (this.normalize01)
			{
				num13 = Mathf.Clamp01((num13 - num5) / num12);
			}
			foreach (int num14 in keyValuePair2.Value)
			{
				array[num14] = new Vector2(0f, num13);
			}
		}
		mesh.uv3 = array;
		this.meshFilter.sharedMesh = mesh;
		Debug.Log(string.Format("Baked {0} balls into UV3.y (mode={1}, normalized={2}).", dictionary.Count, this.store, this.normalize01));
	}

	// Token: 0x04000048 RID: 72
	public MeshFilter meshFilter;

	// Token: 0x04000049 RID: 73
	[Tooltip("Which value to store in UV3.y per ball")]
	public global::BakeBallsToUV3FromUV2Islands.StoreMode store;

	// Token: 0x0400004A RID: 74
	[Tooltip("Group key = floor(uv2.y + islandOffset). If your islands aren't exactly on integers, tweak this.")]
	public float islandOffset;

	// Token: 0x0400004B RID: 75
	public bool normalize01 = true;

	// Token: 0x02000020 RID: 32
	public enum StoreMode
	{
		// Token: 0x0400004D RID: 77
		BottomY,
		// Token: 0x0400004E RID: 78
		CenterY,
		// Token: 0x0400004F RID: 79
		TopY
	}
}
