using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardGame.UI
{
    /// <summary>
    /// Builds a Windows Phone inspired turnstile home menu at runtime.
    /// </summary>
    public class HomepageTurnstileMenu : MonoBehaviour
    {
        private const string CardPacksManifestResourcePath = "CardCoversManifest";
        private float tileAnimDuration = 0.7f;
        private float screenInDelay = 0.2f;
        private float screenInDuration = 0.7f;
        private float screenOutDuration = 0.7f;
        private float tileInDuration = 0.7f;
        private const float ScreenOutTileReturnDelay = 0.3f;
        private const float ScreenHiddenRotY = -70f;
        private const float ScreenHiddenZ = 500f;
        private const float SharedTurnstileAxisOffsetPx = 150f;

        private readonly List<TileItem> tiles = new List<TileItem>();

        private CanvasGroup overlayGroup;
        private RectTransform homeCanvasRect;
        private RectTransform phoneContainer;
        private RectTransform loaderDotsRoot;
        private readonly List<RectTransform> loaderDots = new List<RectTransform>();
        private Coroutine loaderCoroutine;
        private RectTransform tilesGrid;
        private RectTransform appListPanel;
        private RectTransform appScreen;
        private CanvasGroup appScreenGroup;
        private CanvasGroup appListPanelGroup;
        private Image appScreenBackground;
        private Text appTitle;
        private Text appDescription;
        private Text settingsTabSystemTitle;
        private Text settingsTabAppsTitle;
        private RectTransform hubContent;
        private RectTransform cardPackPanel;
        private RectTransform cardPackGridViewport;
        private RectTransform cardPackGridContent;
        private GridLayoutGroup cardPackGridLayout;
        private ScrollRect cardPackGridScroll;
        private Text cardPackHintText;
        private InputField cardPackSearchInput;
        private Text cardPackFilterButtonText;
        private Text cardPackSortButtonText;
        private Text cardPackResetQueryButtonText;
        private RectTransform cardPackDetailPanel;
        private RectTransform cardPackDetailViewport;
        private RectTransform cardPackDetailContent;
        private ScrollRect cardPackDetailScroll;
        private Text cardPackDetailTitle;
        private Text cardPackDetailPageText;
        private InputField cardPackDetailAliasInput;
        private Text cardPackDetailFavoriteButtonText;
        private Text cardPackDetailHideButtonText;
        private Text cardPackDetailResetButtonText;
        private RectTransform cardPackDetailLeftTapZone;
        private RectTransform cardPackDetailRightTapZone;
        private RectTransform previewOverlay;
        private Image previewOverlayImage;
        private Image previewOverlayTransitionImage;
        private Text previewOverlayPageText;
        private Button previewOverlayPrevButton;
        private Button previewOverlayNextButton;
        private RectTransform linkGamePanel;
        private RectTransform starGamePanel;
        private Text linkScoreText;
        private Text linkStatusText;
        private Text starScoreText;
        private Text starStatusText;
        private Text hubTitle;
        private Text hubMainName;
        private Text hubTabs;
        private readonly List<Text> hubListItems = new List<Text>();
        private Image hubPanoramaBg;
        private Text hubNowPlayingText;
        private Coroutine hubMarqueeCoroutine;
        private Button appActionButton;
        private Text appActionLabel;
        private Button backButton;
        private RectTransform settingsPanel;
        private RectTransform settingsListPage;
        private RectTransform settingsThemePage;
        private RectTransform settingsAccentsPage;
        private Text settingsThemeSubtitleText;
        private Text themeBackgroundValueText;
        private Text themeAccentNameText;
        private Image themeAccentSwatch;
        private readonly List<Image> accentSwatches = new List<Image>();
        private readonly List<Text> allMenuTexts = new List<Text>();
        private readonly List<Text> accentTexts = new List<Text>();
        private readonly List<Text> mutedTexts = new List<Text>();
        private readonly Dictionary<Text, int> baseTextSizes = new Dictionary<Text, int>();
        private readonly List<Coroutine> tileIdleCoroutines = new List<Coroutine>();

        private bool isAnimating;
        private bool isHomeVisible = true;
        private bool isAppListVisible;
        private MenuTarget currentTarget = MenuTarget.Settings;
        private readonly List<GameObject> gameplayRoots = new List<GameObject>();
        private readonly List<Behaviour> gameplayBehaviours = new List<Behaviour>();
        private bool darkTheme = true;
        private bool largeText = false;
        private Color accentColor = new Color(0f, 0.54f, 0.82f, 0.98f);
        private string accentName = "cobalt";
        private Color tileTextColor = Color.white;
        private float textScale = 1f;
        private Vector2Int lastScreenSize = Vector2Int.zero;
        private Rect lastSafeArea = Rect.zero;
        private Vector2 homeTilesGridPos;
        private SettingsPage settingsPageState = SettingsPage.List;
        private bool introPlayed;
        private Button navHintButton;
        private readonly List<Button> linkCellButtons = new List<Button>();
        private readonly List<Image> linkCellImages = new List<Image>();
        private readonly List<Text> linkCellLabels = new List<Text>();
        private int[,] linkBoard;
        private int linkRows = 6;
        private int linkCols = 8;
        private int linkScore;
        private int selectedLinkIndex = -1;
        private readonly List<float> linkPressStartTimes = new List<float>();
        private readonly List<bool> linkSuppressClick = new List<bool>();
        private readonly Dictionary<int, string> linkTypeImagePaths = new Dictionary<int, string>();

        private readonly List<Button> starCellButtons = new List<Button>();
        private readonly List<Image> starCellImages = new List<Image>();
        private int[,] starBoard;
        private int starRows = 10;
        private int starCols = 8;
        private int starScore;
        private readonly List<float> starPressStartTimes = new List<float>();
        private readonly List<bool> starSuppressClick = new List<bool>();
        private readonly Dictionary<int, string> starTypeImagePaths = new Dictionary<int, string>();
        private readonly List<CardPackEntry> cardPacks = new List<CardPackEntry>();
        private readonly List<CardPackEntry> filteredCardPacks = new List<CardPackEntry>();
        private bool cardPacksLoaded;
        private bool cardPackMetadataLoaded;
        private readonly List<string> allCardImagePaths = new List<string>();
        private readonly Dictionary<string, CardPackMetadata> cardPackMetadataByKey = new Dictionary<string, CardPackMetadata>();
        private readonly Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
        private int cardPackGridLoadedCount;
        private bool cardPackGridLoading;
        private int cardPackSpriteLoadSuccessCount;
        private int cardPackSpriteLoadFailCount;
        private float cardPackLastRenderStartTime;
        private float cardPackLastRenderCostMs;
        private float cardPackLastGridLoadRequestTime;
        private const float CardPackGridLoadDebounceSeconds = 0.08f;
        private CardPackEntry currentDetailPack;
        private int cardPackDetailLoadedCount;
        private bool cardPackDetailLoading;
        private bool cardPackDetailDragging;
        private Coroutine cardPackDetailSnapCoroutine;
        private Coroutine cardPackDetailEdgeBounceCoroutine;
        private float cardPackGridSavedNormalizedPos = 1f;
        private const int CardPackGridPageSize = 36;
        private const int CardPackInitialRenderCount = 12;
        private const int CardPackDetailPageSize = 12;
        private const int SpriteCacheLimit = 512;
        private readonly Queue<string> spriteCacheOrder = new Queue<string>();
        private const float LongPressDuration = 0.35f;
        private const float PreviewSwipeThreshold = 56f;
        private int currentPreviewIndex = -1;
        private Vector2 previewSwipeStartPos;
        private Coroutine previewTransitionCoroutine;
        private const string CardPackMetadataPrefsKey = "CardPackMetadata.v1";
        private int cardPackMetadataRevision;
        private string cardPackSearchQuery = string.Empty;
        private CardPackFilterMode cardPackFilterMode = CardPackFilterMode.All;
        private CardPackSortMode cardPackSortMode = CardPackSortMode.Name;

        private enum MenuTarget
        {
            Settings,
            CardPack,
            JokerMode,
            LinkGame,
            StarGame
        }

        private class CardPackEntry
        {
            public string Name;
            public string CoverResourcePath;
            public readonly List<string> Images = new List<string>();
        }

        [System.Serializable]
        private class CardPackMetadata
        {
            public string Key;
            public string Alias;
            public bool IsFavorite;
            public bool IsHidden;
            public int UpdatedOrder;
        }

        [System.Serializable]
        private class CardPackMetadataStore
        {
            public int Revision;
            public List<CardPackMetadata> Items = new List<CardPackMetadata>();
        }

        private enum CardPackFilterMode
        {
            All,
            Favorites,
            Hidden
        }

        private enum CardPackSortMode
        {
            Name,
            Count,
            Recent
        }

        private enum SettingsPage
        {
            List,
            Theme,
            Accents
        }

        private class TileItem
        {
            public RectTransform Rect;
            public CanvasGroup Group;
            public Quaternion HomeRotation;
            public Vector2 HomePos;
            public Vector2 HomePivot;
            public Vector2 TurnstileHomePos;
            public Vector2 TurnstilePivot;
            public Vector3 HomeScale;
            public Image Background;
            public Text Label;
            public Text BackInfo;
            public string LabelText;
            public int Col;
            public int Row;
            public int ColSpan;
            public int RowSpan;
            public float DelaySeconds;
            public bool IsFlipping;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (Object.FindAnyObjectByType<HomepageTurnstileMenu>() != null)
            {
                return;
            }

            var root = new GameObject("HomeMenuRuntime");
            DontDestroyOnLoad(root);
            var component = root.AddComponent<HomepageTurnstileMenu>();
            component.Initialize();
        }

        private void Initialize()
        {
            EnsureEventSystem();
            BuildUI();
            CacheGameplayObjects();
            Application.lowMemory += OnLowMemory;
            SetGameplayActive(false);
            SetupHomeState();
            ApplyResponsiveLayout(true);
            ResetAllTileVisualState();
        }

        private void OnDestroy()
        {
            Application.lowMemory -= OnLowMemory;
        }

        private void Update()
        {
            if (lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height || lastSafeArea != Screen.safeArea)
            {
                ApplyResponsiveLayout(false);
            }
        }

        private void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        private void BuildUI()
        {
            var canvasObj = GameObject.Find("HomeCanvas");
            bool isPreloadedCanvas = canvasObj != null;
            if (canvasObj == null)
            {
                canvasObj = new GameObject("HomeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            }
            if (canvasObj.transform.parent != transform)
            {
                canvasObj.transform.SetParent(transform, false);
            }

            var canvas = canvasObj.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasObj.AddComponent<Canvas>();
            }
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 5000;
            homeCanvasRect = canvasObj.GetComponent<RectTransform>();

            var scaler = canvasObj.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = canvasObj.AddComponent<CanvasScaler>();
            }
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            if (canvasObj.GetComponent<GraphicRaycaster>() == null)
            {
                canvasObj.AddComponent<GraphicRaycaster>();
            }
            if (canvasObj.GetComponent<SafeAreaAdapter>() == null)
            {
                canvasObj.AddComponent<SafeAreaAdapter>();
            }

            overlayGroup = canvasObj.GetComponent<CanvasGroup>();
            if (overlayGroup == null)
            {
                overlayGroup = canvasObj.AddComponent<CanvasGroup>();
            }
            overlayGroup.alpha = 1f;
            overlayGroup.interactable = true;
            overlayGroup.blocksRaycasts = true;

            bool canClearChildren = isPreloadedCanvas && canvasObj.name == "HomeCanvas";
            if (canClearChildren)
            {
                for (int i = canvasObj.transform.childCount - 1; i >= 0; i--)
                {
                    var child = canvasObj.transform.GetChild(i);
                    if (child != null)
                    {
                        Destroy(child.gameObject);
                    }
                }
            }

            var homeBackground = CreateImage("HomeBackground", canvasObj.transform, Color.black);
            Stretch(homeBackground.rectTransform);

            phoneContainer = CreateRect("PhoneContainer", canvasObj.transform);
            phoneContainer.anchorMin = new Vector2(0.5f, 0.5f);
            phoneContainer.anchorMax = new Vector2(0.5f, 0.5f);
            phoneContainer.pivot = new Vector2(0.5f, 0.5f);
            phoneContainer.sizeDelta = new Vector2(760f, 1280f);
            phoneContainer.anchoredPosition = Vector2.zero;

            BuildLoader();

            tilesGrid = CreateRect("TilesGrid", phoneContainer);
            tilesGrid.anchorMin = new Vector2(0.5f, 0.5f);
            tilesGrid.anchorMax = new Vector2(0.5f, 0.5f);
            tilesGrid.pivot = new Vector2(0.5f, 0.5f);
            tilesGrid.sizeDelta = new Vector2(680f, 760f);
            tilesGrid.anchoredPosition = new Vector2(0f, 72f);

            // Home tiles.
            CreateTile(tilesGrid, "电话", 0, 0, 1, 1, 0, MenuTarget.CardPack);
            CreateTile(tilesGrid, "消息", 1, 0, 1, 1, 20, MenuTarget.CardPack);
            CreateTile(tilesGrid, "邮件", 2, 0, 1, 1, 40, MenuTarget.CardPack);
            CreateTile(tilesGrid, "设置", 3, 0, 1, 1, 60, MenuTarget.Settings);
            CreateTile(tilesGrid, "连连看", 0, 1, 2, 2, 80, MenuTarget.LinkGame);
            CreateTile(tilesGrid, "消灭星星", 2, 1, 2, 2, 100, MenuTarget.StarGame);
            CreateTile(tilesGrid, "卡牌包", 0, 3, 4, 2, 120, MenuTarget.CardPack);
            CreateTile(tilesGrid, "主题", 2, 5, 1, 1, 140, MenuTarget.Settings);
            CreateTile(tilesGrid, "进入", 3, 5, 1, 1, 160, MenuTarget.LinkGame);

            BuildAppListPanel();
            BuildNavigationHint();

            appScreen = CreateRect("AppScreen", phoneContainer);
            appScreen.anchorMin = new Vector2(0f, 0f);
            appScreen.anchorMax = new Vector2(1f, 1f);
            appScreen.offsetMin = Vector2.zero;
            appScreen.offsetMax = Vector2.zero;
            appScreen.pivot = new Vector2(0.5f, 0.5f);

            appScreenBackground = CreateImage("AppScreenBG", appScreen, Color.black);
            Stretch(appScreenBackground.rectTransform);

            appScreenGroup = appScreen.gameObject.AddComponent<CanvasGroup>();
            appScreenGroup.alpha = 0f;
            appScreenGroup.interactable = false;
            appScreenGroup.blocksRaycasts = false;
            appScreen.localRotation = Quaternion.Euler(0f, ScreenHiddenRotY, 0f);
            appScreen.anchoredPosition = Vector2.zero;
            var hiddenPos = appScreen.localPosition;
            appScreen.localPosition = new Vector3(hiddenPos.x, hiddenPos.y, ScreenHiddenZ);

            appTitle = CreateText("Title", appScreen, "APP", 92, TextAnchor.UpperLeft);
            appTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            appTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            appTitle.rectTransform.pivot = new Vector2(0f, 1f);
            appTitle.rectTransform.sizeDelta = new Vector2(-80f, 120f);
            appTitle.rectTransform.anchoredPosition = new Vector2(46f, -70f);
            RegisterText(appTitle);

            appDescription = CreateText("Desc", appScreen, "正在加载...", 34, TextAnchor.UpperLeft);
            appDescription.color = new Color(0.62f, 0.62f, 0.66f);
            appDescription.rectTransform.anchorMin = new Vector2(0f, 1f);
            appDescription.rectTransform.anchorMax = new Vector2(1f, 1f);
            appDescription.rectTransform.pivot = new Vector2(0f, 1f);
            appDescription.rectTransform.sizeDelta = new Vector2(-100f, 420f);
            appDescription.rectTransform.anchoredPosition = new Vector2(50f, -220f);
            RegisterText(appDescription);
            RegisterMutedText(appDescription);

            BuildHubContent();

            BuildSettingsPanel();
            BuildCardPackPanel();
            BuildMiniGamesPanel();
            BuildPreviewOverlay();

            var enterBtn = CreateButton("ActionButton", appScreen, "点击进入", new Color(0f, 0.54f, 0.82f, 1f));
            appActionButton = enterBtn.GetComponent<Button>();
            appActionLabel = enterBtn.GetComponentInChildren<Text>();
            RegisterText(appActionLabel);
            var enterRt = enterBtn.GetComponent<RectTransform>();
            enterRt.anchorMin = new Vector2(0f, 0f);
            enterRt.anchorMax = new Vector2(0f, 0f);
            enterRt.pivot = new Vector2(0f, 0f);
            enterRt.sizeDelta = new Vector2(280f, 86f);
            enterRt.anchoredPosition = new Vector2(50f, 140f);
            appActionButton.onClick.AddListener(OnActionButton);

            var backBtn = CreateButton("BackButton", appScreen, "← 点击返回", new Color(0f, 0.54f, 0.82f, 0.28f));
            backButton = backBtn.GetComponent<Button>();
            RegisterText(backBtn.GetComponentInChildren<Text>());
            var backRt = backBtn.GetComponent<RectTransform>();
            backRt.anchorMin = new Vector2(0f, 0f);
            backRt.anchorMax = new Vector2(0f, 0f);
            backRt.pivot = new Vector2(0f, 0f);
            backRt.sizeDelta = new Vector2(360f, 76f);
            backRt.anchoredPosition = new Vector2(50f, 40f);
            backButton.onClick.AddListener(() =>
            {
                if (!isAnimating)
                {
                    if (previewOverlay != null && previewOverlay.gameObject.activeSelf)
                    {
                        HidePreview();
                        return;
                    }

                    if (currentTarget == MenuTarget.CardPack && cardPackDetailPanel != null && cardPackDetailPanel.gameObject.activeSelf)
                    {
                        CloseCardPackDetail();
                        return;
                    }

                    if (currentTarget == MenuTarget.Settings && settingsPanel != null && settingsPanel.gameObject.activeSelf)
                    {
                        if (settingsPageState == SettingsPage.Accents)
                        {
                            ShowSettingsPage(SettingsPage.Theme);
                        }
                        else if (settingsPageState == SettingsPage.Theme)
                        {
                            ShowSettingsPage(SettingsPage.List);
                        }
                        else
                        {
                            StartCoroutine(CloseApp());
                        }
                    }
                    else
                    {
                        StartCoroutine(CloseApp());
                    }
                }
            });

            ApplyVisualSettings();
        }

        private void BuildLoader()
        {
            loaderDotsRoot = CreateRect("LoaderDots", phoneContainer);
            loaderDotsRoot.anchorMin = new Vector2(0f, 1f);
            loaderDotsRoot.anchorMax = new Vector2(1f, 1f);
            loaderDotsRoot.offsetMin = new Vector2(18f, -18f);
            loaderDotsRoot.offsetMax = new Vector2(-18f, -10f);
            loaderDotsRoot.gameObject.SetActive(false);

            loaderDots.Clear();
            for (int i = 0; i < 5; i++)
            {
                var dot = CreateImage("Dot" + i, loaderDotsRoot, Color.white);
                var rt = dot.rectTransform;
                rt.anchorMin = new Vector2(0f, 0.5f);
                rt.anchorMax = new Vector2(0f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(6f, 6f);
                rt.anchoredPosition = new Vector2(0f, 0f);
                loaderDots.Add(rt);
            }
        }

        private void BuildNavigationHint()
        {
            var hintObj = new GameObject("NavHint", typeof(RectTransform), typeof(Image), typeof(Button));
            hintObj.transform.SetParent(phoneContainer, false);
            var rt = hintObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.sizeDelta = new Vector2(84f, 84f);
            rt.anchoredPosition = new Vector2(-12f, 12f);

            var image = hintObj.GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.01f);
            var outline = hintObj.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.92f);
            outline.effectDistance = new Vector2(1f, -1f);

            navHintButton = hintObj.GetComponent<Button>();
            var icon = CreateText("Arrow", hintObj.transform, "➔", 52, TextAnchor.MiddleCenter);
            Stretch(icon.rectTransform);
            RegisterText(icon);
            navHintButton.onClick.AddListener(() =>
            {
                if (isAnimating || !isHomeVisible)
                {
                    return;
                }
                StartCoroutine(ToggleAppList());
            });
        }

        private void BuildAppListPanel()
        {
            appListPanel = CreateRect("AppListPanel", phoneContainer);
            appListPanel.anchorMin = Vector2.zero;
            appListPanel.anchorMax = Vector2.one;
            appListPanel.offsetMin = Vector2.zero;
            appListPanel.offsetMax = Vector2.zero;
            appListPanel.anchoredPosition = new Vector2(820f, 0f);

            var bg = CreateImage("BG", appListPanel, new Color(0f, 0f, 0f, 0.95f));
            Stretch(bg.rectTransform);

            appListPanelGroup = appListPanel.gameObject.AddComponent<CanvasGroup>();
            appListPanelGroup.alpha = 0f;
            appListPanelGroup.interactable = false;
            appListPanelGroup.blocksRaycasts = false;

            var header = CreateText("Header", appListPanel, "applications", 76, TextAnchor.UpperLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(38f, -48f);
            header.rectTransform.sizeDelta = new Vector2(0f, 100f);
            RegisterText(header);

            string[] items = { "设置", "卡牌包", "小丑牌玩法", "卡组", "统计", "成就" };
            float y = -170f;
            for (int i = 0; i < items.Length; i++)
            {
                var row = CreateText("Item" + i, appListPanel, items[i], 54, TextAnchor.UpperLeft);
                row.rectTransform.anchorMin = new Vector2(0f, 1f);
                row.rectTransform.anchorMax = new Vector2(1f, 1f);
                row.rectTransform.pivot = new Vector2(0f, 1f);
                row.rectTransform.anchoredPosition = new Vector2(40f, y);
                row.rectTransform.sizeDelta = new Vector2(0f, 66f);
                RegisterText(row);
                y -= 84f;
            }
        }

        private void SetupHomeState()
        {
            isHomeVisible = true;
            overlayGroup.alpha = 1f;
            overlayGroup.interactable = true;
            overlayGroup.blocksRaycasts = true;
            foreach (var tile in tiles)
            {
                tile.Group.alpha = 1f;
                tile.Rect.localRotation = tile.HomeRotation;
                tile.Rect.anchoredPosition = tile.HomePos;
                tile.Rect.localScale = tile.HomeScale;
                Vector3 p = tile.Rect.localPosition;
                tile.Rect.localPosition = new Vector3(p.x, p.y, 0f);
            }

            appScreenGroup.alpha = 0f;
            appScreenGroup.interactable = false;
            appScreenGroup.blocksRaycasts = false;
            appScreen.localRotation = Quaternion.Euler(0f, -70f, 0f);
            appScreen.anchoredPosition = new Vector2(220f, 0f);
            Vector3 sp = appScreen.localPosition;
            appScreen.localPosition = new Vector3(sp.x, sp.y, 500f);
            HideLoader();
            StopHubMarquee();
        }

        private void BuildHubContent()
        {
            hubContent = CreateRect("HubContent", appScreen);
            hubContent.anchorMin = new Vector2(0f, 0f);
            hubContent.anchorMax = new Vector2(1f, 1f);
            hubContent.offsetMin = new Vector2(26f, 130f);
            hubContent.offsetMax = new Vector2(-26f, -150f);
            hubContent.gameObject.SetActive(false);

            hubPanoramaBg = CreateImage("HubPanoramaBg", hubContent, new Color(accentColor.r, accentColor.g, accentColor.b, 0.12f));
            hubPanoramaBg.rectTransform.anchorMin = new Vector2(-0.35f, 0f);
            hubPanoramaBg.rectTransform.anchorMax = new Vector2(1.35f, 1f);
            hubPanoramaBg.rectTransform.offsetMin = new Vector2(0f, 0f);
            hubPanoramaBg.rectTransform.offsetMax = new Vector2(0f, 0f);
            hubPanoramaBg.rectTransform.anchoredPosition = new Vector2(120f, 0f);

            hubTitle = CreateText("HubTitle", hubContent, "音乐+视频", 28, TextAnchor.UpperLeft);
            hubTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            hubTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            hubTitle.rectTransform.pivot = new Vector2(0f, 1f);
            hubTitle.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            hubTitle.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(hubTitle);
            RegisterMutedText(hubTitle);

            hubMainName = CreateText("HubMain", hubContent, "音乐", 96, TextAnchor.UpperLeft);
            hubMainName.rectTransform.anchorMin = new Vector2(0f, 1f);
            hubMainName.rectTransform.anchorMax = new Vector2(1f, 1f);
            hubMainName.rectTransform.pivot = new Vector2(0f, 1f);
            hubMainName.rectTransform.anchoredPosition = new Vector2(0f, -30f);
            hubMainName.rectTransform.sizeDelta = new Vector2(0f, 104f);
            RegisterText(hubMainName);

            hubTabs = CreateText("HubTabs", hubContent, "艺术家     专辑     歌曲", 46, TextAnchor.UpperLeft);
            hubTabs.rectTransform.anchorMin = new Vector2(0f, 1f);
            hubTabs.rectTransform.anchorMax = new Vector2(1f, 1f);
            hubTabs.rectTransform.pivot = new Vector2(0f, 1f);
            hubTabs.rectTransform.anchoredPosition = new Vector2(0f, -130f);
            hubTabs.rectTransform.sizeDelta = new Vector2(0f, 54f);
            RegisterText(hubTabs);
            RegisterMutedText(hubTabs);

            string[] rows = { "周杰伦", "Taylor Swift", "Linkin Park", "Sherman 31°C" };
            float y = -210f;
            for (int i = 0; i < rows.Length; i++)
            {
                var item = CreateText("HubItem" + i, hubContent, rows[i], 54, TextAnchor.UpperLeft);
                item.rectTransform.anchorMin = new Vector2(0f, 1f);
                item.rectTransform.anchorMax = new Vector2(1f, 1f);
                item.rectTransform.pivot = new Vector2(0f, 1f);
                item.rectTransform.anchoredPosition = new Vector2(0f, y);
                item.rectTransform.sizeDelta = new Vector2(0f, 64f);
                item.color = new Color(1f, 1f, 1f, 0f);
                y -= 76f;
                hubListItems.Add(item);
                RegisterText(item);
            }

            var nowPlayingLabel = CreateText("NowPlayingLabel", hubContent, "正在播放", 20, TextAnchor.LowerLeft);
            nowPlayingLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            nowPlayingLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            nowPlayingLabel.rectTransform.pivot = new Vector2(0f, 0f);
            nowPlayingLabel.rectTransform.anchoredPosition = new Vector2(0f, 56f);
            nowPlayingLabel.rectTransform.sizeDelta = new Vector2(0f, 26f);
            RegisterText(nowPlayingLabel);
            RegisterMutedText(nowPlayingLabel);

            hubNowPlayingText = CreateText("NowPlayingMarquee", hubContent, "Hotel California - Live On MTV 1994 Unplugged —— The Eagles", 26, TextAnchor.LowerLeft);
            hubNowPlayingText.rectTransform.anchorMin = new Vector2(0f, 0f);
            hubNowPlayingText.rectTransform.anchorMax = new Vector2(0f, 0f);
            hubNowPlayingText.rectTransform.pivot = new Vector2(0f, 0f);
            hubNowPlayingText.rectTransform.anchoredPosition = new Vector2(0f, 14f);
            hubNowPlayingText.rectTransform.sizeDelta = new Vector2(980f, 34f);
            RegisterText(hubNowPlayingText);
            RegisterAccentText(hubNowPlayingText);
        }

        private void BuildSettingsPanel()
        {
            settingsPanel = CreateRect("SettingsPanel", appScreen);
            settingsPanel.anchorMin = Vector2.zero;
            settingsPanel.anchorMax = Vector2.one;
            settingsPanel.offsetMin = new Vector2(32f, 24f);
            settingsPanel.offsetMax = new Vector2(-32f, -24f);
            settingsPanel.gameObject.SetActive(false);

            BuildSettingsListPage();
            BuildThemePage();
            BuildAccentsPage();
            ShowSettingsPage(SettingsPage.List);
        }

        private void BuildSettingsListPage()
        {
            settingsListPage = CreateRect("SettingsListPage", settingsPanel);
            Stretch(settingsListPage);

            var header = CreateText("Header", settingsListPage, "SETTINGS", 42, TextAnchor.UpperLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(10f, -8f);
            header.rectTransform.sizeDelta = new Vector2(0f, 52f);
            RegisterText(header);

            settingsTabSystemTitle = CreateText("TabSystem", settingsListPage, "system", 102, TextAnchor.UpperLeft);
            settingsTabSystemTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            settingsTabSystemTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            settingsTabSystemTitle.rectTransform.pivot = new Vector2(0f, 1f);
            settingsTabSystemTitle.rectTransform.anchoredPosition = new Vector2(0f, -66f);
            settingsTabSystemTitle.rectTransform.sizeDelta = new Vector2(0f, 110f);
            RegisterText(settingsTabSystemTitle);

            settingsTabAppsTitle = CreateText("TabApps", settingsListPage, "applications", 90, TextAnchor.UpperLeft);
            settingsTabAppsTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            settingsTabAppsTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            settingsTabAppsTitle.rectTransform.pivot = new Vector2(0f, 1f);
            settingsTabAppsTitle.rectTransform.anchoredPosition = new Vector2(320f, -66f);
            settingsTabAppsTitle.rectTransform.sizeDelta = new Vector2(0f, 100f);
            settingsTabAppsTitle.color = new Color(0.42f, 0.42f, 0.42f);
            RegisterText(settingsTabAppsTitle);
            RegisterMutedText(settingsTabAppsTitle);

            float y = -194f;
            settingsThemeSubtitleText = CreateSettingsListRow(settingsListPage, "start+theme", accentName, y, true, () => ShowSettingsPage(SettingsPage.Theme));
            y -= 104f;
            CreateSettingsListRow(settingsListPage, "ringtones+sounds", "2011telephone", y, false, null);
            y -= 104f;
            CreateSettingsListRow(settingsListPage, "email+accounts", "set up email, contacts, and others", y, false, null);
            y -= 104f;
            CreateSettingsListRow(settingsListPage, "internet sharing", "turned off", y, false, null);
            y -= 104f;
            CreateSettingsListRow(settingsListPage, "lock screen", "screen time-out: 1 minute", y, false, null);
            y -= 104f;
            CreateSettingsListRow(settingsListPage, "Wi-Fi", "Brink-Router, Wi-Fi Sense On", y, false, null);
        }

        private void BuildThemePage()
        {
            settingsThemePage = CreateRect("SettingsThemePage", settingsPanel);
            Stretch(settingsThemePage);

            var header = CreateText("Header", settingsThemePage, "SETTINGS", 42, TextAnchor.UpperLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(10f, -8f);
            header.rectTransform.sizeDelta = new Vector2(0f, 52f);
            RegisterText(header);

            var title = CreateText("ThemeTitle", settingsThemePage, "theme", 124, TextAnchor.UpperLeft);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.pivot = new Vector2(0f, 1f);
            title.rectTransform.anchoredPosition = new Vector2(0f, -64f);
            title.rectTransform.sizeDelta = new Vector2(0f, 140f);
            RegisterText(title);

            var desc = CreateText("ThemeDesc", settingsThemePage,
                "Change your phone's background and\naccent color to match your mood today,\nthis week, or all month.",
                30, TextAnchor.UpperLeft);
            desc.rectTransform.anchorMin = new Vector2(0f, 1f);
            desc.rectTransform.anchorMax = new Vector2(1f, 1f);
            desc.rectTransform.pivot = new Vector2(0f, 1f);
            desc.rectTransform.anchoredPosition = new Vector2(0f, -260f);
            desc.rectTransform.sizeDelta = new Vector2(-40f, 170f);
            RegisterText(desc);
            RegisterMutedText(desc);

            var backgroundLabel = CreateText("BackgroundLabel", settingsThemePage, "Background", 30, TextAnchor.UpperLeft);
            backgroundLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            backgroundLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            backgroundLabel.rectTransform.pivot = new Vector2(0f, 1f);
            backgroundLabel.rectTransform.anchoredPosition = new Vector2(0f, -430f);
            backgroundLabel.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(backgroundLabel);

            var bgRow = new GameObject("BackgroundRow", typeof(RectTransform), typeof(Image), typeof(Button));
            bgRow.transform.SetParent(settingsThemePage, false);
            var bgRowRect = bgRow.GetComponent<RectTransform>();
            bgRowRect.anchorMin = new Vector2(0f, 1f);
            bgRowRect.anchorMax = new Vector2(1f, 1f);
            bgRowRect.pivot = new Vector2(0f, 1f);
            bgRowRect.anchoredPosition = new Vector2(0f, -478f);
            bgRowRect.sizeDelta = new Vector2(-12f, 78f);
            var bgRowImage = bgRow.GetComponent<Image>();
            bgRowImage.color = new Color(0f, 0f, 0f, 0.45f);
            bgRowImage.sprite = null;
            bgRowImage.type = Image.Type.Simple;
            var bgOutline = bgRow.AddComponent<Outline>();
            bgOutline.effectColor = Color.white;
            bgOutline.effectDistance = new Vector2(2f, -2f);
            bgRow.GetComponent<Button>().onClick.AddListener(() => SetThemeMode(!darkTheme));

            themeBackgroundValueText = CreateText("BackgroundValue", bgRow.transform, "dark", 44, TextAnchor.MiddleLeft);
            themeBackgroundValueText.rectTransform.anchorMin = new Vector2(0f, 0f);
            themeBackgroundValueText.rectTransform.anchorMax = new Vector2(1f, 1f);
            themeBackgroundValueText.rectTransform.offsetMin = new Vector2(20f, 0f);
            themeBackgroundValueText.rectTransform.offsetMax = new Vector2(-20f, 0f);
            RegisterText(themeBackgroundValueText);

            var accentLabel = CreateText("AccentLabel", settingsThemePage, "Accent color", 30, TextAnchor.UpperLeft);
            accentLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            accentLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            accentLabel.rectTransform.pivot = new Vector2(0f, 1f);
            accentLabel.rectTransform.anchoredPosition = new Vector2(0f, -586f);
            accentLabel.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(accentLabel);

            var accentRow = new GameObject("AccentRow", typeof(RectTransform), typeof(Image), typeof(Button));
            accentRow.transform.SetParent(settingsThemePage, false);
            var accentRowRect = accentRow.GetComponent<RectTransform>();
            accentRowRect.anchorMin = new Vector2(0f, 1f);
            accentRowRect.anchorMax = new Vector2(1f, 1f);
            accentRowRect.pivot = new Vector2(0f, 1f);
            accentRowRect.anchoredPosition = new Vector2(0f, -634f);
            accentRowRect.sizeDelta = new Vector2(-12f, 78f);
            var accentRowImage = accentRow.GetComponent<Image>();
            accentRowImage.color = new Color(0f, 0f, 0f, 0.45f);
            var accentOutline = accentRow.AddComponent<Outline>();
            accentOutline.effectColor = Color.white;
            accentOutline.effectDistance = new Vector2(2f, -2f);
            accentRow.GetComponent<Button>().onClick.AddListener(() => ShowSettingsPage(SettingsPage.Accents));

            themeAccentSwatch = CreateImage("AccentSwatch", accentRow.transform, accentColor);
            var swRect = themeAccentSwatch.rectTransform;
            swRect.anchorMin = new Vector2(0f, 0.5f);
            swRect.anchorMax = new Vector2(0f, 0.5f);
            swRect.pivot = new Vector2(0f, 0.5f);
            swRect.sizeDelta = new Vector2(42f, 42f);
            swRect.anchoredPosition = new Vector2(18f, 0f);

            themeAccentNameText = CreateText("AccentName", accentRow.transform, accentName, 44, TextAnchor.MiddleLeft);
            themeAccentNameText.rectTransform.anchorMin = new Vector2(0f, 0f);
            themeAccentNameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            themeAccentNameText.rectTransform.offsetMin = new Vector2(74f, 0f);
            themeAccentNameText.rectTransform.offsetMax = new Vector2(-20f, 0f);
            RegisterText(themeAccentNameText);
        }

        private void BuildAccentsPage()
        {
            settingsAccentsPage = CreateRect("SettingsAccentsPage", settingsPanel);
            Stretch(settingsAccentsPage);

            var header = CreateText("Header", settingsAccentsPage, "ACCENTS", 42, TextAnchor.UpperLeft);
            header.rectTransform.anchorMin = new Vector2(0f, 1f);
            header.rectTransform.anchorMax = new Vector2(1f, 1f);
            header.rectTransform.pivot = new Vector2(0f, 1f);
            header.rectTransform.anchoredPosition = new Vector2(10f, -8f);
            header.rectTransform.sizeDelta = new Vector2(0f, 52f);
            RegisterText(header);

            Color[] colors =
            {
                new Color(0.67f, 0.78f, 0.04f), new Color(0.37f, 0.68f, 0.08f), new Color(0.00f, 0.60f, 0.00f), new Color(0.10f, 0.65f, 0.65f),
                new Color(0.18f, 0.60f, 0.80f), new Color(0.10f, 0.34f, 0.86f), new Color(0.43f, 0.08f, 0.93f), new Color(0.66f, 0.05f, 0.90f),
                new Color(0.85f, 0.40f, 0.75f), new Color(0.86f, 0.00f, 0.52f), new Color(0.72f, 0.00f, 0.18f), new Color(0.92f, 0.10f, 0.00f),
                new Color(0.98f, 0.45f, 0.00f), new Color(0.95f, 0.65f, 0.05f), new Color(0.89f, 0.79f, 0.00f), new Color(0.55f, 0.39f, 0.18f),
                new Color(0.45f, 0.57f, 0.41f), new Color(0.43f, 0.50f, 0.58f), new Color(0.49f, 0.40f, 0.57f), new Color(0.56f, 0.52f, 0.33f)
            };
            string[] names =
            {
                "lime", "green", "emerald", "teal",
                "cyan", "cobalt", "indigo", "violet",
                "pink", "magenta", "crimson", "red",
                "orange", "amber", "yellow", "brown",
                "olive", "steel", "mauve", "taupe"
            };

            const int columns = 4;
            float tileSize = 120f;
            float gap = 14f;
            float startX = 8f;
            float startY = -98f;
            for (int i = 0; i < colors.Length; i++)
            {
                int col = i % columns;
                int row = i / columns;
                var sw = new GameObject("Accent" + i, typeof(RectTransform), typeof(Image), typeof(Button));
                sw.transform.SetParent(settingsAccentsPage, false);
                var swRect = sw.GetComponent<RectTransform>();
                swRect.anchorMin = new Vector2(0f, 1f);
                swRect.anchorMax = new Vector2(0f, 1f);
                swRect.pivot = new Vector2(0f, 1f);
                swRect.sizeDelta = new Vector2(tileSize, tileSize);
                swRect.anchoredPosition = new Vector2(startX + col * (tileSize + gap), startY - row * (tileSize + gap));

                var swImage = sw.GetComponent<Image>();
                swImage.color = colors[i];
                accentSwatches.Add(swImage);
                int idx = i;
                sw.GetComponent<Button>().onClick.AddListener(() =>
                {
                    SetAccent(colors[idx], names[idx]);
                    ShowSettingsPage(SettingsPage.Theme);
                });
            }
        }

        private void BuildCardPackPanel()
        {
            cardPackPanel = CreateRect("CardPackPanel", appScreen);
            cardPackPanel.anchorMin = new Vector2(0f, 0f);
            cardPackPanel.anchorMax = new Vector2(1f, 1f);
            cardPackPanel.offsetMin = new Vector2(56f, 140f);
            cardPackPanel.offsetMax = new Vector2(-56f, -210f);
            cardPackPanel.gameObject.SetActive(false);

            cardPackHintText = CreateText("CardPackHint", cardPackPanel, "加载中...", 28, TextAnchor.UpperLeft);
            cardPackHintText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackHintText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackHintText.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackHintText.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            cardPackHintText.rectTransform.sizeDelta = new Vector2(0f, 36f);
            RegisterText(cardPackHintText);
            RegisterMutedText(cardPackHintText);

            cardPackSearchInput = CreateInputField("CardPackSearch", cardPackPanel, "搜索卡牌包", 24);
            var searchRt = cardPackSearchInput.GetComponent<RectTransform>();
            searchRt.anchorMin = new Vector2(0f, 1f);
            searchRt.anchorMax = new Vector2(1f, 1f);
            searchRt.pivot = new Vector2(0f, 1f);
            searchRt.offsetMin = new Vector2(0f, -86f);
            searchRt.offsetMax = new Vector2(-294f, -44f);
            cardPackSearchInput.onValueChanged.AddListener(value =>
            {
                cardPackSearchQuery = value ?? string.Empty;
                RefreshCardPackGrid();
            });

            var filterBtn = CreateButton("CardPackFilterButton", cardPackPanel, "", new Color(0f, 0.54f, 0.82f, 0.32f));
            var filterRt = filterBtn.GetComponent<RectTransform>();
            filterRt.anchorMin = new Vector2(1f, 1f);
            filterRt.anchorMax = new Vector2(1f, 1f);
            filterRt.pivot = new Vector2(1f, 1f);
            filterRt.anchoredPosition = new Vector2(-196f, -44f);
            filterRt.sizeDelta = new Vector2(92f, 42f);
            filterBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                cardPackFilterMode = (CardPackFilterMode)(((int)cardPackFilterMode + 1) % 3);
                UpdateCardPackToolbarLabels();
                RefreshCardPackGrid();
            });
            cardPackFilterButtonText = filterBtn.GetComponentInChildren<Text>();

            var sortBtn = CreateButton("CardPackSortButton", cardPackPanel, "", new Color(0f, 0.54f, 0.82f, 0.32f));
            var sortRt = sortBtn.GetComponent<RectTransform>();
            sortRt.anchorMin = new Vector2(1f, 1f);
            sortRt.anchorMax = new Vector2(1f, 1f);
            sortRt.pivot = new Vector2(1f, 1f);
            sortRt.anchoredPosition = new Vector2(-98f, -44f);
            sortRt.sizeDelta = new Vector2(92f, 42f);
            sortBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                cardPackSortMode = (CardPackSortMode)(((int)cardPackSortMode + 1) % 3);
                UpdateCardPackToolbarLabels();
                RefreshCardPackGrid();
            });
            cardPackSortButtonText = sortBtn.GetComponentInChildren<Text>();

            var resetQueryBtn = CreateButton("CardPackResetQueryButton", cardPackPanel, "", new Color(0.52f, 0.18f, 0.18f, 0.38f));
            var resetQueryRt = resetQueryBtn.GetComponent<RectTransform>();
            resetQueryRt.anchorMin = new Vector2(1f, 1f);
            resetQueryRt.anchorMax = new Vector2(1f, 1f);
            resetQueryRt.pivot = new Vector2(1f, 1f);
            resetQueryRt.anchoredPosition = new Vector2(0f, -44f);
            resetQueryRt.sizeDelta = new Vector2(92f, 42f);
            resetQueryBtn.GetComponent<Button>().onClick.AddListener(ClearCardPackQuery);
            cardPackResetQueryButtonText = resetQueryBtn.GetComponentInChildren<Text>();

            var scrollObj = new GameObject("CardPackGridScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(cardPackPanel, false);
            var scrollRt = scrollObj.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.offsetMin = new Vector2(0f, 0f);
            scrollRt.offsetMax = new Vector2(0f, -96f);
            var scrollImage = scrollObj.GetComponent<Image>();
            scrollImage.color = new Color(0f, 0f, 0f, 0.001f);

            var viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportObj.transform.SetParent(scrollObj.transform, false);
            cardPackGridViewport = viewportObj.GetComponent<RectTransform>();
            Stretch(cardPackGridViewport);

            var contentObj = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(viewportObj.transform, false);
            cardPackGridContent = contentObj.GetComponent<RectTransform>();
            cardPackGridContent.anchorMin = new Vector2(0f, 1f);
            cardPackGridContent.anchorMax = new Vector2(1f, 1f);
            cardPackGridContent.pivot = new Vector2(0.5f, 1f);
            cardPackGridContent.anchoredPosition = Vector2.zero;
            cardPackGridContent.sizeDelta = new Vector2(0f, 0f);

            cardPackGridLayout = contentObj.GetComponent<GridLayoutGroup>();
            cardPackGridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            cardPackGridLayout.constraintCount = 3;
            cardPackGridLayout.spacing = new Vector2(10f, 10f);
            cardPackGridLayout.childAlignment = TextAnchor.UpperLeft;
            cardPackGridLayout.padding = new RectOffset(0, 0, 0, 0);

            var fitter = contentObj.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            cardPackGridScroll = scrollObj.GetComponent<ScrollRect>();
            cardPackGridScroll.horizontal = false;
            cardPackGridScroll.vertical = true;
            cardPackGridScroll.movementType = ScrollRect.MovementType.Clamped;
            cardPackGridScroll.viewport = cardPackGridViewport;
            cardPackGridScroll.content = cardPackGridContent;
            cardPackGridScroll.scrollSensitivity = 24f;
            cardPackGridScroll.onValueChanged.AddListener(_ => TryLoadNextCardPackGridPage());

            cardPackDetailPanel = CreateRect("CardPackDetailPanel", appScreen);
            cardPackDetailPanel.anchorMin = new Vector2(0f, 0f);
            cardPackDetailPanel.anchorMax = new Vector2(1f, 1f);
            cardPackDetailPanel.offsetMin = new Vector2(32f, 120f);
            cardPackDetailPanel.offsetMax = new Vector2(-32f, -200f);
            cardPackDetailPanel.gameObject.SetActive(false);

            var detailBg = CreateImage("BG", cardPackDetailPanel, new Color(0f, 0f, 0f, 0.85f));
            Stretch(detailBg.rectTransform);

            cardPackDetailTitle = CreateText("PackTitle", cardPackDetailPanel, "", 34, TextAnchor.UpperLeft);
            cardPackDetailTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackDetailTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackDetailTitle.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackDetailTitle.rectTransform.anchoredPosition = new Vector2(18f, -12f);
            cardPackDetailTitle.rectTransform.sizeDelta = new Vector2(-36f, 40f);
            RegisterText(cardPackDetailTitle);

            cardPackDetailPageText = CreateText("PageInfo", cardPackDetailPanel, "", 24, TextAnchor.UpperRight);
            cardPackDetailPageText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackDetailPageText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackDetailPageText.rectTransform.pivot = new Vector2(1f, 1f);
            cardPackDetailPageText.rectTransform.anchoredPosition = new Vector2(-14f, -14f);
            cardPackDetailPageText.rectTransform.sizeDelta = new Vector2(-36f, 34f);
            RegisterText(cardPackDetailPageText);
            RegisterMutedText(cardPackDetailPageText);

            cardPackDetailAliasInput = CreateInputField("CardPackAliasInput", cardPackDetailPanel, "自定义名称", 24);
            var detailAliasRt = cardPackDetailAliasInput.GetComponent<RectTransform>();
            detailAliasRt.anchorMin = new Vector2(0f, 1f);
            detailAliasRt.anchorMax = new Vector2(1f, 1f);
            detailAliasRt.pivot = new Vector2(0f, 1f);
            detailAliasRt.offsetMin = new Vector2(18f, -92f);
            detailAliasRt.offsetMax = new Vector2(-338f, -54f);

            var favoriteBtn = CreateButton("CardPackFavoriteButton", cardPackDetailPanel, "", new Color(0.84f, 0.58f, 0.12f, 0.42f));
            var favoriteRt = favoriteBtn.GetComponent<RectTransform>();
            favoriteRt.anchorMin = new Vector2(1f, 1f);
            favoriteRt.anchorMax = new Vector2(1f, 1f);
            favoriteRt.pivot = new Vector2(1f, 1f);
            favoriteRt.anchoredPosition = new Vector2(-230f, -54f);
            favoriteRt.sizeDelta = new Vector2(100f, 38f);
            favoriteBtn.GetComponent<Button>().onClick.AddListener(ToggleCurrentCardPackFavorite);
            cardPackDetailFavoriteButtonText = favoriteBtn.GetComponentInChildren<Text>();

            var hideBtn = CreateButton("CardPackHideButton", cardPackDetailPanel, "", new Color(0.54f, 0.18f, 0.18f, 0.42f));
            var hideRt = hideBtn.GetComponent<RectTransform>();
            hideRt.anchorMin = new Vector2(1f, 1f);
            hideRt.anchorMax = new Vector2(1f, 1f);
            hideRt.pivot = new Vector2(1f, 1f);
            hideRt.anchoredPosition = new Vector2(-122f, -54f);
            hideRt.sizeDelta = new Vector2(100f, 38f);
            hideBtn.GetComponent<Button>().onClick.AddListener(ToggleCurrentCardPackHidden);
            cardPackDetailHideButtonText = hideBtn.GetComponentInChildren<Text>();

            var resetBtn = CreateButton("CardPackResetButton", cardPackDetailPanel, "", new Color(0.22f, 0.22f, 0.22f, 0.72f));
            var resetRt = resetBtn.GetComponent<RectTransform>();
            resetRt.anchorMin = new Vector2(1f, 1f);
            resetRt.anchorMax = new Vector2(1f, 1f);
            resetRt.pivot = new Vector2(1f, 1f);
            resetRt.anchoredPosition = new Vector2(-14f, -54f);
            resetRt.sizeDelta = new Vector2(100f, 38f);
            resetBtn.GetComponent<Button>().onClick.AddListener(ResetCurrentCardPackMetadata);
            cardPackDetailResetButtonText = resetBtn.GetComponentInChildren<Text>();

            cardPackDetailAliasInput.onEndEdit.AddListener(_ => SaveCurrentCardPackAlias());

            var detailScrollObj = new GameObject("DetailScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            detailScrollObj.transform.SetParent(cardPackDetailPanel, false);
            var detailScrollRt = detailScrollObj.GetComponent<RectTransform>();
            detailScrollRt.anchorMin = new Vector2(0f, 0f);
            detailScrollRt.anchorMax = new Vector2(1f, 1f);
            detailScrollRt.offsetMin = new Vector2(0f, 0f);
            detailScrollRt.offsetMax = new Vector2(0f, -104f);
            detailScrollObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            var detailViewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            detailViewportObj.transform.SetParent(detailScrollObj.transform, false);
            cardPackDetailViewport = detailViewportObj.GetComponent<RectTransform>();
            Stretch(cardPackDetailViewport);

            cardPackDetailContent = CreateRect("Content", detailViewportObj.transform);
            cardPackDetailContent.anchorMin = new Vector2(0f, 0f);
            cardPackDetailContent.anchorMax = new Vector2(0f, 1f);
            cardPackDetailContent.pivot = new Vector2(0f, 0.5f);
            cardPackDetailContent.anchoredPosition = Vector2.zero;
            cardPackDetailContent.sizeDelta = new Vector2(0f, 0f);

            cardPackDetailScroll = detailScrollObj.GetComponent<ScrollRect>();
            cardPackDetailScroll.horizontal = true;
            cardPackDetailScroll.vertical = false;
            cardPackDetailScroll.movementType = ScrollRect.MovementType.Clamped;
            cardPackDetailScroll.viewport = cardPackDetailViewport;
            cardPackDetailScroll.content = cardPackDetailContent;
            cardPackDetailScroll.scrollSensitivity = 20f;
            cardPackDetailScroll.onValueChanged.AddListener(_ =>
            {
                TryLoadNextCardPackDetailPage();
                UpdateCardPackDetailPageInfo();
            });

            var detailScrollTrigger = detailScrollObj.AddComponent<EventTrigger>();
            var dragBegin = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
            dragBegin.callback.AddListener(_ =>
            {
                cardPackDetailDragging = true;
                if (cardPackDetailSnapCoroutine != null)
                {
                    StopCoroutine(cardPackDetailSnapCoroutine);
                    cardPackDetailSnapCoroutine = null;
                }
            });
            detailScrollTrigger.triggers.Add(dragBegin);

            var dragEnd = new EventTrigger.Entry { eventID = EventTriggerType.EndDrag };
            dragEnd.callback.AddListener(_ =>
            {
                cardPackDetailDragging = false;
                SnapCardPackDetailToNearestPage();
            });
            detailScrollTrigger.triggers.Add(dragEnd);

            cardPackDetailLeftTapZone = CreateRect("LeftTapZone", detailScrollObj.transform);
            cardPackDetailLeftTapZone.anchorMin = new Vector2(0f, 0f);
            cardPackDetailLeftTapZone.anchorMax = new Vector2(0f, 1f);
            cardPackDetailLeftTapZone.pivot = new Vector2(0f, 0.5f);
            cardPackDetailLeftTapZone.sizeDelta = new Vector2(84f, 0f);
            cardPackDetailLeftTapZone.anchoredPosition = Vector2.zero;
            var leftTapImage = cardPackDetailLeftTapZone.gameObject.AddComponent<Image>();
            leftTapImage.color = new Color(1f, 1f, 1f, 0.001f);
            var leftTapButton = cardPackDetailLeftTapZone.gameObject.AddComponent<Button>();
            leftTapButton.targetGraphic = leftTapImage;
            leftTapButton.onClick.AddListener(() => ChangeCardPackDetailPage(-1));

            cardPackDetailRightTapZone = CreateRect("RightTapZone", detailScrollObj.transform);
            cardPackDetailRightTapZone.anchorMin = new Vector2(1f, 0f);
            cardPackDetailRightTapZone.anchorMax = new Vector2(1f, 1f);
            cardPackDetailRightTapZone.pivot = new Vector2(1f, 0.5f);
            cardPackDetailRightTapZone.sizeDelta = new Vector2(84f, 0f);
            cardPackDetailRightTapZone.anchoredPosition = Vector2.zero;
            var rightTapImage = cardPackDetailRightTapZone.gameObject.AddComponent<Image>();
            rightTapImage.color = new Color(1f, 1f, 1f, 0.001f);
            var rightTapButton = cardPackDetailRightTapZone.gameObject.AddComponent<Button>();
            rightTapButton.targetGraphic = rightTapImage;
            rightTapButton.onClick.AddListener(() => ChangeCardPackDetailPage(1));

            UpdateCardPackToolbarLabels();
            UpdateCurrentCardPackActionState();
        }

        private void BuildPreviewOverlay()
        {
            previewOverlay = CreateRect("PreviewOverlay", appScreen);
            previewOverlay.anchorMin = Vector2.zero;
            previewOverlay.anchorMax = Vector2.one;
            previewOverlay.offsetMin = Vector2.zero;
            previewOverlay.offsetMax = Vector2.zero;
            previewOverlay.gameObject.SetActive(false);

            var bg = previewOverlay.gameObject.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.92f);
            var btn = previewOverlay.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(HidePreview);

            previewOverlayImage = CreateImage("PreviewImage", previewOverlay, Color.white);
            var imageRt = previewOverlayImage.rectTransform;
            imageRt.anchorMin = new Vector2(0.5f, 0.5f);
            imageRt.anchorMax = new Vector2(0.5f, 0.5f);
            imageRt.pivot = new Vector2(0.5f, 0.5f);
            imageRt.sizeDelta = new Vector2(760f, 980f);
            imageRt.anchoredPosition = new Vector2(0f, -20f);
            previewOverlayImage.preserveAspect = true;

            previewOverlayTransitionImage = CreateImage("PreviewTransitionImage", previewOverlay, Color.white);
            var transitionRt = previewOverlayTransitionImage.rectTransform;
            transitionRt.anchorMin = new Vector2(0.5f, 0.5f);
            transitionRt.anchorMax = new Vector2(0.5f, 0.5f);
            transitionRt.pivot = new Vector2(0.5f, 0.5f);
            transitionRt.sizeDelta = new Vector2(760f, 980f);
            transitionRt.anchoredPosition = new Vector2(0f, -20f);
            previewOverlayTransitionImage.preserveAspect = true;
            previewOverlayTransitionImage.gameObject.SetActive(false);

            var previewTrigger = previewOverlayImage.gameObject.AddComponent<EventTrigger>();
            var previewDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            previewDown.callback.AddListener(data =>
            {
                var ped = data as PointerEventData;
                if (ped != null)
                {
                    previewSwipeStartPos = ped.position;
                }
            });
            previewTrigger.triggers.Add(previewDown);

            var previewUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            previewUp.callback.AddListener(data =>
            {
                var ped = data as PointerEventData;
                if (ped == null)
                {
                    return;
                }

                float deltaX = ped.position.x - previewSwipeStartPos.x;
                if (Mathf.Abs(deltaX) < PreviewSwipeThreshold)
                {
                    return;
                }

                if (deltaX < 0f) ShowNextPreviewImage();
                else ShowPreviousPreviewImage();
            });
            previewTrigger.triggers.Add(previewUp);

            var prevBtn = CreateButton("PreviewPrev", previewOverlay, "‹", new Color(0f, 0f, 0f, 0.18f));
            previewOverlayPrevButton = prevBtn.GetComponent<Button>();
            var prevRt = prevBtn.GetComponent<RectTransform>();
            prevRt.anchorMin = new Vector2(0f, 0.5f);
            prevRt.anchorMax = new Vector2(0f, 0.5f);
            prevRt.pivot = new Vector2(0f, 0.5f);
            prevRt.anchoredPosition = new Vector2(18f, 0f);
            prevRt.sizeDelta = new Vector2(72f, 120f);
            previewOverlayPrevButton.onClick.AddListener(ShowPreviousPreviewImage);

            var nextBtn = CreateButton("PreviewNext", previewOverlay, "›", new Color(0f, 0f, 0f, 0.18f));
            previewOverlayNextButton = nextBtn.GetComponent<Button>();
            var nextRt = nextBtn.GetComponent<RectTransform>();
            nextRt.anchorMin = new Vector2(1f, 0.5f);
            nextRt.anchorMax = new Vector2(1f, 0.5f);
            nextRt.pivot = new Vector2(1f, 0.5f);
            nextRt.anchoredPosition = new Vector2(-18f, 0f);
            nextRt.sizeDelta = new Vector2(72f, 120f);
            previewOverlayNextButton.onClick.AddListener(ShowNextPreviewImage);

            previewOverlayPageText = CreateText("PreviewPage", previewOverlay, "", 24, TextAnchor.UpperCenter);
            previewOverlayPageText.rectTransform.anchorMin = new Vector2(0f, 1f);
            previewOverlayPageText.rectTransform.anchorMax = new Vector2(1f, 1f);
            previewOverlayPageText.rectTransform.pivot = new Vector2(0.5f, 1f);
            previewOverlayPageText.rectTransform.anchoredPosition = new Vector2(0f, -18f);
            previewOverlayPageText.rectTransform.sizeDelta = new Vector2(0f, 30f);
            RegisterText(previewOverlayPageText);

            var tip = CreateText("Tip", previewOverlay, "点击任意位置关闭", 24, TextAnchor.LowerCenter);
            tip.rectTransform.anchorMin = new Vector2(0f, 0f);
            tip.rectTransform.anchorMax = new Vector2(1f, 0f);
            tip.rectTransform.pivot = new Vector2(0.5f, 0f);
            tip.rectTransform.anchoredPosition = new Vector2(0f, 38f);
            tip.rectTransform.sizeDelta = new Vector2(0f, 32f);
            RegisterText(tip);
            RegisterMutedText(tip);
        }

        private void ShowPreview(Sprite sprite)
        {
            if (previewOverlay == null || previewOverlayImage == null || sprite == null)
            {
                return;
            }

            currentPreviewIndex = -1;
            previewOverlayImage.sprite = sprite;
            UpdatePreviewImageLayout(sprite);
            UpdatePreviewOverlayNavigation();
            previewOverlay.gameObject.SetActive(true);
            previewOverlay.SetAsLastSibling();
        }

        private void ShowCardPackPreview(int index)
        {
            if (currentDetailPack == null || index < 0 || index >= currentDetailPack.Images.Count)
            {
                return;
            }

            currentPreviewIndex = index;
            UpdateCurrentPreviewImage(false, 0);
            if (previewOverlay != null)
            {
                previewOverlay.gameObject.SetActive(true);
                previewOverlay.SetAsLastSibling();
            }
        }

        private void HidePreview()
        {
            if (previewTransitionCoroutine != null)
            {
                StopCoroutine(previewTransitionCoroutine);
                previewTransitionCoroutine = null;
            }

            if (previewOverlay != null)
            {
                previewOverlay.gameObject.SetActive(false);
            }
            if (previewOverlayTransitionImage != null)
            {
                previewOverlayTransitionImage.gameObject.SetActive(false);
            }
            currentPreviewIndex = -1;
        }

        private void ShowPreviousPreviewImage()
        {
            if (currentDetailPack == null || currentPreviewIndex <= 0)
            {
                return;
            }

            currentPreviewIndex--;
            UpdateCurrentPreviewImage(true, 1);
        }

        private void ShowNextPreviewImage()
        {
            if (currentDetailPack == null || currentPreviewIndex < 0 || currentPreviewIndex >= currentDetailPack.Images.Count - 1)
            {
                return;
            }

            currentPreviewIndex++;
            UpdateCurrentPreviewImage(true, -1);
        }

        private void UpdateCurrentPreviewImage(bool animated, int direction)
        {
            if (previewOverlay == null || previewOverlayImage == null || currentDetailPack == null || currentPreviewIndex < 0 || currentPreviewIndex >= currentDetailPack.Images.Count)
            {
                return;
            }

            var sprite = GetCardSprite(currentDetailPack.Images[currentPreviewIndex]);
            if (sprite == null)
            {
                return;
            }

            if (!animated || previewOverlayTransitionImage == null || previewOverlayImage.sprite == null)
            {
                previewOverlayImage.sprite = sprite;
                UpdatePreviewImageLayout(sprite);
                UpdatePreviewOverlayNavigation();
                return;
            }

            if (previewTransitionCoroutine != null)
            {
                StopCoroutine(previewTransitionCoroutine);
            }
            previewTransitionCoroutine = StartCoroutine(AnimatePreviewSlideTransition(sprite, direction));
        }

        private IEnumerator AnimatePreviewSlideTransition(Sprite nextSprite, int direction)
        {
            if (previewOverlayImage == null || previewOverlayTransitionImage == null || nextSprite == null)
            {
                yield break;
            }

            var currentRt = previewOverlayImage.rectTransform;
            var transitionRt = previewOverlayTransitionImage.rectTransform;
            Vector2 nextSize = CalculatePreviewImageSize(nextSprite);
            float width = Mathf.Max(220f, Mathf.Max(currentRt.sizeDelta.x, nextSize.x));
            float y = -12f;

            previewOverlayTransitionImage.sprite = nextSprite;
            transitionRt.sizeDelta = nextSize;
            transitionRt.anchoredPosition = new Vector2(direction * width, y);
            previewOverlayTransitionImage.gameObject.SetActive(true);

            Vector2 fromCurrent = new Vector2(0f, y);
            Vector2 toCurrent = new Vector2(-direction * width, y);
            Vector2 fromNext = new Vector2(direction * width, y);
            Vector2 toNext = new Vector2(0f, y);
            float elapsed = 0f;
            const float duration = 0.32f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = EaseWpTurnstile(t);
                currentRt.anchoredPosition = Vector2.Lerp(fromCurrent, toCurrent, eased);
                transitionRt.anchoredPosition = Vector2.Lerp(fromNext, toNext, eased);
                yield return null;
            }

            previewOverlayImage.sprite = nextSprite;
            UpdatePreviewImageLayout(nextSprite);
            previewOverlayImage.rectTransform.anchoredPosition = new Vector2(0f, -12f);
            previewOverlayTransitionImage.gameObject.SetActive(false);
            previewTransitionCoroutine = null;
            UpdatePreviewOverlayNavigation();
        }

        private void UpdatePreviewOverlayNavigation()
        {
            bool canNavigate = currentDetailPack != null && currentPreviewIndex >= 0;
            if (previewOverlayPrevButton != null)
            {
                previewOverlayPrevButton.gameObject.SetActive(canNavigate);
                previewOverlayPrevButton.interactable = canNavigate && currentPreviewIndex > 0;
            }

            if (previewOverlayNextButton != null)
            {
                previewOverlayNextButton.gameObject.SetActive(canNavigate);
                previewOverlayNextButton.interactable = canNavigate && currentPreviewIndex < currentDetailPack.Images.Count - 1;
            }

            if (previewOverlayPageText != null)
            {
                previewOverlayPageText.text = canNavigate ? $"{currentPreviewIndex + 1}/{currentDetailPack.Images.Count}" : string.Empty;
            }
        }

        private void ShowLoader()
        {
            if (loaderDotsRoot == null)
            {
                return;
            }

            loaderDotsRoot.gameObject.SetActive(true);
            if (loaderCoroutine != null)
            {
                StopCoroutine(loaderCoroutine);
            }
            loaderCoroutine = StartCoroutine(AnimateLoaderDots());
        }

        private void HideLoader()
        {
            if (loaderCoroutine != null)
            {
                StopCoroutine(loaderCoroutine);
                loaderCoroutine = null;
            }

            if (loaderDotsRoot != null)
            {
                loaderDotsRoot.gameObject.SetActive(false);
            }
        }

        private IEnumerator AnimateLoaderDots()
        {
            while (loaderDotsRoot != null && loaderDotsRoot.gameObject.activeSelf)
            {
                float elapsed = 0f;
                const float duration = 1.8f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float width = Mathf.Max(1f, loaderDotsRoot.rect.width);
                    for (int i = 0; i < loaderDots.Count; i++)
                    {
                        if (loaderDots[i] == null)
                        {
                            continue;
                        }

                        float dotT = Mathf.Repeat(elapsed / duration + i * 0.12f, 1f);
                        float x = Mathf.Lerp(0f, width, EaseWpTurnstile(dotT));
                        loaderDots[i].anchoredPosition = new Vector2(x, 0f);
                        float alpha = dotT < 0.15f ? dotT / 0.15f : (dotT > 0.85f ? (1f - dotT) / 0.15f : 1f);
                        var image = loaderDots[i].GetComponent<Image>();
                        if (image != null)
                        {
                            image.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
                        }
                    }
                    yield return null;
                }
            }
        }

        private void UpdatePreviewImageLayout(Sprite sprite)
        {
            if (previewOverlay == null || previewOverlayImage == null || sprite == null)
            {
                return;
            }

            var imageRt = previewOverlayImage.rectTransform;
            imageRt.sizeDelta = CalculatePreviewImageSize(sprite);
            imageRt.anchoredPosition = new Vector2(0f, -12f);
        }

        private Vector2 CalculatePreviewImageSize(Sprite sprite)
        {
            if (previewOverlay == null || sprite == null)
            {
                return new Vector2(220f, 220f);
            }

            var overlayRect = previewOverlay.rect;
            if (overlayRect.width < 1f || overlayRect.height < 1f)
            {
                return new Vector2(220f, 220f);
            }

            float maxWidth = Mathf.Max(220f, overlayRect.width - 72f);
            float maxHeight = Mathf.Max(220f, overlayRect.height - 200f);
            float spriteWidth = Mathf.Max(1f, sprite.rect.width);
            float spriteHeight = Mathf.Max(1f, sprite.rect.height);
            float scale = Mathf.Min(maxWidth / spriteWidth, maxHeight / spriteHeight);
            return new Vector2(spriteWidth * scale, spriteHeight * scale);
        }

        private void StartHubMarquee()
        {
            if (hubNowPlayingText == null)
            {
                return;
            }

            StopHubMarquee();
            hubMarqueeCoroutine = StartCoroutine(AnimateHubMarquee());
        }

        private void StopHubMarquee()
        {
            if (hubMarqueeCoroutine != null)
            {
                StopCoroutine(hubMarqueeCoroutine);
                hubMarqueeCoroutine = null;
            }
        }

        private IEnumerator AnimateHubMarquee()
        {
            yield return null;
            while (hubNowPlayingText != null && hubContent != null && hubContent.gameObject.activeSelf)
            {
                float contentWidth = Mathf.Max(320f, hubContent.rect.width);
                float textWidth = Mathf.Max(contentWidth, LayoutUtility.GetPreferredWidth(hubNowPlayingText.rectTransform));
                float startX = contentWidth;
                float endX = -textWidth - 40f;
                float elapsed = 0f;
                const float duration = 9f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    hubNowPlayingText.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(startX, endX, t), 14f);
                    yield return null;
                }
            }
        }

        private void BuildMiniGamesPanel()
        {
            linkGamePanel = CreateRect("LinkGamePanel", appScreen);
            linkGamePanel.anchorMin = new Vector2(0f, 0f);
            linkGamePanel.anchorMax = new Vector2(1f, 1f);
            linkGamePanel.offsetMin = new Vector2(56f, 160f);
            linkGamePanel.offsetMax = new Vector2(-56f, -220f);
            linkGamePanel.gameObject.SetActive(false);

            linkScoreText = CreateText("LinkScore", linkGamePanel, "分数: 0", 32, TextAnchor.UpperLeft);
            linkScoreText.rectTransform.anchorMin = new Vector2(0f, 1f);
            linkScoreText.rectTransform.anchorMax = new Vector2(1f, 1f);
            linkScoreText.rectTransform.pivot = new Vector2(0f, 1f);
            linkScoreText.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            linkScoreText.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(linkScoreText);

            linkStatusText = CreateText("LinkStatus", linkGamePanel, "点击两个相同图案进行消除", 28, TextAnchor.UpperLeft);
            linkStatusText.rectTransform.anchorMin = new Vector2(0f, 1f);
            linkStatusText.rectTransform.anchorMax = new Vector2(1f, 1f);
            linkStatusText.rectTransform.pivot = new Vector2(0f, 1f);
            linkStatusText.rectTransform.anchoredPosition = new Vector2(0f, -46f);
            linkStatusText.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(linkStatusText);
            RegisterMutedText(linkStatusText);

            var linkRestart = CreateButton("LinkRestart", linkGamePanel, "重新开始", new Color(0f, 0.54f, 0.82f, 1f));
            var linkRestartRt = linkRestart.GetComponent<RectTransform>();
            linkRestartRt.anchorMin = new Vector2(1f, 1f);
            linkRestartRt.anchorMax = new Vector2(1f, 1f);
            linkRestartRt.pivot = new Vector2(1f, 1f);
            linkRestartRt.sizeDelta = new Vector2(170f, 58f);
            linkRestartRt.anchoredPosition = new Vector2(0f, 0f);
            linkRestart.GetComponent<Button>().onClick.AddListener(StartLinkGame);

            var linkGrid = new GameObject("LinkGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            linkGrid.transform.SetParent(linkGamePanel, false);
            var linkGridRt = linkGrid.GetComponent<RectTransform>();
            linkGridRt.anchorMin = new Vector2(0f, 0f);
            linkGridRt.anchorMax = new Vector2(1f, 1f);
            linkGridRt.offsetMin = new Vector2(0f, 0f);
            linkGridRt.offsetMax = new Vector2(0f, -98f);
            var linkLayout = linkGrid.GetComponent<GridLayoutGroup>();
            linkLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            linkLayout.constraintCount = linkCols;
            linkLayout.spacing = new Vector2(8f, 8f);
            linkLayout.childAlignment = TextAnchor.UpperLeft;

            for (int i = 0; i < linkRows * linkCols; i++)
            {
                int idx = i;
                var cell = new GameObject("Cell" + i, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(linkGrid.transform, false);
                var img = cell.GetComponent<Image>();
                var btn = cell.GetComponent<Button>();
                btn.targetGraphic = img;
                btn.onClick.AddListener(() => HandleLinkCellClick(idx));
                var label = CreateText("Label", cell.transform, "", 24, TextAnchor.MiddleCenter);
                Stretch(label.rectTransform);
                linkCellButtons.Add(btn);
                linkCellImages.Add(img);
                linkCellLabels.Add(label);
                linkPressStartTimes.Add(0f);
                linkSuppressClick.Add(false);
                AddLongPressPreview(cell, () => GetLinkCellSprite(idx), () => linkPressStartTimes[idx], v => linkPressStartTimes[idx] = v, () => linkSuppressClick[idx] = true);
            }

            starGamePanel = CreateRect("StarGamePanel", appScreen);
            starGamePanel.anchorMin = new Vector2(0f, 0f);
            starGamePanel.anchorMax = new Vector2(1f, 1f);
            starGamePanel.offsetMin = new Vector2(56f, 160f);
            starGamePanel.offsetMax = new Vector2(-56f, -220f);
            starGamePanel.gameObject.SetActive(false);

            starScoreText = CreateText("StarScore", starGamePanel, "分数: 0", 32, TextAnchor.UpperLeft);
            starScoreText.rectTransform.anchorMin = new Vector2(0f, 1f);
            starScoreText.rectTransform.anchorMax = new Vector2(1f, 1f);
            starScoreText.rectTransform.pivot = new Vector2(0f, 1f);
            starScoreText.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            starScoreText.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(starScoreText);

            starStatusText = CreateText("StarStatus", starGamePanel, "点击相邻同色星星进行消除", 28, TextAnchor.UpperLeft);
            starStatusText.rectTransform.anchorMin = new Vector2(0f, 1f);
            starStatusText.rectTransform.anchorMax = new Vector2(1f, 1f);
            starStatusText.rectTransform.pivot = new Vector2(0f, 1f);
            starStatusText.rectTransform.anchoredPosition = new Vector2(0f, -46f);
            starStatusText.rectTransform.sizeDelta = new Vector2(0f, 40f);
            RegisterText(starStatusText);
            RegisterMutedText(starStatusText);

            var starRestart = CreateButton("StarRestart", starGamePanel, "重新开始", new Color(0f, 0.54f, 0.82f, 1f));
            var starRestartRt = starRestart.GetComponent<RectTransform>();
            starRestartRt.anchorMin = new Vector2(1f, 1f);
            starRestartRt.anchorMax = new Vector2(1f, 1f);
            starRestartRt.pivot = new Vector2(1f, 1f);
            starRestartRt.sizeDelta = new Vector2(170f, 58f);
            starRestartRt.anchoredPosition = new Vector2(0f, 0f);
            starRestart.GetComponent<Button>().onClick.AddListener(StartStarGame);

            var starGrid = new GameObject("StarGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            starGrid.transform.SetParent(starGamePanel, false);
            var starGridRt = starGrid.GetComponent<RectTransform>();
            starGridRt.anchorMin = new Vector2(0f, 0f);
            starGridRt.anchorMax = new Vector2(1f, 1f);
            starGridRt.offsetMin = new Vector2(0f, 0f);
            starGridRt.offsetMax = new Vector2(0f, -98f);
            var starLayout = starGrid.GetComponent<GridLayoutGroup>();
            starLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            starLayout.constraintCount = starCols;
            starLayout.spacing = new Vector2(6f, 6f);
            starLayout.childAlignment = TextAnchor.UpperLeft;

            for (int i = 0; i < starRows * starCols; i++)
            {
                int idx = i;
                var cell = new GameObject("StarCell" + i, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(starGrid.transform, false);
                var img = cell.GetComponent<Image>();
                var btn = cell.GetComponent<Button>();
                btn.targetGraphic = img;
                btn.onClick.AddListener(() => HandleStarCellClick(idx));
                starCellButtons.Add(btn);
                starCellImages.Add(img);
                starPressStartTimes.Add(0f);
                starSuppressClick.Add(false);
                AddLongPressPreview(cell, () => GetStarCellSprite(idx), () => starPressStartTimes[idx], v => starPressStartTimes[idx] = v, () => starSuppressClick[idx] = true);
            }
        }

        private void AddLongPressPreview(GameObject target, System.Func<Sprite> getSprite, System.Func<float> getPressStart, System.Action<float> setPressStart, System.Action setSuppressClick)
        {
            var trigger = target.AddComponent<EventTrigger>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => setPressStart(Time.unscaledTime));
            trigger.triggers.Add(down);

            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ =>
            {
                if (Time.unscaledTime - getPressStart() >= LongPressDuration)
                {
                    var sprite = getSprite();
                    if (sprite != null)
                    {
                        setSuppressClick();
                        ShowPreview(sprite);
                    }
                }
            });
            trigger.triggers.Add(up);
        }

        private Text CreateSettingsListRow(RectTransform parent, string title, string subtitle, float y, bool clickable, System.Action onClick)
        {
            var row = CreateRect(title + "Row", parent);
            row.anchorMin = new Vector2(0f, 1f);
            row.anchorMax = new Vector2(1f, 1f);
            row.pivot = new Vector2(0f, 1f);
            row.anchoredPosition = new Vector2(8f, y);
            row.sizeDelta = new Vector2(-8f, 88f);

            if (clickable)
            {
                var btn = row.gameObject.AddComponent<Button>();
                var triggerImage = row.gameObject.AddComponent<Image>();
                triggerImage.color = new Color(1f, 1f, 1f, 0.001f);
                btn.targetGraphic = triggerImage;
                if (onClick != null)
                {
                    btn.onClick.AddListener(() => onClick.Invoke());
                }
            }

            var t1 = CreateText(title + "Main", row, title, 58, TextAnchor.UpperLeft);
            t1.rectTransform.anchorMin = new Vector2(0f, 1f);
            t1.rectTransform.anchorMax = new Vector2(1f, 1f);
            t1.rectTransform.pivot = new Vector2(0f, 1f);
            t1.rectTransform.anchoredPosition = new Vector2(2f, 0f);
            t1.rectTransform.sizeDelta = new Vector2(-24f, 56f);
            RegisterText(t1);

            var t2 = CreateText(title + "Sub", row, subtitle, 27, TextAnchor.UpperLeft);
            t2.rectTransform.anchorMin = new Vector2(0f, 1f);
            t2.rectTransform.anchorMax = new Vector2(1f, 1f);
            t2.rectTransform.pivot = new Vector2(0f, 1f);
            t2.rectTransform.anchoredPosition = new Vector2(2f, -54f);
            t2.rectTransform.sizeDelta = new Vector2(-24f, 30f);
            t2.color = clickable ? accentColor : new Color(0.70f, 0.70f, 0.72f);
            RegisterText(t2);
            if (clickable) RegisterAccentText(t2);
            else RegisterMutedText(t2);
            return t2;
        }

        private void ShowSettingsPage(SettingsPage page)
        {
            settingsPageState = page;
            if (settingsListPage != null) settingsListPage.gameObject.SetActive(page == SettingsPage.List);
            if (settingsThemePage != null) settingsThemePage.gameObject.SetActive(page == SettingsPage.Theme);
            if (settingsAccentsPage != null) settingsAccentsPage.gameObject.SetActive(page == SettingsPage.Accents);
        }

        private void SetThemeMode(bool isDark)
        {
            darkTheme = isDark;
            ApplyVisualSettings();
        }

        private void SetAccent(Color color, string name)
        {
            accentColor = color;
            accentName = name;
            ApplyVisualSettings();
        }

        private void ApplyVisualSettings()
        {
            Color tileColor = accentColor;
            Color panelColor = Color.black;
            tileTextColor = Color.white;
            Color mutedTextColor = new Color(0.62f, 0.62f, 0.66f);
            textScale = largeText ? 1.16f : 1f;

            if (appScreenBackground != null)
            {
                appScreenBackground.color = panelColor;
            }

            if (hubPanoramaBg != null)
            {
                hubPanoramaBg.color = new Color(tileColor.r, tileColor.g, tileColor.b, 0.12f);
            }

            foreach (var tile in tiles)
            {
                if (tile.Background != null) tile.Background.color = tileColor;
                if (tile.Label != null) tile.Label.color = tileTextColor;
            }

            if (appActionButton != null && appActionButton.targetGraphic is Image enterImage)
            {
                enterImage.color = new Color(tileColor.r, tileColor.g, tileColor.b, 1f);
            }

            if (backButton != null && backButton.targetGraphic is Image backImage)
            {
                backImage.color = new Color(tileColor.r, tileColor.g, tileColor.b, 0.28f);
            }

            foreach (Text text in allMenuTexts.Where(t => t != null))
            {
                text.color = tileTextColor;
                if (baseTextSizes.TryGetValue(text, out int baseSize))
                {
                    text.fontSize = Mathf.RoundToInt(baseSize * textScale);
                }
            }

            foreach (Text text in mutedTexts.Where(t => t != null))
            {
                text.color = mutedTextColor;
            }

            foreach (Text text in accentTexts.Where(t => t != null))
            {
                text.color = accentColor;
            }

            if (themeBackgroundValueText != null)
            {
                themeBackgroundValueText.text = "dark";
            }
            if (themeAccentNameText != null)
            {
                themeAccentNameText.text = accentName;
            }
            if (themeAccentSwatch != null)
            {
                themeAccentSwatch.color = accentColor;
            }
            if (settingsThemeSubtitleText != null)
            {
                settingsThemeSubtitleText.text = accentName;
            }
        }

        private void RegisterText(Text text)
        {
            if (text == null)
            {
                return;
            }

            if (!allMenuTexts.Contains(text))
            {
                allMenuTexts.Add(text);
            }
            if (!baseTextSizes.ContainsKey(text))
            {
                baseTextSizes[text] = text.fontSize;
            }
        }

        private void RegisterAccentText(Text text)
        {
            if (text != null && !accentTexts.Contains(text))
            {
                accentTexts.Add(text);
            }
        }

        private void RegisterMutedText(Text text)
        {
            if (text != null && !mutedTexts.Contains(text))
            {
                mutedTexts.Add(text);
            }
        }

        private void CreateTile(RectTransform parent, string label, int col, int row, int colSpan, int rowSpan, int delayMs, MenuTarget target)
        {
            var tileObj = new GameObject(label + "Tile", typeof(Image), typeof(Button), typeof(CanvasGroup));
            var rect = tileObj.GetComponent<RectTransform>();
            tileObj.transform.SetParent(parent, false);
            rect.pivot = new Vector2(0.5f, 0.5f);

            var image = tileObj.GetComponent<Image>();
            image.color = new Color(0f, 0.54f, 0.82f, 0.98f);

            var button = tileObj.GetComponent<Button>();
            button.targetGraphic = image;

            int labelSize = (colSpan >= 3 || rowSpan >= 2) ? 42 : 30;
            var text = CreateText("Label", rect, label, labelSize, TextAnchor.LowerLeft);
            text.rectTransform.anchorMin = new Vector2(0f, 0f);
            text.rectTransform.anchorMax = new Vector2(1f, 0f);
            text.rectTransform.pivot = new Vector2(0f, 0f);
            text.rectTransform.anchoredPosition = new Vector2(10f, 8f);
            text.rectTransform.sizeDelta = new Vector2(-20f, 48f);
            RegisterText(text);

            var live = CreateText("LiveBack", rect, "LIVE", colSpan >= 3 ? 34 : 24, TextAnchor.MiddleCenter);
            Stretch(live.rectTransform);
            live.color = new Color(1f, 1f, 1f, 0f);
            RegisterText(live);

            var trigger = tileObj.AddComponent<EventTrigger>();
            AddTiltEvents(trigger, rect);

            var group = tileObj.GetComponent<CanvasGroup>();

            var tileItem = new TileItem
            {
                Rect = rect,
                Group = group,
                HomeRotation = Quaternion.identity,
                HomePos = Vector2.zero,
                HomePivot = new Vector2(0.5f, 0.5f),
                TurnstileHomePos = Vector2.zero,
                TurnstilePivot = new Vector2(0.5f, 0.5f),
                HomeScale = Vector3.one,
                Background = image,
                Label = text,
                BackInfo = live,
                LabelText = label,
                Col = col,
                Row = row,
                ColSpan = colSpan,
                RowSpan = rowSpan,
                DelaySeconds = Mathf.Max(0f, delayMs / 1000f)
            };
            tiles.Add(tileItem);

            button.onClick.AddListener(() =>
            {
                if (!isAnimating && isHomeVisible && !isAppListVisible)
                {
                    StartCoroutine(OpenApp(target));
                }
            });
        }

        private void ApplyResponsiveLayout(bool force)
        {
            if (homeCanvasRect == null || phoneContainer == null || tilesGrid == null)
            {
                return;
            }

            if (!force && lastScreenSize.x == Screen.width && lastScreenSize.y == Screen.height && lastSafeArea == Screen.safeArea)
            {
                return;
            }

            Rect safe = Screen.safeArea;
            float canvasW = homeCanvasRect.rect.width;
            float canvasH = homeCanvasRect.rect.height;
            if (canvasW < 1f || canvasH < 1f)
            {
                // Canvas has not been laid out yet, try again on next frame.
                return;
            }

            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            lastSafeArea = Screen.safeArea;

            float safeW = canvasW * (safe.width / Mathf.Max(1f, Screen.width));
            float safeH = canvasH * (safe.height / Mathf.Max(1f, Screen.height));

            // Keep the original 760:1280 design ratio while fitting any screen/safe area.
            const float phoneRatio = 1280f / 760f;
            float widthBySafe = safeW * 0.88f;
            float widthByHeight = (safeH * 0.90f) / phoneRatio;
            float phoneW = Mathf.Min(widthBySafe, widthByHeight);
            float phoneH = phoneW * phoneRatio;
            phoneContainer.sizeDelta = new Vector2(phoneW, phoneH);
            phoneContainer.anchoredPosition = Vector2.zero;
            UpdateAppScreenTurnstilePivot(phoneW);

            float edgePad = Mathf.Clamp(phoneW * 0.055f, 24f, 56f);
            float rightHintSpace = Mathf.Clamp(phoneW * 0.10f, 28f, 62f);
            float homeLeftInset = edgePad + Mathf.Clamp(phoneW * 0.07f, 28f, 72f);
            float homeRightInset = edgePad + rightHintSpace;
            float gridW = phoneW - homeLeftInset - homeRightInset;
            gridW = Mathf.Max(gridW, phoneW * 0.74f);
            int columns = 1;
            int rows = 1;
            for (int i = 0; i < tiles.Count; i++)
            {
                columns = Mathf.Max(columns, tiles[i].Col + tiles[i].ColSpan);
                rows = Mathf.Max(rows, tiles[i].Row + tiles[i].RowSpan);
            }
            float gap = gridW * (10f / 360f);
            float cell = (gridW - gap * (columns - 1)) / columns;
            float gridH = rows * cell + (rows - 1) * gap;
            tilesGrid.sizeDelta = new Vector2(gridW, gridH);
            tilesGrid.anchoredPosition = new Vector2((homeLeftInset - homeRightInset) * 0.5f, phoneH * 0.03f);
            homeTilesGridPos = tilesGrid.anchoredPosition;

            for (int i = 0; i < tiles.Count; i++)
            {
                ApplyTileLayout(tiles[i], !isAnimating);
            }

            ApplyScreenContentLayout(phoneW, phoneH, edgePad, rightHintSpace);

            if (appListPanel != null)
            {
                appListPanel.anchoredPosition = isAppListVisible ? Vector2.zero : new Vector2(phoneContainer.sizeDelta.x * 1.05f, 0f);
            }

            if (previewOverlay != null && previewOverlay.gameObject.activeSelf && previewOverlayImage != null)
            {
                UpdatePreviewImageLayout(previewOverlayImage.sprite);
            }
        }

        private void ApplyScreenContentLayout(float phoneW, float phoneH, float edgePad, float rightHintSpace)
        {
            float titleTop = Mathf.Clamp(phoneH * 0.055f, 56f, 90f);
            float contentLeft = edgePad + 20f;
            float contentRight = edgePad + rightHintSpace * 0.25f;

            if (appTitle != null)
            {
                appTitle.rectTransform.anchoredPosition = new Vector2(contentLeft, -titleTop);
                appTitle.rectTransform.sizeDelta = new Vector2(-(contentLeft + contentRight), 120f);
            }

            if (appDescription != null)
            {
                appDescription.rectTransform.anchoredPosition = new Vector2(contentLeft + 4f, -(titleTop + 150f));
                appDescription.rectTransform.sizeDelta = new Vector2(-(contentLeft + contentRight + 12f), 420f);
            }

            if (hubContent != null)
            {
                hubContent.offsetMin = new Vector2(contentLeft, 140f);
                hubContent.offsetMax = new Vector2(-contentRight, -150f);
            }

            if (settingsPanel != null)
            {
                settingsPanel.offsetMin = new Vector2(contentLeft, 24f);
                settingsPanel.offsetMax = new Vector2(-contentRight, -24f);
            }

            if (cardPackPanel != null)
            {
                cardPackPanel.offsetMin = new Vector2(contentLeft, 140f);
                cardPackPanel.offsetMax = new Vector2(-contentRight, -210f);
            }

            if (cardPackDetailPanel != null)
            {
                cardPackDetailPanel.offsetMin = new Vector2(contentLeft - 12f, 120f);
                cardPackDetailPanel.offsetMax = new Vector2(-contentRight + 12f, -200f);
            }

            if (linkGamePanel != null)
            {
                linkGamePanel.offsetMin = new Vector2(contentLeft, 160f);
                linkGamePanel.offsetMax = new Vector2(-contentRight, -220f);
                ResizeGridCells(linkGamePanel, "LinkGrid", linkCols, 8f, linkRows);
            }

            if (starGamePanel != null)
            {
                starGamePanel.offsetMin = new Vector2(contentLeft, 160f);
                starGamePanel.offsetMax = new Vector2(-contentRight, -220f);
                ResizeGridCells(starGamePanel, "StarGrid", starCols, 6f, starRows);
            }

            ResizeCardPackGridCells();

            if (settingsTabSystemTitle != null && settingsTabAppsTitle != null)
            {
                float contentWidth = Mathf.Max(320f, phoneW - contentLeft - contentRight);
                float appsX = Mathf.Clamp(contentWidth * 0.46f, 220f, 360f);
                settingsTabAppsTitle.rectTransform.anchoredPosition = new Vector2(appsX, -66f);
            }

            if (appActionButton != null)
            {
                var enterRt = appActionButton.GetComponent<RectTransform>();
                enterRt.anchoredPosition = new Vector2(contentLeft + 4f, 140f);
            }

            if (backButton != null)
            {
                var backRt = backButton.GetComponent<RectTransform>();
                backRt.anchoredPosition = new Vector2(contentLeft + 4f, 40f);
            }

            if (navHintButton != null)
            {
                var hintRt = navHintButton.GetComponent<RectTransform>();
                hintRt.anchoredPosition = new Vector2(-Mathf.Max(12f, edgePad * 0.35f), Mathf.Max(12f, edgePad * 0.35f));
            }
        }

        private void UpdateAppScreenTurnstilePivot(float phoneWidth)
        {
            if (appScreen == null)
            {
                return;
            }

            float safeWidth = Mathf.Max(1f, phoneWidth);
            float pivotX = -SharedTurnstileAxisOffsetPx / safeWidth;
            SetRectPivotPreservePosition(appScreen, new Vector2(pivotX, 0.5f));
        }

        private void ApplyTileLayout(TileItem tile, bool snapVisual)
        {
            float gridW = tilesGrid.sizeDelta.x;
            float gridH = tilesGrid.sizeDelta.y;
            int columns = 1;
            for (int i = 0; i < tiles.Count; i++)
            {
                columns = Mathf.Max(columns, tiles[i].Col + tiles[i].ColSpan);
            }

            float gap = gridW * (10f / 360f);
            float cell = (gridW - gap * (columns - 1)) / columns;

            float tileW = cell * tile.ColSpan + gap * (tile.ColSpan - 1);
            float tileH = cell * tile.RowSpan + gap * (tile.RowSpan - 1);
            float x = -gridW * 0.5f + tileW * 0.5f + tile.Col * (cell + gap);
            float y = gridH * 0.5f - tileH * 0.5f - tile.Row * (cell + gap);
            float tileLeft = x - tileW * 0.5f;
            float sharedAxisX = -gridW * 0.5f - SharedTurnstileAxisOffsetPx;
            float turnstilePivotX = (sharedAxisX - tileLeft) / Mathf.Max(1f, tileW);
            float homePivotX = Mathf.Clamp01(turnstilePivotX);
            float homeAnchoredX = x + (homePivotX - 0.5f) * tileW;
            float turnstileAnchoredX = x + (turnstilePivotX - 0.5f) * tileW;

            tile.Rect.sizeDelta = new Vector2(tileW, tileH);
            tile.HomePivot = new Vector2(homePivotX, 0.5f);
            tile.TurnstilePivot = new Vector2(turnstilePivotX, 0.5f);
            tile.Rect.pivot = tile.HomePivot;
            tile.HomePos = new Vector2(homeAnchoredX, y);
            tile.TurnstileHomePos = new Vector2(turnstileAnchoredX, y);
            if (snapVisual)
            {
                tile.Rect.anchoredPosition = tile.HomePos;
            }

            if (tile.Label != null)
            {
                tile.Label.fontSize = Mathf.RoundToInt((tile.ColSpan >= 3 || tile.RowSpan >= 2) ? 42 * textScale : 30 * textScale);
            }
            if (tile.BackInfo != null)
            {
                tile.BackInfo.fontSize = Mathf.RoundToInt((tile.ColSpan >= 3) ? 34 * textScale : 24 * textScale);
                tile.BackInfo.text = tile.ColSpan >= 3 ? "倍率 x3\n连击可叠加" : "LIVE";
            }
        }

        private IEnumerator PlayIntroEntrance()
        {
            if (introPlayed)
            {
                yield break;
            }

            introPlayed = true;
            isAnimating = true;
            var orderedTiles = tiles.OrderBy(t => t.DelaySeconds).ToList();
            for (int i = 0; i < orderedTiles.Count; i++)
            {
                var t = orderedTiles[i];
                t.Group.alpha = 0f;
                SetTilePivotPreserveFrame(t, t.TurnstilePivot);
                t.Rect.anchoredPosition = t.TurnstileHomePos + new Vector2(220f, 0f);
                t.Rect.localRotation = Quaternion.Euler(0f, -70f, 0f);
            }

            for (int i = 0; i < orderedTiles.Count; i++)
            {
                StartCoroutine(AnimateTileInFromRight(orderedTiles[i], orderedTiles[i].DelaySeconds));
            }

            float maxDelay = orderedTiles.Count > 0 ? orderedTiles[orderedTiles.Count - 1].DelaySeconds : 0f;
            yield return new WaitForSeconds(maxDelay + 0.9f);
            isAnimating = false;
            StartIdleLiveTileEffects();
        }

        private IEnumerator AnimateTileInFromRight(TileItem tile, float delay)
        {
            yield return new WaitForSeconds(delay);
            float elapsed = 0f;
            const float duration = 0.42f;
            Vector2 fromPos = tile.TurnstileHomePos + new Vector2(220f, 0f);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = EaseWpTurnstile(t);
                tile.Rect.anchoredPosition = Vector2.Lerp(fromPos, tile.TurnstileHomePos, eased);
                tile.Rect.localRotation = Quaternion.Euler(0f, Mathf.Lerp(-70f, 0f, eased), 0f);
                tile.Group.alpha = eased;
                yield return null;
            }
            tile.Rect.anchoredPosition = tile.TurnstileHomePos;
            SetTilePivotPreserveFrame(tile, tile.HomePivot);
            tile.Rect.localRotation = tile.HomeRotation;
            tile.Group.alpha = 1f;
        }

        private void StartIdleLiveTileEffects()
        {
            StopIdleLiveTileEffects();
            for (int i = 0; i < tiles.Count; i++)
            {
                tileIdleCoroutines.Add(StartCoroutine(IdleFlipLoop(tiles[i])));
            }
        }

        private void StopIdleLiveTileEffects()
        {
            for (int i = 0; i < tileIdleCoroutines.Count; i++)
            {
                if (tileIdleCoroutines[i] != null)
                {
                    StopCoroutine(tileIdleCoroutines[i]);
                }
            }
            tileIdleCoroutines.Clear();
        }

        private IEnumerator IdleFlipLoop(TileItem tile)
        {
            while (true)
            {
                // Lower frequency to keep home stable and closer to WP cadence.
                yield return new WaitForSeconds(Random.Range(8.5f, 14.5f));
                if (isAnimating || isAppListVisible || !isHomeVisible || (appScreenGroup != null && appScreenGroup.alpha > 0.01f))
                {
                    continue;
                }
                yield return FlipTile(tile);
            }
        }

        private IEnumerator FlipTile(TileItem tile)
        {
            if (tile == null || tile.Rect == null || tile.IsFlipping)
            {
                yield break;
            }

            tile.IsFlipping = true;
            float elapsed = 0f;
            const float duration = 0.56f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float y = Mathf.Lerp(0f, 180f, t);
                tile.Rect.localRotation = Quaternion.Euler(0f, y, 0f);
                bool showBack = y > 90f;
                if (tile.Label != null) tile.Label.color = new Color(tile.Label.color.r, tile.Label.color.g, tile.Label.color.b, showBack ? 0f : 1f);
                if (tile.BackInfo != null) tile.BackInfo.color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, showBack ? 1f : 0f);
                yield return null;
            }

            // Flip back
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float y = Mathf.Lerp(180f, 360f, t);
                tile.Rect.localRotation = Quaternion.Euler(0f, y, 0f);
                bool showFront = y > 270f;
                if (tile.Label != null) tile.Label.color = new Color(tile.Label.color.r, tile.Label.color.g, tile.Label.color.b, showFront ? 1f : 0f);
                if (tile.BackInfo != null) tile.BackInfo.color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, showFront ? 0f : 1f);
                yield return null;
            }
            tile.Rect.localRotation = Quaternion.identity;
            tile.IsFlipping = false;
        }

        private IEnumerator ToggleAppList()
        {
            isAnimating = true;
            bool opening = !isAppListVisible;
            Vector2 fromGrid = tilesGrid.anchoredPosition;
            Vector2 toGrid = opening ? new Vector2(-phoneContainer.sizeDelta.x * 0.88f, homeTilesGridPos.y) : homeTilesGridPos;
            Vector2 fromList = appListPanel.anchoredPosition;
            Vector2 toList = opening ? Vector2.zero : new Vector2(phoneContainer.sizeDelta.x * 1.05f, 0f);
            float fromAlpha = appListPanelGroup.alpha;
            float toAlpha = opening ? 1f : 0f;
            float elapsed = 0f;
            const float duration = 0.38f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = EaseOutCubic(t);
                tilesGrid.anchoredPosition = Vector2.Lerp(fromGrid, toGrid, eased);
                appListPanel.anchoredPosition = Vector2.Lerp(fromList, toList, eased);
                appListPanelGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, eased);
                yield return null;
            }
            tilesGrid.anchoredPosition = toGrid;
            appListPanel.anchoredPosition = toList;
            appListPanelGroup.alpha = toAlpha;
            appListPanelGroup.interactable = opening;
            appListPanelGroup.blocksRaycasts = opening;
            isAppListVisible = opening;
            isAnimating = false;
        }

        private void AddTiltEvents(EventTrigger trigger, RectTransform rect)
        {
            if (trigger == null || rect == null)
            {
                return;
            }

            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(data =>
            {
                if (isAnimating || !isHomeVisible)
                {
                    return;
                }

                var ped = data as PointerEventData;
                if (ped == null)
                {
                    return;
                }

                Vector2 localPoint;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, ped.position, ped.pressEventCamera, out localPoint))
                {
                    return;
                }

                Rect r = rect.rect;
                float nx = Mathf.Clamp(localPoint.x / Mathf.Max(1f, r.width * 0.5f), -1f, 1f);
                float ny = Mathf.Clamp(localPoint.y / Mathf.Max(1f, r.height * 0.5f), -1f, 1f);
                rect.localScale = new Vector3(0.965f, 0.965f, 1f);
                rect.localRotation = Quaternion.Euler(-ny * 7.5f, nx * 7.5f, 0f);
            });
            trigger.triggers.Add(down);

            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ =>
            {
                if (isAnimating)
                {
                    return;
                }

                rect.localScale = Vector3.one;
                rect.localRotation = Quaternion.identity;
            });
            trigger.triggers.Add(up);

            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ =>
            {
                if (isAnimating)
                {
                    return;
                }

                rect.localScale = Vector3.one;
                rect.localRotation = Quaternion.identity;
            });
            trigger.triggers.Add(exit);
        }

        private IEnumerator OpenApp(MenuTarget target)
        {
            isAnimating = true;
            ResetAllTileVisualState();
            currentTarget = target;
            PopulateScreen(target);
            ShowLoader();

            var orderedTiles = tiles.OrderBy(t => t.DelaySeconds).ToList();
            for (int i = 0; i < orderedTiles.Count; i++)
            {
                StartCoroutine(AnimateTileOut(orderedTiles[i], orderedTiles[i].DelaySeconds));
            }

            yield return new WaitForSeconds(screenInDelay);
            yield return AnimateScreen(true);
            HideLoader();
            if (target == MenuTarget.JokerMode)
            {
                yield return AnimateHubItemsIn();
                StartHubMarquee();
            }

            isAnimating = false;
        }

        private IEnumerator CloseApp()
        {
            isAnimating = true;
            HideLoader();
            StopHubMarquee();
            HidePreview();
            CloseCardPackDetail();
            StartCoroutine(AnimateScreen(false));
            yield return new WaitForSeconds(ScreenOutTileReturnDelay);

            var orderedTiles = tiles.OrderBy(t => t.DelaySeconds).ToList();
            for (int i = 0; i < orderedTiles.Count; i++)
            {
                StartCoroutine(AnimateTileIn(orderedTiles[i], orderedTiles[i].DelaySeconds));
            }

            float maxDelay = orderedTiles.Count > 0 ? orderedTiles[orderedTiles.Count - 1].DelaySeconds : 0f;
            yield return new WaitForSeconds(maxDelay + tileInDuration + 0.05f);
            isAnimating = false;
        }

        private void ResetAllTileVisualState()
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                ResetTileVisualState(tiles[i]);
            }
        }

        private void ResetTileVisualState(TileItem tile)
        {
            if (tile == null || tile.Rect == null)
            {
                return;
            }

            tile.IsFlipping = false;
            tile.Rect.localScale = Vector3.one;
            SetTilePivotPreserveFrame(tile, tile.HomePivot);
            tile.Rect.localRotation = Quaternion.identity;
            tile.Rect.anchoredPosition = tile.HomePos;
            Vector3 p = tile.Rect.localPosition;
            tile.Rect.localPosition = new Vector3(p.x, p.y, 0f);
            if (tile.Label != null)
            {
                tile.Label.color = new Color(tile.Label.color.r, tile.Label.color.g, tile.Label.color.b, 1f);
            }
            if (tile.BackInfo != null)
            {
                tile.BackInfo.color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, 0f);
            }
        }

        private void PopulateScreen(MenuTarget target)
        {
            if (hubContent != null)
            {
                hubContent.gameObject.SetActive(false);
            }
            if (linkGamePanel != null) linkGamePanel.gameObject.SetActive(false);
            if (starGamePanel != null) starGamePanel.gameObject.SetActive(false);

            switch (target)
            {
                case MenuTarget.Settings:
                    appTitle.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    settingsPanel.gameObject.SetActive(true);
                    appActionButton.gameObject.SetActive(false);
                    ShowSettingsPage(SettingsPage.List);
                    break;
                case MenuTarget.CardPack:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "卡牌包";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    appActionButton.gameObject.SetActive(false);
                    if (cardPackPanel != null) cardPackPanel.gameObject.SetActive(true);
                    CloseCardPackDetail();
                    RefreshCardPackGrid();
                    break;
                case MenuTarget.LinkGame:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "连连看";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    appActionButton.gameObject.SetActive(false);
                    if (linkGamePanel != null) linkGamePanel.gameObject.SetActive(true);
                    StartLinkGame();
                    break;
                case MenuTarget.StarGame:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "消灭星星";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    appActionButton.gameObject.SetActive(false);
                    if (starGamePanel != null) starGamePanel.gameObject.SetActive(true);
                    StartStarGame();
                    break;
                default:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "小丑牌";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(true);
                    appActionButton.gameObject.SetActive(true);
                    appDescription.gameObject.SetActive(false);
                    if (hubContent != null) hubContent.gameObject.SetActive(true);
                    if (hubMainName != null) hubMainName.text = "小丑牌";
                    if (hubTitle != null) hubTitle.text = "玩法枢纽";
                    if (hubPanoramaBg != null) hubPanoramaBg.rectTransform.anchoredPosition = new Vector2(140f, 0f);
                    appActionLabel.text = "点击进入";
                    break;
            }

            for (int i = 0; i < hubListItems.Count; i++)
            {
                var rt = hubListItems[i].rectTransform;
                rt.anchoredPosition = new Vector2(0f, rt.anchoredPosition.y);
                hubListItems[i].color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, 0f);
            }
        }

        private void OnActionButton()
        {
            if (isAnimating)
            {
                return;
            }

            if (currentTarget == MenuTarget.JokerMode)
            {
                StartCoroutine(EnterGame());
                return;
            }

            if (currentTarget == MenuTarget.Settings)
            {
                StartCoroutine(CloseApp());
            }
        }

        private void ResizeGridCells(RectTransform panel, string gridName, int columns, float spacing, int rows)
        {
            var grid = panel.Find(gridName);
            if (grid == null)
            {
                return;
            }
            var layout = grid.GetComponent<GridLayoutGroup>();
            var rt = grid.GetComponent<RectTransform>();
            if (layout == null || rt == null)
            {
                return;
            }

            float width = rt.rect.width;
            float height = rt.rect.height;
            if (width < 1f || height < 1f)
            {
                return;
            }

            float cellW = (width - spacing * (columns - 1)) / columns;
            float cellH = (height - spacing * (rows - 1)) / rows;
            float cell = Mathf.Floor(Mathf.Min(cellW, cellH));
            layout.spacing = new Vector2(spacing, spacing);
            layout.cellSize = new Vector2(cell, cell);
        }

        private void ResizeCardPackGridCells()
        {
            if (cardPackGridLayout == null || cardPackGridViewport == null)
            {
                return;
            }

            float width = cardPackGridViewport.rect.width;
            if (width < 1f)
            {
                return;
            }

            float spacing = cardPackGridLayout.spacing.x;
            float cell = Mathf.Floor((width - spacing * 2f) / 3f);
            cell = Mathf.Max(86f, cell);
            cardPackGridLayout.padding = new RectOffset(2, 2, 2, 2);
            cardPackGridLayout.cellSize = new Vector2(cell, cell * 1.18f);
        }

        private void EnsureCardPacksLoaded()
        {
            if (cardPacksLoaded)
            {
                return;
            }

            cardPacksLoaded = true;
            cardPacks.Clear();
            filteredCardPacks.Clear();
            allCardImagePaths.Clear();
            EnsureCardPackMetadataLoaded();

            bool loadedFromManifest = TryLoadCardPacksFromManifest();
            if (!loadedFromManifest)
            {
                LoadCardPacksFromDirectory();
            }

            UpdateCardPackHint();
            if (allCardImagePaths.Count > 0)
            {
                var dedup = allCardImagePaths.Distinct().ToList();
                allCardImagePaths.Clear();
                allCardImagePaths.AddRange(dedup);
            }

            // iOS/部分运行环境下，Directory 枚举可能不可用，增加 Resources 兜底。
            if (cardPacks.Count == 0)
            {
                var textures = Resources.LoadAll<Texture2D>("CardCovers");
                if (textures != null && textures.Length > 0)
                {
                    var fallback = new CardPackEntry { Name = "CardCovers" };
                    for (int i = 0; i < textures.Length; i++)
                    {
                        string p = "CardCovers/" + textures[i].name;
                        fallback.Images.Add(p);
                        allCardImagePaths.Add(p);
                    }
                    fallback.CoverResourcePath = fallback.Images[0];
                    cardPacks.Add(fallback);
                }
            }

            RebuildFilteredCardPacks();
            UpdateCardPackHint();
        }

        private void EnsureCardPackMetadataLoaded()
        {
            if (cardPackMetadataLoaded)
            {
                return;
            }

            cardPackMetadataLoaded = true;
            cardPackMetadataByKey.Clear();
            cardPackMetadataRevision = 0;

            string json = PlayerPrefs.GetString(CardPackMetadataPrefsKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return;
            }

            var store = JsonUtility.FromJson<CardPackMetadataStore>(json);
            if (store == null)
            {
                return;
            }

            cardPackMetadataRevision = Mathf.Max(0, store.Revision);
            if (store.Items == null)
            {
                return;
            }

            foreach (var item in store.Items)
            {
                if (item == null || string.IsNullOrEmpty(item.Key))
                {
                    continue;
                }

                cardPackMetadataByKey[item.Key] = item;
            }
        }

        private void SaveCardPackMetadata()
        {
            var store = new CardPackMetadataStore
            {
                Revision = cardPackMetadataRevision,
                Items = cardPackMetadataByKey.Values
                    .Where(item => item != null && !IsCardPackMetadataDefault(item))
                    .OrderBy(item => item.Key, System.StringComparer.Ordinal)
                    .ToList()
            };

            PlayerPrefs.SetString(CardPackMetadataPrefsKey, JsonUtility.ToJson(store));
            PlayerPrefs.Save();
        }

        private static bool IsCardPackMetadataDefault(CardPackMetadata metadata)
        {
            return metadata == null
                || (!metadata.IsFavorite && !metadata.IsHidden && string.IsNullOrWhiteSpace(metadata.Alias));
        }

        private string GetCardPackKey(CardPackEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            return entry.Name + "|" + entry.CoverResourcePath;
        }

        private bool TryGetCardPackMetadata(CardPackEntry entry, out CardPackMetadata metadata)
        {
            metadata = null;
            string key = GetCardPackKey(entry);
            return !string.IsNullOrEmpty(key) && cardPackMetadataByKey.TryGetValue(key, out metadata);
        }

        private CardPackMetadata GetOrCreateCardPackMetadata(CardPackEntry entry)
        {
            string key = GetCardPackKey(entry);
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            if (!cardPackMetadataByKey.TryGetValue(key, out var metadata))
            {
                metadata = new CardPackMetadata { Key = key };
                cardPackMetadataByKey[key] = metadata;
            }

            return metadata;
        }

        private void TouchCardPackMetadata(CardPackMetadata metadata)
        {
            if (metadata == null)
            {
                return;
            }

            cardPackMetadataRevision++;
            metadata.UpdatedOrder = cardPackMetadataRevision;
        }

        private string GetCardPackDisplayName(CardPackEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            if (TryGetCardPackMetadata(entry, out var metadata) && !string.IsNullOrWhiteSpace(metadata.Alias))
            {
                return metadata.Alias.Trim();
            }

            return entry.Name;
        }

        private bool IsCardPackFavorite(CardPackEntry entry)
        {
            return TryGetCardPackMetadata(entry, out var metadata) && metadata.IsFavorite;
        }

        private bool IsCardPackHidden(CardPackEntry entry)
        {
            return TryGetCardPackMetadata(entry, out var metadata) && metadata.IsHidden;
        }

        private void RebuildFilteredCardPacks()
        {
            filteredCardPacks.Clear();

            IEnumerable<CardPackEntry> query = cardPacks;
            string keyword = (cardPackSearchQuery ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(entry =>
                    GetCardPackDisplayName(entry).IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0
                    || entry.Name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0);
            }

            switch (cardPackFilterMode)
            {
                case CardPackFilterMode.Favorites:
                    query = query.Where(IsCardPackFavorite).Where(entry => !IsCardPackHidden(entry));
                    break;
                case CardPackFilterMode.Hidden:
                    query = query.Where(IsCardPackHidden);
                    break;
                default:
                    query = query.Where(entry => !IsCardPackHidden(entry));
                    break;
            }

            switch (cardPackSortMode)
            {
                case CardPackSortMode.Count:
                    query = query.OrderByDescending(entry => entry.Images.Count)
                        .ThenBy(entry => GetCardPackDisplayName(entry), System.StringComparer.Ordinal);
                    break;
                case CardPackSortMode.Recent:
                    query = query.OrderByDescending(entry =>
                    {
                        CardPackMetadata metadata;
                        return TryGetCardPackMetadata(entry, out metadata) ? metadata.UpdatedOrder : -1;
                    })
                        .ThenBy(entry => GetCardPackDisplayName(entry), System.StringComparer.Ordinal);
                    break;
                default:
                    query = query.OrderBy(entry => GetCardPackDisplayName(entry), System.StringComparer.Ordinal);
                    break;
            }

            filteredCardPacks.AddRange(query);
        }

        private void UpdateCardPackToolbarLabels()
        {
            if (cardPackFilterButtonText != null)
            {
                switch (cardPackFilterMode)
                {
                    case CardPackFilterMode.Favorites:
                        cardPackFilterButtonText.text = "收藏";
                        break;
                    case CardPackFilterMode.Hidden:
                        cardPackFilterButtonText.text = "隐藏";
                        break;
                    default:
                        cardPackFilterButtonText.text = "全部";
                        break;
                }
            }

            if (cardPackSortButtonText != null)
            {
                switch (cardPackSortMode)
                {
                    case CardPackSortMode.Count:
                        cardPackSortButtonText.text = "张数";
                        break;
                    case CardPackSortMode.Recent:
                        cardPackSortButtonText.text = "最近";
                        break;
                    default:
                        cardPackSortButtonText.text = "名称";
                        break;
                }
            }

            if (cardPackResetQueryButtonText != null)
            {
                cardPackResetQueryButtonText.text = "清空";
            }
        }

        private void ClearCardPackQuery()
        {
            cardPackSearchQuery = string.Empty;
            cardPackFilterMode = CardPackFilterMode.All;
            cardPackSortMode = CardPackSortMode.Name;
            if (cardPackSearchInput != null)
            {
                cardPackSearchInput.SetTextWithoutNotify(string.Empty);
            }
            UpdateCardPackToolbarLabels();
            RefreshCardPackGrid();
        }

        private void UpdateCurrentCardPackActionState()
        {
            if (cardPackDetailAliasInput != null)
            {
                string alias = string.Empty;
                if (currentDetailPack != null)
                {
                    CardPackMetadata metadata;
                    if (TryGetCardPackMetadata(currentDetailPack, out metadata))
                    {
                        alias = metadata.Alias ?? string.Empty;
                    }
                }
                cardPackDetailAliasInput.SetTextWithoutNotify(alias);
            }

            if (cardPackDetailFavoriteButtonText != null)
            {
                cardPackDetailFavoriteButtonText.text = currentDetailPack != null && IsCardPackFavorite(currentDetailPack) ? "取消收藏" : "收藏";
            }

            if (cardPackDetailHideButtonText != null)
            {
                cardPackDetailHideButtonText.text = currentDetailPack != null && IsCardPackHidden(currentDetailPack) ? "取消隐藏" : "隐藏";
            }

            if (cardPackDetailResetButtonText != null)
            {
                cardPackDetailResetButtonText.text = "重置";
            }
        }

        private void SaveCurrentCardPackAlias()
        {
            if (currentDetailPack == null || cardPackDetailAliasInput == null)
            {
                return;
            }

            string alias = (cardPackDetailAliasInput.text ?? string.Empty).Trim();
            var metadata = GetOrCreateCardPackMetadata(currentDetailPack);
            if (metadata == null)
            {
                return;
            }

            metadata.Alias = alias;
            if (IsCardPackMetadataDefault(metadata))
            {
                cardPackMetadataByKey.Remove(metadata.Key);
            }
            else
            {
                TouchCardPackMetadata(metadata);
            }

            SaveCardPackMetadata();
            RefreshCurrentCardPackPresentation();
        }

        private void ToggleCurrentCardPackFavorite()
        {
            if (currentDetailPack == null)
            {
                return;
            }

            var metadata = GetOrCreateCardPackMetadata(currentDetailPack);
            if (metadata == null)
            {
                return;
            }

            metadata.IsFavorite = !metadata.IsFavorite;
            if (IsCardPackMetadataDefault(metadata))
            {
                cardPackMetadataByKey.Remove(metadata.Key);
            }
            else
            {
                TouchCardPackMetadata(metadata);
            }

            SaveCardPackMetadata();
            RefreshCurrentCardPackPresentation();
        }

        private void ToggleCurrentCardPackHidden()
        {
            if (currentDetailPack == null)
            {
                return;
            }

            var metadata = GetOrCreateCardPackMetadata(currentDetailPack);
            if (metadata == null)
            {
                return;
            }

            metadata.IsHidden = !metadata.IsHidden;
            if (IsCardPackMetadataDefault(metadata))
            {
                cardPackMetadataByKey.Remove(metadata.Key);
            }
            else
            {
                TouchCardPackMetadata(metadata);
            }

            SaveCardPackMetadata();
            RefreshCurrentCardPackPresentation();
        }

        private void ResetCurrentCardPackMetadata()
        {
            if (currentDetailPack == null)
            {
                return;
            }

            string key = GetCardPackKey(currentDetailPack);
            if (!string.IsNullOrEmpty(key))
            {
                cardPackMetadataByKey.Remove(key);
                SaveCardPackMetadata();
            }

            RefreshCurrentCardPackPresentation();
        }

        private void RefreshCurrentCardPackPresentation()
        {
            if (currentDetailPack != null && cardPackDetailTitle != null)
            {
                cardPackDetailTitle.text = GetCardPackDisplayName(currentDetailPack) + $" ({currentDetailPack.Images.Count})";
            }

            UpdateCurrentCardPackActionState();
            RefreshCardPackGrid();

            if (currentDetailPack == null)
            {
                return;
            }

            bool hidden = IsCardPackHidden(currentDetailPack);
            bool detailShouldClose =
                (hidden && cardPackFilterMode != CardPackFilterMode.Hidden)
                || (!hidden && cardPackFilterMode == CardPackFilterMode.Hidden);
            if (detailShouldClose)
            {
                CloseCardPackDetail();
            }
        }

        private void LoadCardPacksFromDirectory()
        {
            string root = Path.Combine(Application.dataPath, "Resources/CardCovers");
            if (!Directory.Exists(root))
            {
                return;
            }

            var dirs = Directory.GetDirectories(root, "*", SearchOption.TopDirectoryOnly).OrderBy(d => d).ToList();
            if (dirs.Count == 0)
            {
                dirs.Add(root);
            }

            foreach (string dir in dirs)
            {
                var files = Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories)
                    .Where(IsImageFile)
                    .OrderBy(f => f)
                    .ToList();
                if (files.Count == 0)
                {
                    continue;
                }

                var entry = new CardPackEntry { Name = Path.GetFileName(dir) };
                for (int i = 0; i < files.Count; i++)
                {
                    string resPath = ToResourcesPath(files[i]);
                    if (string.IsNullOrEmpty(resPath))
                    {
                        continue;
                    }

                    entry.Images.Add(resPath);
                    allCardImagePaths.Add(resPath);
                }

                FinalizeCardPackEntry(entry);
            }
        }

        private bool TryLoadCardPacksFromManifest()
        {
            var manifest = Resources.Load<TextAsset>(CardPacksManifestResourcePath);
            if (manifest == null || string.IsNullOrWhiteSpace(manifest.text))
            {
                return false;
            }

            var entriesByName = new Dictionary<string, CardPackEntry>();
            using (var reader = new StringReader(manifest.text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    int split = line.IndexOf('\t');
                    if (split <= 0 || split >= line.Length - 1)
                    {
                        continue;
                    }

                    string packName = line.Substring(0, split).Trim();
                    string resPath = line.Substring(split + 1).Trim();
                    if (string.IsNullOrEmpty(packName) || string.IsNullOrEmpty(resPath))
                    {
                        continue;
                    }

                    if (!entriesByName.TryGetValue(packName, out var entry))
                    {
                        entry = new CardPackEntry { Name = packName };
                        entriesByName.Add(packName, entry);
                    }

                    entry.Images.Add(resPath);
                    allCardImagePaths.Add(resPath);
                }
            }

            foreach (var entry in entriesByName.OrderBy(kv => kv.Key, System.StringComparer.Ordinal).Select(kv => kv.Value))
            {
                FinalizeCardPackEntry(entry);
            }

            return cardPacks.Count > 0;
        }

        private void FinalizeCardPackEntry(CardPackEntry entry)
        {
            if (entry == null || entry.Images.Count == 0)
            {
                return;
            }

            entry.CoverResourcePath = entry.Images[0];
            cardPacks.Add(entry);
        }

        private void RefreshCardPackGrid()
        {
            if (cardPackGridContent == null)
            {
                return;
            }

            for (int i = cardPackGridContent.childCount - 1; i >= 0; i--)
            {
                Destroy(cardPackGridContent.GetChild(i).gameObject);
            }
            cardPackGridLoadedCount = 0;
            cardPackGridLoading = false;
            cardPackSpriteLoadSuccessCount = 0;
            cardPackSpriteLoadFailCount = 0;
            cardPackLastRenderCostMs = 0f;
            cardPackLastRenderStartTime = Time.realtimeSinceStartup;
            if (cardPackGridScroll != null)
            {
                cardPackGridScroll.verticalNormalizedPosition = 1f;
            }

            EnsureCardPacksLoaded();
            RebuildFilteredCardPacks();
            if (cardPackHintText != null) cardPackHintText.gameObject.SetActive(true);
            UpdateCardPackHint();
            ResizeCardPackGridCells();

            int initial = Mathf.Min(CardPackInitialRenderCount, filteredCardPacks.Count);
            for (int i = 0; i < initial; i++)
            {
                CreateCardPackGridItem(i);
            }
            cardPackGridLoadedCount = initial;
            RebuildCardPackGridLayout(true);
            cardPackLastRenderCostMs = (Time.realtimeSinceStartup - cardPackLastRenderStartTime) * 1000f;
            UpdateCardPackHint();

            TryLoadNextCardPackGridPage(true);
            StartCoroutine(EnsureCardPackGridVisibleNextFrame());
        }

        private void TryLoadNextCardPackGridPage(bool force = false)
        {
            if (cardPackGridLoading || filteredCardPacks.Count == 0 || cardPackGridLoadedCount >= filteredCardPacks.Count)
            {
                return;
            }
            if (!force && Time.unscaledTime - cardPackLastGridLoadRequestTime < CardPackGridLoadDebounceSeconds)
            {
                return;
            }
            if (!force && cardPackGridScroll != null && cardPackGridScroll.verticalNormalizedPosition > 0.25f)
            {
                return;
            }
            cardPackLastGridLoadRequestTime = Time.unscaledTime;
            StartCoroutine(LoadCardPackGridPageCoroutine());
        }

        private IEnumerator EnsureCardPackGridVisibleNextFrame()
        {
            yield return null;
            ResizeCardPackGridCells();
            if (cardPackGridContent == null || filteredCardPacks.Count == 0 || cardPackGridContent.childCount > 0)
            {
                yield break;
            }

            int initial = Mathf.Min(CardPackInitialRenderCount, filteredCardPacks.Count);
            for (int i = 0; i < initial; i++)
            {
                CreateCardPackGridItem(i);
            }
            cardPackGridLoadedCount = initial;
            RebuildCardPackGridLayout(true);
            UpdateCardPackHint();
            TryLoadNextCardPackGridPage(true);
        }

        private IEnumerator LoadCardPackGridPageCoroutine()
        {
            cardPackGridLoading = true;
            int end = Mathf.Min(cardPackGridLoadedCount + CardPackGridPageSize, filteredCardPacks.Count);
            int batched = 0;
            for (int i = cardPackGridLoadedCount; i < end; i++)
            {
                CreateCardPackGridItem(i);
                batched++;
                if (batched % 6 == 0)
                {
                    RebuildCardPackGridLayout(false);
                    yield return null;
                }
            }
            cardPackGridLoadedCount = end;
            RebuildCardPackGridLayout(true);
            cardPackGridLoading = false;
            cardPackLastRenderCostMs = (Time.realtimeSinceStartup - cardPackLastRenderStartTime) * 1000f;
            UpdateCardPackHint();
        }

        private void CreateCardPackGridItem(int index)
        {
            if (index < 0 || index >= filteredCardPacks.Count)
            {
                return;
            }

            int idx = index;
            var pack = filteredCardPacks[index];
            var item = new GameObject("Pack" + index, typeof(RectTransform), typeof(Image), typeof(Button));
            item.transform.SetParent(cardPackGridContent, false);
            var img = item.GetComponent<Image>();
            img.color = IsCardPackFavorite(pack) ? new Color(0.30f, 0.22f, 0.05f, 1f) : new Color(0.18f, 0.18f, 0.18f, 1f);
            var outline = item.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.12f);
            outline.effectDistance = new Vector2(1f, -1f);
            var btn = item.GetComponent<Button>();
            btn.targetGraphic = img;

            var cover = CreateImage("Cover", item.transform, Color.white);
            var coverRt = cover.rectTransform;
            coverRt.anchorMin = new Vector2(0f, 0f);
            coverRt.anchorMax = new Vector2(1f, 1f);
            coverRt.offsetMin = new Vector2(0f, 28f);
            coverRt.offsetMax = new Vector2(0f, 0f);
            cover.preserveAspect = true;
            cover.sprite = GetCardSprite(pack.CoverResourcePath);
            cover.GetComponent<RectTransform>().SetAsFirstSibling();
            if (cover.sprite == null)
            {
                var placeholder = CreateText("Placeholder", item.transform, "封面缺失\n点击重试", 18, TextAnchor.MiddleCenter);
                placeholder.rectTransform.anchorMin = new Vector2(0f, 0f);
                placeholder.rectTransform.anchorMax = new Vector2(1f, 1f);
                placeholder.rectTransform.offsetMin = new Vector2(8f, 34f);
                placeholder.rectTransform.offsetMax = new Vector2(-8f, -8f);
                placeholder.color = new Color(1f, 1f, 1f, 0.78f);
                RegisterText(placeholder);
            }
            btn.onClick.AddListener(() => OnCardPackGridItemClick(idx, cover));

            string title = GetCardPackDisplayName(pack);
            if (IsCardPackFavorite(pack))
            {
                title = "★ " + title;
            }

            var name = CreateText("Name", item.transform, title, 20, TextAnchor.MiddleLeft);
            name.rectTransform.anchorMin = new Vector2(0f, 0f);
            name.rectTransform.anchorMax = new Vector2(1f, 0f);
            name.rectTransform.pivot = new Vector2(0f, 0f);
            name.rectTransform.anchoredPosition = new Vector2(6f, 4f);
            name.rectTransform.sizeDelta = new Vector2(-12f, 24f);
            name.horizontalOverflow = HorizontalWrapMode.Wrap;
            RegisterText(name);
        }

        private void OnCardPackGridItemClick(int index, Image cover)
        {
            if (index < 0 || index >= filteredCardPacks.Count)
            {
                return;
            }

            var pack = filteredCardPacks[index];

            if (cover != null && cover.sprite == null)
            {
                cover.sprite = GetCardSprite(pack.CoverResourcePath);
                UpdateCardPackHint();
            }

            OpenCardPackDetail(pack);
        }

        private void OpenCardPackDetail(CardPackEntry pack)
        {
            if (pack == null || cardPackDetailPanel == null || cardPackDetailViewport == null || cardPackDetailContent == null)
            {
                return;
            }

            HidePreview();
            currentDetailPack = pack;
            if (cardPackGridScroll != null)
            {
                cardPackGridSavedNormalizedPos = cardPackGridScroll.verticalNormalizedPosition;
            }
            cardPackDetailLoadedCount = 0;
            cardPackDetailLoading = false;
            cardPackDetailPanel.gameObject.SetActive(true);
            if (cardPackDetailEdgeBounceCoroutine != null)
            {
                StopCoroutine(cardPackDetailEdgeBounceCoroutine);
                cardPackDetailEdgeBounceCoroutine = null;
            }
            if (cardPackDetailTitle != null) cardPackDetailTitle.text = GetCardPackDisplayName(pack) + $" ({pack.Images.Count})";
            UpdateCurrentCardPackActionState();

            for (int i = cardPackDetailContent.childCount - 1; i >= 0; i--)
            {
                Destroy(cardPackDetailContent.GetChild(i).gameObject);
            }

            float pageW = Mathf.Max(220f, cardPackDetailViewport.rect.width);
            float pageH = Mathf.Max(220f, cardPackDetailViewport.rect.height);
            cardPackDetailContent.sizeDelta = new Vector2(pack.Images.Count * pageW, pageH);
            cardPackDetailContent.anchoredPosition = Vector2.zero;
            if (cardPackDetailScroll != null)
            {
                cardPackDetailScroll.horizontalNormalizedPosition = 0f;
            }
            TryLoadNextCardPackDetailPage(true);
            TryLoadNextCardPackDetailPage(true);
            UpdateCardPackDetailPageInfo();
            SnapCardPackDetailToNearestPage();
        }

        private void TryLoadNextCardPackDetailPage(bool force = false)
        {
            if (currentDetailPack == null || !cardPackDetailPanel.gameObject.activeSelf || cardPackDetailLoading)
            {
                return;
            }
            if (cardPackDetailLoadedCount >= currentDetailPack.Images.Count)
            {
                return;
            }
            if (!force && cardPackDetailScroll != null && cardPackDetailScroll.horizontalNormalizedPosition < 0.82f)
            {
                return;
            }
            StartCoroutine(LoadCardPackDetailPageCoroutine());
        }

        private void SnapCardPackDetailToNearestPage()
        {
            if (cardPackDetailScroll == null || currentDetailPack == null || currentDetailPack.Images.Count <= 0 || cardPackDetailDragging)
            {
                return;
            }

            int targetIndex = GetCurrentCardPackDetailPageIndex();
            JumpToCardPackDetailPage(targetIndex);
        }

        private int GetCurrentCardPackDetailPageIndex()
        {
            if (cardPackDetailScroll == null || currentDetailPack == null || currentDetailPack.Images.Count <= 1)
            {
                return 0;
            }

            float raw = cardPackDetailScroll.horizontalNormalizedPosition * (currentDetailPack.Images.Count - 1);
            return Mathf.Clamp(Mathf.RoundToInt(raw), 0, currentDetailPack.Images.Count - 1);
        }

        private IEnumerator AnimateCardPackDetailSnap(int targetIndex)
        {
            if (cardPackDetailScroll == null || currentDetailPack == null)
            {
                yield break;
            }

            float from = cardPackDetailScroll.horizontalNormalizedPosition;
            float to = currentDetailPack.Images.Count <= 1 ? 0f : (float)targetIndex / (currentDetailPack.Images.Count - 1);
            float elapsed = 0f;
            const float duration = 0.26f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                cardPackDetailScroll.horizontalNormalizedPosition = Mathf.Lerp(from, to, EaseWpTurnstile(t));
                UpdateCardPackDetailPageInfo();
                yield return null;
            }
            cardPackDetailScroll.horizontalNormalizedPosition = to;
            UpdateCardPackDetailPageInfo();
            cardPackDetailSnapCoroutine = null;
        }

        private void ChangeCardPackDetailPage(int delta)
        {
            if (delta == 0 || currentDetailPack == null || cardPackDetailScroll == null || cardPackDetailDragging)
            {
                return;
            }
            if (previewOverlay != null && previewOverlay.gameObject.activeSelf)
            {
                return;
            }

            int currentIndex = GetCurrentCardPackDetailPageIndex();
            int targetIndex = Mathf.Clamp(currentIndex + delta, 0, currentDetailPack.Images.Count - 1);
            if (targetIndex == currentIndex)
            {
                PlayCardPackDetailEdgeBounce(delta);
                return;
            }

            JumpToCardPackDetailPage(targetIndex);
        }

        private void JumpToCardPackDetailPage(int targetIndex)
        {
            if (currentDetailPack == null || cardPackDetailScroll == null || currentDetailPack.Images.Count <= 0)
            {
                return;
            }

            targetIndex = Mathf.Clamp(targetIndex, 0, currentDetailPack.Images.Count - 1);
            if (cardPackDetailSnapCoroutine != null)
            {
                StopCoroutine(cardPackDetailSnapCoroutine);
                cardPackDetailSnapCoroutine = null;
            }
            if (cardPackDetailEdgeBounceCoroutine != null)
            {
                StopCoroutine(cardPackDetailEdgeBounceCoroutine);
                cardPackDetailEdgeBounceCoroutine = null;
            }
            if (targetIndex >= cardPackDetailLoadedCount - 2)
            {
                TryLoadNextCardPackDetailPage(true);
            }
            cardPackDetailSnapCoroutine = StartCoroutine(AnimateCardPackDetailSnap(targetIndex));
        }

        private void PlayCardPackDetailEdgeBounce(int direction)
        {
            if (cardPackDetailContent == null)
            {
                return;
            }
            if (cardPackDetailEdgeBounceCoroutine != null)
            {
                StopCoroutine(cardPackDetailEdgeBounceCoroutine);
            }
            cardPackDetailEdgeBounceCoroutine = StartCoroutine(AnimateCardPackDetailEdgeBounce(direction));
        }

        private IEnumerator AnimateCardPackDetailEdgeBounce(int direction)
        {
            if (cardPackDetailContent == null)
            {
                yield break;
            }

            Vector2 origin = cardPackDetailContent.anchoredPosition;
            Vector2 overshoot = origin + new Vector2(direction < 0 ? 28f : -28f, 0f);
            float elapsed = 0f;
            const float duration = 0.18f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float curve = t < 0.5f ? EaseWpTurnstile(t * 2f) : 1f - EaseWpTurnstile((t - 0.5f) * 2f);
                cardPackDetailContent.anchoredPosition = Vector2.LerpUnclamped(origin, overshoot, curve);
                yield return null;
            }
            cardPackDetailContent.anchoredPosition = origin;
            cardPackDetailEdgeBounceCoroutine = null;
        }

        private IEnumerator LoadCardPackDetailPageCoroutine()
        {
            cardPackDetailLoading = true;
            float pageW = Mathf.Max(220f, cardPackDetailViewport.rect.width);
            float pageH = Mathf.Max(220f, cardPackDetailViewport.rect.height);
            int end = Mathf.Min(cardPackDetailLoadedCount + CardPackDetailPageSize, currentDetailPack.Images.Count);
            for (int i = cardPackDetailLoadedCount; i < end; i++)
            {
                int previewIndex = i;
                var page = CreateRect("Page" + i, cardPackDetailContent);
                page.anchorMin = new Vector2(0f, 0.5f);
                page.anchorMax = new Vector2(0f, 0.5f);
                page.pivot = new Vector2(0f, 0.5f);
                page.sizeDelta = new Vector2(pageW, pageH);
                page.anchoredPosition = new Vector2(i * pageW, 0f);

                var image = CreateImage("Image", page, Color.white);
                Stretch(image.rectTransform);
                image.preserveAspect = true;
                image.sprite = GetCardSprite(currentDetailPack.Images[i]);

                var trigger = page.gameObject.AddComponent<EventTrigger>();
                Coroutine pressCoroutine = null;
                bool suppressClick = false;
                var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
                down.callback.AddListener(_ =>
                {
                    if (pressCoroutine != null)
                    {
                        StopCoroutine(pressCoroutine);
                    }
                    pressCoroutine = StartCoroutine(LongPressPreviewCoroutine(() =>
                    {
                        if (image.sprite != null)
                        {
                            ShowCardPackPreview(previewIndex);
                            suppressClick = true;
                        }
                    }));
                });
                trigger.triggers.Add(down);
                var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
                up.callback.AddListener(_ =>
                {
                    if (pressCoroutine != null)
                    {
                        StopCoroutine(pressCoroutine);
                        pressCoroutine = null;
                    }
                });
                trigger.triggers.Add(up);
                var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                exit.callback.AddListener(_ =>
                {
                    if (pressCoroutine != null)
                    {
                        StopCoroutine(pressCoroutine);
                        pressCoroutine = null;
                    }
                });
                trigger.triggers.Add(exit);
                var click = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
                click.callback.AddListener(_ =>
                {
                    if (suppressClick)
                    {
                        suppressClick = false;
                        return;
                    }
                    ShowCardPackPreview(previewIndex);
                });
                trigger.triggers.Add(click);

                if ((i - cardPackDetailLoadedCount) % 4 == 3)
                {
                    yield return null;
                }
            }
            cardPackDetailLoadedCount = end;
            cardPackDetailLoading = false;
        }

        private void CloseCardPackDetail()
        {
            if (cardPackDetailPanel == null || !cardPackDetailPanel.gameObject.activeSelf)
            {
                return;
            }
            HidePreview();
            if (cardPackDetailSnapCoroutine != null)
            {
                StopCoroutine(cardPackDetailSnapCoroutine);
                cardPackDetailSnapCoroutine = null;
            }
            if (cardPackDetailEdgeBounceCoroutine != null)
            {
                StopCoroutine(cardPackDetailEdgeBounceCoroutine);
                cardPackDetailEdgeBounceCoroutine = null;
            }
            cardPackDetailDragging = false;
            currentDetailPack = null;
            cardPackDetailLoadedCount = 0;
            cardPackDetailLoading = false;
            cardPackDetailPanel.gameObject.SetActive(false);
            UpdateCurrentCardPackActionState();
            if (cardPackGridScroll != null)
            {
                cardPackGridScroll.verticalNormalizedPosition = cardPackGridSavedNormalizedPos;
            }
            for (int i = cardPackDetailContent.childCount - 1; i >= 0; i--)
            {
                Destroy(cardPackDetailContent.GetChild(i).gameObject);
            }
        }

        private static bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".webp" || ext == ".tga";
        }

        private static string ToResourcesPath(string fullPath)
        {
            string p = fullPath.Replace('\\', '/');
            int idx = p.IndexOf("/Resources/", System.StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
            {
                return null;
            }
            string rel = p.Substring(idx + "/Resources/".Length);
            int dot = rel.LastIndexOf('.');
            if (dot > 0)
            {
                rel = rel.Substring(0, dot);
            }
            return rel;
        }

        private void StartLinkGame()
        {
            EnsureCardPacksLoaded();
            linkBoard = new int[linkRows, linkCols];
            List<int> values = new List<int>();
            int pairs = linkRows * linkCols / 2;
            for (int i = 0; i < pairs; i++)
            {
                int v = i % 12;
                values.Add(v);
                values.Add(v);
            }
            for (int i = values.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = values[i];
                values[i] = values[j];
                values[j] = tmp;
            }

            int k = 0;
            for (int r = 0; r < linkRows; r++)
            {
                for (int c = 0; c < linkCols; c++)
                {
                    linkBoard[r, c] = values[k++];
                }
            }

            linkTypeImagePaths.Clear();
            for (int t = 0; t < 12; t++)
            {
                if (allCardImagePaths.Count > 0)
                {
                    linkTypeImagePaths[t] = allCardImagePaths[Random.Range(0, allCardImagePaths.Count)];
                }
            }

            linkScore = 0;
            selectedLinkIndex = -1;
            if (linkStatusText != null) linkStatusText.text = "点击两个相同图案进行消除";
            UpdateLinkBoardUI();
        }

        private void HandleLinkCellClick(int idx)
        {
            if (idx >= 0 && idx < linkSuppressClick.Count && linkSuppressClick[idx])
            {
                linkSuppressClick[idx] = false;
                return;
            }
            OnLinkCellClicked(idx);
        }

        private void OnLinkCellClicked(int idx)
        {
            if (linkBoard == null)
            {
                return;
            }
            int r = idx / linkCols;
            int c = idx % linkCols;
            if (linkBoard[r, c] < 0)
            {
                return;
            }

            if (selectedLinkIndex < 0)
            {
                selectedLinkIndex = idx;
                UpdateLinkBoardUI();
                return;
            }

            if (selectedLinkIndex == idx)
            {
                selectedLinkIndex = -1;
                UpdateLinkBoardUI();
                return;
            }

            int r1 = selectedLinkIndex / linkCols;
            int c1 = selectedLinkIndex % linkCols;
            bool matched = linkBoard[r1, c1] == linkBoard[r, c] && CanLinkConnect(r1, c1, r, c);
            if (matched)
            {
                linkBoard[r1, c1] = -1;
                linkBoard[r, c] = -1;
                linkScore += 10;
                if (linkStatusText != null) linkStatusText.text = "消除成功";
                if (IsLinkCleared() && linkStatusText != null)
                {
                    linkStatusText.text = "通关! 点击重新开始";
                }
            }
            else if (linkStatusText != null)
            {
                linkStatusText.text = "无法连接，换一对试试";
            }

            selectedLinkIndex = -1;
            UpdateLinkBoardUI();
        }

        private bool IsLinkCleared()
        {
            for (int r = 0; r < linkRows; r++)
            {
                for (int c = 0; c < linkCols; c++)
                {
                    if (linkBoard[r, c] >= 0) return false;
                }
            }
            return true;
        }

        private bool CanLinkConnect(int r1, int c1, int r2, int c2)
        {
            int exRows = linkRows + 2;
            int exCols = linkCols + 2;
            bool[,] occupied = new bool[exRows, exCols];
            for (int r = 0; r < linkRows; r++)
            {
                for (int c = 0; c < linkCols; c++)
                {
                    occupied[r + 1, c + 1] = linkBoard[r, c] >= 0;
                }
            }

            int aR = r1 + 1;
            int aC = c1 + 1;
            int bR = r2 + 1;
            int bC = c2 + 1;
            occupied[aR, aC] = false;
            occupied[bR, bC] = false;

            if (ClearLine(occupied, aR, aC, bR, bC)) return true;
            if (!occupied[aR, bC] && ClearLine(occupied, aR, aC, aR, bC) && ClearLine(occupied, aR, bC, bR, bC)) return true;
            if (!occupied[bR, aC] && ClearLine(occupied, aR, aC, bR, aC) && ClearLine(occupied, bR, aC, bR, bC)) return true;

            for (int row = 0; row < exRows; row++)
            {
                if (!occupied[row, aC] && !occupied[row, bC]
                    && ClearLine(occupied, aR, aC, row, aC)
                    && ClearLine(occupied, row, aC, row, bC)
                    && ClearLine(occupied, row, bC, bR, bC))
                {
                    return true;
                }
            }
            for (int col = 0; col < exCols; col++)
            {
                if (!occupied[aR, col] && !occupied[bR, col]
                    && ClearLine(occupied, aR, aC, aR, col)
                    && ClearLine(occupied, aR, col, bR, col)
                    && ClearLine(occupied, bR, col, bR, bC))
                {
                    return true;
                }
            }
            return false;
        }

        private bool ClearLine(bool[,] occupied, int r1, int c1, int r2, int c2)
        {
            if (r1 == r2)
            {
                int s = Mathf.Min(c1, c2) + 1;
                int e = Mathf.Max(c1, c2) - 1;
                for (int c = s; c <= e; c++)
                {
                    if (occupied[r1, c]) return false;
                }
                return true;
            }
            if (c1 == c2)
            {
                int s = Mathf.Min(r1, r2) + 1;
                int e = Mathf.Max(r1, r2) - 1;
                for (int r = s; r <= e; r++)
                {
                    if (occupied[r, c1]) return false;
                }
                return true;
            }
            return false;
        }

        private void UpdateLinkBoardUI()
        {
            Color[] palette =
            {
                new Color(0.96f, 0.38f, 0.38f), new Color(0.96f, 0.60f, 0.22f), new Color(0.95f, 0.83f, 0.25f),
                new Color(0.38f, 0.78f, 0.31f), new Color(0.18f, 0.72f, 0.66f), new Color(0.24f, 0.64f, 0.90f),
                new Color(0.34f, 0.48f, 0.94f), new Color(0.62f, 0.43f, 0.94f), new Color(0.88f, 0.39f, 0.90f),
                new Color(0.95f, 0.25f, 0.60f), new Color(0.68f, 0.49f, 0.34f), new Color(0.56f, 0.63f, 0.70f)
            };
            string[] glyph = { "◆", "●", "■", "▲", "★", "✿", "☀", "☘", "♠", "♥", "♣", "♦" };

            for (int i = 0; i < linkCellButtons.Count; i++)
            {
                int r = i / linkCols;
                int c = i % linkCols;
                int v = linkBoard[r, c];
                bool active = v >= 0;
                linkCellButtons[i].interactable = active;
                var sprite = active && linkTypeImagePaths.TryGetValue(v, out var path) ? GetCardSprite(path) : null;
                if (sprite != null)
                {
                    linkCellImages[i].sprite = sprite;
                    linkCellImages[i].color = active ? Color.white : new Color(1f, 1f, 1f, 0.08f);
                    linkCellImages[i].preserveAspect = true;
                    linkCellLabels[i].text = "";
                }
                else
                {
                    linkCellImages[i].sprite = null;
                    linkCellImages[i].color = active ? palette[v % palette.Length] : new Color(1f, 1f, 1f, 0.08f);
                    linkCellLabels[i].text = active ? glyph[v % glyph.Length] : "";
                    linkCellLabels[i].color = Color.white;
                }
                if (i == selectedLinkIndex && active)
                {
                    linkCellImages[i].color = Color.Lerp(linkCellImages[i].color, Color.white, 0.35f);
                }
            }

            if (linkScoreText != null) linkScoreText.text = "分数: " + linkScore;
        }

        private void StartStarGame()
        {
            EnsureCardPacksLoaded();
            starBoard = new int[starRows, starCols];
            for (int r = 0; r < starRows; r++)
            {
                for (int c = 0; c < starCols; c++)
                {
                    starBoard[r, c] = Random.Range(0, 5);
                }
            }
            starTypeImagePaths.Clear();
            for (int t = 0; t < 5; t++)
            {
                if (allCardImagePaths.Count > 0)
                {
                    starTypeImagePaths[t] = allCardImagePaths[Random.Range(0, allCardImagePaths.Count)];
                }
            }
            starScore = 0;
            if (starStatusText != null) starStatusText.text = "点击相邻同色星星进行消除";
            UpdateStarBoardUI();
        }

        private void HandleStarCellClick(int idx)
        {
            if (idx >= 0 && idx < starSuppressClick.Count && starSuppressClick[idx])
            {
                starSuppressClick[idx] = false;
                return;
            }
            OnStarCellClicked(idx);
        }

        private void OnStarCellClicked(int idx)
        {
            if (starBoard == null)
            {
                return;
            }
            int r = idx / starCols;
            int c = idx % starCols;
            int color = starBoard[r, c];
            if (color < 0)
            {
                return;
            }

            List<Vector2Int> group = CollectStarGroup(r, c, color);
            if (group.Count < 2)
            {
                if (starStatusText != null) starStatusText.text = "至少连接 2 个同色星星";
                return;
            }

            for (int i = 0; i < group.Count; i++)
            {
                starBoard[group[i].x, group[i].y] = -1;
            }
            starScore += group.Count * group.Count * 5;
            CollapseStarBoard();
            if (starStatusText != null) starStatusText.text = "消除 " + group.Count + " 个";
            if (!HasStarMove())
            {
                if (starStatusText != null) starStatusText.text = IsStarCleared() ? "清空成功! 点击重新开始" : "无可消除组合，点击重新开始";
            }
            UpdateStarBoardUI();
        }

        private List<Vector2Int> CollectStarGroup(int sr, int sc, int color)
        {
            bool[,] visited = new bool[starRows, starCols];
            Queue<Vector2Int> q = new Queue<Vector2Int>();
            List<Vector2Int> result = new List<Vector2Int>();
            q.Enqueue(new Vector2Int(sr, sc));
            visited[sr, sc] = true;
            int[] dr = { 1, -1, 0, 0 };
            int[] dc = { 0, 0, 1, -1 };
            while (q.Count > 0)
            {
                var p = q.Dequeue();
                result.Add(p);
                for (int i = 0; i < 4; i++)
                {
                    int nr = p.x + dr[i];
                    int nc = p.y + dc[i];
                    if (nr < 0 || nr >= starRows || nc < 0 || nc >= starCols) continue;
                    if (visited[nr, nc] || starBoard[nr, nc] != color) continue;
                    visited[nr, nc] = true;
                    q.Enqueue(new Vector2Int(nr, nc));
                }
            }
            return result;
        }

        private void CollapseStarBoard()
        {
            for (int c = 0; c < starCols; c++)
            {
                int write = starRows - 1;
                for (int r = starRows - 1; r >= 0; r--)
                {
                    if (starBoard[r, c] >= 0)
                    {
                        starBoard[write, c] = starBoard[r, c];
                        if (write != r) starBoard[r, c] = -1;
                        write--;
                    }
                }
                for (int r = write; r >= 0; r--) starBoard[r, c] = -1;
            }

            int writeCol = 0;
            for (int c = 0; c < starCols; c++)
            {
                bool empty = true;
                for (int r = 0; r < starRows; r++)
                {
                    if (starBoard[r, c] >= 0) { empty = false; break; }
                }
                if (!empty)
                {
                    if (writeCol != c)
                    {
                        for (int r = 0; r < starRows; r++)
                        {
                            starBoard[r, writeCol] = starBoard[r, c];
                            starBoard[r, c] = -1;
                        }
                    }
                    writeCol++;
                }
            }
        }

        private bool HasStarMove()
        {
            for (int r = 0; r < starRows; r++)
            {
                for (int c = 0; c < starCols; c++)
                {
                    if (starBoard[r, c] < 0) continue;
                    if (r + 1 < starRows && starBoard[r + 1, c] == starBoard[r, c]) return true;
                    if (c + 1 < starCols && starBoard[r, c + 1] == starBoard[r, c]) return true;
                }
            }
            return false;
        }

        private bool IsStarCleared()
        {
            for (int r = 0; r < starRows; r++)
            {
                for (int c = 0; c < starCols; c++)
                {
                    if (starBoard[r, c] >= 0) return false;
                }
            }
            return true;
        }

        private void UpdateStarBoardUI()
        {
            Color[] colors =
            {
                new Color(0.94f, 0.30f, 0.35f), new Color(0.93f, 0.77f, 0.23f), new Color(0.29f, 0.79f, 0.35f),
                new Color(0.22f, 0.62f, 0.94f), new Color(0.73f, 0.40f, 0.90f)
            };

            for (int i = 0; i < starCellButtons.Count; i++)
            {
                int r = i / starCols;
                int c = i % starCols;
                int v = starBoard[r, c];
                bool active = v >= 0;
                starCellButtons[i].interactable = active;
                var sprite = active && starTypeImagePaths.TryGetValue(v, out var path) ? GetCardSprite(path) : null;
                if (sprite != null)
                {
                    starCellImages[i].sprite = sprite;
                    starCellImages[i].color = active ? Color.white : new Color(1f, 1f, 1f, 0.08f);
                    starCellImages[i].preserveAspect = true;
                }
                else
                {
                    starCellImages[i].sprite = null;
                    starCellImages[i].color = active ? colors[v % colors.Length] : new Color(1f, 1f, 1f, 0.08f);
                }
            }

            if (starScoreText != null) starScoreText.text = "分数: " + starScore;
        }

        private Sprite GetLinkCellSprite(int idx)
        {
            if (linkBoard == null || idx < 0 || idx >= linkRows * linkCols)
            {
                return null;
            }
            int r = idx / linkCols;
            int c = idx % linkCols;
            int v = linkBoard[r, c];
            if (v < 0 || !linkTypeImagePaths.TryGetValue(v, out var path))
            {
                return null;
            }
            return GetCardSprite(path);
        }

        private Sprite GetStarCellSprite(int idx)
        {
            if (starBoard == null || idx < 0 || idx >= starRows * starCols)
            {
                return null;
            }
            int r = idx / starCols;
            int c = idx % starCols;
            int v = starBoard[r, c];
            if (v < 0 || !starTypeImagePaths.TryGetValue(v, out var path))
            {
                return null;
            }
            return GetCardSprite(path);
        }

        private Sprite GetCardSprite(string resPath)
        {
            if (string.IsNullOrEmpty(resPath))
            {
                return null;
            }
            if (spriteCache.TryGetValue(resPath, out var cached) && cached != null)
            {
                return cached;
            }
            var tex = Resources.Load<Texture2D>(resPath);
            if (tex == null)
            {
                cardPackSpriteLoadFailCount++;
                return null;
            }
            var sp = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            cardPackSpriteLoadSuccessCount++;
            spriteCache[resPath] = sp;
            spriteCacheOrder.Enqueue(resPath);
            while (spriteCacheOrder.Count > SpriteCacheLimit)
            {
                string oldest = spriteCacheOrder.Dequeue();
                if (oldest != resPath)
                {
                    spriteCache.Remove(oldest);
                }
            }
            return sp;
        }

        private void UpdateCardPackHint()
        {
            if (cardPackHintText == null)
            {
                return;
            }

            int total = cardPacks.Count;
            int visible = filteredCardPacks.Count;
            int favorites = cardPacks.Count(IsCardPackFavorite);
            int hidden = cardPacks.Count(IsCardPackHidden);

            if (total <= 0)
            {
                cardPackHintText.text = "未找到可用卡牌包";
                return;
            }

            int rendered = cardPackGridContent != null ? cardPackGridContent.childCount : 0;
            cardPackHintText.text =
                $"总 {total} | 当前 {visible} | 收藏 {favorites} | 隐藏 {hidden} | 已渲染 {rendered} | 命中 {cardPackSpriteLoadSuccessCount} 失败 {cardPackSpriteLoadFailCount}";
        }

        private void RebuildCardPackGridLayout(bool immediate)
        {
            if (cardPackGridContent == null)
            {
                return;
            }

            if (immediate)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(cardPackGridContent);
                return;
            }

            LayoutRebuilder.MarkLayoutForRebuild(cardPackGridContent);
        }

        private void UpdateCardPackDetailPageInfo()
        {
            if (cardPackDetailPageText == null || currentDetailPack == null || cardPackDetailViewport == null || cardPackDetailScroll == null)
            {
                return;
            }

            int total = Mathf.Max(1, currentDetailPack.Images.Count);
            int current = Mathf.Clamp(
                Mathf.RoundToInt(cardPackDetailScroll.horizontalNormalizedPosition * Mathf.Max(0, total - 1)) + 1,
                1,
                total);
            cardPackDetailPageText.text = $"{current}/{total}";
        }

        private void OnLowMemory()
        {
            // Keep only visible UI and release cached sprites to avoid iOS memory pressure black screen.
            spriteCache.Clear();
            spriteCacheOrder.Clear();
            Resources.UnloadUnusedAssets();
            UpdateCardPackHint();
        }

        private IEnumerator LongPressPreviewCoroutine(System.Action onLongPress)
        {
            yield return new WaitForSecondsRealtime(LongPressDuration);
            onLongPress?.Invoke();
        }

        private IEnumerator EnterGame()
        {
            isAnimating = true;
            yield return AnimateScreen(false);
            overlayGroup.alpha = 0f;
            isHomeVisible = false;
            overlayGroup.interactable = false;
            overlayGroup.blocksRaycasts = false;
            SetGameplayActive(true);
            isAnimating = false;
        }

        private void CacheGameplayObjects()
        {
            gameplayRoots.Clear();
            gameplayBehaviours.Clear();

            var canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                foreach (Transform child in canvas.transform)
                {
                    if (child.name.StartsWith("Card Group"))
                    {
                        gameplayRoots.Add(child.gameObject);
                    }
                }

                var floatController = canvas.GetComponent<UIFloatController>();
                if (floatController != null)
                {
                    gameplayBehaviours.Add(floatController);
                }
            }

            // Keep deterministic order: Card Group 1/2/3.
            gameplayRoots.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        }

        private void SetGameplayActive(bool active)
        {
            foreach (var root in gameplayRoots.Where(root => root != null))
            {
                root.SetActive(active);
            }

            foreach (var behaviour in gameplayBehaviours.Where(behaviour => behaviour != null))
            {
                behaviour.enabled = active;
            }
        }

        private IEnumerator AnimateTileOut(TileItem tile, float delay)
        {
            yield return new WaitForSeconds(delay);
            SetTilePivotPreserveFrame(tile, tile.TurnstilePivot);

            float elapsed = 0f;
            while (elapsed < tileAnimDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / tileAnimDuration);
                float eased = EaseWpTurnstile(t);
                float rot = Mathf.Lerp(0f, 90f, eased);
                float depthZ = Mathf.Lerp(0f, -600f, eased);
                tile.Rect.localRotation = Quaternion.Euler(0f, rot, 0f);
                tile.Rect.anchoredPosition = tile.TurnstileHomePos;
                Vector3 p = tile.Rect.localPosition;
                tile.Rect.localPosition = new Vector3(p.x, p.y, depthZ);
                tile.Group.alpha = Mathf.Lerp(1f, 0f, eased);
                yield return null;
            }

            tile.Rect.localRotation = Quaternion.Euler(0f, 90f, 0f);
            tile.Rect.anchoredPosition = tile.TurnstileHomePos;
            Vector3 finalPos = tile.Rect.localPosition;
            tile.Rect.localPosition = new Vector3(finalPos.x, finalPos.y, -600f);
            tile.Group.alpha = 0f;
        }

        private IEnumerator AnimateTileIn(TileItem tile, float delay)
        {
            yield return new WaitForSeconds(delay);
            SetTilePivotPreserveFrame(tile, tile.TurnstilePivot);

            float elapsed = 0f;
            while (elapsed < tileInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / tileInDuration);
                float eased = EaseWpTurnstile(t);
                float rot = Mathf.Lerp(90f, 0f, eased);
                float depthZ = Mathf.Lerp(-600f, 0f, eased);
                tile.Rect.localRotation = Quaternion.Euler(0f, rot, 0f);
                tile.Rect.anchoredPosition = tile.TurnstileHomePos;
                Vector3 p = tile.Rect.localPosition;
                tile.Rect.localPosition = new Vector3(p.x, p.y, depthZ);
                tile.Group.alpha = Mathf.Lerp(0f, 1f, eased);
                yield return null;
            }

            SetTilePivotPreserveFrame(tile, tile.HomePivot);
            tile.Rect.localRotation = tile.HomeRotation;
            tile.Rect.anchoredPosition = tile.HomePos;
            Vector3 finalPos = tile.Rect.localPosition;
            tile.Rect.localPosition = new Vector3(finalPos.x, finalPos.y, 0f);
            tile.Group.alpha = 1f;
        }

        private void SetTilePivotPreserveFrame(TileItem tile, Vector2 newPivot)
        {
            if (tile == null || tile.Rect == null || tile.Rect.pivot == newPivot)
            {
                return;
            }

            SetRectPivotPreservePosition(tile.Rect, newPivot);
        }

        private void SetRectPivotPreservePosition(RectTransform rect, Vector2 newPivot)
        {
            if (rect == null || rect.pivot == newPivot)
            {
                return;
            }

            Vector2 size = rect.rect.size;
            Vector2 delta = new Vector2((newPivot.x - rect.pivot.x) * size.x, (newPivot.y - rect.pivot.y) * size.y);
            rect.pivot = newPivot;
            rect.anchoredPosition += delta;
        }

        private IEnumerator AnimateScreen(bool show)
        {
            float duration = show ? screenInDuration : screenOutDuration;
            float fromAlpha = appScreenGroup.alpha;
            float toAlpha = show ? 1f : 0f;
            float fromRot = appScreen.localEulerAngles.y;
            if (fromRot > 180f)
            {
                fromRot -= 360f;
            }
            float toRot = show ? 0f : ScreenHiddenRotY;
            Vector2 fromPos = appScreen.anchoredPosition;
            Vector2 toPos = Vector2.zero;
            float fromZ = appScreen.localPosition.z;
            float toZ = show ? 0f : ScreenHiddenZ;
            const float alphaDuration = 0.4f;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = EaseWpTurnstile(t);
                float alphaT = Mathf.Clamp01(elapsed / alphaDuration);
                float alphaEase = EaseWpTurnstile(alphaT);
                appScreenGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, alphaEase);
                appScreen.localRotation = Quaternion.Euler(0f, Mathf.Lerp(fromRot, toRot, eased), 0f);
                appScreen.anchoredPosition = Vector2.Lerp(fromPos, toPos, eased);
                Vector3 p = appScreen.localPosition;
                appScreen.localPosition = new Vector3(p.x, p.y, Mathf.Lerp(fromZ, toZ, eased));
                yield return null;
            }

            appScreenGroup.alpha = toAlpha;
            appScreen.localRotation = Quaternion.Euler(0f, toRot, 0f);
            appScreen.anchoredPosition = toPos;
            Vector3 finalPos = appScreen.localPosition;
            appScreen.localPosition = new Vector3(finalPos.x, finalPos.y, toZ);
            appScreenGroup.interactable = show;
            appScreenGroup.blocksRaycasts = show;
        }

        private IEnumerator AnimateHubItemsIn()
        {
            if (hubListItems.Count == 0)
            {
                yield break;
            }

            if (hubPanoramaBg != null)
            {
                hubPanoramaBg.rectTransform.anchoredPosition = new Vector2(140f, 0f);
            }
            for (int i = 0; i < hubListItems.Count; i++)
            {
                StartCoroutine(AnimateHubItem(hubListItems[i], 0.4f + i * 0.1f));
            }
            StartCoroutine(AnimateHubPanoramaDrift());
            yield return new WaitForSeconds(1.1f);
        }

        private IEnumerator AnimateHubPanoramaDrift()
        {
            if (hubPanoramaBg == null)
            {
                yield break;
            }

            Vector2 from = hubPanoramaBg.rectTransform.anchoredPosition;
            Vector2 to = new Vector2(-80f, 0f);
            float elapsed = 0f;
            const float duration = 0.7f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                hubPanoramaBg.rectTransform.anchoredPosition = Vector2.Lerp(from, to, EaseWpTurnstile(t));
                yield return null;
            }
            hubPanoramaBg.rectTransform.anchoredPosition = to;
        }

        private IEnumerator AnimateHubItem(Text item, float delay)
        {
            yield return new WaitForSeconds(delay);
            float elapsed = 0f;
            const float duration = 0.45f;
            Vector2 start = item.rectTransform.anchoredPosition + new Vector2(50f, 0f);
            Vector2 end = item.rectTransform.anchoredPosition;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = EaseWpTurnstile(t);
                item.rectTransform.anchoredPosition = Vector2.Lerp(start, end, eased);
                item.color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, eased);
                yield return null;
            }
            item.rectTransform.anchoredPosition = end;
            item.color = new Color(tileTextColor.r, tileTextColor.g, tileTextColor.b, 1f);
        }

        private static float EaseOutCubic(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }

        // WP turnstile style cubic-bezier(0.1, 0.9, 0.2, 1)
        private static float EaseWpTurnstile(float t)
        {
            t = Mathf.Clamp01(t);
            const float x1 = 0.1f;
            const float y1 = 0.9f;
            const float x2 = 0.2f;
            const float y2 = 1f;

            float u = t;
            for (int i = 0; i < 5; i++)
            {
                float x = CubicBezier(u, 0f, x1, x2, 1f);
                float dx = CubicBezierDerivative(u, 0f, x1, x2, 1f);
                if (Mathf.Abs(dx) < 0.0001f)
                {
                    break;
                }
                u -= (x - t) / dx;
                u = Mathf.Clamp01(u);
            }

            return CubicBezier(u, 0f, y1, y2, 1f);
        }

        private static float CubicBezier(float t, float p0, float p1, float p2, float p3)
        {
            float omt = 1f - t;
            return omt * omt * omt * p0
                   + 3f * omt * omt * t * p1
                   + 3f * omt * t * t * p2
                   + t * t * t * p3;
        }

        private static float CubicBezierDerivative(float t, float p0, float p1, float p2, float p3)
        {
            float omt = 1f - t;
            return 3f * omt * omt * (p1 - p0)
                   + 6f * omt * t * (p2 - p1)
                   + 3f * t * t * (p3 - p2);
        }


        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }

        private static Text CreateText(string name, Transform parent, string value, int size, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var txt = go.GetComponent<Text>();
            // Unity 6 no longer exposes Arial.ttf as a built-in runtime font.
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.text = value;
            txt.alignment = align;
            txt.fontSize = size;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.color = Color.white;
            return txt;
        }

        private InputField CreateInputField(string name, Transform parent, string placeholderText, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            var bg = go.GetComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.08f);

            var input = go.GetComponent<InputField>();
            input.targetGraphic = bg;
            input.lineType = InputField.LineType.SingleLine;
            input.textComponent = CreateText("Text", go.transform, "", fontSize, TextAnchor.MiddleLeft);
            input.textComponent.rectTransform.anchorMin = new Vector2(0f, 0f);
            input.textComponent.rectTransform.anchorMax = new Vector2(1f, 1f);
            input.textComponent.rectTransform.offsetMin = new Vector2(12f, 4f);
            input.textComponent.rectTransform.offsetMax = new Vector2(-12f, -4f);
            input.textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
            RegisterText(input.textComponent);

            var placeholder = CreateText("Placeholder", go.transform, placeholderText, fontSize, TextAnchor.MiddleLeft);
            placeholder.rectTransform.anchorMin = new Vector2(0f, 0f);
            placeholder.rectTransform.anchorMax = new Vector2(1f, 1f);
            placeholder.rectTransform.offsetMin = new Vector2(12f, 4f);
            placeholder.rectTransform.offsetMax = new Vector2(-12f, -4f);
            placeholder.color = new Color(1f, 1f, 1f, 0.35f);
            RegisterText(placeholder);
            RegisterMutedText(placeholder);
            input.placeholder = placeholder;
            return input;
        }

        private static GameObject CreateButton(string name, Transform parent, string label, Color color)
        {
            var btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(parent, false);
            var img = btnObj.GetComponent<Image>();
            img.color = color;

            var button = btnObj.GetComponent<Button>();
            button.targetGraphic = img;

            var text = CreateText("Label", btnObj.transform, label, 34, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            return btnObj;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
