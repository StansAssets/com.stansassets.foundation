#if UNITY_2019_4_OR_NEWER
using JetBrains.Annotations;
using StansAssets.Foundation.Editor;
using UnityEngine.UIElements;

namespace StansAssets.Foundation.UIElements
{
    /// <summary>
    /// A selectable label field.
    /// The same feature as we use to have with IMGUI
    /// <see href="https://docs.unity3d.com/ScriptReference/EditorGUILayout.SelectableLabel.html"/>
    /// </summary>
#if UNITY_2023_2_OR_NEWER
    [UxmlElement]
    public partial class SelectableLabel : Label
#else
    public class SelectableLabel : Label
#endif
    {
#if !UNITY_2023_2_OR_NEWER // Unity 6.6 removed UxmlFactory/UxmlTraits; [UxmlElement] replaces them from 2023.2
        /// <exclude/>
        [UsedImplicitly]
        public new class UxmlFactory : UxmlFactory<SelectableLabel, UxmlTraits> { }

        /// <exclude/>
        public new class UxmlTraits : Label.UxmlTraits { }
#endif

        /// <summary>
        /// The text associated with the element.
        /// </summary>
        public override string text
        {
            get => TextField.value;
            set => TextField.value = value;
        }

        /// <summary>
        /// SelectableLabel Uss class name.
        /// </summary>
        public const string USSClassName = "stansassets-selectable-label";
        
        /// <summary>
        /// SelectableLabel input Uss class name.
        /// </summary>
        public const string InputUSSClassName = "stansassets-selectable-label__input";

        TextField m_TextField;

        TextField TextField
        {
            get
            {
                if (m_TextField == null)
                {
                    m_TextField = new TextField { isReadOnly = true };
                    m_TextField.Q("unity-text-input").AddToClassList(InputUSSClassName);
                    Add(m_TextField);
                }

                return m_TextField;
            }
        }

        /// <summary>
        /// Creates new settings block.
        /// </summary>
        public SelectableLabel()
        {
            AddToClassList(USSClassName);
            UIToolkitEditorUtility.ApplyStyleForInternalControl(this);
        }
    }
}
#endif