using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Facepunch
{
	// Token: 0x020015D3 RID: 5587
	public class VirtualScroll : MonoBehaviour
	{
		// Token: 0x06007C39 RID: 31801 RVA: 0x002BDB50 File Offset: 0x002BBD50
		public void Awake()
		{
			this.ScrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollChanged));
			if (this.DataSourceObject != null)
			{
				this.SetDataSource(this.DataSourceObject.GetComponent<VirtualScroll.IDataSource>(), false);
			}
		}

		// Token: 0x06007C3A RID: 31802 RVA: 0x002BDB90 File Offset: 0x002BBD90
		public void OnDestroy()
		{
			this.ScrollRect.onValueChanged.RemoveListener(new UnityAction<Vector2>(this.OnScrollChanged));
		}

		// Token: 0x06007C3B RID: 31803 RVA: 0x002BDBB0 File Offset: 0x002BBDB0
		private void OnScrollChanged(Vector2 pos)
		{
			this.Rebuild();
		}

		// Token: 0x06007C3C RID: 31804 RVA: 0x002BDBB8 File Offset: 0x002BBDB8
		public void SetDataSource(VirtualScroll.IDataSource source, bool forceRebuild = false)
		{
			if (this.dataSource == source && !forceRebuild)
			{
				return;
			}
			this.dataSource = source;
			this.FullRebuild();
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06007C3D RID: 31805 RVA: 0x002BDBD4 File Offset: 0x002BBDD4
		private int BlockHeight
		{
			get
			{
				return this.ItemHeight + this.ItemSpacing;
			}
		}

		// Token: 0x06007C3E RID: 31806 RVA: 0x002BDBE4 File Offset: 0x002BBDE4
		public void FullRebuild()
		{
			foreach (int key in this.ActivePool.Keys.ToArray<int>())
			{
				this.Recycle(key);
			}
			this.Rebuild();
		}

		// Token: 0x06007C3F RID: 31807 RVA: 0x002BDC24 File Offset: 0x002BBE24
		public void DataChanged()
		{
			foreach (KeyValuePair<int, GameObject> keyValuePair in this.ActivePool)
			{
				this.dataSource.SetItemData(keyValuePair.Key, keyValuePair.Value);
			}
			this.Rebuild();
		}

		// Token: 0x06007C40 RID: 31808 RVA: 0x002BDC90 File Offset: 0x002BBE90
		protected virtual float GetContentHeight(int itemCount)
		{
			return (float)(this.BlockHeight * itemCount - this.ItemSpacing + this.Padding.top + this.Padding.bottom);
		}

		// Token: 0x06007C41 RID: 31809 RVA: 0x002BDCBC File Offset: 0x002BBEBC
		protected virtual float SetCanvasSize(int items)
		{
			RectTransform rectTransform = (this.OverrideContentRoot != null) ? this.OverrideContentRoot : (this.ScrollRect.viewport.GetChild(0) as RectTransform);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.GetContentHeight(items));
			return rectTransform.anchoredPosition.y;
		}

		// Token: 0x06007C42 RID: 31810 RVA: 0x002BDD10 File Offset: 0x002BBF10
		public void Rebuild()
		{
			if (this.dataSource == null)
			{
				return;
			}
			int itemCount = this.dataSource.GetItemCount();
			float num = this.SetCanvasSize(itemCount);
			int num2 = Mathf.Max(2, Mathf.CeilToInt(this.ScrollRect.viewport.rect.height / (float)this.BlockHeight));
			int num3 = Mathf.FloorToInt((num - (float)this.Padding.top) / (float)this.BlockHeight);
			int num4 = num3 + num2;
			this.RecycleOutOfRange(num3, (float)num4);
			for (int i = num3; i <= num4; i++)
			{
				if (i >= 0 && i < itemCount)
				{
					this.BuildItem(i);
				}
			}
		}

		// Token: 0x06007C43 RID: 31811 RVA: 0x002BDDB0 File Offset: 0x002BBFB0
		public void Update()
		{
			VirtualScroll.IVisualUpdate visualUpdate = this.dataSource as VirtualScroll.IVisualUpdate;
			if (visualUpdate != null)
			{
				foreach (KeyValuePair<int, GameObject> keyValuePair in this.ActivePool)
				{
					visualUpdate.OnVisualUpdate(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06007C44 RID: 31812 RVA: 0x002BDE20 File Offset: 0x002BC020
		private void RecycleOutOfRange(int startVisible, float endVisible)
		{
			foreach (int key in (from x in this.ActivePool.Keys
			where x < startVisible || (float)x > endVisible
			select x).ToArray<int>())
			{
				this.Recycle(key);
			}
		}

		// Token: 0x06007C45 RID: 31813 RVA: 0x002BDEA0 File Offset: 0x002BC0A0
		private void Recycle(int key)
		{
			GameObject gameObject = this.ActivePool[key];
			gameObject.SetActive(false);
			this.ActivePool.Remove(key);
			this.InactivePool.Push(gameObject);
		}

		// Token: 0x06007C46 RID: 31814 RVA: 0x002BDEDC File Offset: 0x002BC0DC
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
			RectTransform rectTransform = item.transform as RectTransform;
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(0.5f, 1f);
			rectTransform.offsetMin = new Vector2(0f, 0f);
			rectTransform.offsetMax = new Vector2(0f, (float)this.ItemHeight);
			rectTransform.sizeDelta = new Vector2((float)((this.Padding.left + this.Padding.right) * -1), (float)this.ItemHeight);
			rectTransform.anchoredPosition = new Vector2((float)(this.Padding.left - this.Padding.right) * 0.5f, (float)(-1 * (i * this.BlockHeight + this.Padding.top)));
			this.ActivePool[i] = item;
		}

		// Token: 0x06007C47 RID: 31815 RVA: 0x002BE008 File Offset: 0x002BC208
		private GameObject GetItem()
		{
			if (this.InactivePool.Count == 0)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.SourceObject);
				gameObject.transform.SetParent((this.OverrideContentRoot != null) ? this.OverrideContentRoot : this.ScrollRect.viewport.GetChild(0), false);
				gameObject.transform.localScale = Vector3.one;
				gameObject.SetActive(false);
				this.InactivePool.Push(gameObject);
			}
			return this.InactivePool.Pop();
		}

		// Token: 0x04007730 RID: 30512
		public int ItemHeight = 40;

		// Token: 0x04007731 RID: 30513
		public int ItemSpacing = 10;

		// Token: 0x04007732 RID: 30514
		public RectOffset Padding;

		// Token: 0x04007733 RID: 30515
		[Tooltip("Optional, we'll try to GetComponent IDataSource from this object on awake")]
		public GameObject DataSourceObject;

		// Token: 0x04007734 RID: 30516
		public GameObject SourceObject;

		// Token: 0x04007735 RID: 30517
		public ScrollRect ScrollRect;

		// Token: 0x04007736 RID: 30518
		public RectTransform OverrideContentRoot;

		// Token: 0x04007737 RID: 30519
		private VirtualScroll.IDataSource dataSource;

		// Token: 0x04007738 RID: 30520
		private Dictionary<int, GameObject> ActivePool = new Dictionary<int, GameObject>();

		// Token: 0x04007739 RID: 30521
		private Stack<GameObject> InactivePool = new Stack<GameObject>();

		// Token: 0x020015D4 RID: 5588
		public interface IDataSource
		{
			// Token: 0x06007C49 RID: 31817
			int GetItemCount();

			// Token: 0x06007C4A RID: 31818
			void SetItemData(int i, GameObject obj);
		}

		// Token: 0x020015D5 RID: 5589
		public interface IVisualUpdate
		{
			// Token: 0x06007C4B RID: 31819
			void OnVisualUpdate(int i, GameObject obj);
		}
	}
}
