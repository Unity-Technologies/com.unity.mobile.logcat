using UnityEngine;
using UnityEditor;
using Unity.Scripting.LifecycleManagement;

namespace Unity.Android.Logcat
{
    /// <summary>
    /// UI styles.
    /// Note: Don't use EditorStyles, since they're not initialized if Editor is ran in batch mode, for ex., tests
    /// </summary>
    [NoAutoStaticsCleanup]
    static class AndroidLogcatStyles
    {
        public const int kFontSize = 10;
        public const int kFixedHeight = kFontSize + 9;
        public static readonly GUIStyle toolbar = new GUIStyle("toolbar") { fontSize = kFontSize, fixedHeight = kFixedHeight };
        public static readonly GUIStyle toolbarButton = new GUIStyle("toolbarButton") { fontSize = kFontSize, fixedHeight = kFixedHeight };
        public static readonly GUIStyle toolbarPopup = new GUIStyle("toolbarPopup") { fontSize = kFontSize, fixedHeight = kFixedHeight };
        public static readonly GUIStyle toolbarPopupCenter = new GUIStyle("toolbarPopup") { fontSize = kFontSize, fixedHeight = kFixedHeight, alignment = TextAnchor.MiddleCenter };
        public static readonly GUIStyle toolbarLabelLeft = new GUIStyle("toolbarButton") { fontSize = kFontSize, fixedHeight = kFixedHeight, alignment = TextAnchor.MiddleLeft };

        public static readonly GUIStyle columnHeader = new GUIStyle("OL TITLE");
        public static readonly GUIStyle scrollCornerToggle = new GUIStyle("toolbarButton") { padding = new RectOffset(), margin = new RectOffset(), fixedWidth = 0, fixedHeight = 0 };

        public static int kLogEntryFontSize = 11;
        public static int kLogEntryFixedHeight = kLogEntryFontSize + 5;
        public static readonly GUIStyle background = new GUIStyle("CN EntryBackodd") { fixedHeight = kLogEntryFixedHeight };
        public static readonly GUIStyle backgroundOdd = new GUIStyle("CN EntryBackodd") { fixedHeight = kLogEntryFixedHeight };
        public static readonly GUIStyle backgroundEven = new GUIStyle("CN EntryBackEven") { fixedHeight = kLogEntryFixedHeight };

        public static readonly Vector2 kSmallIconSize = new Vector2(16, 16);
        public static readonly GUIStyle infoSmallStyle = new GUIStyle("CN EntryInfoIconSmall") { fixedHeight = kLogEntryFixedHeight };
        public static readonly GUIStyle warningSmallStyle = new GUIStyle("CN EntryWarnIconSmall") { fixedHeight = kLogEntryFixedHeight };
        public static readonly GUIStyle errorSmallStyle = new GUIStyle("CN EntryErrorIconSmall") { fixedHeight = kLogEntryFixedHeight };
        public static readonly GUIStyle priorityDefaultStyle = new GUIStyle("miniLabel")
        {
            fontSize = kLogEntryFontSize,
            fixedHeight = kLogEntryFixedHeight,
            padding = new RectOffset(0, 0, 1, 1),
            font = GetFont()
        };

        public static readonly GUIStyle[] priorityStyles = new[]
        {
            new GUIStyle(priorityDefaultStyle) {},
            new GUIStyle(priorityDefaultStyle) {},
            new GUIStyle(priorityDefaultStyle) {},
            new GUIStyle(priorityDefaultStyle) { normal = new GUIStyleState() { textColor = Color.yellow } },
            new GUIStyle(priorityDefaultStyle) { normal = new GUIStyleState() { textColor = Color.red } },
            new GUIStyle(priorityDefaultStyle) { normal = new GUIStyleState() { textColor = Color.red } },
        };

        public const int kStatusBarFontSize = 13;
        public const int kLStatusBarFixedHeight = kStatusBarFontSize + 5;
        public static readonly GUIStyle statusBarBackground = new GUIStyle("toolbar") { fixedHeight = kLStatusBarFixedHeight };
        public static readonly GUIStyle statusLabel = new GUIStyle("label") { fontSize = kStatusBarFontSize, fixedHeight = kLStatusBarFixedHeight, richText = true };

        public const int kTagEntryFontSize = 11;
        public const int kTagEntryFixedHeight = kTagEntryFontSize + 7;
        public const int ktagToggleFixedWidth = 10;
        public static readonly GUIStyle tagEntryBackground = new GUIStyle("CN EntryBackodd") { fixedHeight = kTagEntryFixedHeight };
        public static readonly GUIStyle tagEntryBackgroundOdd = new GUIStyle("CN EntryBackodd") { fixedHeight = kTagEntryFixedHeight };
#if UNITY_7000_0_OR_NEWER
        // Not "CN EntryBackEven", since Unity 7000 draws it much darker than the frame the lists are drawn in,
        // a subtle tint keeps the look the lists had in Unity 6
        public static readonly GUIStyle tagEntryBackgroundEven = CreateTintStyle(EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.03f) : new Color(0, 0, 0, 0.03f), kTagEntryFixedHeight);
#else
        public static readonly GUIStyle tagEntryBackgroundEven = new GUIStyle("CN EntryBackEven") { fixedHeight = kTagEntryFixedHeight };
#endif
        public static readonly GUIStyle tagEntryStyle = new GUIStyle("miniLabel") { fontSize = kTagEntryFontSize, fixedHeight = kTagEntryFixedHeight };
        public static readonly GUIStyle tagToggleStyle = new GUIStyle("toggle") { fixedWidth = ktagToggleFixedWidth, fixedHeight = kTagEntryFixedHeight };
        public static readonly GUIStyle tagButtonStyle = new GUIStyle("miniButton") { fixedHeight = kTagEntryFixedHeight };
        public static readonly GUIStyle removeTextStyle = new GUIStyle("miniLabel") { fontSize = 8, fixedHeight = kTagEntryFixedHeight };
        public static readonly GUIStyle kSeriesLabel = "ProfilerPaneSubLabel";

        public static readonly GUIStyle stacktraceStyle = new GUIStyle("textArea")
        {
            fontSize = kLogEntryFontSize,
            font = GetFont(),
            richText = true,
            wordWrap = false
        };

        public static readonly GUIStyle resolvedStacktraceStyle = new GUIStyle("textArea")
        {
            fontSize = kLogEntryFontSize,
            font = GetFont(),
            fontStyle = FontStyle.BoldAndItalic,
            richText = true,
            wordWrap = false,
        };

        public static readonly GUIStyle infoStyle = new GUIStyle("label")
        {
            fontSize = kLogEntryFontSize,
            font = GetFont()
        };

        public static readonly GUIStyle errorStyle = new GUIStyle("label")
        {
            fontSize = kLogEntryFontSize,
            font = GetFont(),
            normal = new GUIStyleState() { textColor = Color.red }
        };

        public static readonly GUIStyle internalLogStyle = new GUIStyle("CN EntryBackodd")
        {
            fixedHeight = 13,
            fontSize = 13,
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            font = GetFont()
        };


        public static Font GetFont()
        {
            return (Font)EditorGUIUtility.LoadRequired("Packages/com.unity.mobile.android-logcat/Editor/Fonts/consola.ttf");
        }

#if UNITY_7000_0_OR_NEWER
        // Like the help box in Unity 6: a dark border and a translucent fill which slightly lightens the contents
        static readonly Color kFrameBorder = EditorGUIUtility.isProSkin ? new Color(0, 0, 0, 0.4f) : new Color(0, 0, 0, 0.25f);
        static readonly Color kFrameFill = EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.04f) : new Color(1, 1, 1, 0.15f);

        private static GUIStyle CreateTintStyle(Color color, float fixedHeight)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            var style = new GUIStyle() { fixedHeight = fixedHeight };
            style.normal.background = texture;
            return style;
        }

        static AndroidLogcatStyles()
        {
            // Unity 7000 styles have no left margin on labels and fill their whole rect, make the tag list entries look like in Unity 6:
            // start the entries inside the list frame, and leave a gap between the toggles/buttons of neighbouring entries
            var m = tagEntryStyle.margin;
            tagEntryStyle.margin = new RectOffset(4, m.right, m.top, m.bottom);
            tagToggleStyle.overflow = Shrink(tagToggleStyle.overflow, 1);
            tagButtonStyle.overflow = Shrink(tagButtonStyle.overflow, 1);
        }

        private static RectOffset Shrink(RectOffset o, int value)
        {
            return new RectOffset(o.left - value, o.right - value, o.top - value, o.bottom - value);
        }
#endif

        /// <summary>
        /// Draws a frame around an area, call it after the area's contents are drawn.
        /// </summary>
        internal static void DrawFrame(Rect rc)
        {
#if UNITY_7000_0_OR_NEWER
            // Unity 7000 draws helpBox with an opaque background, which would hide the contents
            EditorGUI.DrawRect(rc, kFrameFill);
            EditorGUI.DrawRect(new Rect(rc.x, rc.y, rc.width, 1), kFrameBorder);
            EditorGUI.DrawRect(new Rect(rc.x, rc.yMax - 1, rc.width, 1), kFrameBorder);
            EditorGUI.DrawRect(new Rect(rc.x, rc.y + 1, 1, rc.height - 2), kFrameBorder);
            EditorGUI.DrawRect(new Rect(rc.xMax - 1, rc.y + 1, 1, rc.height - 2), kFrameBorder);
#else
            GUI.Box(rc, GUIContent.none, EditorStyles.helpBox);
#endif
        }

        internal class StatusWheel
        {
            GUIContent[] m_StatusWheel = new GUIContent[12];
            public StatusWheel()
            {
                for (int i = 0; i < m_StatusWheel.Length; i++)
                    m_StatusWheel[i] = EditorGUIUtility.IconContent("WaitSpin" + i.ToString("00"));
            }

            public GUIContent GetContent(int index)
            {
                return m_StatusWheel[index];
            }

            public int GetMaxIndex()
            {
                return m_StatusWheel.Length - 1;
            }
        }

        private static StatusWheel m_StatusWheel;
        internal static StatusWheel Status
        {
            get
            {
                if (m_StatusWheel == null)
                    m_StatusWheel = new StatusWheel();

                return m_StatusWheel;
            }
        }

        public static readonly GUIStyle StatusIcon = "toolbarButton";

        public static Texture2D LoadIcon(string name)
        {
            var tex = (Texture2D)EditorGUIUtility.Load($"Packages/com.unity.mobile.android-logcat/Editor/Textures/{name}.png");
            return tex;
        }

        internal static readonly GUIContent kIconToolbarDown = new GUIContent(LoadIcon("DownArrow"));
        internal static readonly GUIContent kIconToolbarUp = new GUIContent(LoadIcon("UpArrow"));
        internal static readonly GUIContent kIconReset = new GUIContent(LoadIcon("Reset"), "Reset");
        internal static readonly GUIContent kIconAutoScroll = new GUIContent(LoadIcon("DownArrowToLine"), "Auto Scroll: scroll to the last message and follow new ones. Turns off when you scroll up, and back on when you scroll to the last message.");
        internal static readonly GUIContent[] kIconPlay = new[] {
            new GUIContent(LoadIcon("PlayOn")),
            new GUIContent(LoadIcon("PlayOff"))
        };
    }
}
