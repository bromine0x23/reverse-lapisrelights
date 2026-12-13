// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SeanLib.Core
{
public class InspectorPlus
{
	public abstract class InspectorPlusAttribute : PropertyAttribute
	{
// RVA: 0x19511EC
		protected InspectorPlusAttribute()
		{
		}
	}
	public class Orderable : PropertyAttribute
	{
// RVA: 0x1951394
		public Orderable()
		{
		}
	}
	public class Singleton : PropertyAttribute
	{
// RVA: 0x19514CC
		public Singleton()
		{
		}
	}
	public class ReadOnly : InspectorPlusAttribute
	{
// RVA: 0x1951460
		public ReadOnly()
		{
		}
	}
	[AttributeUsage(AttributeTargets.Field)]
	public class GUID : InspectorPlusAttribute
	{
// RVA: 0x195120C
		public GUID()
		{
		}
	}
	[AttributeUsage(AttributeTargets.Field)]
	public class TypeName : InspectorPlusAttribute
	{
// RVA: 0x1951510
		public TypeName()
		{
		}
	}
	public class SceneRefAtt : InspectorPlusAttribute
	{
		public bool ShowFieldStr;
		public bool ShowRefType;
		public bool ShowDetail;
// RVA: 0x1951468
		public SceneRefAtt()
		{
		}
	}
	public class HelpBox : Attribute
	{
		public string Msg;
		public int MessageType;
// RVA: 0x1951258
		public HelpBox()
		{
		}
	}
	public class SetProperty : InspectorPlusAttribute
	{
		public int id;
		public string Name
		{
// RVA: 0x195147C
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x1951484
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x195148C
		public SetProperty(string name)
		{
		}
	}
	public class GroupBegin : InspectorPlusAttribute
	{
		public string Name
		{
// RVA: 0x1951214
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x195121C
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x1951224
		public GroupBegin(string name)
		{
		}
	}
	public class GroupEnd : InspectorPlusAttribute
	{
// RVA: 0x1951250
		public GroupEnd()
		{
		}
	}
	public class PopupObject : InspectorPlusAttribute
	{
		public float width;
		public float heigth;
		public string title;
// RVA: 0x195139C
		public PopupObject()
		{
		}
	}
	public class ColorPalette : InspectorPlusAttribute
	{
		public string Name
		{
// RVA: 0x19511B0
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x19511B8
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x19511C0
		public ColorPalette(string name)
		{
		}
	}
	public class EnumToggleButtons : InspectorPlusAttribute
	{
// RVA: 0x19511F4
		public EnumToggleButtons()
		{
		}
	}
	public class Line : InspectorPlusAttribute
	{
		public enum LineType
		{
			Normal
		}
		public LineType m_type;
// RVA: 0x19512A4
		public Line(LineType type = LineType.Normal)
		{
		}
	}
	[AttributeUsage(AttributeTargets.Method)]
	public class Button : Attribute
	{
		public bool Playing;
		public bool Editor;
		public string Title;
		public string Help;
// RVA: 0x19511A0
		public Button()
		{
		}
	}
	public class TitleAttribute : InspectorPlusAttribute
	{
		public string Name
		{
// RVA: 0x19514D4
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x19514DC
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x19514E4
		public TitleAttribute(string name)
		{
		}
	}
	public class HorizontalGroupAttribute : InspectorPlusAttribute
	{
		public string Name
		{
// RVA: 0x1951268
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x1951270
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x1951278
		public HorizontalGroupAttribute(string name)
		{
		}
	}
	public class Range : InspectorPlusAttribute
	{
		public float Min
		{
// RVA: 0x1951408
			[CompilerGenerated]
			get
			{
				return default(float);
			}
// RVA: 0x1951410
			[CompilerGenerated]
			private set
			{
			}
		}
		public float Max
		{
// RVA: 0x1951418
			[CompilerGenerated]
			get
			{
				return default(float);
			}
// RVA: 0x1951420
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x1951428
		public Range(float min, float max)
		{
		}
	}
	public class MaxValueAttribute : InspectorPlusAttribute
	{
		public float Value
		{
// RVA: 0x19512D0
			[CompilerGenerated]
			get
			{
				return default(float);
			}
// RVA: 0x19512D8
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x19512E0
		public MaxValueAttribute(float value)
		{
		}
	}
	public class MinValueAttribute : InspectorPlusAttribute
	{
		public float Value
		{
// RVA: 0x1951314
			[CompilerGenerated]
			get
			{
				return default(float);
			}
// RVA: 0x195131C
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x1951324
		public MinValueAttribute(float value)
		{
		}
	}
	public class OnValueChangedAttribute : InspectorPlusAttribute
	{
		public string Name
		{
// RVA: 0x1951358
			[CompilerGenerated]
			get
			{
				return null;
			}
// RVA: 0x1951360
			[CompilerGenerated]
			private set
			{
			}
		}
// RVA: 0x1951368
		public OnValueChangedAttribute(string name)
		{
		}
	}
	public class ExpandableAttribute : InspectorPlusAttribute
	{
		public bool SetRuntime;
// RVA: 0x19511FC
		public ExpandableAttribute()
		{
		}
	}
// RVA: 0x1951198
	public InspectorPlus()
	{
	}
}

}
