using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.Generating
{
	// Token: 0x02001694 RID: 5780
	[Serializable]
	public class PrefabReference
	{
		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060082FD RID: 33533 RVA: 0x002E3920 File Offset: 0x002E1B20
		public GameObject CoreGameObject
		{
			get
			{
				return this.Prefab;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060082FE RID: 33534 RVA: 0x002E3928 File Offset: 0x002E1B28
		public Collider CoreCollider
		{
			get
			{
				return this.MainCollider;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060082FF RID: 33535 RVA: 0x002E3930 File Offset: 0x002E1B30
		public GameObject GameObject
		{
			get
			{
				if (this.tempReplacePrefab != null)
				{
					return this.tempReplacePrefab;
				}
				return this.Prefab;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06008300 RID: 33536 RVA: 0x002E3950 File Offset: 0x002E1B50
		public Collider Collider
		{
			get
			{
				if (this.tempReplaceCollider != null)
				{
					return this.tempReplaceCollider;
				}
				return this.MainCollider;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06008301 RID: 33537 RVA: 0x002E3970 File Offset: 0x002E1B70
		public Texture Preview
		{
			get
			{
				if (this.Prefab == null)
				{
					this.tex = null;
					return null;
				}
				if (this.tex == null || this.id != this.Prefab.GetInstanceID())
				{
					this.id = this.Prefab.GetInstanceID();
				}
				return this.tex;
			}
		}

		// Token: 0x06008302 RID: 33538 RVA: 0x002E39CC File Offset: 0x002E1BCC
		protected virtual void DrawGUIWithPrefab(Color color, int previewSize = 72, string predicate = "", Action clickCallback = null, Action removeCallback = null, bool drawThumbnail = true, bool drawPrefabField = true)
		{
		}

		// Token: 0x06008303 RID: 33539 RVA: 0x002E39D0 File Offset: 0x002E1BD0
		protected virtual void DrawGUIWithoutPrefab(int previewSize = 72, string predicate = "", Action removeCallback = null, bool drawPrefabField = true)
		{
		}

		// Token: 0x06008304 RID: 33540 RVA: 0x002E39D4 File Offset: 0x002E1BD4
		public virtual void OnPrefabChanges()
		{
		}

		// Token: 0x06008305 RID: 33541 RVA: 0x002E39D8 File Offset: 0x002E1BD8
		public static void DrawPrefabField(PrefabReference prefabRef, Color defaultColor, string predicate = "", int previewSize = 72, Action clickCallback = null, Action removeCallback = null, bool drawThumbnail = true, UnityEngine.Object toDiry = null, bool drawPrefabField = true, bool drawAdditionalButtons = true)
		{
		}

		// Token: 0x06008306 RID: 33542 RVA: 0x002E39DC File Offset: 0x002E1BDC
		public static void DrawPrefabsList<T>(List<T> list, ref bool foldout, ref int selected, ref bool thumbnails, Color defaultC, Color selectedC, float viewWidth = 500f, int previewSize = 72, bool searchButtons = false, UnityEngine.Object toDirty = null, bool allowAdding = true) where T : PrefabReference, new()
		{
		}

		// Token: 0x06008307 RID: 33543 RVA: 0x002E39E0 File Offset: 0x002E1BE0
		public Mesh GetMesh(bool refresh = false)
		{
			if (this.Prefab == null)
			{
				return null;
			}
			if (refresh)
			{
				this._refMesh = null;
			}
			else if (this._refMesh)
			{
				if (this.MainCollider == null)
				{
					this.GetCollider();
				}
				return this._refMesh;
			}
			List<SkinnedMeshRenderer> list = FTransformMethods.FindComponentsInAllChildren<SkinnedMeshRenderer>(this.Prefab.transform, false, false);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] && list[i].sharedMesh)
				{
					this._refMesh = list[i].sharedMesh;
					if (this.MainCollider == null)
					{
						this.GetCollider();
					}
					return this._refMesh;
				}
			}
			List<MeshFilter> list2 = FTransformMethods.FindComponentsInAllChildren<MeshFilter>(this.Prefab.transform, false, false);
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2[j] && list2[j].sharedMesh)
				{
					this._refMesh = list2[j].sharedMesh;
					if (this.MainCollider == null)
					{
						this.GetCollider();
					}
					return this._refMesh;
				}
			}
			if (this.MainCollider == null)
			{
				this.MainCollider = FTransformMethods.FindComponentInAllChildren<Collider>(this.Prefab.transform);
			}
			return this._refMesh;
		}

		// Token: 0x06008308 RID: 33544 RVA: 0x002E3B44 File Offset: 0x002E1D44
		public Collider GetCollider()
		{
			if (this.Prefab == null)
			{
				return null;
			}
			if (this._refCol)
			{
				if (this.MainCollider == null)
				{
					this.MainCollider = this._refCol;
				}
				return this._refCol;
			}
			List<Collider> list = FTransformMethods.FindComponentsInAllChildren<Collider>(this.Prefab.transform, false, false);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i])
				{
					this._refCol = list[i];
					if (this.MainCollider == null)
					{
						this.MainCollider = this._refCol;
					}
					return this._refCol;
				}
			}
			if (this._refCol == null)
			{
				this._refCol = this.Prefab.GetComponent<Collider>();
			}
			if (this.MainCollider == null)
			{
				this.MainCollider = this._refCol;
			}
			return this._refCol;
		}

		// Token: 0x06008309 RID: 33545 RVA: 0x002E3C30 File Offset: 0x002E1E30
		public void SetPrefab(GameObject pf)
		{
			this.Prefab = pf;
		}

		// Token: 0x0600830A RID: 33546 RVA: 0x002E3C3C File Offset: 0x002E1E3C
		public void SetCollider(Collider pf)
		{
			this.MainCollider = pf;
		}

		// Token: 0x0600830B RID: 33547 RVA: 0x002E3C48 File Offset: 0x002E1E48
		public void TemporaryReplace(GameObject tempRepl)
		{
			if (tempRepl == null)
			{
				this.tempReplacePrefab = null;
				this.tempReplaceCollider = null;
				return;
			}
			this.tempReplacePrefab = tempRepl;
			this.tempReplaceCollider = tempRepl.GetComponentInChildren<Collider>();
		}

		// Token: 0x04007C4B RID: 31819
		[SerializeField]
		private GameObject Prefab;

		// Token: 0x04007C4C RID: 31820
		private GameObject tempReplacePrefab;

		// Token: 0x04007C4D RID: 31821
		[SerializeField]
		private Collider MainCollider;

		// Token: 0x04007C4E RID: 31822
		private Collider tempReplaceCollider;

		// Token: 0x04007C4F RID: 31823
		private int id;

		// Token: 0x04007C50 RID: 31824
		public int subID;

		// Token: 0x04007C51 RID: 31825
		private Texture tex;

		// Token: 0x04007C52 RID: 31826
		public static GUILayoutOption[] opt;

		// Token: 0x04007C53 RID: 31827
		public static GUILayoutOption[] opt2;

		// Token: 0x04007C54 RID: 31828
		public static GUILayoutOption[] opt3;

		// Token: 0x04007C55 RID: 31829
		public static bool StopReloadLayoutOptions;

		// Token: 0x04007C56 RID: 31830
		[HideInInspector]
		[SerializeField]
		protected Mesh _refMesh;

		// Token: 0x04007C57 RID: 31831
		[HideInInspector]
		[SerializeField]
		protected Collider _refCol;
	}
}
