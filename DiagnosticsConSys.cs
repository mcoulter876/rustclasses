using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Facepunch;
using Facepunch.Rust;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020006B8 RID: 1720
[ConsoleSystem.Factory("global")]
public class DiagnosticsConSys : ConsoleSystem
{
	// Token: 0x06004222 RID: 16930 RVA: 0x0018EA98 File Offset: 0x0018CC98
	private static void DumpAnimators(string targetFolder)
	{
		Animator[] array = UnityEngine.Object.FindObjectsOfType<Animator>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("All animators");
		stringBuilder.AppendLine();
		foreach (Animator animator in array)
		{
			stringBuilder.AppendFormat("{1}\t{0}", animator.transform.GetRecursiveName(""), animator.enabled);
			stringBuilder.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Animators.List.txt", stringBuilder.ToString());
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine("All animators - grouped by object name");
		stringBuilder2.AppendLine();
		foreach (IGrouping<string, Animator> source in from x in array
		group x by x.transform.GetRecursiveName("") into x
		orderby x.Count<Animator>() descending
		select x)
		{
			stringBuilder2.AppendFormat("{1:N0}\t{0}", source.First<Animator>().transform.GetRecursiveName(""), source.Count<Animator>());
			stringBuilder2.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Animators.Counts.txt", stringBuilder2.ToString());
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("All animators - grouped by enabled/disabled");
		stringBuilder3.AppendLine();
		foreach (IGrouping<string, Animator> source2 in from x in array
		group x by x.transform.GetRecursiveName(x.enabled ? "" : " (DISABLED)") into x
		orderby x.Count<Animator>() descending
		select x)
		{
			stringBuilder3.AppendFormat("{1:N0}\t{0}", source2.First<Animator>().transform.GetRecursiveName(source2.First<Animator>().enabled ? "" : " (DISABLED)"), source2.Count<Animator>());
			stringBuilder3.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Animators.Counts.Enabled.txt", stringBuilder3.ToString());
	}

	// Token: 0x06004223 RID: 16931 RVA: 0x0018ED08 File Offset: 0x0018CF08
	[ServerVar]
	[ClientVar(ClientAdmin = true)]
	public static void dump(ConsoleSystem.Arg args)
	{
		if (Directory.Exists("diagnostics"))
		{
			Directory.CreateDirectory("diagnostics");
		}
		int num = 1;
		while (Directory.Exists("diagnostics/" + num.ToString()))
		{
			num++;
		}
		Directory.CreateDirectory("diagnostics/" + num.ToString());
		string targetFolder = "diagnostics/" + num.ToString() + "/";
		global::DiagnosticsConSys.DumpLODGroups(targetFolder);
		global::DiagnosticsConSys.DumpSystemInformation(targetFolder);
		List<global::DiagnosticsConSys.SceneDumpOutput> list = new List<global::DiagnosticsConSys.SceneDumpOutput>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			list.Add(global::DiagnosticsConSys.DumpSceneGameObjects(targetFolder, i));
		}
		HashSet<Transform> sceneRoots = list.SelectMany((global::DiagnosticsConSys.SceneDumpOutput x) => x.Roots).ToHashSet<Transform>();
		Transform[] allRootObjects = global::TransformUtil.GetAllRootObjects();
		(from x in allRootObjects
		where !sceneRoots.Contains(x)
		select x).ToArray<Transform>();
		global::DiagnosticsConSys.SceneDumpOutput sceneDumpOutput = global::DiagnosticsConSys.DumpSceneGameObjects(targetFolder, "DontDestroyOnLoad", allRootObjects);
		sceneDumpOutput.SceneName = "DontDestroyOnLoad";
		sceneDumpOutput.SceneIndex = -1;
		list.Add(sceneDumpOutput);
		global::DiagnosticsConSys.DumpObjectsPerScene(targetFolder, list);
		global::DiagnosticsConSys.DumpGameObjects(targetFolder, allRootObjects);
		global::DiagnosticsConSys.DumpObjects(targetFolder);
		global::DiagnosticsConSys.DumpEntities(targetFolder);
		global::DiagnosticsConSys.DumpNetwork(targetFolder);
		global::DiagnosticsConSys.DumpPhysics(targetFolder);
		global::DiagnosticsConSys.DumpAnimators(targetFolder);
		global::DiagnosticsConSys.DumpWarmup(targetFolder);
	}

	// Token: 0x06004224 RID: 16932 RVA: 0x0018EE64 File Offset: 0x0018D064
	private static void DumpSystemInformation(string targetFolder)
	{
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "System.Info.txt", global::SystemInfoGeneralText.currentInfo);
	}

	// Token: 0x06004225 RID: 16933 RVA: 0x0018EE7C File Offset: 0x0018D07C
	private static void WriteTextToFile(string file, string text)
	{
		File.WriteAllText(file, text);
	}

	// Token: 0x06004226 RID: 16934 RVA: 0x0018EE88 File Offset: 0x0018D088
	private static void DumpEntities(string targetFolder)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("All entities");
		stringBuilder.AppendLine();
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			string format = "{1}\t{0}";
			object prefabName = baseNetworkable.PrefabName;
			Networkable net = baseNetworkable.net;
			stringBuilder2.AppendFormat(format, prefabName, ((net != null) ? net.ID : default(NetworkableId)).Value);
			stringBuilder.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Entity.SV.List.txt", stringBuilder.ToString());
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("All entities");
		stringBuilder3.AppendLine();
		foreach (IGrouping<uint, global::BaseNetworkable> source in from x in global::BaseNetworkable.serverEntities
		group x by x.prefabID into x
		orderby x.Count<global::BaseNetworkable>() descending
		select x)
		{
			stringBuilder3.AppendFormat("{1:N0}\t{0}", source.First<global::BaseNetworkable>().PrefabName, source.Count<global::BaseNetworkable>());
			stringBuilder3.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Entity.SV.Counts.txt", stringBuilder3.ToString());
		StringBuilder stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("Saved entities");
		stringBuilder4.AppendLine();
		foreach (IGrouping<uint, global::BaseEntity> source2 in from x in global::BaseEntity.saveList
		group x by x.prefabID into x
		orderby x.Count<global::BaseEntity>() descending
		select x)
		{
			stringBuilder4.AppendFormat("{1:N0}\t{0}", source2.First<global::BaseEntity>().PrefabName, source2.Count<global::BaseEntity>());
			stringBuilder4.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Entity.SV.Savelist.Counts.txt", stringBuilder4.ToString());
	}

	// Token: 0x06004227 RID: 16935 RVA: 0x0018F104 File Offset: 0x0018D304
	private static void DumpLODGroups(string targetFolder)
	{
		global::DiagnosticsConSys.DumpLODGroupTotals(targetFolder);
	}

	// Token: 0x06004228 RID: 16936 RVA: 0x0018F10C File Offset: 0x0018D30C
	private static void DumpLODGroupTotals(string targetFolder)
	{
		IEnumerable<LODGroup> source = UnityEngine.Object.FindObjectsOfType<LODGroup>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("LODGroups");
		stringBuilder.AppendLine();
		foreach (IGrouping<string, LODGroup> grouping in from x in source
		group x by x.transform.GetRecursiveName("") into x
		orderby x.Count<LODGroup>() descending
		select x)
		{
			stringBuilder.AppendFormat("{1:N0}\t{0}", grouping.Key, grouping.Count<LODGroup>());
			stringBuilder.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "LODGroups.Objects.txt", stringBuilder.ToString());
	}

	// Token: 0x06004229 RID: 16937 RVA: 0x0018F1EC File Offset: 0x0018D3EC
	private static void DumpNetwork(string targetFolder)
	{
		if (Net.sv.IsConnected())
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Server Network Statistics");
			stringBuilder.AppendLine();
			stringBuilder.Append(Net.sv.GetDebug(null).Replace("\n", "\r\n"));
			stringBuilder.AppendLine();
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				stringBuilder.AppendLine("Name: " + basePlayer.displayName);
				stringBuilder.AppendLine("SteamID: " + basePlayer.userID.Get().ToString());
				stringBuilder.Append((basePlayer.net == null) ? "INVALID - NET IS NULL" : Net.sv.GetDebug(basePlayer.net.connection).Replace("\n", "\r\n"));
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
			}
			global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Network.Server.txt", stringBuilder.ToString());
		}
	}

	// Token: 0x0600422A RID: 16938 RVA: 0x0018F334 File Offset: 0x0018D534
	private static void DumpObjects(string targetFolder)
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType<UnityEngine.Object>();
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType<UnityEngine.Object>(true);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("All active UnityEngine.Object, ordered by count");
		stringBuilder.AppendLine(string.Format("Total: {0}", array.Length));
		stringBuilder.AppendLine();
		foreach (IGrouping<Type, UnityEngine.Object> source in from x in array
		group x by x.GetType() into x
		orderby x.Count<UnityEngine.Object>() descending
		select x)
		{
			stringBuilder.AppendFormat("{1:N0}\t{0}", source.First<UnityEngine.Object>().GetType().Name, source.Count<UnityEngine.Object>());
			stringBuilder.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Object.Count.txt", stringBuilder.ToString());
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine("All active + inactive UnityEngine.Object, ordered by count");
		stringBuilder2.AppendLine(string.Format("Total: {0}", array2.Length));
		stringBuilder2.AppendLine();
		foreach (IGrouping<Type, UnityEngine.Object> source2 in from x in array2
		group x by x.GetType() into x
		orderby x.Count<UnityEngine.Object>() descending
		select x)
		{
			stringBuilder2.AppendFormat("{1:N0}\t{0}", source2.First<UnityEngine.Object>().GetType().Name, source2.Count<UnityEngine.Object>());
			stringBuilder2.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Object_All.Count.txt", stringBuilder2.ToString());
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("All active UnityEngine.ScriptableObject, ordered by count");
		stringBuilder3.AppendLine();
		foreach (IGrouping<Type, UnityEngine.Object> source3 in from x in array
		where x is ScriptableObject
		group x by x.GetType() into x
		orderby x.Count<UnityEngine.Object>() descending
		select x)
		{
			stringBuilder3.AppendFormat("{1:N0}\t{0}", source3.First<UnityEngine.Object>().GetType().Name, source3.Count<UnityEngine.Object>());
			stringBuilder3.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.ScriptableObject.Count.txt", stringBuilder3.ToString());
	}

	// Token: 0x0600422B RID: 16939 RVA: 0x0018F640 File Offset: 0x0018D840
	private static void DumpPhysics(string targetFolder)
	{
		global::DiagnosticsConSys.DumpTotals(targetFolder);
		global::DiagnosticsConSys.DumpColliders(targetFolder);
		global::DiagnosticsConSys.DumpRigidBodies(targetFolder);
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x0018F654 File Offset: 0x0018D854
	private static void DumpTotals(string targetFolder)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Physics Information");
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Total Colliders:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<Collider>().Count<Collider>());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Active Colliders:\t{0:N0}", (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
		where x.enabled
		select x).Count<Collider>());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Total RigidBodys:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<Rigidbody>().Count<Rigidbody>());
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Mesh Colliders:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<MeshCollider>().Count<MeshCollider>());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Box Colliders:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<BoxCollider>().Count<BoxCollider>());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Sphere Colliders:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<SphereCollider>().Count<SphereCollider>());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("Capsule Colliders:\t{0:N0}", UnityEngine.Object.FindObjectsOfType<CapsuleCollider>().Count<CapsuleCollider>());
		stringBuilder.AppendLine();
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Physics.txt", stringBuilder.ToString());
	}

	// Token: 0x0600422D RID: 16941 RVA: 0x0018F7AC File Offset: 0x0018D9AC
	private static void DumpColliders(string targetFolder)
	{
		IEnumerable<Collider> source = UnityEngine.Object.FindObjectsOfType<Collider>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Physics Colliders");
		stringBuilder.AppendLine();
		foreach (IGrouping<string, Collider> grouping in from x in source
		group x by x.transform.GetRecursiveName("") into x
		orderby x.Count<Collider>() descending
		select x)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			string format = "{1:N0}\t{0} ({2:N0} triggers) ({3:N0} enabled)";
			object[] array = new object[4];
			array[0] = grouping.Key;
			array[1] = grouping.Count<Collider>();
			array[2] = grouping.Count((Collider x) => x.isTrigger);
			array[3] = grouping.Count((Collider x) => x.enabled);
			stringBuilder2.AppendFormat(format, array);
			stringBuilder.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Physics.Colliders.Objects.txt", stringBuilder.ToString());
	}

	// Token: 0x0600422E RID: 16942 RVA: 0x0018F8F8 File Offset: 0x0018DAF8
	private static void DumpRigidBodies(string targetFolder)
	{
		IEnumerable<Rigidbody> source = UnityEngine.Object.FindObjectsOfType<Rigidbody>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("RigidBody");
		stringBuilder.AppendLine();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine("RigidBody");
		stringBuilder2.AppendLine();
		foreach (IGrouping<string, Rigidbody> grouping in from x in source
		group x by x.transform.GetRecursiveName("") into x
		orderby x.Count<Rigidbody>() descending
		select x)
		{
			StringBuilder stringBuilder3 = stringBuilder;
			string format = "{1:N0}\t{0} ({2:N0} awake) ({3:N0} kinematic) ({4:N0} non-discrete)";
			object[] array = new object[5];
			array[0] = grouping.Key;
			array[1] = grouping.Count<Rigidbody>();
			array[2] = grouping.Count((Rigidbody x) => !x.IsSleeping());
			array[3] = grouping.Count((Rigidbody x) => x.isKinematic);
			array[4] = grouping.Count((Rigidbody x) => x.collisionDetectionMode > CollisionDetectionMode.Discrete);
			stringBuilder3.AppendFormat(format, array);
			stringBuilder.AppendLine();
			foreach (Rigidbody rigidbody in grouping)
			{
				stringBuilder2.AppendFormat("{0} -{1}{2}{3}", new object[]
				{
					grouping.Key,
					rigidbody.isKinematic ? " KIN" : "",
					rigidbody.IsSleeping() ? " SLEEP" : "",
					rigidbody.useGravity ? " GRAVITY" : ""
				});
				stringBuilder2.AppendLine();
				stringBuilder2.AppendFormat("Mass: {0}\tVelocity: {1}\tsleepThreshold: {2}", rigidbody.mass, rigidbody.velocity, rigidbody.sleepThreshold);
				stringBuilder2.AppendLine();
				stringBuilder2.AppendLine();
			}
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Physics.RigidBody.Objects.txt", stringBuilder.ToString());
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Physics.RigidBody.All.txt", stringBuilder2.ToString());
	}

	// Token: 0x0600422F RID: 16943 RVA: 0x0018FB9C File Offset: 0x0018DD9C
	private static string GetOutputDirectoryForScene(string targetFolder, string sceneName)
	{
		string path = sceneName.Replace("\\", "_").Replace("/", "_").Replace(" ", "_");
		targetFolder = Path.Combine(targetFolder, "Scenes", path);
		return Directory.CreateDirectory(targetFolder).FullName + Path.DirectorySeparatorChar.ToString();
	}

	// Token: 0x06004230 RID: 16944 RVA: 0x0018FC04 File Offset: 0x0018DE04
	private static global::DiagnosticsConSys.SceneDumpOutput DumpSceneGameObjects(string targetFolder, int sceneIndex)
	{
		Scene sceneAt = SceneManager.GetSceneAt(sceneIndex);
		Transform[] array = (from x in sceneAt.GetRootGameObjects()
		select x.transform).ToArray<Transform>();
		string sceneFolderName = string.Format("{0}_{1}", sceneIndex, sceneAt.name);
		global::DiagnosticsConSys.SceneDumpOutput sceneDumpOutput = global::DiagnosticsConSys.DumpSceneGameObjects(targetFolder, sceneFolderName, array);
		sceneDumpOutput.Roots = array;
		sceneDumpOutput.SceneName = sceneAt.name;
		sceneDumpOutput.SceneIndex = sceneIndex;
		return sceneDumpOutput;
	}

	// Token: 0x06004231 RID: 16945 RVA: 0x0018FC84 File Offset: 0x0018DE84
	private static void DumpObjectsPerScene(string targetFolder, List<global::DiagnosticsConSys.SceneDumpOutput> scenes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Summary of all scenes");
		stringBuilder.AppendLine(string.Format("Total Transforms: {0}", scenes.Sum((global::DiagnosticsConSys.SceneDumpOutput x) => x.TransformCount)));
		stringBuilder.AppendLine(string.Format("Total Components + Transforms: {0}", scenes.Sum((global::DiagnosticsConSys.SceneDumpOutput x) => x.TransfromPlusComponentCount)));
		stringBuilder.AppendLine();
		using (TextTable textTable = Pool.Get<TextTable>())
		{
			textTable.AddColumns(new string[]
			{
				"Index",
				"Scene",
				"Transforms",
				"Transforms + Components"
			});
			foreach (global::DiagnosticsConSys.SceneDumpOutput sceneDumpOutput in from x in scenes
			orderby x.TransfromPlusComponentCount descending
			select x)
			{
				textTable.AddValue(sceneDumpOutput.SceneIndex);
				textTable.AddValue(sceneDumpOutput.SceneName ?? "Unknown");
				textTable.AddValue(sceneDumpOutput.TransformCount.ToString("N0"));
				textTable.AddValue(sceneDumpOutput.TransfromPlusComponentCount.ToString("N0"));
			}
			stringBuilder.AppendLine(textTable.ToString());
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Scenes.Summary.txt", stringBuilder.ToString());
	}

	// Token: 0x06004232 RID: 16946 RVA: 0x0018FE34 File Offset: 0x0018E034
	private static global::DiagnosticsConSys.SceneDumpOutput DumpSceneGameObjects(string targetFolder, string sceneFolderName, Transform[] rootObjects)
	{
		return global::DiagnosticsConSys.DumpGameObjects(global::DiagnosticsConSys.GetOutputDirectoryForScene(targetFolder, sceneFolderName), rootObjects);
	}

	// Token: 0x06004233 RID: 16947 RVA: 0x0018FE44 File Offset: 0x0018E044
	private static global::DiagnosticsConSys.SceneDumpOutput DumpGameObjects(string targetFolder, Transform[] allRootObjects)
	{
		global::DiagnosticsConSys.SceneDumpOutput sceneDumpOutput = new global::DiagnosticsConSys.SceneDumpOutput();
		Transform[] source = (from x in allRootObjects
		where x.gameObject.activeSelf
		select x).ToArray<Transform>();
		Transform[] source2 = (from x in allRootObjects
		where !x.gameObject.activeSelf
		select x).ToArray<Transform>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("All active + inactive game objects");
		stringBuilder.AppendLine();
		global::DiagnosticsConSys.DumpHierarchy(stringBuilder, allRootObjects, false, false);
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Hierarchy.txt", stringBuilder.ToString());
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine("All active + inactive game objects including components");
		stringBuilder2.AppendLine();
		global::DiagnosticsConSys.DumpHierarchy(stringBuilder2, allRootObjects, true, false);
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Hierarchy.Components.txt", stringBuilder2.ToString());
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendLine("All active + inactive game objects including components");
		stringBuilder3.AppendLine();
		global::DiagnosticsConSys.DumpHierarchy(stringBuilder3, allRootObjects, false, true);
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Hierarchy.Totals.txt", stringBuilder3.ToString());
		StringBuilder stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("Active + inactive root gameobjects, grouped by name, ordered by the total count of root objects");
		stringBuilder4.AppendLine();
		foreach (IGrouping<string, Transform> source3 in from x in source
		group x by x.name into x
		orderby x.Count<Transform>() descending
		select x)
		{
			Transform transform = source3.First<Transform>();
			stringBuilder4.AppendFormat("{1:N0}\t{0}", transform.name, source3.Count<Transform>());
			stringBuilder4.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Roots.txt", stringBuilder4.ToString());
		stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("Active root gameobjects, grouped by name, ordered by the total count of root objects");
		stringBuilder4.AppendLine();
		foreach (IGrouping<string, Transform> source4 in from x in source
		group x by x.name into x
		orderby x.Count<Transform>() descending
		select x)
		{
			Transform transform2 = source4.First<Transform>();
			stringBuilder4.AppendFormat("{1:N0}\t{0}", transform2.name, source4.Count<Transform>());
			stringBuilder4.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Roots.Active.txt", stringBuilder4.ToString());
		stringBuilder4 = new StringBuilder();
		stringBuilder4.AppendLine("Inactive root gameobjects, grouped by name, ordered by the total count of root objects");
		stringBuilder4.AppendLine();
		foreach (IGrouping<string, Transform> source5 in from x in source2
		group x by x.name into x
		orderby x.Count<Transform>() descending
		select x)
		{
			Transform transform3 = source5.First<Transform>();
			stringBuilder4.AppendFormat("{1:N0}\t{0}", transform3.name, source5.Count<Transform>());
			stringBuilder4.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Roots.Inactive.txt", stringBuilder4.ToString());
		StringBuilder stringBuilder5 = new StringBuilder();
		stringBuilder5.AppendLine("Active + inactive hierachies, ordered by the size of the root + all children transforms");
		stringBuilder5.AppendLine();
		IOrderedEnumerable<KeyValuePair<Transform, int>> orderedEnumerable = from x in allRootObjects
		group x by x.name into x
		select new KeyValuePair<Transform, int>(x.First<Transform>(), x.Sum((Transform y) => y.GetAllChildren().Count)) into x
		orderby x.Value descending
		select x;
		sceneDumpOutput.TransformCount = orderedEnumerable.Sum((KeyValuePair<Transform, int> x) => x.Value);
		foreach (KeyValuePair<Transform, int> keyValuePair in orderedEnumerable)
		{
			stringBuilder5.AppendFormat("{1:N0}\t{0}", keyValuePair.Key.name, keyValuePair.Value);
			stringBuilder5.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Children.txt", stringBuilder5.ToString());
		stringBuilder5 = new StringBuilder();
		stringBuilder5.AppendLine("Active hierachies, ordered by the size of the root + all children transforms");
		stringBuilder5.AppendLine();
		foreach (KeyValuePair<Transform, int> keyValuePair2 in from x in source
		group x by x.name into x
		select new KeyValuePair<Transform, int>(x.First<Transform>(), x.Sum((Transform y) => y.GetAllChildren().Count)) into x
		orderby x.Value descending
		select x)
		{
			stringBuilder5.AppendFormat("{1:N0}\t{0}", keyValuePair2.Key.name, keyValuePair2.Value);
			stringBuilder5.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Children.Active.txt", stringBuilder5.ToString());
		stringBuilder5 = new StringBuilder();
		stringBuilder5.AppendLine("Inactive hierachies, ordered by the size of the root + all children transforms");
		stringBuilder5.AppendLine();
		foreach (KeyValuePair<Transform, int> keyValuePair3 in from x in source2
		group x by x.name into x
		select new KeyValuePair<Transform, int>(x.First<Transform>(), x.Sum((Transform y) => y.GetAllChildren().Count)) into x
		orderby x.Value descending
		select x)
		{
			stringBuilder5.AppendFormat("{1:N0}\t{0}", keyValuePair3.Key.name, keyValuePair3.Value);
			stringBuilder5.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "GameObject.Children.Inactive.txt", stringBuilder5.ToString());
		Component[] array = (from x in allRootObjects.SelectMany((Transform x) => x.GetComponentsInChildren<Component>(true))
		where x != null
		select x).ToArray<Component>();
		IEnumerable<KeyValuePair<Type, int>> source6 = (from x in array
		group x by x.GetType()).ToDictionary((IGrouping<Type, Component> x) => x.Key, (IGrouping<Type, Component> x) => x.Count<Component>());
		sceneDumpOutput.TransfromPlusComponentCount = array.Length;
		StringBuilder stringBuilder6 = new StringBuilder();
		stringBuilder6.AppendLine("All transform roots and all it's children + components active + inactive, ordered by count");
		stringBuilder6.AppendLine(string.Format("Total: {0}", array.Length));
		foreach (KeyValuePair<Type, int> keyValuePair4 in from x in source6
		orderby x.Value descending
		select x)
		{
			stringBuilder6.AppendFormat("{1:N0}\t{0}", keyValuePair4.Key.Name, keyValuePair4.Value);
			stringBuilder6.AppendLine();
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "UnityEngine.Object.Count.txt", stringBuilder6.ToString());
		return sceneDumpOutput;
	}

	// Token: 0x06004234 RID: 16948 RVA: 0x001906D0 File Offset: 0x0018E8D0
	private static void DumpHierarchy(StringBuilder str, Transform[] roots, bool includeComponents = false, bool showTotals = false)
	{
		foreach (global::DiagnosticsConSys.GameObjectRecursiveData data in from x in (from x in roots
		select global::DiagnosticsConSys.CollectGameObjectRecursive(x, 0)).ToArray<global::DiagnosticsConSys.GameObjectRecursiveData>()
		orderby x.TotalComponentCount descending
		select x)
		{
			global::DiagnosticsConSys.PrintGameObjectRecursive(str, data, includeComponents, showTotals);
			str.AppendLine();
		}
	}

	// Token: 0x06004235 RID: 16949 RVA: 0x00190770 File Offset: 0x0018E970
	private static global::DiagnosticsConSys.GameObjectRecursiveData CollectGameObjectRecursive(Transform tx, int depth = 0)
	{
		global::DiagnosticsConSys.GameObjectRecursiveData gameObjectRecursiveData = new global::DiagnosticsConSys.GameObjectRecursiveData
		{
			GameObject = tx.gameObject,
			Depth = depth,
			Components = tx.GetComponents<Component>()
		};
		gameObjectRecursiveData.TotalTransformCount = 1;
		gameObjectRecursiveData.TotalComponentCount = gameObjectRecursiveData.Components.Length + 1;
		for (int i = 0; i < tx.childCount; i++)
		{
			global::DiagnosticsConSys.GameObjectRecursiveData gameObjectRecursiveData2 = global::DiagnosticsConSys.CollectGameObjectRecursive(tx.GetChild(i), depth + 1);
			gameObjectRecursiveData.Children.Add(gameObjectRecursiveData2);
			gameObjectRecursiveData.TotalTransformCount += gameObjectRecursiveData2.TotalTransformCount;
			gameObjectRecursiveData.TotalComponentCount += gameObjectRecursiveData2.TotalComponentCount;
		}
		return gameObjectRecursiveData;
	}

	// Token: 0x06004236 RID: 16950 RVA: 0x00190810 File Offset: 0x0018EA10
	private static void PrintGameObjectRecursive(StringBuilder str, global::DiagnosticsConSys.GameObjectRecursiveData data, bool includeComponents, bool showTotals)
	{
		int num = data.Depth * 4;
		str.Append(' ', num);
		str.Append(data.GameObject.activeSelf ? "+ " : "- ");
		str.Append(data.GameObject.name);
		str.Append(" [").Append(data.Components.Length - 1).Append(']');
		if (showTotals)
		{
			str.Append(" (").Append(data.TotalComponentCount.ToString("N0")).Append(")");
		}
		str.AppendLine();
		if (includeComponents)
		{
			foreach (Component component in data.Components)
			{
				if (!(component is Transform))
				{
					str.Append(' ', num + 3);
					bool? flag = component.IsEnabled();
					if (flag == null)
					{
						str.Append("[~] ");
					}
					else
					{
						bool? flag2 = flag;
						bool flag3 = true;
						if (flag2.GetValueOrDefault() == flag3 & flag2 != null)
						{
							str.Append("[✓] ");
						}
						else
						{
							str.Append("[ ] ");
						}
					}
					str.Append((component == null) ? "NULL" : component.GetType().ToString());
					str.AppendLine();
				}
			}
		}
		foreach (global::DiagnosticsConSys.GameObjectRecursiveData data2 in from x in data.Children
		orderby x.TotalComponentCount descending
		select x)
		{
			global::DiagnosticsConSys.PrintGameObjectRecursive(str, data2, includeComponents, showTotals);
		}
	}

	// Token: 0x06004237 RID: 16951 RVA: 0x001909E0 File Offset: 0x0018EBE0
	private static void DumpWarmup(string targetFolder)
	{
		global::DiagnosticsConSys.DumpWarmupTimings(targetFolder);
		global::DiagnosticsConSys.DumpWorldSpawnTimings(targetFolder);
	}

	// Token: 0x06004238 RID: 16952 RVA: 0x001909F0 File Offset: 0x0018EBF0
	private static void DumpWarmupTimings(string targetFolder)
	{
		if (!global::FileSystem_Warmup.GetWarmupTimes().Any<ValueTuple<string, TimeSpan>>())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("index,prefab,time");
		int num = 0;
		foreach (ValueTuple<string, TimeSpan> valueTuple in global::FileSystem_Warmup.GetWarmupTimes())
		{
			StringBuilder stringBuilder2 = stringBuilder;
			string format = "{0},{1},{2}";
			object arg = num;
			object item = valueTuple.Item1;
			TimeSpan item2 = valueTuple.Item2;
			stringBuilder2.AppendLine(string.Format(format, arg, item, item2.Ticks * Facepunch.Rust.EventRecord.NSPerTick));
			num++;
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "Asset.Warmup.csv", stringBuilder.ToString());
	}

	// Token: 0x06004239 RID: 16953 RVA: 0x00190AA8 File Offset: 0x0018ECA8
	private static void DumpWorldSpawnTimings(string targetFolder)
	{
		if (!global::World.GetSpawnTimings().Any<global::World.SpawnTiming>())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("index,prefab,time,category,position,rotation");
		int num = 0;
		foreach (global::World.SpawnTiming spawnTiming in global::World.GetSpawnTimings())
		{
			StringBuilder stringBuilder2 = stringBuilder;
			string format = "{0},{1},{2},{3},{4},{5}";
			object[] array = new object[6];
			array[0] = num;
			array[1] = spawnTiming.prefab.Name;
			int num2 = 2;
			TimeSpan time = spawnTiming.time;
			array[num2] = time.Ticks * Facepunch.Rust.EventRecord.NSPerTick;
			array[3] = spawnTiming.category;
			array[4] = spawnTiming.position;
			array[5] = spawnTiming.rotation;
			stringBuilder2.AppendLine(string.Format(format, array));
			num++;
		}
		global::DiagnosticsConSys.WriteTextToFile(targetFolder + "World.Spawn.csv", stringBuilder.ToString());
	}

	// Token: 0x020006B9 RID: 1721
	public class SceneDumpOutput
	{
		// Token: 0x04002F34 RID: 12084
		public string SceneName;

		// Token: 0x04002F35 RID: 12085
		public int SceneIndex;

		// Token: 0x04002F36 RID: 12086
		public int TransformCount;

		// Token: 0x04002F37 RID: 12087
		public int TransfromPlusComponentCount;

		// Token: 0x04002F38 RID: 12088
		public Transform[] Roots;
	}

	// Token: 0x020006BA RID: 1722
	private class GameObjectRecursiveData
	{
		// Token: 0x04002F39 RID: 12089
		public GameObject GameObject;

		// Token: 0x04002F3A RID: 12090
		public Component[] Components;

		// Token: 0x04002F3B RID: 12091
		public int Depth;

		// Token: 0x04002F3C RID: 12092
		public int TotalTransformCount;

		// Token: 0x04002F3D RID: 12093
		public int TotalComponentCount;

		// Token: 0x04002F3E RID: 12094
		public List<global::DiagnosticsConSys.GameObjectRecursiveData> Children = new List<global::DiagnosticsConSys.GameObjectRecursiveData>();
	}
}
