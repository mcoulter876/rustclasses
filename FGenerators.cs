using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.Generating
{
	// Token: 0x02001692 RID: 5778
	public static class FGenerators
	{
		// Token: 0x060082B6 RID: 33462 RVA: 0x002E3210 File Offset: 0x002E1410
		public static GameObject InstantiateObject(GameObject obj)
		{
			return UnityEngine.Object.Instantiate<GameObject>(obj);
		}

		// Token: 0x060082B7 RID: 33463 RVA: 0x002E3218 File Offset: 0x002E1418
		public static void ClearGenerated<T>(List<T> generated) where T : UnityEngine.Object
		{
			if (generated == null)
			{
				return;
			}
			for (int i = 0; i < generated.Count; i++)
			{
				if (!(generated[i] == null))
				{
					if (generated[i] is Component)
					{
						FGenerators.DestroyObject(generated[i] as Component, false);
					}
					else
					{
						FGenerators.DestroyObject(generated[i], false);
					}
				}
			}
			generated.Clear();
		}

		// Token: 0x060082B8 RID: 33464 RVA: 0x002E3294 File Offset: 0x002E1494
		public static bool CheckIfIsNull(object o)
		{
			return o == null;
		}

		// Token: 0x060082B9 RID: 33465 RVA: 0x002E329C File Offset: 0x002E149C
		public static bool Exists(object o)
		{
			return FGenerators.CheckIfExist_NOTNULL(o);
		}

		// Token: 0x060082BA RID: 33466 RVA: 0x002E32A4 File Offset: 0x002E14A4
		public static bool NotNull(object o)
		{
			return FGenerators.CheckIfExist_NOTNULL(o);
		}

		// Token: 0x060082BB RID: 33467 RVA: 0x002E32AC File Offset: 0x002E14AC
		public static bool IsNull(object o)
		{
			return FGenerators.CheckIfIsNull(o);
		}

		// Token: 0x060082BC RID: 33468 RVA: 0x002E32B4 File Offset: 0x002E14B4
		public static bool CheckIfExist_NOTNULL(object o)
		{
			return !FGenerators.CheckIfIsNull(o);
		}

		// Token: 0x060082BD RID: 33469 RVA: 0x002E32C0 File Offset: 0x002E14C0
		public static bool IsChildOf(Transform child, Transform rootParent)
		{
			Transform transform = child;
			while (transform != null && transform != rootParent)
			{
				transform = transform.parent;
			}
			return !(transform == null);
		}

		// Token: 0x060082BE RID: 33470 RVA: 0x002E32F8 File Offset: 0x002E14F8
		public static void DestroyObject(UnityEngine.Object obj, bool allowDestroyAssets = false)
		{
			if (obj == null)
			{
				return;
			}
			UnityEngine.Object.Destroy(obj);
		}

		// Token: 0x060082BF RID: 33471 RVA: 0x002E330C File Offset: 0x002E150C
		public static bool RefIsNull(object varMat)
		{
			return FGenerators.CheckIfIsNull(varMat) || varMat == null || varMat == null || varMat.Equals(null);
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060082C0 RID: 33472 RVA: 0x002E3330 File Offset: 0x002E1530
		public static System.Random GlobalRandomInstance
		{
			get
			{
				return FGenerators.random;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060082C1 RID: 33473 RVA: 0x002E3338 File Offset: 0x002E1538
		// (set) Token: 0x060082C2 RID: 33474 RVA: 0x002E3340 File Offset: 0x002E1540
		public static int LatestSeed { get; private set; }

		// Token: 0x060082C3 RID: 33475 RVA: 0x002E3348 File Offset: 0x002E1548
		public static void SetSeed(int seed)
		{
			FGenerators.random = new System.Random(seed);
			FGenerators.LatestSeed = seed;
		}

		// Token: 0x060082C4 RID: 33476 RVA: 0x002E335C File Offset: 0x002E155C
		public static bool GetRandomFlip()
		{
			return FGenerators.GetRandomFlip(FGenerators.random);
		}

		// Token: 0x060082C5 RID: 33477 RVA: 0x002E3368 File Offset: 0x002E1568
		public static bool GetRandomFlip(System.Random rand)
		{
			return FGenerators.GetRandom(0, 2, rand) == 1;
		}

		// Token: 0x060082C6 RID: 33478 RVA: 0x002E3378 File Offset: 0x002E1578
		public static float GetRandom()
		{
			return FGenerators.GetRandom(FGenerators.random);
		}

		// Token: 0x060082C7 RID: 33479 RVA: 0x002E3384 File Offset: 0x002E1584
		public static int GetRandomInclusive(int from, int to)
		{
			return FGenerators.GetRandomInclusive(from, to, FGenerators.random);
		}

		// Token: 0x060082C8 RID: 33480 RVA: 0x002E3394 File Offset: 0x002E1594
		public static int GetRandomInclusive(int from, int to, System.Random rand)
		{
			return rand.Next(from, to + 1);
		}

		// Token: 0x060082C9 RID: 33481 RVA: 0x002E33A0 File Offset: 0x002E15A0
		public static float GetRandom(System.Random rand)
		{
			return (float)rand.NextDouble();
		}

		// Token: 0x060082CA RID: 33482 RVA: 0x002E33AC File Offset: 0x002E15AC
		public static Vector2 SwampToBeRising(Vector2 minMax)
		{
			if (minMax.y < minMax.x)
			{
				float x = minMax.x;
				minMax.x = minMax.y;
				minMax.y = x;
			}
			return minMax;
		}

		// Token: 0x060082CB RID: 33483 RVA: 0x002E33E4 File Offset: 0x002E15E4
		public static float GetRandomSwap(float from, float to, System.Random rand)
		{
			if (from > to)
			{
				float num = from;
				from = to;
				to = num;
			}
			return FGenerators.GetRandom(from, to, rand);
		}

		// Token: 0x060082CC RID: 33484 RVA: 0x002E33F8 File Offset: 0x002E15F8
		public static float GetRandomSwap(float from, float to)
		{
			return FGenerators.GetRandomSwap(from, to, FGenerators.random);
		}

		// Token: 0x060082CD RID: 33485 RVA: 0x002E3408 File Offset: 0x002E1608
		public static float GetRandomPlusMinus(float plusminus)
		{
			return FGenerators.GetRandomPlusMinus(plusminus, FGenerators.random);
		}

		// Token: 0x060082CE RID: 33486 RVA: 0x002E3418 File Offset: 0x002E1618
		public static float GetRandomPlusMinus(float plusminus, System.Random rand)
		{
			return FGenerators.GetRandom(-plusminus, plusminus, rand);
		}

		// Token: 0x060082CF RID: 33487 RVA: 0x002E3424 File Offset: 0x002E1624
		public static float GetRandom(float from, float to)
		{
			return FGenerators.GetRandom(from, to, FGenerators.random);
		}

		// Token: 0x060082D0 RID: 33488 RVA: 0x002E3434 File Offset: 0x002E1634
		public static float GetRandom(float from, float to, System.Random rand)
		{
			return from + (float)rand.NextDouble() * (to - from);
		}

		// Token: 0x060082D1 RID: 33489 RVA: 0x002E3444 File Offset: 0x002E1644
		public static Vector3 GetRandom(Vector3 plusMinusRangesPerAxis)
		{
			return FGenerators.GetRandom(plusMinusRangesPerAxis, FGenerators.random);
		}

		// Token: 0x060082D2 RID: 33490 RVA: 0x002E3454 File Offset: 0x002E1654
		public static Vector3 GetRandom(Vector3 plusMinusRangesPerAxis, System.Random rand)
		{
			Vector3 vector = plusMinusRangesPerAxis;
			vector.x = FGenerators.GetRandom(-vector.x, vector.x, rand);
			vector.y = FGenerators.GetRandom(-vector.y, vector.y, rand);
			vector.z = FGenerators.GetRandom(-vector.z, vector.z, rand);
			return vector;
		}

		// Token: 0x060082D3 RID: 33491 RVA: 0x002E34B4 File Offset: 0x002E16B4
		public static int GetRandom(int from, int to)
		{
			return FGenerators.GetRandom(from, to, FGenerators.random);
		}

		// Token: 0x060082D4 RID: 33492 RVA: 0x002E34C4 File Offset: 0x002E16C4
		public static int GetRandom(int from, int to, System.Random rand)
		{
			return rand.Next(from, to);
		}

		// Token: 0x060082D5 RID: 33493 RVA: 0x002E34D0 File Offset: 0x002E16D0
		public static int GetRandom(FIMSpace.Generating.MinMax minMax)
		{
			return FGenerators.GetRandom(minMax, FGenerators.random);
		}

		// Token: 0x060082D6 RID: 33494 RVA: 0x002E34E0 File Offset: 0x002E16E0
		public static int GetRandom(FIMSpace.Generating.MinMax minMax, System.Random rand)
		{
			return (int)((float)minMax.Min + (float)rand.NextDouble() * (float)(minMax.Max + 1 - minMax.Min));
		}

		// Token: 0x060082D7 RID: 33495 RVA: 0x002E3504 File Offset: 0x002E1704
		public static void GetIncrementalTo<T>(List<T> list) where T : UnityEngine.Object
		{
		}

		// Token: 0x060082D8 RID: 33496 RVA: 0x002E3508 File Offset: 0x002E1708
		public static void GetSimilarTo<T>(List<T> list) where T : UnityEngine.Object
		{
		}

		// Token: 0x060082D9 RID: 33497 RVA: 0x002E350C File Offset: 0x002E170C
		public static int IndexOfFirstNumber(string name)
		{
			for (int i = 0; i < name.Length; i++)
			{
				int num;
				if (int.TryParse(name[i].ToString(), out num))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060082DA RID: 33498 RVA: 0x002E3548 File Offset: 0x002E1748
		public static List<T> CopyList<T>(List<T> cellsInstructions)
		{
			List<T> list = new List<T>();
			for (int i = 0; i < cellsInstructions.Count; i++)
			{
				list.Add(cellsInstructions[i]);
			}
			return list;
		}

		// Token: 0x060082DB RID: 33499 RVA: 0x002E357C File Offset: 0x002E177C
		public static bool IsRightMouseButton()
		{
			return Event.current != null && (Event.current.type == EventType.Used && Event.current.button == 1);
		}

		// Token: 0x060082DC RID: 33500 RVA: 0x002E35A8 File Offset: 0x002E17A8
		public static float InspectorViewWidth()
		{
			return 0f;
		}

		// Token: 0x060082DD RID: 33501 RVA: 0x002E35B0 File Offset: 0x002E17B0
		public static Rect GUILastRect()
		{
			return default(Rect);
		}

		// Token: 0x060082DE RID: 33502 RVA: 0x002E35C8 File Offset: 0x002E17C8
		public static void ResetCoords(this Transform t)
		{
			t.localPosition = Vector3.zero;
			t.localRotation = Quaternion.identity;
			t.localScale = Vector3.one;
		}

		// Token: 0x060082DF RID: 33503 RVA: 0x002E35EC File Offset: 0x002E17EC
		public static Vector2 GetEventMousePosition()
		{
			return Vector2.zero;
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060082E0 RID: 33504 RVA: 0x002E35F4 File Offset: 0x002E17F4
		public static string GetLastPath
		{
			get
			{
				return FGenerators.lastPath;
			}
		}

		// Token: 0x060082E1 RID: 33505 RVA: 0x002E35FC File Offset: 0x002E17FC
		public static ScriptableObject GenerateScriptable(ScriptableObject reference, string exampleFilename = "", string playerPrefId = "LastFGenSaveDir")
		{
			return reference;
		}

		// Token: 0x060082E2 RID: 33506 RVA: 0x002E3600 File Offset: 0x002E1800
		public static void DrawScriptableModificatorList<T>(List<T> toDraw, GUIStyle style, string title, ref bool foldout, bool newButton = false, bool moveButtons = false, UnityEngine.Object toDirty = null, string first = "[Base]", string defaultFilename = "New Scriptable File") where T : ScriptableObject
		{
		}

		// Token: 0x060082E3 RID: 33507 RVA: 0x002E3604 File Offset: 0x002E1804
		public static void AddScriptableToSimple(ScriptableObject parent, ScriptableObject toAdd, bool reload = true)
		{
		}

		// Token: 0x060082E4 RID: 33508 RVA: 0x002E3608 File Offset: 0x002E1808
		public static bool AssetContainsAsset(UnityEngine.Object subAsset, UnityEngine.Object parentAsset)
		{
			return false;
		}

		// Token: 0x060082E5 RID: 33509 RVA: 0x002E360C File Offset: 0x002E180C
		public static void AddScriptableTo(ScriptableObject toAdd, UnityEngine.Object parentAsset, bool checkIfAlreadyContains = true, bool reload = true)
		{
		}

		// Token: 0x060082E6 RID: 33510 RVA: 0x002E3610 File Offset: 0x002E1810
		public static bool IsAssetSaved(UnityEngine.Object asset)
		{
			return false;
		}

		// Token: 0x060082E7 RID: 33511 RVA: 0x002E3614 File Offset: 0x002E1814
		public static void SwapElements<T>(List<T> list, int index1, int index2, bool loop = false)
		{
			if (index1 == index2)
			{
				return;
			}
			if (loop)
			{
				if (index1 >= list.Count)
				{
					index1 -= list.Count;
				}
				if (index1 < 0)
				{
					index1 += list.Count;
				}
				if (index2 >= list.Count)
				{
					index2 -= list.Count;
				}
				if (index2 < 0)
				{
					index2 += list.Count;
				}
			}
			T value = list[index1];
			list[index1] = list[index2];
			list[index2] = value;
		}

		// Token: 0x060082E8 RID: 33512 RVA: 0x002E368C File Offset: 0x002E188C
		public static void SwapElements<T>(T[] list, int index1, int index2)
		{
			if (index1 == index2)
			{
				return;
			}
			T t = list[index1];
			list[index1] = list[index2];
			list[index2] = t;
		}

		// Token: 0x060082E9 RID: 33513 RVA: 0x002E36BC File Offset: 0x002E18BC
		public static void CheckForNulls<T>(List<T> classes)
		{
			for (int i = classes.Count - 1; i >= 0; i--)
			{
				if (classes[i] == null)
				{
					classes.RemoveAt(i);
				}
			}
		}

		// Token: 0x060082EA RID: 33514 RVA: 0x002E36F4 File Offset: 0x002E18F4
		public static bool IndexInListRange<T>(List<T> list, int index)
		{
			return list != null && index >= 0 && index < list.Count;
		}

		// Token: 0x060082EB RID: 33515 RVA: 0x002E3710 File Offset: 0x002E1910
		public static T GetListElementOrNull<T>(this List<T> list, int index) where T : class
		{
			if (list == null)
			{
				return default(T);
			}
			if (index < 0)
			{
				return default(T);
			}
			if (index >= list.Count)
			{
				return default(T);
			}
			if (FGenerators.CheckIfIsNull(list[index]))
			{
				return default(T);
			}
			return list[index];
		}

		// Token: 0x060082EC RID: 33516 RVA: 0x002E3770 File Offset: 0x002E1970
		public static void AdjustCount<T>(List<T> list, int targetCount, bool addNulls = false) where T : class, new()
		{
			if (list.Count == targetCount)
			{
				return;
			}
			if (list.Count >= targetCount)
			{
				while (list.Count > targetCount)
				{
					list.RemoveAt(list.Count - 1);
				}
				return;
			}
			if (addNulls)
			{
				while (list.Count < targetCount)
				{
					list.Add(default(T));
				}
				return;
			}
			while (list.Count < targetCount)
			{
				list.Add(Activator.CreateInstance<T>());
			}
		}

		// Token: 0x060082ED RID: 33517 RVA: 0x002E37DC File Offset: 0x002E19DC
		public static void Shuffle<T>(this IList<T> list)
		{
			list.Shuffle(FGenerators.random);
		}

		// Token: 0x060082EE RID: 33518 RVA: 0x002E37EC File Offset: 0x002E19EC
		public static void Shuffle<T>(this IList<T> list, System.Random random)
		{
			int i = list.Count;
			while (i > 1)
			{
				i--;
				int index = random.Next(i + 1);
				T value = list[index];
				list[index] = list[i];
				list[i] = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060082EF RID: 33519 RVA: 0x002E3834 File Offset: 0x002E1A34
		public static float EditorUIScale
		{
			get
			{
				return FGenerators.GetEditorUIScale();
			}
		}

		// Token: 0x060082F0 RID: 33520 RVA: 0x002E383C File Offset: 0x002E1A3C
		public static float GetEditorUIScale()
		{
			return 1f;
		}

		// Token: 0x04007C44 RID: 31812
		private static System.Random random = new System.Random();

		// Token: 0x04007C46 RID: 31814
		public static string lastPath = "";

		// Token: 0x04007C47 RID: 31815
		private static float _editorUiScaling;

		// Token: 0x04007C48 RID: 31816
		public static readonly Color Color_Remove = new Color(1f, 0.825f, 0.825f, 1f);

		// Token: 0x02001693 RID: 5779
		public class DefinedRandom
		{
			// Token: 0x17000B63 RID: 2915
			// (get) Token: 0x060082F2 RID: 33522 RVA: 0x002E3878 File Offset: 0x002E1A78
			// (set) Token: 0x060082F3 RID: 33523 RVA: 0x002E3880 File Offset: 0x002E1A80
			public int Seed { get; private set; }

			// Token: 0x060082F4 RID: 33524 RVA: 0x002E388C File Offset: 0x002E1A8C
			public DefinedRandom(int seed)
			{
				this.random = new System.Random(seed);
			}

			// Token: 0x060082F5 RID: 33525 RVA: 0x002E38A0 File Offset: 0x002E1AA0
			public void ReInitializeSeed(int seed)
			{
				this.random = new System.Random(seed);
			}

			// Token: 0x060082F6 RID: 33526 RVA: 0x002E38B0 File Offset: 0x002E1AB0
			public float GetRandom()
			{
				return FGenerators.GetRandom(this.random);
			}

			// Token: 0x060082F7 RID: 33527 RVA: 0x002E38C0 File Offset: 0x002E1AC0
			public float GetRandom(float from, float to)
			{
				return FGenerators.GetRandom(from, to, this.random);
			}

			// Token: 0x060082F8 RID: 33528 RVA: 0x002E38D0 File Offset: 0x002E1AD0
			public float GetRandomPlusMinus(float range)
			{
				return FGenerators.GetRandomPlusMinus(range, this.random);
			}

			// Token: 0x060082F9 RID: 33529 RVA: 0x002E38E0 File Offset: 0x002E1AE0
			public int GetRandom(int from, int to)
			{
				return FGenerators.GetRandom(from, to, this.random);
			}

			// Token: 0x060082FA RID: 33530 RVA: 0x002E38F0 File Offset: 0x002E1AF0
			public int GetRandomInclusive(int from, int to)
			{
				return FGenerators.GetRandomInclusive(from, to, this.random);
			}

			// Token: 0x060082FB RID: 33531 RVA: 0x002E3900 File Offset: 0x002E1B00
			public int GetRandom(FIMSpace.Generating.MinMax minMax)
			{
				return FGenerators.GetRandom(minMax, this.random);
			}

			// Token: 0x060082FC RID: 33532 RVA: 0x002E3910 File Offset: 0x002E1B10
			public bool GetRandomFlip()
			{
				return FGenerators.GetRandomFlip(this.random);
			}

			// Token: 0x04007C4A RID: 31818
			private System.Random random;
		}
	}
}
