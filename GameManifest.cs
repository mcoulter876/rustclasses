using System;
using System.Collections.Generic;
using System.Text;
using Development.Attributes;
using UnityEngine;

// Token: 0x02000FB6 RID: 4022
[Development.Attributes.ResetStaticFields]
public class GameManifest : ScriptableObject
{
	// Token: 0x17000842 RID: 2114
	// (get) Token: 0x06006961 RID: 26977 RVA: 0x00265F44 File Offset: 0x00264144
	public static global::GameManifest Current
	{
		get
		{
			if (global::GameManifest.loadedManifest != null)
			{
				return global::GameManifest.loadedManifest;
			}
			global::GameManifest.Load();
			return global::GameManifest.loadedManifest;
		}
	}

	// Token: 0x06006962 RID: 26978 RVA: 0x00265F64 File Offset: 0x00264164
	public static void Load()
	{
		if (global::GameManifest.loadedManifest != null)
		{
			return;
		}
		global::GameManifest.loadedManifest = FileSystem.Load<global::GameManifest>("Assets/manifest.asset", true);
		foreach (global::GameManifest.PrefabProperties prefabProperties in global::GameManifest.loadedManifest.prefabProperties)
		{
			global::GameManifest.guidToPath.Add(prefabProperties.guid, prefabProperties.name);
			global::GameManifest.pathToGuid.Add(prefabProperties.name, prefabProperties.guid);
		}
		foreach (global::GameManifest.GuidPath guidPath in global::GameManifest.loadedManifest.guidPaths)
		{
			if (!global::GameManifest.guidToPath.ContainsKey(guidPath.guid))
			{
				global::GameManifest.guidToPath.Add(guidPath.guid, guidPath.name);
				global::GameManifest.pathToGuid.Add(guidPath.name, guidPath.guid);
			}
		}
		DebugEx.Log(global::GameManifest.GetMetadataStatus(), StackTraceLogType.None);
	}

	// Token: 0x06006963 RID: 26979 RVA: 0x00266044 File Offset: 0x00264244
	public static void LoadAssets()
	{
		if (Skinnable.All != null)
		{
			return;
		}
		Skinnable.All = FileSystem.LoadAllFromBundle<Skinnable>("skinnables.preload.bundle", "t:Skinnable");
		if (Skinnable.All == null || Skinnable.All.Length == 0)
		{
			throw new Exception("Error loading skinnables");
		}
		DebugEx.Log(global::GameManifest.GetAssetStatus(), StackTraceLogType.None);
	}

	// Token: 0x06006964 RID: 26980 RVA: 0x00266094 File Offset: 0x00264294
	internal static Dictionary<string, string[]> LoadEffectDictionary()
	{
		global::GameManifest.EffectCategory[] array = global::GameManifest.loadedManifest.effectCategories;
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		foreach (global::GameManifest.EffectCategory effectCategory in array)
		{
			dictionary.Add(effectCategory.folder, effectCategory.prefabs.ToArray());
		}
		return dictionary;
	}

	// Token: 0x06006965 RID: 26981 RVA: 0x002660DC File Offset: 0x002642DC
	internal static string GUIDToPath(string guid)
	{
		if (string.IsNullOrEmpty(guid))
		{
			Debug.LogError("GUIDToPath: guid is empty");
			return string.Empty;
		}
		global::GameManifest.Load();
		string result;
		if (global::GameManifest.guidToPath.TryGetValue(guid, out result))
		{
			return result;
		}
		Debug.LogWarning("GUIDToPath: no path found for guid " + guid);
		return string.Empty;
	}

	// Token: 0x06006966 RID: 26982 RVA: 0x0026612C File Offset: 0x0026432C
	internal static UnityEngine.Object GUIDToObject(string guid)
	{
		UnityEngine.Object result = null;
		if (global::GameManifest.guidToObject.TryGetValue(guid, out result))
		{
			return result;
		}
		string text = global::GameManifest.GUIDToPath(guid);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning("Missing file for guid " + guid);
			global::GameManifest.guidToObject.Add(guid, null);
			return null;
		}
		UnityEngine.Object @object = FileSystem.Load<UnityEngine.Object>(text, true);
		global::GameManifest.guidToObject.Add(guid, @object);
		return @object;
	}

	// Token: 0x06006967 RID: 26983 RVA: 0x00266190 File Offset: 0x00264390
	public static void Invalidate(string path)
	{
		string key;
		if (!global::GameManifest.pathToGuid.TryGetValue(path, out key))
		{
			return;
		}
		UnityEngine.Object @object;
		if (!global::GameManifest.guidToObject.TryGetValue(key, out @object))
		{
			return;
		}
		if (@object != null)
		{
			UnityEngine.Object.DestroyImmediate(@object, true);
		}
		global::GameManifest.guidToObject.Remove(key);
	}

	// Token: 0x06006968 RID: 26984 RVA: 0x002661DC File Offset: 0x002643DC
	private static string GetMetadataStatus()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (global::GameManifest.loadedManifest != null)
		{
			stringBuilder.Append("Manifest Metadata Loaded");
			stringBuilder.AppendLine();
			stringBuilder.Append("\t");
			stringBuilder.Append(global::GameManifest.loadedManifest.pooledStrings.Length.ToString());
			stringBuilder.Append(" pooled strings");
			stringBuilder.AppendLine();
			stringBuilder.Append("\t");
			stringBuilder.Append(global::GameManifest.loadedManifest.prefabProperties.Length.ToString());
			stringBuilder.Append(" prefab properties");
			stringBuilder.AppendLine();
			stringBuilder.Append("\t");
			stringBuilder.Append(global::GameManifest.loadedManifest.effectCategories.Length.ToString());
			stringBuilder.Append(" effect categories");
			stringBuilder.AppendLine();
			stringBuilder.Append("\t");
			stringBuilder.Append(global::GameManifest.loadedManifest.entities.Length.ToString());
			stringBuilder.Append(" entity names");
			stringBuilder.AppendLine();
		}
		else
		{
			stringBuilder.Append("Manifest Metadata Missing");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06006969 RID: 26985 RVA: 0x00266310 File Offset: 0x00264510
	private static string GetAssetStatus()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (global::GameManifest.loadedManifest != null)
		{
			stringBuilder.Append("Manifest Assets Loaded");
			stringBuilder.AppendLine();
			stringBuilder.Append("\t");
			stringBuilder.Append((Skinnable.All != null) ? Skinnable.All.Length.ToString() : "0");
			stringBuilder.Append(" skinnable objects");
		}
		else
		{
			stringBuilder.Append("Manifest Assets Missing");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04005941 RID: 22849
	internal static global::GameManifest loadedManifest;

	// Token: 0x04005942 RID: 22850
	public static Dictionary<string, string> guidToPath = new Dictionary<string, string>();

	// Token: 0x04005943 RID: 22851
	public static Dictionary<string, string> pathToGuid = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04005944 RID: 22852
	public static Dictionary<string, UnityEngine.Object> guidToObject = new Dictionary<string, UnityEngine.Object>();

	// Token: 0x04005945 RID: 22853
	public global::GameManifest.PooledString[] pooledStrings;

	// Token: 0x04005946 RID: 22854
	public global::GameManifest.PrefabProperties[] prefabProperties;

	// Token: 0x04005947 RID: 22855
	public global::GameManifest.EffectCategory[] effectCategories;

	// Token: 0x04005948 RID: 22856
	public global::GameManifest.GuidPath[] guidPaths;

	// Token: 0x04005949 RID: 22857
	public string[] entities;

	// Token: 0x02000FB7 RID: 4023
	[Serializable]
	public struct PooledString
	{
		// Token: 0x0400594A RID: 22858
		[HideInInspector]
		public string str;

		// Token: 0x0400594B RID: 22859
		public uint hash;
	}

	// Token: 0x02000FB8 RID: 4024
	[Serializable]
	public class PrefabProperties
	{
		// Token: 0x0400594C RID: 22860
		[HideInInspector]
		public string name;

		// Token: 0x0400594D RID: 22861
		public string guid;

		// Token: 0x0400594E RID: 22862
		public uint hash;

		// Token: 0x0400594F RID: 22863
		public bool pool;
	}

	// Token: 0x02000FB9 RID: 4025
	[Serializable]
	public class EffectCategory
	{
		// Token: 0x04005950 RID: 22864
		[HideInInspector]
		public string folder;

		// Token: 0x04005951 RID: 22865
		public List<string> prefabs;
	}

	// Token: 0x02000FBA RID: 4026
	[Serializable]
	public class GuidPath
	{
		// Token: 0x04005952 RID: 22866
		[HideInInspector]
		public string name;

		// Token: 0x04005953 RID: 22867
		public string guid;
	}
}
