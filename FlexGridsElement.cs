using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace Facepunch.Flexbox
{
	// Token: 0x020015D9 RID: 5593
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class FlexGridsElement : FlexElementBase
	{
		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06007C5F RID: 31839 RVA: 0x002BE2FC File Offset: 0x002BC4FC
		public bool[,] GridMapBuffer
		{
			get
			{
				return this._gridMapBuffer;
			}
		}

		// Token: 0x06007C60 RID: 31840 RVA: 0x002BE304 File Offset: 0x002BC504
		public void EnsureGridMapSize(int columns, int rows)
		{
			if (this._gridMapBuffer == null || this._gridMapColumns < columns || this._gridMapRows < rows)
			{
				this._gridMapBuffer = new bool[columns, rows];
				this._gridMapColumns = columns;
				this._gridMapRows = rows;
				return;
			}
			Array.Clear(this._gridMapBuffer, 0, this._gridMapBuffer.Length);
		}

		// Token: 0x06007C61 RID: 31841 RVA: 0x002BE360 File Offset: 0x002BC560
		protected override void MeasureHorizontalImpl()
		{
			float num = 0f;
			int num2 = Mathf.Min(this.ColumnCount, Mathf.Max(1, this.Children.Count));
			num = (float)(num2 * this.ColumnMinWidth) + (float)Mathf.Max(num2 - 1, 0) * this.Gap;
			foreach (IFlexNode flexNode in this.Children)
			{
				if (flexNode.IsDirty)
				{
					flexNode.MeasureHorizontal();
				}
			}
			float b = (this.Basis.HasValue && this.Basis.Unit == FlexUnit.Pixels) ? this.Basis.Value : 0f;
			float a = (this.MinWidth.HasValue && this.MinWidth.Unit == FlexUnit.Pixels) ? this.MinWidth.Value : 0f;
			float max = (this.MaxWidth.HasValue && this.MaxWidth.Unit == FlexUnit.Pixels) ? this.MaxWidth.Value : float.PositiveInfinity;
			float num3 = this.Padding.left + this.Padding.right;
			this.PrefWidth = Mathf.Clamp(num + num3, Mathf.Max(a, b), max);
		}

		// Token: 0x06007C62 RID: 31842 RVA: 0x002BE4B8 File Offset: 0x002BC6B8
		protected override void LayoutHorizontalImpl(float maxWidth, float maxHeight)
		{
			float num = maxWidth - this.Padding.left - this.Padding.right;
			float fillValue = maxHeight - this.Padding.top - this.Padding.bottom;
			float num2 = (num - this.Gap * (float)(this.ColumnCount - 1)) / (float)this.ColumnCount;
			float num3 = (float)this.RowMinHeight;
			if (this.BestFitOrdering)
			{
				this.ReOrderChildren(num, num2);
			}
			int num4 = this.FixedRowCount ? this.RowCount : 50;
			this.EnsureGridMapSize(this.ColumnCount, num4);
			Array.Clear(this._gridMapBuffer, 0, this._gridMapBuffer.Length);
			List<FlexGridsElement.GridSlot> list = Pool.Get<List<FlexGridsElement.GridSlot>>();
			foreach (IFlexNode flexNode in this.Children)
			{
				FlexLength flexLength = flexNode.MinWidth;
				int num5 = Mathf.Clamp(Mathf.CeilToInt(FlexElementBase.CalculateLengthValue(flexLength, num, 0f) / (num2 + this.Gap)), 1, this.ColumnCount);
				flexLength = flexNode.MinHeight;
				int num6 = Mathf.Clamp(Mathf.CeilToInt(FlexElementBase.CalculateLengthValue(flexLength, fillValue, 0f) / (num3 + this.Gap)), 1, num4);
				bool flag = false;
				for (int i = 0; i < num4; i++)
				{
					for (int j = 0; j <= this.ColumnCount - num5; j++)
					{
						if (FlexGridsElement.CanPlaceAt(j, i, num5, num6, this._gridMapBuffer))
						{
							FlexGridsElement.MarkUsed(j, i, num5, num6, this._gridMapBuffer);
							list.Add(new FlexGridsElement.GridSlot
							{
								Child = flexNode,
								X = j,
								Y = i,
								SpanX = num5,
								SpanY = num6
							});
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			foreach (FlexGridsElement.GridSlot gridSlot in list)
			{
				RectTransform transform = gridSlot.Child.Transform;
				float x = this.Padding.left + (float)gridSlot.X * (num2 + this.Gap);
				float num7 = this.Padding.top + (float)gridSlot.Y * (num3 + this.Gap);
				float num8 = (float)gridSlot.SpanX * num2 + (float)(gridSlot.SpanX - 1) * this.Gap;
				float num9 = (float)gridSlot.SpanY * num3 + (float)(gridSlot.SpanY - 1) * this.Gap;
				gridSlot.Child.LayoutHorizontal(num8, float.PositiveInfinity);
				gridSlot.Child.LayoutVertical(float.PositiveInfinity, num9);
				transform.anchoredPosition = new Vector2(x, -num7);
				transform.sizeDelta = new Vector2(num8, num9);
			}
			Pool.FreeUnmanaged<FlexGridsElement.GridSlot>(ref list);
		}

		// Token: 0x06007C63 RID: 31843 RVA: 0x002BE7DC File Offset: 0x002BC9DC
		public static bool CanPlaceAt(int xPos, int yPos, int sizeX, int sizeY, bool[,] grid)
		{
			for (int i = 0; i < sizeY; i++)
			{
				for (int j = 0; j < sizeX; j++)
				{
					if (grid[xPos + j, yPos + i])
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06007C64 RID: 31844 RVA: 0x002BE814 File Offset: 0x002BCA14
		public static void MarkUsed(int xPos, int yPos, int sizeX, int sizeY, bool[,] grid)
		{
			for (int i = 0; i < sizeY; i++)
			{
				for (int j = 0; j < sizeX; j++)
				{
					grid[xPos + j, yPos + i] = true;
				}
			}
		}

		// Token: 0x06007C65 RID: 31845 RVA: 0x002BE848 File Offset: 0x002BCA48
		private void ReOrderChildren(float innerWidth, float columnWidth)
		{
			List<FlexGridsElement.GridSlot> list = this.Children.Select(delegate(IFlexNode child)
			{
				FlexLength flexLength = child.MinWidth;
				float min = FlexElementBase.CalculateLengthValue(flexLength, innerWidth, 0f);
				flexLength = child.MaxWidth;
				float max = FlexElementBase.CalculateLengthValue(flexLength, innerWidth, float.PositiveInfinity);
				float num2 = Mathf.Clamp(columnWidth, min, max);
				flexLength = child.MinHeight;
				float min2 = FlexElementBase.CalculateLengthValue(flexLength, float.PositiveInfinity, 0f);
				float num3 = Mathf.Clamp((float)this.RowMinHeight, min2, float.PositiveInfinity);
				int spanX = Mathf.Clamp(Mathf.CeilToInt((num2 + this.Gap) / (columnWidth + this.Gap)), 1, this.ColumnCount);
				int spanY = Mathf.Clamp(Mathf.CeilToInt((num3 + this.Gap) / ((float)this.RowMinHeight + this.Gap)), 1, 64);
				return new FlexGridsElement.GridSlot
				{
					Child = child,
					SpanX = spanX,
					SpanY = spanY
				};
			}).ToList<FlexGridsElement.GridSlot>();
			list.Sort(delegate(FlexGridsElement.GridSlot a, FlexGridsElement.GridSlot b)
			{
				int value = a.SpanX * a.SpanY;
				return (b.SpanX * b.SpanY).CompareTo(value);
			});
			List<IFlexNode> list2 = Pool.Get<List<IFlexNode>>();
			while (list.Count > 0)
			{
				int num = this.ColumnCount;
				int i = 0;
				while (i < list.Count)
				{
					if (list[i].SpanX <= num)
					{
						list2.Add(list[i].Child);
						num -= list[i].SpanX;
						list.RemoveAt(i);
					}
					else
					{
						i++;
					}
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				list2[j].Transform.SetSiblingIndex(j);
			}
			Pool.FreeUnmanaged<IFlexNode>(ref list2);
		}

		// Token: 0x06007C66 RID: 31846 RVA: 0x002BE94C File Offset: 0x002BCB4C
		protected override void MeasureVerticalImpl()
		{
			float num;
			if (this.FixedRowCount)
			{
				num = (float)(this.RowCount * this.RowMinHeight) + (float)Mathf.Max(this.RowCount - 1, 0) * this.Gap;
			}
			else
			{
				int[] array = new int[this.ColumnCount];
				int num2 = 0;
				foreach (IFlexNode flexNode in this.Children)
				{
					if (flexNode.IsDirty)
					{
						flexNode.MeasureVertical();
					}
					FlexLength flexLength = flexNode.MinWidth;
					float num3 = FlexElementBase.CalculateLengthValue(flexLength, 0f, 0f);
					flexLength = flexNode.MinHeight;
					float num4 = FlexElementBase.CalculateLengthValue(flexLength, 0f, 0f);
					int num5 = Mathf.Clamp(Mathf.CeilToInt((num3 + this.Gap) / ((float)this.ColumnMinWidth + this.Gap)), 1, this.ColumnCount);
					int num6 = Mathf.Clamp(Mathf.CeilToInt((num4 + this.Gap) / ((float)this.RowMinHeight + this.Gap)), 1, 64);
					int num7 = -1;
					int num8 = int.MaxValue;
					for (int i = 0; i <= this.ColumnCount - num5; i++)
					{
						int num9 = 0;
						for (int j = 0; j < num5; j++)
						{
							num9 = Mathf.Max(num9, array[i + j]);
						}
						if (num9 < num8)
						{
							num8 = num9;
							num7 = i;
						}
					}
					if (num7 >= 0)
					{
						for (int k = 0; k < num5; k++)
						{
							array[num7 + k] = num8 + num6;
						}
						num2 = Mathf.Max(num2, num8 + num6);
					}
				}
				num = (float)(num2 * this.RowMinHeight) + (float)Mathf.Max(num2 - 1, 0) * this.Gap;
			}
			float b = (this.Basis.HasValue && this.Basis.Unit == FlexUnit.Pixels) ? this.Basis.Value : 0f;
			float a = (this.MinHeight.HasValue && this.MinHeight.Unit == FlexUnit.Pixels) ? this.MinHeight.Value : 0f;
			float max = (this.MaxHeight.HasValue && this.MaxHeight.Unit == FlexUnit.Pixels) ? this.MaxHeight.Value : float.PositiveInfinity;
			float num10 = this.Padding.top + this.Padding.bottom;
			this.PrefHeight = Mathf.Clamp(num + num10, Mathf.Max(a, b), max);
		}

		// Token: 0x06007C67 RID: 31847 RVA: 0x002BEBE0 File Offset: 0x002BCDE0
		protected override void LayoutVerticalImpl(float maxWidth, float maxHeight)
		{
		}

		// Token: 0x04007741 RID: 30529
		[Tooltip("Spacing to add from this elements borders to where children are laid out.")]
		public FlexPadding Padding;

		// Token: 0x04007742 RID: 30530
		[Tooltip("Spacing to add between each child flex item.")]
		[Min(0f)]
		public float Gap;

		// Token: 0x04007743 RID: 30531
		[Tooltip("The number of columns to use when using a fixed number of columns.")]
		[Min(1f)]
		public int ColumnCount = 1;

		// Token: 0x04007744 RID: 30532
		[FormerlySerializedAs("ColumnWidth")]
		[Tooltip("The minimum width of each column when not using a fixed number of columns.")]
		[Min(1f)]
		public int ColumnMinWidth = 100;

		// Token: 0x04007745 RID: 30533
		public bool FixedRowCount;

		// Token: 0x04007746 RID: 30534
		[Min(1f)]
		public int RowCount = 1;

		// Token: 0x04007747 RID: 30535
		[Min(1f)]
		public int RowMinHeight = 100;

		// Token: 0x04007748 RID: 30536
		public bool BestFitOrdering;

		// Token: 0x04007749 RID: 30537
		private bool[,] _gridMapBuffer = new bool[32, 32];

		// Token: 0x0400774A RID: 30538
		private int _gridMapColumns = 32;

		// Token: 0x0400774B RID: 30539
		private int _gridMapRows = 32;

		// Token: 0x020015DA RID: 5594
		private struct GridSlot
		{
			// Token: 0x0400774C RID: 30540
			public IFlexNode Child;

			// Token: 0x0400774D RID: 30541
			public int X;

			// Token: 0x0400774E RID: 30542
			public int Y;

			// Token: 0x0400774F RID: 30543
			public int SpanX;

			// Token: 0x04007750 RID: 30544
			public int SpanY;
		}
	}
}
