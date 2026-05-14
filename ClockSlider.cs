using System;
using UnityEngine;
using UnityEngine.Events;

namespace Rust.UI
{
	// Token: 0x0200190C RID: 6412
	public class ClockSlider : RustSlider
	{
		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060093BC RID: 37820 RVA: 0x00348FD0 File Offset: 0x003471D0
		// (set) Token: 0x060093BD RID: 37821 RVA: 0x00348FD8 File Offset: 0x003471D8
		public override float Value
		{
			get
			{
				return base.Value;
			}
			set
			{
				value = Mathf.Clamp(value, this.MinValue, this.MaxValue);
				if (this.Integer)
				{
					value = Mathf.Round(value);
				}
				if (this.ValueInternal != value)
				{
					this.ValueInternal = value;
				}
				string text = this.FormatText(value);
				if (this.NumberInput != null && !this.NumberInput.IsFocused && this.NumberInput.Text != text)
				{
					this.UpdateTextNoNotify(text);
				}
				this.SliderCanvas.fillAmount = base.ValueNormalized;
				if (this.lastCallbackValue != value)
				{
					this.lastCallbackValue = value;
					RustSlider.ChangedEvent onChanged = this.OnChanged;
					if (onChanged == null)
					{
						return;
					}
					onChanged.Invoke(value);
				}
			}
		}

		// Token: 0x060093BE RID: 37822 RVA: 0x00349088 File Offset: 0x00347288
		protected override void Awake()
		{
			base.Awake();
			if (this.NumberInput != null)
			{
				this.NumberInput.OnValueChanged.RemoveListener(new UnityAction<string>(this.TextChanged));
				this.NumberInput.OnValueChanged.AddListener(new UnityAction<string>(this.TextChanged));
				this.NumberInput.OnEndEdit.RemoveListener(new UnityAction<string>(this.OnEndEdit));
				this.NumberInput.OnEndEdit.AddListener(new UnityAction<string>(this.OnEndEdit));
			}
		}

		// Token: 0x060093BF RID: 37823 RVA: 0x0034911C File Offset: 0x0034731C
		public void OnEndEdit(string text)
		{
			if (this.isUpdatingText)
			{
				return;
			}
			if (!text.Contains(":"))
			{
				if (text.Length == 4)
				{
					text = text.Insert(2, ":");
				}
				else if (text.Length == 3)
				{
					text = text.Insert(1, ":");
				}
				else if (text.Length == 1)
				{
					text = "0" + text + ":00";
				}
				else
				{
					text = "00:00";
				}
				this.UpdateTextNoNotify(text);
			}
			else
			{
				if (text.Length == 3)
				{
					text = text.Insert(3, "00");
				}
				this.UpdateTextNoNotify(text);
			}
			this.UpdateValue(text, true);
		}

		// Token: 0x060093C0 RID: 37824 RVA: 0x003491C4 File Offset: 0x003473C4
		public new void TextChanged(string text)
		{
			if (this.isUpdatingText)
			{
				return;
			}
			int num = -1;
			if (!text.Contains(":"))
			{
				if (text.Length == 2)
				{
					text = text.Insert(2, ":");
					num = 3;
				}
				if (text.Length == 1)
				{
					int num2;
					int.TryParse(text, out num2);
					if (num2 > 2)
					{
						text = "0" + text + ":";
						num = 3;
					}
				}
				this.UpdateTextNoNotify(text);
				if (num != -1)
				{
					this.NumberInput.InputField.caretPosition = num;
				}
			}
			this.UpdateValue(text, false);
		}

		// Token: 0x060093C1 RID: 37825 RVA: 0x00349250 File Offset: 0x00347450
		private void UpdateValue(string text, bool updateText)
		{
			string[] array = text.Split(':', StringSplitOptions.None);
			int num;
			int num2;
			if (array.Length == 2 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2))
			{
				num = Mathf.Clamp(num, 0, 23);
				num2 = Mathf.Clamp(num2, 0, 59);
				this.Value = (float)num + (float)num2 / 60f;
				if (updateText)
				{
					string text2 = this.FormatText(this.Value);
					if (this.NumberInput.Text != text2)
					{
						this.UpdateTextNoNotify(text2);
					}
				}
			}
		}

		// Token: 0x060093C2 RID: 37826 RVA: 0x003492D4 File Offset: 0x003474D4
		private string FormatText(float value)
		{
			int num = Mathf.RoundToInt(value * 60f);
			int num2 = num / 60;
			int num3 = num % 60;
			return string.Format("{0:D2}:{1:D2}", num2, num3);
		}

		// Token: 0x060093C3 RID: 37827 RVA: 0x0034930C File Offset: 0x0034750C
		private void UpdateTextNoNotify(string text)
		{
			this.isUpdatingText = true;
			this.NumberInput.Text = text;
			this.isUpdatingText = false;
		}

		// Token: 0x04008D17 RID: 36119
		private bool isUpdatingText;
	}
}
