using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000034 RID: 52
public class FlexVirtualScroll : MonoBehaviour
{
	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060000BF RID: 191 RVA: 0x000048B0 File Offset: 0x00002AB0
	public int BlockHeight
	{
		get
		{
			if (this.FlexContentRoot != null)
			{
				return this.ItemHeight;
			}
			if (this.FlexGrid != null)
			{
				return this.ItemHeight;
			}
			return 0;
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000048E0 File Offset: 0x00002AE0
	public void Awake()
	{
		this.ScrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollChanged));
		if (this.DataSourceObject != null)
		{
			this.SetDataSource(this.DataSourceObject.GetComponent<Facepunch.VirtualScroll.IDataSource>(), false);
		}
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00004920 File Offset: 0x00002B20
	public void PrewarmPool()
	{
		foreach (GameObject gameObject in this.PreloadObjects)
		{
			gameObject.SetActive(false);
			if (this.FlexContentRoot != null)
			{
				gameObject.transform.SetParent(this.FlexContentRoot.transform, false);
			}
			else if (this.FlexGrid != null)
			{
				gameObject.transform.SetParent(this.FlexGrid.transform, false);
			}
			this.InactivePool.Push(gameObject);
		}
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x000049CC File Offset: 0x00002BCC
	public void OnDestroy()
	{
		this.ScrollRect.onValueChanged.RemoveListener(new UnityAction<Vector2>(this.OnScrollChanged));
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x000049EC File Offset: 0x00002BEC
	private void OnScrollChanged(Vector2 pos)
	{
		this.Rebuild();
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x000049F4 File Offset: 0x00002BF4
	public void SetDataSource(Facepunch.VirtualScroll.IDataSource source, bool forceRebuild = false)
	{
		if (this.dataSource == source && !forceRebuild)
		{
			return;
		}
		this.dataSource = source;
		this.FullRebuild();
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00004A10 File Offset: 0x00002C10
	public void FullRebuild()
	{
		foreach (int key in this.ActivePool.Keys.ToArray<int>())
		{
			this.Recycle(key);
		}
		this.Rebuild();
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00004A50 File Offset: 0x00002C50
	public void DataChanged()
	{
		foreach (KeyValuePair<int, GameObject> keyValuePair in this.ActivePool)
		{
			this.dataSource.SetItemData(keyValuePair.Key, keyValuePair.Value);
		}
		this.Rebuild();
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00004ABC File Offset: 0x00002CBC
	public void Rebuild()
	{
		if (this.dataSource == null)
		{
			return;
		}
		int itemCount = this.dataSource.GetItemCount();
		int num = Mathf.CeilToInt((float)itemCount / (float)this.ItemsPerLine);
		float size = (float)(num * this.BlockHeight + Mathf.Max(0, (num - 1) * this.Gap));
		this.ScrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		float y = this.ScrollRect.content.anchoredPosition.y;
		float num2 = this.ScrollRect.content.anchoredPosition.y + this.ScrollRect.viewport.rect.height;
		float num3 = (float)(this.BlockHeight + this.Gap);
		int num4 = 0;
		int num5 = num - 1;
		for (int i = 0; i < num; i++)
		{
			if ((float)(i * (this.BlockHeight + this.Gap)) + (float)this.BlockHeight >= y - num3)
			{
				num4 = i;
				break;
			}
		}
		for (int j = num - 1; j >= 0; j--)
		{
			if ((float)(j * (this.BlockHeight + this.Gap)) <= num2 + num3)
			{
				num5 = j;
				break;
			}
		}
		int num6 = num4 * this.ItemsPerLine;
		int num7 = Mathf.Min((num5 + 1) * this.ItemsPerLine, itemCount);
		this.RecycleOutOfRange(num6, (float)(num7 - 1));
		for (int k = num6; k < num7; k++)
		{
			this.BuildItem(k);
		}
		this.ReorderFlexChildren(num6, num7 - 1);
		this.topHeight.Value = (float)(num4 * (this.BlockHeight + this.Gap));
		this.topHeight.HasValue = true;
		float num8 = (float)(num - (num5 + 1));
		this.bottomHeight.Value = num8 * (float)(this.BlockHeight + this.Gap);
		this.bottomHeight.HasValue = true;
		this.topSpacer.OverridePreferredHeight = this.topHeight;
		this.bottomSpacer.OverridePreferredHeight = this.bottomHeight;
		if (this.FlexGrid != null)
		{
			this.FlexGrid.SetLayoutDirty(true);
		}
		if (this.FlexContentRoot != null)
		{
			this.FlexContentRoot.SetLayoutDirty(true);
		}
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00004CE0 File Offset: 0x00002EE0
	public void Update()
	{
		global::FlexVirtualScroll.IVisualUpdate visualUpdate = this.dataSource as global::FlexVirtualScroll.IVisualUpdate;
		if (visualUpdate != null)
		{
			foreach (KeyValuePair<int, GameObject> keyValuePair in this.ActivePool)
			{
				visualUpdate.OnVisualUpdate(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00004D50 File Offset: 0x00002F50
	private void RecycleOutOfRange(int startVisible, float endVisible)
	{
		foreach (int key in (from x in this.ActivePool.Keys
		where x < startVisible || (float)x > endVisible
		select x).ToArray<int>())
		{
			this.Recycle(key);
		}
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00004DD0 File Offset: 0x00002FD0
	private void Recycle(int key)
	{
		GameObject gameObject = this.ActivePool[key];
		gameObject.SetActive(false);
		this.ActivePool.Remove(key);
		this.InactivePool.Push(gameObject);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00004E0C File Offset: 0x0000300C
	private void BuildItem(int i)
	{
		if (i < 0)
		{
			return;
		}
		if (this.ActivePool.ContainsKey(i))
		{
			return;
		}
		GameObject item = this.GetItem();
		item.SetActive(true);
		this.dataSource.SetItemData(i, item);
		this.ActivePool[i] = item;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00004E58 File Offset: 0x00003058
	private GameObject GetItem()
	{
		if (this.InactivePool.Count == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.SourceObject);
			if (this.FlexContentRoot != null)
			{
				gameObject.transform.SetParent(this.FlexContentRoot.transform, false);
			}
			if (this.FlexGrid != null)
			{
				gameObject.transform.SetParent(this.FlexGrid.transform, false);
			}
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(false);
			this.InactivePool.Push(gameObject);
		}
		return this.InactivePool.Pop();
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00004EF8 File Offset: 0x000030F8
	private void ReorderFlexChildren(int startIndex, int endIndex)
	{
		int num = 0;
		this.topSpacer.transform.SetSiblingIndex(num++);
		for (int i = startIndex; i <= endIndex; i++)
		{
			GameObject gameObject;
			if (this.ActivePool.TryGetValue(i, out gameObject))
			{
				gameObject.transform.SetSiblingIndex(num++);
			}
		}
		this.bottomSpacer.transform.SetSiblingIndex(num++);
	}

	// Token: 0x0400008F RID: 143
	[Tooltip("Optional, we'll try to GetComponent IDataSource from this object on awake")]
	public GameObject DataSourceObject;

	// Token: 0x04000090 RID: 144
	public GameObject SourceObject;

	// Token: 0x04000091 RID: 145
	public ScrollRect ScrollRect;

	// Token: 0x04000092 RID: 146
	public FlexElement FlexContentRoot;

	// Token: 0x04000093 RID: 147
	public Facepunch.Flexbox.FlexGridsElement FlexGrid;

	// Token: 0x04000094 RID: 148
	public int ItemHeight;

	// Token: 0x04000095 RID: 149
	public int ItemsPerLine = 1;

	// Token: 0x04000096 RID: 150
	public int Gap;

	// Token: 0x04000097 RID: 151
	public FlexElement topSpacer;

	// Token: 0x04000098 RID: 152
	public FlexElement bottomSpacer;

	// Token: 0x04000099 RID: 153
	[Tooltip("Objects that are already spawned and in editor rather than being instantiated at runtime")]
	public List<GameObject> PreloadObjects = new List<GameObject>();

	// Token: 0x0400009A RID: 154
	private Facepunch.VirtualScroll.IDataSource dataSource;

	// Token: 0x0400009B RID: 155
	private Dictionary<int, GameObject> ActivePool = new Dictionary<int, GameObject>();

	// Token: 0x0400009C RID: 156
	private Stack<GameObject> InactivePool = new Stack<GameObject>();

	// Token: 0x0400009D RID: 157
	private FlexValue topHeight;

	// Token: 0x0400009E RID: 158
	private FlexValue bottomHeight;

	// Token: 0x02000035 RID: 53
	public interface IVisualUpdate
	{
		// Token: 0x060000CF RID: 207
		void OnVisualUpdate(int i, GameObject obj);
	}
}
