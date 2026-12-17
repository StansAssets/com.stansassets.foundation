#if UNITY_2019_4_OR_NEWER
using JetBrains.Annotations;
using StansAssets.Foundation.Editor;
using UnityEngine;
using UnityEngine.UIElements;

namespace StansAssets.Foundation.UIElements
{
#if UNITY_2023_2_OR_NEWER
    [UxmlElement]
    public partial class Hyperlink : BindableElement
#else
    public class Hyperlink : BindableElement
#endif
    {
#if !UNITY_2023_2_OR_NEWER // Unity 6.6 removed UxmlFactory/UxmlTraits; [UxmlElement] replaces them from 2023.2
        [UsedImplicitly]
        public new class UxmlFactory : UxmlFactory<Hyperlink, UxmlTraits> { }

        public new class UxmlTraits : BindableElement.UxmlTraits
        {
            readonly UxmlStringAttributeDescription m_Link = new UxmlStringAttributeDescription { name = "link" };

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                ((Hyperlink)ve).Link = m_Link.GetValueFromBag(bag, cc);
            }
        }
#endif

        public const string USSClassName = "stansassets-hyperlink-block";
        public const string HeaderUssClassName = USSClassName + "__header";
        public const string ContentUssClassName = USSClassName + "__content";

        string m_Link;
        readonly VisualElement m_Container;

        public override VisualElement contentContainer => m_Container;

#if UNITY_2023_2_OR_NEWER
        [UxmlAttribute("link")]
#endif
        public string Link
        {
            get => m_Link;
            set => m_Link = value;
        }

        public Hyperlink()
        {
            AddToClassList(USSClassName);
            
            var button = new Button()
            {
                name = "header",
            };
            button.clicked += () => { Application.OpenURL(m_Link); };
            button.AddToClassList(HeaderUssClassName);
            
            m_Container = new VisualElement()
            {
                name = "content",
            };
            m_Container.AddToClassList(ContentUssClassName);
            
            button.Add(m_Container);
            
            hierarchy.Add(button);

            UIToolkitEditorUtility.ApplyStyleForInternalControl(this, nameof(Hyperlink));
        }
    }
}
#endif