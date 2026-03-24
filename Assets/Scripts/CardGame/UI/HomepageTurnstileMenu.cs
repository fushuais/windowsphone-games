using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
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
        private RectTransform cardPackGridPoolRoot;
        private GridLayoutGroup cardPackGridLayout;
        private ScrollRect cardPackGridScroll;
        private Text cardPackHintText;
        private RectTransform cardPackTabBar;
        private Button cardPackLocalTabButton;
        private Button cardPackOnlineTabButton;
        private Text cardPackLocalTabText;
        private Text cardPackOnlineTabText;
        private InputField cardPackSearchInput;
        private Text cardPackFilterButtonText;
        private Text cardPackSortButtonText;
        private Text cardPackResetQueryButtonText;
        private Button cardPackSettingsButton;
        private RectTransform cardPackSettingsPanel;
        private InputField cardPackImportNameInput;
        private InputField cardPackImportUrlInput;
        private InputField cardPackImportLimitInput;
        private Text cardPackImportStatusText;
        private RectTransform cardPackManagePanel;
        private InputField cardPackManageRenameInput;
        private Text cardPackManageTitleText;
        private RectTransform cardPackOnlinePreviewRoot;
        private InputField cardPackOnlineUrlInput;
        private InputField cardPackOnlineFavoriteNameInput;
        private Text cardPackOnlineStatusText;
        private Text cardPackOnlinePageTitleText;
        private ScrollRect cardPackOnlinePreviewScroll;
        private RectTransform cardPackOnlinePreviewContent;
        private GridLayoutGroup cardPackOnlinePreviewLayout;
        private Button cardPackOnlineLoadButton;
        private Button cardPackOnlineSaveButton;
        private Button cardPackOnlineBrowseModeButton;
        private Button cardPackOnlineSingleSelectButton;
        private Button cardPackOnlineMultiSelectButton;
        private Coroutine cardPackOnlineLoadCoroutine;
        private Coroutine cardPackOnlineSaveCoroutine;
        private RectTransform cardPackOnlineFavoritesPanel;
        private RectTransform cardPackOnlineFavoritesContent;
        private readonly List<Button> cardPackOnlineFavoriteButtons = new List<Button>();
        private readonly List<Text> cardPackOnlineFavoriteButtonTexts = new List<Text>();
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
        private readonly List<RectTransform> linkCellRects = new List<RectTransform>();
        private readonly List<Coroutine> linkCellScaleCoroutines = new List<Coroutine>();
        private int[,] linkBoard;
        private int linkRows = 5;
        private int linkCols = 4;
        private int linkScore;
        private int selectedLinkIndex = -1;
        private int linkCurrentLevel = 1;
        private const int LinkMaxLevels = 80;
        private readonly List<float> linkPressStartTimes = new List<float>();
        private readonly List<bool> linkSuppressClick = new List<bool>();
        private readonly Dictionary<int, string> linkTypeImagePaths = new Dictionary<int, string>();
        private RectTransform linkGridRoot;
        private RectTransform linkLineOverlay;
        private Text linkLevelText;
        private Coroutine linkLineAnimationCoroutine;
        private Coroutine linkLevelAdvanceCoroutine;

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
        private readonly Dictionary<string, ImportedCardPackRecord> importedCardPacksById = new Dictionary<string, ImportedCardPackRecord>();
        private readonly Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
        private int cardPackGridLoadedCount;
        private bool cardPackGridLoading;
        private bool cardPackGridDirty = true;
        private int cardPackSpriteLoadSuccessCount;
        private int cardPackSpriteLoadFailCount;
        private float cardPackLastRenderStartTime;
        private float cardPackLastRenderCostMs;
        private float cardPackLastGridLoadRequestTime;
        private Coroutine cardPackGridRefreshCoroutine;
        private Coroutine cardPackGridEnsureVisibleCoroutine;
        private Coroutine cardPackGridLoadCoroutine;
        private Coroutine cardPackCoverLoadCoroutine;
        private Coroutine cardPackTabSwitchCoroutine;
        private const float CardPackGridLoadDebounceSeconds = 0.08f;
        private CardPackEntry currentDetailPack;
        private CardPackEntry currentManagedPack;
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
        private readonly Queue<PendingCardPackCoverLoad> pendingCardPackCoverLoads = new Queue<PendingCardPackCoverLoad>();
        private const float LongPressDuration = 0.35f;
        private const float PreviewSwipeThreshold = 56f;
        private int currentPreviewIndex = -1;
        private Vector2 previewSwipeStartPos;
        private Coroutine previewTransitionCoroutine;
        private const string CardPackMetadataPrefsKey = "CardPackMetadata.v1";
        private const string ImportedCardPacksPrefsKey = "ImportedCardPacks.v1";
        private const string CardPackOnlineFavoritesPrefsKey = "CardPackOnlineFavorites.v1";
        private const int CardPackImportMaxImages = 80;
        private int cardPackMetadataRevision;
        private string cardPackSearchQuery = string.Empty;
        private CardPackFilterMode cardPackFilterMode = CardPackFilterMode.All;
        private CardPackSortMode cardPackSortMode = CardPackSortMode.Name;
        private CardPackModuleTab cardPackModuleTab = CardPackModuleTab.Local;
        private readonly List<OnlinePreviewImageItem> cardPackOnlinePreviewItems = new List<OnlinePreviewImageItem>();
        private readonly List<OnlineFavoriteEntry> cardPackOnlineFavorites = new List<OnlineFavoriteEntry>();
        private int selectedOnlineFavoriteIndex = -1;
        private OnlinePreviewInteractionMode cardPackOnlineInteractionMode = OnlinePreviewInteractionMode.Browse;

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
            public bool IsImported;
            public string ImportedId;
        }

        [System.Serializable]
        private class CardPackMetadata
        {
            public string Key;
            public string Alias;
            public bool IsFavorite;
            public bool IsHidden;
            public int UpdatedOrder;
            public int PinnedOrder;
        }

        [System.Serializable]
        private class CardPackMetadataStore
        {
            public int Revision;
            public List<CardPackMetadata> Items = new List<CardPackMetadata>();
        }

        [System.Serializable]
        private class ImportedCardPackRecord
        {
            public string Id;
            public string Name;
            public List<string> Files = new List<string>();
        }

        [System.Serializable]
        private class ImportedCardPackStore
        {
            public List<ImportedCardPackRecord> Items = new List<ImportedCardPackRecord>();
        }

        private class PendingCardPackCoverLoad
        {
            public Image Cover;
            public Text Placeholder;
            public string ResourcePath;
        }

        private enum CardPackModuleTab
        {
            Local,
            OnlinePreview
        }

        private class OnlinePreviewImageItem
        {
            public Uri ImageUri;
            public Uri LinkUri;
            public string Caption;
            public Sprite Sprite;
            public Texture2D Texture;
            public bool IsSelected;
            public GameObject RootObject;
            public Image PreviewImage;
            public Text CaptionText;
            public Text SelectionText;
        }

        [System.Serializable]
        private class OnlineFavoriteEntry
        {
            public string Name;
            public string Url;
        }

        [System.Serializable]
        private class OnlineFavoriteStore
        {
            public List<OnlineFavoriteEntry> Items = new List<OnlineFavoriteEntry>();
        }

        private enum OnlinePreviewInteractionMode
        {
            Browse,
            SingleSelect,
            MultiSelect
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

            if (UnityEngine.Object.FindAnyObjectByType<HomepageTurnstileMenu>() != null)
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
            StartCoroutine(PrewarmCardPacksAfterBoot());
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
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null)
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

            var backBtn = CreateButton("BackButton", appScreen, "← 点击返回", new Color(0f, 0f, 0f, 0.88f));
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

            cardPackHintText = CreateText("CardPackHint", cardPackPanel, "", 28, TextAnchor.UpperLeft);
            cardPackHintText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackHintText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackHintText.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackHintText.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            cardPackHintText.rectTransform.sizeDelta = new Vector2(0f, 0f);
            RegisterText(cardPackHintText);
            RegisterMutedText(cardPackHintText);

            var settingsBtn = CreateButton("CardPackSettingsButton", cardPackPanel, "设置", new Color(0f, 0.54f, 0.82f, 0.88f));
            cardPackSettingsButton = settingsBtn.GetComponent<Button>();
            var settingsRt = settingsBtn.GetComponent<RectTransform>();
            settingsRt.anchorMin = new Vector2(1f, 1f);
            settingsRt.anchorMax = new Vector2(1f, 1f);
            settingsRt.pivot = new Vector2(1f, 1f);
            settingsRt.anchoredPosition = new Vector2(0f, -2f);
            settingsRt.sizeDelta = new Vector2(96f, 42f);
            cardPackSettingsButton.onClick.AddListener(ToggleCardPackSettingsPanel);

            cardPackTabBar = CreateRect("CardPackTabBar", cardPackPanel);
            cardPackTabBar.anchorMin = new Vector2(0f, 1f);
            cardPackTabBar.anchorMax = new Vector2(1f, 1f);
            cardPackTabBar.pivot = new Vector2(0f, 1f);
            cardPackTabBar.offsetMin = new Vector2(0f, -58f);
            cardPackTabBar.offsetMax = new Vector2(-108f, -12f);

            var localTab = CreateButton("CardPackLocalTab", cardPackTabBar, "本地卡包", new Color(0f, 0.54f, 0.82f, 0.88f));
            cardPackLocalTabButton = localTab.GetComponent<Button>();
            var localTabRt = localTab.GetComponent<RectTransform>();
            localTabRt.anchorMin = new Vector2(0f, 1f);
            localTabRt.anchorMax = new Vector2(0f, 1f);
            localTabRt.pivot = new Vector2(0f, 1f);
            localTabRt.anchoredPosition = Vector2.zero;
            localTabRt.sizeDelta = new Vector2(176f, 40f);
            cardPackLocalTabButton.onClick.AddListener(() => SetCardPackModuleTab(CardPackModuleTab.Local));
            cardPackLocalTabText = localTab.GetComponentInChildren<Text>();

            var onlineTab = CreateButton("CardPackOnlineTab", cardPackTabBar, "在线预览", new Color(1f, 1f, 1f, 0.10f));
            cardPackOnlineTabButton = onlineTab.GetComponent<Button>();
            var onlineTabRt = onlineTab.GetComponent<RectTransform>();
            onlineTabRt.anchorMin = new Vector2(0f, 1f);
            onlineTabRt.anchorMax = new Vector2(0f, 1f);
            onlineTabRt.pivot = new Vector2(0f, 1f);
            onlineTabRt.anchoredPosition = new Vector2(188f, 0f);
            onlineTabRt.sizeDelta = new Vector2(176f, 40f);
            cardPackOnlineTabButton.onClick.AddListener(() => SetCardPackModuleTab(CardPackModuleTab.OnlinePreview));
            cardPackOnlineTabText = onlineTab.GetComponentInChildren<Text>();

            cardPackSearchInput = CreateInputField("CardPackSearch", cardPackPanel, "搜索卡牌包", 24);
            var searchRt = cardPackSearchInput.GetComponent<RectTransform>();
            searchRt.anchorMin = new Vector2(0f, 1f);
            searchRt.anchorMax = new Vector2(1f, 1f);
            searchRt.pivot = new Vector2(0f, 1f);
            searchRt.offsetMin = new Vector2(0f, -136f);
            searchRt.offsetMax = new Vector2(-294f, -94f);
            cardPackSearchInput.onValueChanged.AddListener(value =>
            {
                cardPackSearchQuery = value ?? string.Empty;
                MarkCardPackGridDirty();
            });

            var filterBtn = CreateButton("CardPackFilterButton", cardPackPanel, "", new Color(0f, 0.54f, 0.82f, 0.32f));
            var filterRt = filterBtn.GetComponent<RectTransform>();
            filterRt.anchorMin = new Vector2(1f, 1f);
            filterRt.anchorMax = new Vector2(1f, 1f);
            filterRt.pivot = new Vector2(1f, 1f);
            filterRt.anchoredPosition = new Vector2(-196f, -94f);
            filterRt.sizeDelta = new Vector2(92f, 42f);
            filterBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                cardPackFilterMode = (CardPackFilterMode)(((int)cardPackFilterMode + 1) % 3);
                UpdateCardPackToolbarLabels();
                MarkCardPackGridDirty();
            });
            cardPackFilterButtonText = filterBtn.GetComponentInChildren<Text>();

            var sortBtn = CreateButton("CardPackSortButton", cardPackPanel, "", new Color(0f, 0.54f, 0.82f, 0.32f));
            var sortRt = sortBtn.GetComponent<RectTransform>();
            sortRt.anchorMin = new Vector2(1f, 1f);
            sortRt.anchorMax = new Vector2(1f, 1f);
            sortRt.pivot = new Vector2(1f, 1f);
            sortRt.anchoredPosition = new Vector2(-98f, -94f);
            sortRt.sizeDelta = new Vector2(92f, 42f);
            sortBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                cardPackSortMode = (CardPackSortMode)(((int)cardPackSortMode + 1) % 3);
                UpdateCardPackToolbarLabels();
                MarkCardPackGridDirty();
            });
            cardPackSortButtonText = sortBtn.GetComponentInChildren<Text>();

            var resetQueryBtn = CreateButton("CardPackResetQueryButton", cardPackPanel, "", new Color(0.52f, 0.18f, 0.18f, 0.38f));
            var resetQueryRt = resetQueryBtn.GetComponent<RectTransform>();
            resetQueryRt.anchorMin = new Vector2(1f, 1f);
            resetQueryRt.anchorMax = new Vector2(1f, 1f);
            resetQueryRt.pivot = new Vector2(1f, 1f);
            resetQueryRt.anchoredPosition = new Vector2(0f, -94f);
            resetQueryRt.sizeDelta = new Vector2(92f, 42f);
            resetQueryBtn.GetComponent<Button>().onClick.AddListener(ClearCardPackQuery);
            cardPackResetQueryButtonText = resetQueryBtn.GetComponentInChildren<Text>();

            BuildCardPackSettingsPanel();
            BuildCardPackManagePanel();

            var scrollObj = new GameObject("CardPackGridScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(cardPackPanel, false);
            var scrollRt = scrollObj.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.offsetMin = new Vector2(0f, 0f);
            scrollRt.offsetMax = new Vector2(0f, -144f);
            var scrollImage = scrollObj.GetComponent<Image>();
            scrollImage.color = new Color(0f, 0f, 0f, 0.001f);

            var viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportObj.transform.SetParent(scrollObj.transform, false);
            cardPackGridViewport = viewportObj.GetComponent<RectTransform>();
            Stretch(cardPackGridViewport);

            cardPackGridPoolRoot = CreateRect("CardPackGridPoolRoot", cardPackPanel);
            Stretch(cardPackGridPoolRoot);
            cardPackGridPoolRoot.gameObject.SetActive(false);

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

            BuildCardPackOnlinePreviewPanel();

            if (cardPackSettingsPanel != null)
            {
                cardPackSettingsPanel.SetAsLastSibling();
            }

            SetCardPackModuleTab(CardPackModuleTab.Local);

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

        private void BuildCardPackOnlinePreviewPanel()
        {
            cardPackOnlinePreviewRoot = CreateRect("CardPackOnlinePreviewRoot", cardPackPanel);
            cardPackOnlinePreviewRoot.anchorMin = new Vector2(0f, 0f);
            cardPackOnlinePreviewRoot.anchorMax = new Vector2(1f, 1f);
            cardPackOnlinePreviewRoot.offsetMin = Vector2.zero;
            cardPackOnlinePreviewRoot.offsetMax = new Vector2(0f, -58f);
            cardPackOnlinePreviewRoot.gameObject.SetActive(false);

            cardPackOnlineUrlInput = CreateInputField("CardPackOnlineUrl", cardPackOnlinePreviewRoot, "输入网址，抓取页面图片预览", 24);
            var urlRt = cardPackOnlineUrlInput.GetComponent<RectTransform>();
            urlRt.anchorMin = new Vector2(0f, 1f);
            urlRt.anchorMax = new Vector2(1f, 1f);
            urlRt.pivot = new Vector2(0f, 1f);
            urlRt.offsetMin = new Vector2(0f, -78f);
            urlRt.offsetMax = new Vector2(-478f, -36f);

            var loadBtn = CreateButton("CardPackOnlineLoad", cardPackOnlinePreviewRoot, "加载页面", new Color(0f, 0.54f, 0.82f, 0.92f));
            cardPackOnlineLoadButton = loadBtn.GetComponent<Button>();
            var loadRt = loadBtn.GetComponent<RectTransform>();
            loadRt.anchorMin = new Vector2(1f, 1f);
            loadRt.anchorMax = new Vector2(1f, 1f);
            loadRt.pivot = new Vector2(1f, 1f);
            loadRt.anchoredPosition = new Vector2(-128f, -36f);
            loadRt.sizeDelta = new Vector2(118f, 42f);
            cardPackOnlineLoadButton.onClick.AddListener(() => StartCardPackOnlinePreviewLoad());

            var browseBtn = CreateButton("CardPackOnlineBrowseMode", cardPackOnlinePreviewRoot, "浏览", new Color(0f, 0.54f, 0.82f, 0.88f));
            cardPackOnlineBrowseModeButton = browseBtn.GetComponent<Button>();
            var browseRt = browseBtn.GetComponent<RectTransform>();
            browseRt.anchorMin = new Vector2(1f, 1f);
            browseRt.anchorMax = new Vector2(1f, 1f);
            browseRt.pivot = new Vector2(1f, 1f);
            browseRt.anchoredPosition = new Vector2(-256f, -36f);
            browseRt.sizeDelta = new Vector2(74f, 42f);
            cardPackOnlineBrowseModeButton.onClick.AddListener(() => SetOnlinePreviewInteractionMode(OnlinePreviewInteractionMode.Browse));

            var singleBtn = CreateButton("CardPackOnlineSingleSelect", cardPackOnlinePreviewRoot, "单选", new Color(1f, 1f, 1f, 0.10f));
            cardPackOnlineSingleSelectButton = singleBtn.GetComponent<Button>();
            var singleRt = singleBtn.GetComponent<RectTransform>();
            singleRt.anchorMin = new Vector2(1f, 1f);
            singleRt.anchorMax = new Vector2(1f, 1f);
            singleRt.pivot = new Vector2(1f, 1f);
            singleRt.anchoredPosition = new Vector2(-336f, -36f);
            singleRt.sizeDelta = new Vector2(74f, 42f);
            cardPackOnlineSingleSelectButton.onClick.AddListener(() => SetOnlinePreviewInteractionMode(OnlinePreviewInteractionMode.SingleSelect));

            var multiBtn = CreateButton("CardPackOnlineMultiSelect", cardPackOnlinePreviewRoot, "多选", new Color(1f, 1f, 1f, 0.10f));
            cardPackOnlineMultiSelectButton = multiBtn.GetComponent<Button>();
            var multiRt = multiBtn.GetComponent<RectTransform>();
            multiRt.anchorMin = new Vector2(1f, 1f);
            multiRt.anchorMax = new Vector2(1f, 1f);
            multiRt.pivot = new Vector2(1f, 1f);
            multiRt.anchoredPosition = new Vector2(-416f, -36f);
            multiRt.sizeDelta = new Vector2(74f, 42f);
            cardPackOnlineMultiSelectButton.onClick.AddListener(() => SetOnlinePreviewInteractionMode(OnlinePreviewInteractionMode.MultiSelect));

            var saveBtn = CreateButton("CardPackOnlineSave", cardPackOnlinePreviewRoot, "保存选中", new Color(0.22f, 0.22f, 0.22f, 0.92f));
            cardPackOnlineSaveButton = saveBtn.GetComponent<Button>();
            var saveRt = saveBtn.GetComponent<RectTransform>();
            saveRt.anchorMin = new Vector2(1f, 1f);
            saveRt.anchorMax = new Vector2(1f, 1f);
            saveRt.pivot = new Vector2(1f, 1f);
            saveRt.anchoredPosition = new Vector2(0f, -36f);
            saveRt.sizeDelta = new Vector2(118f, 42f);
            cardPackOnlineSaveButton.onClick.AddListener(StartSaveSelectedOnlinePreviewImages);
            cardPackOnlineSaveButton.interactable = false;
            cardPackOnlineSaveButton.gameObject.SetActive(false);

            cardPackOnlinePageTitleText = CreateText("CardPackOnlinePageTitle", cardPackOnlinePreviewRoot, "在线预览", 28, TextAnchor.UpperLeft);
            cardPackOnlinePageTitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackOnlinePageTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackOnlinePageTitleText.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackOnlinePageTitleText.rectTransform.anchoredPosition = new Vector2(0f, -92f);
            cardPackOnlinePageTitleText.rectTransform.sizeDelta = new Vector2(-12f, 32f);
            RegisterText(cardPackOnlinePageTitleText);

            cardPackOnlineStatusText = CreateText("CardPackOnlineStatus", cardPackOnlinePreviewRoot, "输入网址后加载页面图片。", 22, TextAnchor.UpperLeft);
            cardPackOnlineStatusText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackOnlineStatusText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackOnlineStatusText.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackOnlineStatusText.rectTransform.anchoredPosition = new Vector2(0f, -126f);
            cardPackOnlineStatusText.rectTransform.sizeDelta = new Vector2(-12f, 28f);
            RegisterText(cardPackOnlineStatusText);
            RegisterMutedText(cardPackOnlineStatusText);

            cardPackOnlineFavoritesPanel = CreateRect("CardPackOnlineFavoritesPanel", cardPackPanel);
            cardPackOnlineFavoritesPanel.anchorMin = new Vector2(0f, 1f);
            cardPackOnlineFavoritesPanel.anchorMax = new Vector2(0f, 1f);
            cardPackOnlineFavoritesPanel.pivot = new Vector2(0f, 1f);
            cardPackOnlineFavoritesPanel.anchoredPosition = new Vector2(376f, -12f);
            cardPackOnlineFavoritesPanel.sizeDelta = new Vector2(232f, 232f);
            cardPackOnlineFavoritesPanel.gameObject.SetActive(false);
            cardPackOnlineFavoritesPanel.SetAsLastSibling();

            var favBg = CreateImage("BG", cardPackOnlineFavoritesPanel, new Color(1f, 1f, 1f, 0.05f));
            Stretch(favBg.rectTransform);

            var favTitle = CreateText("Title", cardPackOnlineFavoritesPanel, "常用地址", 24, TextAnchor.UpperLeft);
            favTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            favTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            favTitle.rectTransform.pivot = new Vector2(0f, 1f);
            favTitle.rectTransform.anchoredPosition = new Vector2(14f, -14f);
            favTitle.rectTransform.sizeDelta = new Vector2(-28f, 28f);
            RegisterText(favTitle);

            cardPackOnlineFavoriteNameInput = CreateInputField("FavoriteName", cardPackOnlineFavoritesPanel, "常用地址名称", 20);
            var favNameRt = cardPackOnlineFavoriteNameInput.GetComponent<RectTransform>();
            favNameRt.anchorMin = new Vector2(0f, 1f);
            favNameRt.anchorMax = new Vector2(1f, 1f);
            favNameRt.pivot = new Vector2(0f, 1f);
            favNameRt.offsetMin = new Vector2(14f, -60f);
            favNameRt.offsetMax = new Vector2(-14f, -24f);

            var addFavBtn = CreateButton("AddFavorite", cardPackOnlineFavoritesPanel, "添加", new Color(0f, 0.54f, 0.82f, 0.88f));
            var addFavRt = addFavBtn.GetComponent<RectTransform>();
            addFavRt.anchorMin = new Vector2(0f, 1f);
            addFavRt.anchorMax = new Vector2(0f, 1f);
            addFavRt.pivot = new Vector2(0f, 1f);
            addFavRt.anchoredPosition = new Vector2(14f, -72f);
            addFavRt.sizeDelta = new Vector2(58f, 28f);
            addFavBtn.GetComponent<Button>().onClick.AddListener(AddCurrentOnlineFavorite);

            var renameFavBtn = CreateButton("RenameFavorite", cardPackOnlineFavoritesPanel, "重命名", new Color(0.22f, 0.22f, 0.22f, 0.88f));
            var renameFavRt = renameFavBtn.GetComponent<RectTransform>();
            renameFavRt.anchorMin = new Vector2(0f, 1f);
            renameFavRt.anchorMax = new Vector2(0f, 1f);
            renameFavRt.pivot = new Vector2(0f, 1f);
            renameFavRt.anchoredPosition = new Vector2(78f, -72f);
            renameFavRt.sizeDelta = new Vector2(74f, 28f);
            renameFavBtn.GetComponent<Button>().onClick.AddListener(RenameSelectedOnlineFavorite);

            var deleteFavBtn = CreateButton("DeleteFavorite", cardPackOnlineFavoritesPanel, "删除", new Color(0.54f, 0.18f, 0.18f, 0.88f));
            var deleteFavRt = deleteFavBtn.GetComponent<RectTransform>();
            deleteFavRt.anchorMin = new Vector2(0f, 1f);
            deleteFavRt.anchorMax = new Vector2(0f, 1f);
            deleteFavRt.pivot = new Vector2(0f, 1f);
            deleteFavRt.anchoredPosition = new Vector2(160f, -72f);
            deleteFavRt.sizeDelta = new Vector2(46f, 28f);
            deleteFavBtn.GetComponent<Button>().onClick.AddListener(DeleteSelectedOnlineFavorite);

            var favScrollObj = new GameObject("FavoritesScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            favScrollObj.transform.SetParent(cardPackOnlineFavoritesPanel, false);
            var favScrollRt = favScrollObj.GetComponent<RectTransform>();
            favScrollRt.anchorMin = new Vector2(0f, 0f);
            favScrollRt.anchorMax = new Vector2(1f, 1f);
            favScrollRt.offsetMin = new Vector2(10f, 10f);
            favScrollRt.offsetMax = new Vector2(-10f, -108f);
            favScrollObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            var favViewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            favViewportObj.transform.SetParent(favScrollObj.transform, false);
            var favViewport = favViewportObj.GetComponent<RectTransform>();
            Stretch(favViewport);

            cardPackOnlineFavoritesContent = CreateRect("Content", favViewportObj.transform);
            cardPackOnlineFavoritesContent.anchorMin = new Vector2(0f, 1f);
            cardPackOnlineFavoritesContent.anchorMax = new Vector2(1f, 1f);
            cardPackOnlineFavoritesContent.pivot = new Vector2(0.5f, 1f);
            cardPackOnlineFavoritesContent.anchoredPosition = Vector2.zero;
            var favLayout = cardPackOnlineFavoritesContent.gameObject.AddComponent<VerticalLayoutGroup>();
            favLayout.spacing = 8f;
            favLayout.childControlWidth = true;
            favLayout.childControlHeight = false;
            favLayout.childForceExpandHeight = false;
            favLayout.childForceExpandWidth = true;
            var favFitter = cardPackOnlineFavoritesContent.gameObject.AddComponent<ContentSizeFitter>();
            favFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            favFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var favScroll = favScrollObj.GetComponent<ScrollRect>();
            favScroll.horizontal = false;
            favScroll.vertical = true;
            favScroll.movementType = ScrollRect.MovementType.Clamped;
            favScroll.viewport = favViewport;
            favScroll.content = cardPackOnlineFavoritesContent;

            EnsureOnlineFavoritesLoaded();
            RefreshOnlineFavoritesList();
            if (cardPackOnlineFavorites.Count > 0)
            {
                SelectOnlineFavorite(Mathf.Clamp(selectedOnlineFavoriteIndex, 0, cardPackOnlineFavorites.Count - 1));
            }
            SetOnlinePreviewInteractionMode(OnlinePreviewInteractionMode.Browse);

            var scrollObj = new GameObject("CardPackOnlineScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(cardPackOnlinePreviewRoot, false);
            var scrollRt = scrollObj.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.offsetMin = new Vector2(0f, 0f);
            scrollRt.offsetMax = new Vector2(0f, -164f);
            scrollObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            var viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportObj.transform.SetParent(scrollObj.transform, false);
            var viewport = viewportObj.GetComponent<RectTransform>();
            Stretch(viewport);

            cardPackOnlinePreviewContent = CreateRect("Content", viewportObj.transform);
            cardPackOnlinePreviewContent.anchorMin = new Vector2(0f, 1f);
            cardPackOnlinePreviewContent.anchorMax = new Vector2(1f, 1f);
            cardPackOnlinePreviewContent.pivot = new Vector2(0.5f, 1f);
            cardPackOnlinePreviewContent.anchoredPosition = Vector2.zero;
            cardPackOnlinePreviewContent.sizeDelta = new Vector2(0f, 0f);
            cardPackOnlinePreviewLayout = cardPackOnlinePreviewContent.gameObject.AddComponent<GridLayoutGroup>();
            cardPackOnlinePreviewLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            cardPackOnlinePreviewLayout.constraintCount = 2;
            cardPackOnlinePreviewLayout.spacing = new Vector2(12f, 12f);
            cardPackOnlinePreviewLayout.childAlignment = TextAnchor.UpperLeft;
            cardPackOnlinePreviewLayout.padding = new RectOffset(0, 0, 0, 16);
            var fitter = cardPackOnlinePreviewContent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            cardPackOnlinePreviewScroll = scrollObj.GetComponent<ScrollRect>();
            cardPackOnlinePreviewScroll.horizontal = false;
            cardPackOnlinePreviewScroll.vertical = true;
            cardPackOnlinePreviewScroll.movementType = ScrollRect.MovementType.Clamped;
            cardPackOnlinePreviewScroll.viewport = viewport;
            cardPackOnlinePreviewScroll.content = cardPackOnlinePreviewContent;
            cardPackOnlinePreviewScroll.scrollSensitivity = 24f;
        }

        private void SetCardPackModuleTab(CardPackModuleTab tab)
        {
            if (cardPackModuleTab == tab
                && ((tab == CardPackModuleTab.Local && cardPackGridScroll != null && cardPackGridScroll.gameObject.activeSelf)
                    || (tab == CardPackModuleTab.OnlinePreview && cardPackOnlinePreviewRoot != null && cardPackOnlinePreviewRoot.gameObject.activeSelf)))
            {
                return;
            }

            cardPackModuleTab = tab;
            bool isLocal = tab == CardPackModuleTab.Local;

            if (isLocal && cardPackOnlineLoadCoroutine != null)
            {
                StopCoroutine(cardPackOnlineLoadCoroutine);
                cardPackOnlineLoadCoroutine = null;
                if (cardPackOnlineLoadButton != null)
                {
                    cardPackOnlineLoadButton.interactable = true;
                }
            }

            if (cardPackSearchInput != null) cardPackSearchInput.gameObject.SetActive(isLocal);
            if (cardPackFilterButtonText != null) cardPackFilterButtonText.transform.parent.gameObject.SetActive(isLocal);
            if (cardPackSortButtonText != null) cardPackSortButtonText.transform.parent.gameObject.SetActive(isLocal);
            if (cardPackResetQueryButtonText != null) cardPackResetQueryButtonText.transform.parent.gameObject.SetActive(isLocal);

            if (cardPackLocalTabButton != null && cardPackLocalTabButton.targetGraphic is Image localImage)
            {
                localImage.color = isLocal ? new Color(0f, 0.54f, 0.82f, 0.88f) : new Color(1f, 1f, 1f, 0.10f);
            }
            if (cardPackOnlineTabButton != null && cardPackOnlineTabButton.targetGraphic is Image onlineImage)
            {
                onlineImage.color = isLocal ? new Color(1f, 1f, 1f, 0.10f) : new Color(0f, 0.54f, 0.82f, 0.88f);
            }

            if (cardPackTabSwitchCoroutine != null)
            {
                StopCoroutine(cardPackTabSwitchCoroutine);
                cardPackTabSwitchCoroutine = null;
            }

            if (cardPackPanel == null || !cardPackPanel.gameObject.activeInHierarchy)
            {
                ApplyCardPackTabVisibilityInstant(isLocal);
                return;
            }

            cardPackTabSwitchCoroutine = StartCoroutine(AnimateCardPackTabSwitch(isLocal));
        }

        private void ApplyCardPackTabVisibilityInstant(bool isLocal)
        {
            if (cardPackGridScroll != null)
            {
                var localGroup = EnsureCanvasGroup(cardPackGridScroll.GetComponent<RectTransform>());
                cardPackGridScroll.gameObject.SetActive(isLocal);
                localGroup.alpha = isLocal ? 1f : 0f;
                cardPackGridScroll.transform.localPosition = new Vector3(0f, cardPackGridScroll.transform.localPosition.y, 0f);
            }

            if (cardPackOnlinePreviewRoot != null)
            {
                var onlineGroup = EnsureCanvasGroup(cardPackOnlinePreviewRoot);
                cardPackOnlinePreviewRoot.gameObject.SetActive(!isLocal);
                onlineGroup.alpha = isLocal ? 0f : 1f;
                cardPackOnlinePreviewRoot.localPosition = new Vector3(0f, cardPackOnlinePreviewRoot.localPosition.y, 0f);
            }

            if (cardPackOnlineFavoritesPanel != null)
            {
                var favoritesGroup = EnsureCanvasGroup(cardPackOnlineFavoritesPanel);
                cardPackOnlineFavoritesPanel.gameObject.SetActive(!isLocal);
                favoritesGroup.alpha = isLocal ? 0f : 1f;
                cardPackOnlineFavoritesPanel.localPosition = new Vector3(cardPackOnlineFavoritesPanel.localPosition.x, cardPackOnlineFavoritesPanel.localPosition.y, 0f);
            }
        }

        private IEnumerator AnimateCardPackTabSwitch(bool showLocal)
        {
            var localRect = cardPackGridScroll != null ? cardPackGridScroll.GetComponent<RectTransform>() : null;
            var onlineRect = cardPackOnlinePreviewRoot;
            var favoritesRect = cardPackOnlineFavoritesPanel;

            var localGroup = EnsureCanvasGroup(localRect);
            var onlineGroup = EnsureCanvasGroup(onlineRect);
            var favoritesGroup = EnsureCanvasGroup(favoritesRect);

            Vector3 localBase = localRect != null ? localRect.localPosition : Vector3.zero;
            Vector3 onlineBase = onlineRect != null ? onlineRect.localPosition : Vector3.zero;
            Vector3 favoritesBase = favoritesRect != null ? favoritesRect.localPosition : Vector3.zero;

            float direction = showLocal ? -1f : 1f;
            Vector3 incomingOffset = new Vector3(48f * direction, 0f, 0f);
            Vector3 outgoingOffset = new Vector3(-36f * direction, 0f, 0f);

            if (localRect != null)
            {
                localRect.gameObject.SetActive(true);
                localRect.localPosition = showLocal ? localBase + incomingOffset : localBase;
                localGroup.alpha = showLocal ? 0f : 1f;
            }

            if (onlineRect != null)
            {
                onlineRect.gameObject.SetActive(true);
                onlineRect.localPosition = showLocal ? onlineBase : onlineBase + incomingOffset;
                onlineGroup.alpha = showLocal ? 1f : 0f;
            }

            if (favoritesRect != null)
            {
                favoritesRect.gameObject.SetActive(true);
                favoritesRect.localPosition = showLocal ? favoritesBase : favoritesBase + incomingOffset;
                favoritesGroup.alpha = showLocal ? 1f : 0f;
            }

            float duration = 0.26f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float eased = EaseWpTurnstile(Mathf.Clamp01(elapsed / duration));

                if (localRect != null)
                {
                    localRect.localPosition = Vector3.Lerp(showLocal ? localBase + incomingOffset : localBase,
                        showLocal ? localBase : localBase + outgoingOffset, eased);
                    localGroup.alpha = Mathf.Lerp(showLocal ? 0f : 1f, showLocal ? 1f : 0f, eased);
                }

                if (onlineRect != null)
                {
                    onlineRect.localPosition = Vector3.Lerp(showLocal ? onlineBase : onlineBase + incomingOffset,
                        showLocal ? onlineBase + outgoingOffset : onlineBase, eased);
                    onlineGroup.alpha = Mathf.Lerp(showLocal ? 1f : 0f, showLocal ? 0f : 1f, eased);
                }

                if (favoritesRect != null)
                {
                    favoritesRect.localPosition = Vector3.Lerp(showLocal ? favoritesBase : favoritesBase + incomingOffset,
                        showLocal ? favoritesBase + outgoingOffset : favoritesBase, eased);
                    favoritesGroup.alpha = Mathf.Lerp(showLocal ? 1f : 0f, showLocal ? 0f : 1f, eased);
                }

                yield return null;
            }

            ApplyCardPackTabVisibilityInstant(showLocal);
            cardPackTabSwitchCoroutine = null;
        }

        private CanvasGroup EnsureCanvasGroup(RectTransform rect)
        {
            if (rect == null)
            {
                return null;
            }

            if (!rect.TryGetComponent<CanvasGroup>(out var group))
            {
                group = rect.gameObject.AddComponent<CanvasGroup>();
            }

            return group;
        }

        private void SetOnlinePreviewInteractionMode(OnlinePreviewInteractionMode mode)
        {
            cardPackOnlineInteractionMode = mode;
            if (cardPackOnlineBrowseModeButton != null && cardPackOnlineBrowseModeButton.targetGraphic is Image browseImage)
            {
                browseImage.color = mode == OnlinePreviewInteractionMode.Browse ? new Color(0f, 0.54f, 0.82f, 0.88f) : new Color(1f, 1f, 1f, 0.10f);
            }
            if (cardPackOnlineSingleSelectButton != null && cardPackOnlineSingleSelectButton.targetGraphic is Image singleImage)
            {
                singleImage.color = mode == OnlinePreviewInteractionMode.SingleSelect ? new Color(0f, 0.54f, 0.82f, 0.88f) : new Color(1f, 1f, 1f, 0.10f);
            }
            if (cardPackOnlineMultiSelectButton != null && cardPackOnlineMultiSelectButton.targetGraphic is Image multiImage)
            {
                multiImage.color = mode == OnlinePreviewInteractionMode.MultiSelect ? new Color(0f, 0.54f, 0.82f, 0.88f) : new Color(1f, 1f, 1f, 0.10f);
            }

            if (mode == OnlinePreviewInteractionMode.Browse)
            {
                for (int i = 0; i < cardPackOnlinePreviewItems.Count; i++)
                {
                    if (cardPackOnlinePreviewItems[i] != null)
                    {
                        cardPackOnlinePreviewItems[i].IsSelected = false;
                        RefreshOnlinePreviewItemSelection(cardPackOnlinePreviewItems[i]);
                    }
                }
            }

            UpdateOnlinePreviewSelectionState();
        }

        private void EnsureOnlineFavoritesLoaded()
        {
            if (cardPackOnlineFavorites.Count > 0)
            {
                return;
            }

            string json = PlayerPrefs.GetString(CardPackOnlineFavoritesPrefsKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                var store = JsonUtility.FromJson<OnlineFavoriteStore>(json);
                if (store != null && store.Items != null)
                {
                    cardPackOnlineFavorites.AddRange(store.Items.Where(item =>
                        item != null && !string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(item.Url)));
                }
            }

            if (cardPackOnlineFavorites.Count == 0)
            {
                cardPackOnlineFavorites.Add(new OnlineFavoriteEntry
                {
                    Name = "Pornstars",
                    Url = "https://www.pornpics.com/zh/pornstars/"
                });
                SaveOnlineFavorites();
            }
        }

        private void SaveOnlineFavorites()
        {
            var store = new OnlineFavoriteStore
            {
                Items = cardPackOnlineFavorites
                    .Where(item => item != null && !string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(item.Url))
                    .ToList()
            };
            PlayerPrefs.SetString(CardPackOnlineFavoritesPrefsKey, JsonUtility.ToJson(store));
            PlayerPrefs.Save();
        }

        private void RefreshOnlineFavoritesList()
        {
            if (cardPackOnlineFavoritesContent == null)
            {
                return;
            }

            for (int i = cardPackOnlineFavoritesContent.childCount - 1; i >= 0; i--)
            {
                Destroy(cardPackOnlineFavoritesContent.GetChild(i).gameObject);
            }
            cardPackOnlineFavoriteButtons.Clear();
            cardPackOnlineFavoriteButtonTexts.Clear();

            for (int i = 0; i < cardPackOnlineFavorites.Count; i++)
            {
                int idx = i;
                var entry = cardPackOnlineFavorites[i];
                var btnObj = CreateButton("Favorite" + i, cardPackOnlineFavoritesContent, entry.Name, idx == selectedOnlineFavoriteIndex ? new Color(0f, 0.54f, 0.82f, 0.88f) : new Color(1f, 1f, 1f, 0.10f));
                var btnRt = btnObj.GetComponent<RectTransform>();
                btnRt.sizeDelta = new Vector2(0f, 42f);
                var layout = btnObj.AddComponent<LayoutElement>();
                layout.preferredHeight = 42f;
                var btn = btnObj.GetComponent<Button>();
                btn.onClick.AddListener(() => SelectOnlineFavorite(idx));
                cardPackOnlineFavoriteButtons.Add(btn);
                cardPackOnlineFavoriteButtonTexts.Add(btnObj.GetComponentInChildren<Text>());
            }
        }

        private void SelectOnlineFavorite(int index)
        {
            if (index < 0 || index >= cardPackOnlineFavorites.Count)
            {
                return;
            }

            selectedOnlineFavoriteIndex = index;
            var entry = cardPackOnlineFavorites[index];
            if (cardPackOnlineUrlInput != null)
            {
                cardPackOnlineUrlInput.SetTextWithoutNotify(entry.Url);
            }
            if (cardPackOnlineFavoriteNameInput != null)
            {
                cardPackOnlineFavoriteNameInput.SetTextWithoutNotify(entry.Name);
            }
            RefreshOnlineFavoritesList();
        }

        private void AddCurrentOnlineFavorite()
        {
            string url = NormalizeWebImportUrl(cardPackOnlineUrlInput != null ? cardPackOnlineUrlInput.text : string.Empty);
            string name = (cardPackOnlineFavoriteNameInput != null ? cardPackOnlineFavoriteNameInput.text : string.Empty)?.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "常用地址 " + (cardPackOnlineFavorites.Count + 1);
            }

            cardPackOnlineFavorites.Add(new OnlineFavoriteEntry { Name = name, Url = url });
            selectedOnlineFavoriteIndex = cardPackOnlineFavorites.Count - 1;
            SaveOnlineFavorites();
            RefreshOnlineFavoritesList();
        }

        private void RenameSelectedOnlineFavorite()
        {
            if (selectedOnlineFavoriteIndex < 0 || selectedOnlineFavoriteIndex >= cardPackOnlineFavorites.Count || cardPackOnlineFavoriteNameInput == null)
            {
                return;
            }

            string name = (cardPackOnlineFavoriteNameInput.text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            cardPackOnlineFavorites[selectedOnlineFavoriteIndex].Name = name;
            SaveOnlineFavorites();
            RefreshOnlineFavoritesList();
        }

        private void DeleteSelectedOnlineFavorite()
        {
            if (selectedOnlineFavoriteIndex < 0 || selectedOnlineFavoriteIndex >= cardPackOnlineFavorites.Count)
            {
                return;
            }

            cardPackOnlineFavorites.RemoveAt(selectedOnlineFavoriteIndex);
            selectedOnlineFavoriteIndex = Mathf.Clamp(selectedOnlineFavoriteIndex - 1, -1, cardPackOnlineFavorites.Count - 1);
            SaveOnlineFavorites();
            RefreshOnlineFavoritesList();
            if (selectedOnlineFavoriteIndex >= 0)
            {
                SelectOnlineFavorite(selectedOnlineFavoriteIndex);
            }
            else if (cardPackOnlineFavoriteNameInput != null)
            {
                cardPackOnlineFavoriteNameInput.SetTextWithoutNotify(string.Empty);
            }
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

            var leftTapZone = CreateRect("PreviewLeftTapZone", previewOverlay);
            leftTapZone.anchorMin = new Vector2(0f, 0f);
            leftTapZone.anchorMax = new Vector2(0.5f, 1f);
            leftTapZone.offsetMin = Vector2.zero;
            leftTapZone.offsetMax = new Vector2(0f, -88f);
            var leftTapImage = leftTapZone.gameObject.AddComponent<Image>();
            leftTapImage.color = new Color(1f, 1f, 1f, 0.001f);
            var leftTapButton = leftTapZone.gameObject.AddComponent<Button>();
            leftTapButton.targetGraphic = leftTapImage;
            leftTapButton.onClick.AddListener(ShowPreviousPreviewImage);
            leftTapZone.SetAsFirstSibling();

            var rightTapZone = CreateRect("PreviewRightTapZone", previewOverlay);
            rightTapZone.anchorMin = new Vector2(0.5f, 0f);
            rightTapZone.anchorMax = new Vector2(1f, 1f);
            rightTapZone.offsetMin = Vector2.zero;
            rightTapZone.offsetMax = new Vector2(0f, -88f);
            var rightTapImage = rightTapZone.gameObject.AddComponent<Image>();
            rightTapImage.color = new Color(1f, 1f, 1f, 0.001f);
            var rightTapButton = rightTapZone.gameObject.AddComponent<Button>();
            rightTapButton.targetGraphic = rightTapImage;
            rightTapButton.onClick.AddListener(ShowNextPreviewImage);
            rightTapZone.SetAsFirstSibling();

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

            var closeBtn = CreateButton("PreviewClose", previewOverlay, "关闭", new Color(0f, 0f, 0f, 0.32f));
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.pivot = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-18f, -18f);
            closeRt.sizeDelta = new Vector2(96f, 40f);
            closeBtn.GetComponent<Button>().onClick.AddListener(HidePreview);

            previewOverlayPageText = CreateText("PreviewPage", previewOverlay, "", 24, TextAnchor.UpperCenter);
            previewOverlayPageText.rectTransform.anchorMin = new Vector2(0f, 1f);
            previewOverlayPageText.rectTransform.anchorMax = new Vector2(1f, 1f);
            previewOverlayPageText.rectTransform.pivot = new Vector2(0.5f, 1f);
            previewOverlayPageText.rectTransform.anchoredPosition = new Vector2(0f, -18f);
            previewOverlayPageText.rectTransform.sizeDelta = new Vector2(0f, 30f);
            previewOverlayPageText.raycastTarget = false;
            RegisterText(previewOverlayPageText);

            var tip = CreateText("Tip", previewOverlay, "点击左侧或右侧切换，右上角关闭", 24, TextAnchor.LowerCenter);
            tip.rectTransform.anchorMin = new Vector2(0f, 0f);
            tip.rectTransform.anchorMax = new Vector2(1f, 0f);
            tip.rectTransform.pivot = new Vector2(0.5f, 0f);
            tip.rectTransform.anchoredPosition = new Vector2(0f, 38f);
            tip.rectTransform.sizeDelta = new Vector2(0f, 32f);
            tip.raycastTarget = false;
            RegisterText(tip);
            RegisterMutedText(tip);
            closeRt.SetAsLastSibling();
        }

        private void BuildCardPackSettingsPanel()
        {
            cardPackSettingsPanel = CreateRect("CardPackSettingsPanel", cardPackPanel);
            cardPackSettingsPanel.anchorMin = new Vector2(0.5f, 0.5f);
            cardPackSettingsPanel.anchorMax = new Vector2(0.5f, 0.5f);
            cardPackSettingsPanel.pivot = new Vector2(0.5f, 0.5f);
            cardPackSettingsPanel.sizeDelta = new Vector2(620f, 380f);
            cardPackSettingsPanel.anchoredPosition = Vector2.zero;
            cardPackSettingsPanel.gameObject.SetActive(false);

            var bg = CreateImage("BG", cardPackSettingsPanel, new Color(0f, 0f, 0f, 0.92f));
            Stretch(bg.rectTransform);

            var title = CreateText("Title", cardPackSettingsPanel, "卡牌包设置", 34, TextAnchor.UpperLeft);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.pivot = new Vector2(0f, 1f);
            title.rectTransform.anchoredPosition = new Vector2(18f, -16f);
            title.rectTransform.sizeDelta = new Vector2(-36f, 40f);
            RegisterText(title);

            var closeBtn = CreateButton("Close", cardPackSettingsPanel, "关闭", new Color(0.22f, 0.22f, 0.22f, 0.9f));
            var closeRt = closeBtn.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.pivot = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-18f, -16f);
            closeRt.sizeDelta = new Vector2(96f, 38f);
            closeBtn.GetComponent<Button>().onClick.AddListener(CloseCardPackSettingsPanel);

            cardPackImportNameInput = CreateInputField("ImportName", cardPackSettingsPanel, "卡牌包名称（可选）", 24);
            var nameRt = cardPackImportNameInput.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0f, 1f);
            nameRt.anchorMax = new Vector2(1f, 1f);
            nameRt.pivot = new Vector2(0f, 1f);
            nameRt.offsetMin = new Vector2(18f, -92f);
            nameRt.offsetMax = new Vector2(-18f, -52f);

            cardPackImportUrlInput = CreateInputField("ImportUrl", cardPackSettingsPanel, "输入网页网址，自动抓取图片", 24);
            var urlRt = cardPackImportUrlInput.GetComponent<RectTransform>();
            urlRt.anchorMin = new Vector2(0f, 1f);
            urlRt.anchorMax = new Vector2(1f, 1f);
            urlRt.pivot = new Vector2(0f, 1f);
            urlRt.offsetMin = new Vector2(18f, -146f);
            urlRt.offsetMax = new Vector2(-210f, -106f);

            cardPackImportLimitInput = CreateInputField("ImportLimit", cardPackSettingsPanel, "数量上限", 22);
            var limitRt = cardPackImportLimitInput.GetComponent<RectTransform>();
            limitRt.anchorMin = new Vector2(1f, 1f);
            limitRt.anchorMax = new Vector2(1f, 1f);
            limitRt.pivot = new Vector2(1f, 1f);
            limitRt.anchoredPosition = new Vector2(-18f, -106f);
            limitRt.sizeDelta = new Vector2(180f, 40f);
            cardPackImportLimitInput.SetTextWithoutNotify("24");

            var importBtn = CreateButton("Import", cardPackSettingsPanel, "从网页导入", new Color(0f, 0.54f, 0.82f, 0.92f));
            var importRt = importBtn.GetComponent<RectTransform>();
            importRt.anchorMin = new Vector2(0f, 1f);
            importRt.anchorMax = new Vector2(0f, 1f);
            importRt.pivot = new Vector2(0f, 1f);
            importRt.anchoredPosition = new Vector2(18f, -168f);
            importRt.sizeDelta = new Vector2(180f, 42f);
            importBtn.GetComponent<Button>().onClick.AddListener(() => StartCoroutine(ImportCardPackFromWebCoroutine()));

            var hint = CreateText("Hint", cardPackSettingsPanel, "编辑卡牌包：长按任意卡牌包，可重命名、删除或移动置顶。", 22, TextAnchor.UpperLeft);
            hint.rectTransform.anchorMin = new Vector2(0f, 1f);
            hint.rectTransform.anchorMax = new Vector2(1f, 1f);
            hint.rectTransform.pivot = new Vector2(0f, 1f);
            hint.rectTransform.anchoredPosition = new Vector2(18f, -228f);
            hint.rectTransform.sizeDelta = new Vector2(-36f, 64f);
            RegisterText(hint);
            RegisterMutedText(hint);

            cardPackImportStatusText = CreateText("Status", cardPackSettingsPanel, "", 22, TextAnchor.UpperLeft);
            cardPackImportStatusText.rectTransform.anchorMin = new Vector2(0f, 0f);
            cardPackImportStatusText.rectTransform.anchorMax = new Vector2(1f, 0f);
            cardPackImportStatusText.rectTransform.pivot = new Vector2(0f, 0f);
            cardPackImportStatusText.rectTransform.anchoredPosition = new Vector2(18f, 18f);
            cardPackImportStatusText.rectTransform.sizeDelta = new Vector2(-36f, 112f);
            RegisterText(cardPackImportStatusText);
            RegisterMutedText(cardPackImportStatusText);
        }

        private void BuildCardPackManagePanel()
        {
            cardPackManagePanel = CreateRect("CardPackManagePanel", appScreen);
            cardPackManagePanel.anchorMin = new Vector2(0.5f, 0.5f);
            cardPackManagePanel.anchorMax = new Vector2(0.5f, 0.5f);
            cardPackManagePanel.pivot = new Vector2(0.5f, 0.5f);
            cardPackManagePanel.sizeDelta = new Vector2(560f, 300f);
            cardPackManagePanel.anchoredPosition = Vector2.zero;
            cardPackManagePanel.gameObject.SetActive(false);

            var bg = CreateImage("BG", cardPackManagePanel, new Color(0f, 0f, 0f, 0.94f));
            Stretch(bg.rectTransform);

            cardPackManageTitleText = CreateText("Title", cardPackManagePanel, "编辑卡牌包", 32, TextAnchor.UpperLeft);
            cardPackManageTitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            cardPackManageTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            cardPackManageTitleText.rectTransform.pivot = new Vector2(0f, 1f);
            cardPackManageTitleText.rectTransform.anchoredPosition = new Vector2(18f, -18f);
            cardPackManageTitleText.rectTransform.sizeDelta = new Vector2(-36f, 38f);
            RegisterText(cardPackManageTitleText);

            cardPackManageRenameInput = CreateInputField("RenameInput", cardPackManagePanel, "输入新名称", 24);
            var renameRt = cardPackManageRenameInput.GetComponent<RectTransform>();
            renameRt.anchorMin = new Vector2(0f, 1f);
            renameRt.anchorMax = new Vector2(1f, 1f);
            renameRt.pivot = new Vector2(0f, 1f);
            renameRt.offsetMin = new Vector2(18f, -86f);
            renameRt.offsetMax = new Vector2(-18f, -46f);

            var renameBtn = CreateButton("Rename", cardPackManagePanel, "重命名", new Color(0f, 0.54f, 0.82f, 0.92f));
            var renameBtnRt = renameBtn.GetComponent<RectTransform>();
            renameBtnRt.anchorMin = new Vector2(0f, 1f);
            renameBtnRt.anchorMax = new Vector2(0f, 1f);
            renameBtnRt.pivot = new Vector2(0f, 1f);
            renameBtnRt.anchoredPosition = new Vector2(18f, -108f);
            renameBtnRt.sizeDelta = new Vector2(120f, 40f);
            renameBtn.GetComponent<Button>().onClick.AddListener(ApplyManagedCardPackRename);

            var moveBtn = CreateButton("Move", cardPackManagePanel, "移动置顶", new Color(0.24f, 0.24f, 0.24f, 0.92f));
            var moveBtnRt = moveBtn.GetComponent<RectTransform>();
            moveBtnRt.anchorMin = new Vector2(0f, 1f);
            moveBtnRt.anchorMax = new Vector2(0f, 1f);
            moveBtnRt.pivot = new Vector2(0f, 1f);
            moveBtnRt.anchoredPosition = new Vector2(152f, -108f);
            moveBtnRt.sizeDelta = new Vector2(140f, 40f);
            moveBtn.GetComponent<Button>().onClick.AddListener(MoveManagedCardPackToTop);

            var deleteBtn = CreateButton("Delete", cardPackManagePanel, "删除", new Color(0.54f, 0.18f, 0.18f, 0.92f));
            var deleteBtnRt = deleteBtn.GetComponent<RectTransform>();
            deleteBtnRt.anchorMin = new Vector2(0f, 1f);
            deleteBtnRt.anchorMax = new Vector2(0f, 1f);
            deleteBtnRt.pivot = new Vector2(0f, 1f);
            deleteBtnRt.anchoredPosition = new Vector2(306f, -108f);
            deleteBtnRt.sizeDelta = new Vector2(120f, 40f);
            deleteBtn.GetComponent<Button>().onClick.AddListener(DeleteManagedCardPack);

            var closeBtn = CreateButton("Close", cardPackManagePanel, "关闭", new Color(0.18f, 0.18f, 0.18f, 0.92f));
            var closeBtnRt = closeBtn.GetComponent<RectTransform>();
            closeBtnRt.anchorMin = new Vector2(1f, 1f);
            closeBtnRt.anchorMax = new Vector2(1f, 1f);
            closeBtnRt.pivot = new Vector2(1f, 1f);
            closeBtnRt.anchoredPosition = new Vector2(-18f, -18f);
            closeBtnRt.sizeDelta = new Vector2(90f, 38f);
            closeBtn.GetComponent<Button>().onClick.AddListener(CloseCardPackManagePanel);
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
            if (backButton != null)
            {
                backButton.transform.SetAsLastSibling();
            }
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
                if (backButton != null)
                {
                    backButton.transform.SetAsLastSibling();
                }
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
            linkGamePanel.offsetMin = new Vector2(24f, 120f);
            linkGamePanel.offsetMax = new Vector2(-24f, -132f);
            linkGamePanel.gameObject.SetActive(false);

            linkScoreText = CreateText("LinkScore", linkGamePanel, "分数: 0", 32, TextAnchor.UpperLeft);
            linkScoreText.rectTransform.anchorMin = new Vector2(0f, 1f);
            linkScoreText.rectTransform.anchorMax = new Vector2(1f, 1f);
            linkScoreText.rectTransform.pivot = new Vector2(0f, 1f);
            linkScoreText.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            linkScoreText.rectTransform.sizeDelta = new Vector2(-228f, 30f);
            RegisterText(linkScoreText);

            linkLevelText = CreateText("LinkLevel", linkGamePanel, "第 1/80 关", 28, TextAnchor.UpperRight);
            linkLevelText.rectTransform.anchorMin = new Vector2(0f, 1f);
            linkLevelText.rectTransform.anchorMax = new Vector2(1f, 1f);
            linkLevelText.rectTransform.pivot = new Vector2(1f, 1f);
            linkLevelText.rectTransform.anchoredPosition = new Vector2(-198f, 0f);
            linkLevelText.rectTransform.sizeDelta = new Vector2(-248f, 30f);
            RegisterText(linkLevelText);
            RegisterMutedText(linkLevelText);

            linkStatusText = CreateText("LinkStatus", linkGamePanel, "点击两个相同图案进行消除", 28, TextAnchor.UpperLeft);
            linkStatusText.rectTransform.anchorMin = new Vector2(0f, 1f);
            linkStatusText.rectTransform.anchorMax = new Vector2(1f, 1f);
            linkStatusText.rectTransform.pivot = new Vector2(0f, 1f);
            linkStatusText.rectTransform.anchoredPosition = new Vector2(0f, -28f);
            linkStatusText.rectTransform.sizeDelta = new Vector2(-12f, 26f);
            RegisterText(linkStatusText);
            RegisterMutedText(linkStatusText);

            var linkRestart = CreateButton("LinkRestart", linkGamePanel, "重新开始", new Color(0f, 0.54f, 0.82f, 1f));
            var linkRestartRt = linkRestart.GetComponent<RectTransform>();
            linkRestartRt.anchorMin = new Vector2(1f, 1f);
            linkRestartRt.anchorMax = new Vector2(1f, 1f);
            linkRestartRt.pivot = new Vector2(1f, 1f);
            linkRestartRt.sizeDelta = new Vector2(126f, 38f);
            linkRestartRt.anchoredPosition = new Vector2(0f, 0f);
            linkRestart.GetComponent<Button>().onClick.AddListener(ResetLinkGame);

            var linkShuffle = CreateButton("LinkShuffle", linkGamePanel, "洗牌", new Color(0.08f, 0.08f, 0.08f, 0.96f));
            var linkShuffleRt = linkShuffle.GetComponent<RectTransform>();
            linkShuffleRt.anchorMin = new Vector2(1f, 1f);
            linkShuffleRt.anchorMax = new Vector2(1f, 1f);
            linkShuffleRt.pivot = new Vector2(1f, 1f);
            linkShuffleRt.sizeDelta = new Vector2(88f, 38f);
            linkShuffleRt.anchoredPosition = new Vector2(-132f, 0f);
            linkShuffle.GetComponent<Button>().onClick.AddListener(ShuffleLinkBoard);

            linkGridRoot = CreateRect("LinkGridRoot", linkGamePanel);
            linkGridRoot.anchorMin = new Vector2(0f, 0f);
            linkGridRoot.anchorMax = new Vector2(1f, 1f);
            linkGridRoot.offsetMin = new Vector2(0f, 0f);
            linkGridRoot.offsetMax = new Vector2(0f, -58f);

            var linkGrid = new GameObject("LinkGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            linkGrid.transform.SetParent(linkGridRoot, false);
            var linkGridRt = linkGrid.GetComponent<RectTransform>();
            Stretch(linkGridRt);
            var linkLayout = linkGrid.GetComponent<GridLayoutGroup>();
            linkLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            linkLayout.constraintCount = linkCols;
            linkLayout.spacing = new Vector2(2f, 2f);
            linkLayout.childAlignment = TextAnchor.UpperLeft;

            linkLineOverlay = CreateRect("LinkLineOverlay", linkGridRoot);
            Stretch(linkLineOverlay);
            linkLineOverlay.SetAsLastSibling();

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
                linkCellRects.Add(cell.GetComponent<RectTransform>());
                linkCellScaleCoroutines.Add(null);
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
            starRestart.GetComponent<Button>().onClick.AddListener(ResetStarGame);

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
            Coroutine pressCoroutine = null;
            bool previewShown = false;

            void CancelLongPress(bool hidePreview)
            {
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                    pressCoroutine = null;
                }

                setPressStart(0f);
                if (hidePreview && previewShown)
                {
                    HidePreview();
                    previewShown = false;
                }
            }

            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ =>
            {
                CancelLongPress(false);
                setPressStart(Time.unscaledTime);
                pressCoroutine = StartCoroutine(LongPressPreviewCoroutine(() =>
                {
                    var sprite = getSprite();
                    if (sprite == null)
                    {
                        return;
                    }

                    setSuppressClick();
                    previewShown = true;
                    ShowPreview(sprite);
                }));
            });
            trigger.triggers.Add(down);

            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => CancelLongPress(true));
            trigger.triggers.Add(up);

            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => CancelLongPress(false));
            trigger.triggers.Add(exit);

            var beginDrag = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
            beginDrag.callback.AddListener(_ => CancelLongPress(false));
            trigger.triggers.Add(beginDrag);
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
                backImage.color = new Color(0f, 0f, 0f, 0.88f);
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
                linkGamePanel.offsetMin = new Vector2(contentLeft - 12f, 120f);
                linkGamePanel.offsetMax = new Vector2(-contentRight + 12f, -132f);
                ResizeLinkGridCells();
            }

            if (starGamePanel != null)
            {
                starGamePanel.offsetMin = new Vector2(contentLeft, 160f);
                starGamePanel.offsetMax = new Vector2(-contentRight, -220f);
                ResizeGridCells(starGamePanel, "StarGrid", starCols, 6f, starRows);
            }

            ResizeCardPackGridCells();
            ResizeCardPackOnlinePreviewCells();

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
                yield return new WaitForSeconds(UnityEngine.Random.Range(8.5f, 14.5f));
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
            StopMiniGameTransientState();
            if (hubContent != null)
            {
                hubContent.gameObject.SetActive(false);
            }
            if (cardPackPanel != null)
            {
                cardPackPanel.gameObject.SetActive(false);
            }
            if (cardPackOnlineLoadCoroutine != null)
            {
                StopCoroutine(cardPackOnlineLoadCoroutine);
                cardPackOnlineLoadCoroutine = null;
                if (cardPackOnlineLoadButton != null)
                {
                    cardPackOnlineLoadButton.interactable = true;
                }
            }
            if (cardPackOnlineSaveCoroutine != null)
            {
                StopCoroutine(cardPackOnlineSaveCoroutine);
                cardPackOnlineSaveCoroutine = null;
            }
            if (cardPackSettingsPanel != null)
            {
                CloseCardPackSettingsPanel();
            }
            if (cardPackManagePanel != null)
            {
                cardPackManagePanel.gameObject.SetActive(false);
            }
            if (cardPackDetailPanel != null && cardPackDetailPanel.gameObject.activeSelf)
            {
                CloseCardPackDetail();
            }
            else
            {
                HidePreview();
            }
            currentManagedPack = null;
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
                    if (cardPackGridDirty || cardPackGridContent == null || cardPackGridContent.childCount == 0)
                    {
                        ScheduleCardPackRefresh(false);
                    }
                    else
                    {
                        UpdateCardPackHint();
                    }
                    break;
                case MenuTarget.LinkGame:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "连连看";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    appActionButton.gameObject.SetActive(false);
                    if (linkGamePanel != null) linkGamePanel.gameObject.SetActive(true);
                    ResetLinkGame();
                    break;
                case MenuTarget.StarGame:
                    appTitle.gameObject.SetActive(true);
                    appTitle.text = "消灭星星";
                    settingsPanel.gameObject.SetActive(false);
                    appDescription.gameObject.SetActive(false);
                    appActionButton.gameObject.SetActive(false);
                    if (starGamePanel != null) starGamePanel.gameObject.SetActive(true);
                    ResetStarGame();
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

        private void ResizeLinkGridCells()
        {
            if (linkGridRoot == null)
            {
                return;
            }

            var grid = linkGridRoot.Find("LinkGrid");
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

            const float spacing = 2f;
            const float posterAspect = 1.42f;
            float maxCellWidth = (width - spacing * (linkCols - 1)) / linkCols;
            float maxCellHeight = (height - spacing * (linkRows - 1)) / linkRows;

            float cellWidth = Mathf.Min(maxCellWidth, maxCellHeight / posterAspect);
            float cellHeight = cellWidth * posterAspect;

            float usedWidth = cellWidth * linkCols + spacing * (linkCols - 1);
            float usedHeight = cellHeight * linkRows + spacing * (linkRows - 1);
            int horizontalInset = Mathf.Max(0, Mathf.RoundToInt((width - usedWidth) * 0.5f));
            int topInset = Mathf.Max(0, Mathf.RoundToInt((height - usedHeight) * 0.5f));

            layout.spacing = new Vector2(spacing, spacing);
            layout.cellSize = new Vector2(Mathf.Floor(cellWidth), Mathf.Floor(cellHeight));
            layout.padding = new RectOffset(horizontalInset, horizontalInset, topInset, 0);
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

        private void ResizeCardPackOnlinePreviewCells()
        {
            if (cardPackOnlinePreviewLayout == null || cardPackOnlinePreviewScroll == null || cardPackOnlinePreviewScroll.viewport == null)
            {
                return;
            }

            float width = cardPackOnlinePreviewScroll.viewport.rect.width;
            if (width < 1f)
            {
                return;
            }

            float spacing = cardPackOnlinePreviewLayout.spacing.x;
            int columns = width >= 540f ? 2 : 1;
            float cellWidth = (width - spacing * (columns - 1)) / columns;
            cellWidth = Mathf.Max(180f, Mathf.Floor(cellWidth));
            float cellHeight = Mathf.Floor(cellWidth * 1.42f + 88f);
            cardPackOnlinePreviewLayout.constraintCount = columns;
            cardPackOnlinePreviewLayout.cellSize = new Vector2(cellWidth, cellHeight);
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
            EnsureImportedCardPacksLoaded();

            bool loadedFromManifest = TryLoadCardPacksFromManifest();
            if (!loadedFromManifest)
            {
                LoadCardPacksFromDirectory();
            }
            LoadImportedCardPacks();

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

        private void EnsureImportedCardPacksLoaded()
        {
            importedCardPacksById.Clear();
            string json = PlayerPrefs.GetString(ImportedCardPacksPrefsKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return;
            }

            var store = JsonUtility.FromJson<ImportedCardPackStore>(json);
            if (store == null || store.Items == null)
            {
                return;
            }

            foreach (var item in store.Items)
            {
                if (item == null || string.IsNullOrEmpty(item.Id) || item.Files == null || item.Files.Count == 0)
                {
                    continue;
                }

                importedCardPacksById[item.Id] = item;
            }
        }

        private void SaveImportedCardPacks()
        {
            var store = new ImportedCardPackStore
            {
                Items = importedCardPacksById.Values
                    .Where(item => item != null && !string.IsNullOrEmpty(item.Id) && item.Files != null && item.Files.Count > 0)
                    .OrderByDescending(item =>
                    {
                        var entry = cardPacks.FirstOrDefault(pack => pack != null && pack.IsImported && pack.ImportedId == item.Id);
                        return entry != null && TryGetCardPackMetadata(entry, out var metadata) ? metadata.PinnedOrder : -1;
                    })
                    .ThenBy(item => item.Name, System.StringComparer.Ordinal)
                    .ToList()
            };

            PlayerPrefs.SetString(ImportedCardPacksPrefsKey, JsonUtility.ToJson(store));
            PlayerPrefs.Save();
        }

        private void LoadImportedCardPacks()
        {
            foreach (var record in importedCardPacksById.Values.OrderBy(item => item.Name, System.StringComparer.Ordinal))
            {
                if (record == null || record.Files == null || record.Files.Count == 0)
                {
                    continue;
                }

                var entry = new CardPackEntry
                {
                    Name = string.IsNullOrWhiteSpace(record.Name) ? "Imported Pack" : record.Name.Trim(),
                    IsImported = true,
                    ImportedId = record.Id
                };

                foreach (var file in record.Files)
                {
                    if (string.IsNullOrWhiteSpace(file))
                    {
                        continue;
                    }

                    string path = ToPersistentCardPath(record.Id, file);
                    if (!File.Exists(path))
                    {
                        continue;
                    }

                    string spritePath = PersistentSpritePath(record.Id, file);
                    entry.Images.Add(spritePath);
                    allCardImagePaths.Add(spritePath);
                }

                FinalizeCardPackEntry(entry);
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
                || (!metadata.IsFavorite && !metadata.IsHidden && string.IsNullOrWhiteSpace(metadata.Alias) && metadata.PinnedOrder <= 0);
        }

        private string GetCardPackKey(CardPackEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            if (entry.IsImported && !string.IsNullOrEmpty(entry.ImportedId))
            {
                return "imported|" + entry.ImportedId;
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

            var baseSorted = query.ToList();
            filteredCardPacks.AddRange(baseSorted
                .Select((entry, index) => new { entry, index })
                .OrderByDescending(item =>
                {
                    if (TryGetCardPackMetadata(item.entry, out var metadata))
                    {
                        return metadata.PinnedOrder;
                    }
                    return -1;
                })
                .ThenBy(item => item.index)
                .Select(item => item.entry));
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
            MarkCardPackGridDirty();
        }

        private void ToggleCardPackSettingsPanel()
        {
            if (cardPackSettingsPanel == null)
            {
                return;
            }

            CloseCardPackManagePanel();
            bool next = !cardPackSettingsPanel.gameObject.activeSelf;
            cardPackSettingsPanel.gameObject.SetActive(next);
            if (next && cardPackImportStatusText != null)
            {
                cardPackImportStatusText.text = "输入网页网址后，自动抓取页面内图片并创建卡牌包。";
            }
            if (next && cardPackImportLimitInput != null && string.IsNullOrWhiteSpace(cardPackImportLimitInput.text))
            {
                cardPackImportLimitInput.SetTextWithoutNotify("24");
            }
            if (next)
            {
                cardPackSettingsPanel.SetAsLastSibling();
            }
        }

        private void CloseCardPackSettingsPanel()
        {
            if (cardPackSettingsPanel == null)
            {
                return;
            }

            cardPackSettingsPanel.gameObject.SetActive(false);
            if (cardPackImportStatusText != null)
            {
                cardPackImportStatusText.text = string.Empty;
            }
        }

        private void MarkCardPackGridDirty(bool refreshIfVisible = true)
        {
            cardPackGridDirty = true;
            if (refreshIfVisible && currentTarget == MenuTarget.CardPack && cardPackPanel != null && cardPackPanel.gameObject.activeSelf)
            {
                ScheduleCardPackRefresh(false);
            }
        }

        private void ScheduleCardPackRefresh(bool immediate)
        {
            if (cardPackGridRefreshCoroutine != null)
            {
                StopCoroutine(cardPackGridRefreshCoroutine);
                cardPackGridRefreshCoroutine = null;
            }

            if (immediate)
            {
                RefreshCardPackGrid();
                return;
            }

            cardPackGridRefreshCoroutine = StartCoroutine(RefreshCardPackGridNextFrame());
        }

        private IEnumerator RefreshCardPackGridNextFrame()
        {
            yield return null;
            cardPackGridRefreshCoroutine = null;
            RefreshCardPackGrid();
        }

        private IEnumerator PrewarmCardPacksAfterBoot()
        {
            yield return null;
            if (!cardPacksLoaded)
            {
                EnsureCardPacksLoaded();
                cardPackGridDirty = true;
            }
        }

        private void OpenCardPackManagePanel(CardPackEntry pack)
        {
            if (pack == null || cardPackManagePanel == null)
            {
                return;
            }

            currentManagedPack = pack;
            cardPackManagePanel.gameObject.SetActive(true);
            if (cardPackManageTitleText != null)
            {
                cardPackManageTitleText.text = "编辑: " + GetCardPackDisplayName(pack);
            }
            if (cardPackManageRenameInput != null)
            {
                cardPackManageRenameInput.SetTextWithoutNotify(GetCardPackDisplayName(pack));
            }
        }

        private void CloseCardPackManagePanel()
        {
            currentManagedPack = null;
            if (cardPackManagePanel != null)
            {
                cardPackManagePanel.gameObject.SetActive(false);
            }
        }

        private void ApplyManagedCardPackRename()
        {
            if (currentManagedPack == null || cardPackManageRenameInput == null)
            {
                return;
            }

            string alias = (cardPackManageRenameInput.text ?? string.Empty).Trim();
            var metadata = GetOrCreateCardPackMetadata(currentManagedPack);
            if (metadata == null)
            {
                return;
            }

            metadata.Alias = alias;
            TouchCardPackMetadata(metadata);
            SaveCardPackMetadata();

            if (currentManagedPack.IsImported && importedCardPacksById.TryGetValue(currentManagedPack.ImportedId, out var record))
            {
                record.Name = string.IsNullOrWhiteSpace(alias) ? currentManagedPack.Name : alias;
                currentManagedPack.Name = record.Name;
                SaveImportedCardPacks();
            }

            MarkCardPackGridDirty();
            RefreshCurrentCardPackPresentation();
            CloseCardPackManagePanel();
        }

        private void MoveManagedCardPackToTop()
        {
            if (currentManagedPack == null)
            {
                return;
            }

            var metadata = GetOrCreateCardPackMetadata(currentManagedPack);
            if (metadata == null)
            {
                return;
            }

            cardPackMetadataRevision++;
            metadata.PinnedOrder = cardPackMetadataRevision;
            metadata.UpdatedOrder = cardPackMetadataRevision;
            SaveCardPackMetadata();
            MarkCardPackGridDirty();
            CloseCardPackManagePanel();
        }

        private void DeleteManagedCardPack()
        {
            if (currentManagedPack == null)
            {
                return;
            }

            if (currentManagedPack.IsImported && importedCardPacksById.TryGetValue(currentManagedPack.ImportedId, out var record))
            {
                string dir = ImportedCardPackDirectory(record.Id);
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
                importedCardPacksById.Remove(record.Id);
                SaveImportedCardPacks();
                cardPacksLoaded = false;
                EnsureCardPacksLoaded();
                MarkCardPackGridDirty();
            }
            else
            {
                var metadata = GetOrCreateCardPackMetadata(currentManagedPack);
                if (metadata != null)
                {
                    metadata.IsHidden = true;
                    TouchCardPackMetadata(metadata);
                    SaveCardPackMetadata();
                    MarkCardPackGridDirty();
                    RefreshCurrentCardPackPresentation();
                }
            }

            CloseCardPackManagePanel();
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
            MarkCardPackGridDirty();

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

            if (cardPackGridLoadCoroutine != null)
            {
                StopCoroutine(cardPackGridLoadCoroutine);
                cardPackGridLoadCoroutine = null;
            }
            if (cardPackGridEnsureVisibleCoroutine != null)
            {
                StopCoroutine(cardPackGridEnsureVisibleCoroutine);
                cardPackGridEnsureVisibleCoroutine = null;
            }
            if (cardPackCoverLoadCoroutine != null)
            {
                StopCoroutine(cardPackCoverLoadCoroutine);
                cardPackCoverLoadCoroutine = null;
            }
            pendingCardPackCoverLoads.Clear();

            RecycleAllCardPackGridItems();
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
            cardPackGridDirty = false;

            TryLoadNextCardPackGridPage(true);
            cardPackGridEnsureVisibleCoroutine = StartCoroutine(EnsureCardPackGridVisibleNextFrame());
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
            if (cardPackGridLoadCoroutine == null)
            {
                cardPackGridLoadCoroutine = StartCoroutine(LoadCardPackGridPageCoroutine());
            }
        }

        private IEnumerator EnsureCardPackGridVisibleNextFrame()
        {
            yield return null;
            cardPackGridEnsureVisibleCoroutine = null;
            ResizeCardPackGridCells();
            if (cardPackGridContent == null || filteredCardPacks.Count == 0 || GetActiveCardPackGridItemCount() > 0)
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
            cardPackGridLoadCoroutine = null;
            cardPackLastRenderCostMs = (Time.realtimeSinceStartup - cardPackLastRenderStartTime) * 1000f;
            UpdateCardPackHint();
        }

        private void RecycleAllCardPackGridItems()
        {
            if (cardPackGridContent == null || cardPackGridPoolRoot == null)
            {
                return;
            }

            for (int i = cardPackGridContent.childCount - 1; i >= 0; i--)
            {
                var child = cardPackGridContent.GetChild(i) as RectTransform;
                if (child == null)
                {
                    continue;
                }

                child.SetParent(cardPackGridPoolRoot, false);
                child.gameObject.SetActive(false);
            }
        }

        private int GetActiveCardPackGridItemCount()
        {
            if (cardPackGridContent == null)
            {
                return 0;
            }

            int active = 0;
            for (int i = 0; i < cardPackGridContent.childCount; i++)
            {
                if (cardPackGridContent.GetChild(i).gameObject.activeSelf)
                {
                    active++;
                }
            }
            return active;
        }

        private void CreateCardPackGridItem(int index)
        {
            if (index < 0 || index >= filteredCardPacks.Count)
            {
                return;
            }

            int idx = index;
            var pack = filteredCardPacks[index];
            GameObject item;
            if (cardPackGridPoolRoot != null && cardPackGridPoolRoot.childCount > 0)
            {
                item = cardPackGridPoolRoot.GetChild(0).gameObject;
                item.transform.SetParent(cardPackGridContent, false);
                item.SetActive(true);
            }
            else
            {
                item = new GameObject("Pack" + index, typeof(RectTransform), typeof(Image), typeof(Button));
                item.transform.SetParent(cardPackGridContent, false);
            }
            item.name = "Pack" + index;
            var img = item.GetComponent<Image>();
            img.color = IsCardPackFavorite(pack) ? new Color(0.30f, 0.22f, 0.05f, 1f) : new Color(0.18f, 0.18f, 0.18f, 1f);
            var outline = item.GetComponent<Outline>();
            if (outline == null)
            {
                outline = item.AddComponent<Outline>();
            }
            outline.effectColor = new Color(1f, 1f, 1f, 0.12f);
            outline.effectDistance = new Vector2(1f, -1f);
            var btn = item.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.RemoveAllListeners();
            Coroutine pressCoroutine = null;
            bool suppressClick = false;

            var coverTransform = item.transform.Find("Cover");
            var cover = coverTransform != null ? coverTransform.GetComponent<Image>() : CreateImage("Cover", item.transform, Color.white);
            var coverRt = cover.rectTransform;
            coverRt.anchorMin = new Vector2(0f, 0f);
            coverRt.anchorMax = new Vector2(1f, 1f);
            coverRt.offsetMin = new Vector2(0f, 28f);
            coverRt.offsetMax = new Vector2(0f, 0f);
            cover.preserveAspect = true;
            cover.sprite = null;
            cover.GetComponent<RectTransform>().SetAsFirstSibling();
            var placeholderTransform = item.transform.Find("Placeholder");
            var placeholder = placeholderTransform != null ? placeholderTransform.GetComponent<Text>() : null;
            if (placeholder == null)
            {
                placeholder = CreateText("Placeholder", item.transform, "封面加载中...", 18, TextAnchor.MiddleCenter);
                placeholder.color = new Color(1f, 1f, 1f, 0.78f);
                RegisterText(placeholder);
            }
            placeholder.rectTransform.anchorMin = new Vector2(0f, 0f);
            placeholder.rectTransform.anchorMax = new Vector2(1f, 1f);
            placeholder.rectTransform.offsetMin = new Vector2(8f, 34f);
            placeholder.rectTransform.offsetMax = new Vector2(-8f, -8f);
            placeholder.text = "封面加载中...";
            placeholder.gameObject.SetActive(true);
            QueueCardPackCoverLoad(cover, placeholder, pack.CoverResourcePath);
            btn.onClick.AddListener(() =>
            {
                if (suppressClick)
                {
                    suppressClick = false;
                    return;
                }
                OnCardPackGridItemClick(idx, cover);
            });

            var trigger = item.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = item.AddComponent<EventTrigger>();
            }
            trigger.triggers.Clear();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ =>
            {
                ForwardCardPackGridScrollEvent(_, (scroll, ped) => scroll.OnInitializePotentialDrag(ped));
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                }
                pressCoroutine = StartCoroutine(LongPressPreviewCoroutine(() =>
                {
                    suppressClick = true;
                    OpenCardPackManagePanel(pack);
                }));
            });
            trigger.triggers.Add(down);

            var beginDrag = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
            beginDrag.callback.AddListener(data =>
            {
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                    pressCoroutine = null;
                }
                ForwardCardPackGridScrollEvent(data, (scroll, ped) => scroll.OnBeginDrag(ped));
            });
            trigger.triggers.Add(beginDrag);

            var drag = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
            drag.callback.AddListener(data =>
            {
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                    pressCoroutine = null;
                }
                ForwardCardPackGridScrollEvent(data, (scroll, ped) => scroll.OnDrag(ped));
            });
            trigger.triggers.Add(drag);

            var endDrag = new EventTrigger.Entry { eventID = EventTriggerType.EndDrag };
            endDrag.callback.AddListener(data =>
            {
                ForwardCardPackGridScrollEvent(data, (scroll, ped) => scroll.OnEndDrag(ped));
            });
            trigger.triggers.Add(endDrag);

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

            string title = GetCardPackDisplayName(pack);
            if (IsCardPackFavorite(pack))
            {
                title = "★ " + title;
            }

            var nameTransform = item.transform.Find("Name");
            var name = nameTransform != null ? nameTransform.GetComponent<Text>() : CreateText("Name", item.transform, title, 20, TextAnchor.MiddleLeft);
            name.text = title;
            name.rectTransform.anchorMin = new Vector2(0f, 0f);
            name.rectTransform.anchorMax = new Vector2(1f, 0f);
            name.rectTransform.pivot = new Vector2(0f, 0f);
            name.rectTransform.anchoredPosition = new Vector2(6f, 4f);
            name.rectTransform.sizeDelta = new Vector2(-12f, 24f);
            name.horizontalOverflow = HorizontalWrapMode.Wrap;
            if (!allMenuTexts.Contains(name))
            {
                RegisterText(name);
            }
        }

        private void ForwardCardPackGridScrollEvent(BaseEventData data, Action<ScrollRect, PointerEventData> forwarder)
        {
            if (cardPackGridScroll == null || data == null || forwarder == null)
            {
                return;
            }

            if (data is PointerEventData ped)
            {
                forwarder(cardPackGridScroll, ped);
            }
        }

        private void QueueCardPackCoverLoad(Image cover, Text placeholder, string resourcePath)
        {
            if (cover == null || string.IsNullOrEmpty(resourcePath))
            {
                return;
            }

            pendingCardPackCoverLoads.Enqueue(new PendingCardPackCoverLoad
            {
                Cover = cover,
                Placeholder = placeholder,
                ResourcePath = resourcePath
            });

            if (cardPackCoverLoadCoroutine == null)
            {
                cardPackCoverLoadCoroutine = StartCoroutine(LoadCardPackCoverSpritesCoroutine());
            }
        }

        private IEnumerator LoadCardPackCoverSpritesCoroutine()
        {
            while (pendingCardPackCoverLoads.Count > 0)
            {
                int batch = Mathf.Min(3, pendingCardPackCoverLoads.Count);
                for (int i = 0; i < batch; i++)
                {
                    var pending = pendingCardPackCoverLoads.Dequeue();
                    if (pending == null || pending.Cover == null)
                    {
                        continue;
                    }

                    var sprite = GetCardSprite(pending.ResourcePath);
                    pending.Cover.sprite = sprite;
                    if (pending.Placeholder != null)
                    {
                        pending.Placeholder.text = sprite != null ? string.Empty : "封面缺失\n点击重试";
                        pending.Placeholder.gameObject.SetActive(sprite == null);
                    }
                }

                UpdateCardPackHint();
                yield return null;
            }

            cardPackCoverLoadCoroutine = null;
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

        private static string ImportedCardPackRootDirectory()
        {
            return Path.Combine(Application.persistentDataPath, "ImportedCardPacks");
        }

        private static string ImportedCardPackDirectory(string packId)
        {
            return Path.Combine(ImportedCardPackRootDirectory(), packId ?? "pack");
        }

        private static string ToPersistentCardPath(string packId, string fileName)
        {
            return Path.Combine(ImportedCardPackDirectory(packId), fileName ?? string.Empty);
        }

        private static string PersistentSpritePath(string packId, string fileName)
        {
            return $"persistent://{packId}/{fileName}";
        }

        private static bool TryParsePersistentSpritePath(string path, out string packId, out string fileName)
        {
            packId = string.Empty;
            fileName = string.Empty;
            if (string.IsNullOrEmpty(path) || !path.StartsWith("persistent://"))
            {
                return false;
            }

            string rel = path.Substring("persistent://".Length);
            int split = rel.IndexOf('/');
            if (split <= 0 || split >= rel.Length - 1)
            {
                return false;
            }

            packId = rel.Substring(0, split);
            fileName = rel.Substring(split + 1);
            return !string.IsNullOrEmpty(packId) && !string.IsNullOrEmpty(fileName);
        }

        private static Uri ForceHttpsUri(Uri uri)
        {
            if (uri == null || !string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            {
                return uri;
            }

            var builder = new UriBuilder(uri)
            {
                Scheme = Uri.UriSchemeHttps,
                Port = -1
            };
            return builder.Uri;
        }

        private static string NormalizeWebImportUrl(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                return string.Empty;
            }

            string normalized = rawUrl.Trim();
            if (!normalized.Contains("://"))
            {
                normalized = "https://" + normalized.TrimStart('/');
            }

            return normalized;
        }

        private static string NormalizeImgCandidate(string rawSrc)
        {
            if (string.IsNullOrWhiteSpace(rawSrc))
            {
                return string.Empty;
            }

            string normalized = rawSrc.Trim();
            if (normalized.Contains(","))
            {
                normalized = normalized.Split(',')[0].Trim();
            }
            if (normalized.Contains(" "))
            {
                normalized = normalized.Split(' ')[0].Trim();
            }
            return normalized;
        }

        private List<OnlinePreviewImageItem> ExtractOnlinePreviewItems(string html, Uri pageUri, int maxCount)
        {
            var items = new List<OnlinePreviewImageItem>();
            if (string.IsNullOrEmpty(html) || pageUri == null)
            {
                return items;
            }

            var linkedMatches = Regex.Matches(html,
                "<a[^>]+href=[\"'](?<href>[^\"'#>]+)[\"'][^>]*>(?<inner>.*?)</a>",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            foreach (Match linkMatch in linkedMatches)
            {
                if (items.Count >= maxCount)
                {
                    break;
                }

                string href = (linkMatch.Groups["href"].Value ?? string.Empty).Trim();
                if (!Uri.TryCreate(pageUri, href, out var linkUri))
                {
                    continue;
                }
                linkUri = ForceHttpsUri(linkUri);

                string innerHtml = linkMatch.Groups["inner"].Value ?? string.Empty;
                var imgMatch = Regex.Match(innerHtml,
                    "<img[^>]+(?:(?:src)|(?:data-src)|(?:data-original)|(?:data-lazy-src)|(?:srcset))=[\"'](?<src>[^\"'#>]+)[\"'][^>]*?(?:alt=[\"'](?<alt>[^\"']*)[\"'])?",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (!imgMatch.Success)
                {
                    continue;
                }

                string rawSrc = NormalizeImgCandidate(imgMatch.Groups["src"].Value);
                if (string.IsNullOrEmpty(rawSrc) || rawSrc.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (!Uri.TryCreate(pageUri, rawSrc, out var imageUri))
                {
                    continue;
                }
                imageUri = ForceHttpsUri(imageUri);
                string ext = Path.GetExtension(imageUri.AbsolutePath).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    continue;
                }
                if (items.Any(item => item.ImageUri.AbsoluteUri == imageUri.AbsoluteUri))
                {
                    continue;
                }

                items.Add(new OnlinePreviewImageItem
                {
                    ImageUri = imageUri,
                    LinkUri = linkUri,
                    Caption = (imgMatch.Groups["alt"].Value ?? string.Empty).Trim()
                });
            }

            var matches = Regex.Matches(html,
                "<img[^>]+(?:(?:src)|(?:data-src)|(?:data-original)|(?:data-lazy-src)|(?:srcset))=[\"'](?<src>[^\"'#>]+)[\"'][^>]*?(?:alt=[\"'](?<alt>[^\"']*)[\"'])?",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            foreach (Match match in matches)
            {
                if (items.Count >= maxCount)
                {
                    break;
                }

                string rawSrc = NormalizeImgCandidate(match.Groups["src"].Value);
                if (string.IsNullOrEmpty(rawSrc) || rawSrc.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!Uri.TryCreate(pageUri, rawSrc, out var imageUri))
                {
                    continue;
                }

                imageUri = ForceHttpsUri(imageUri);
                string ext = Path.GetExtension(imageUri.AbsolutePath).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    continue;
                }

                if (items.Any(item => item.ImageUri.AbsoluteUri == imageUri.AbsoluteUri))
                {
                    continue;
                }

                items.Add(new OnlinePreviewImageItem
                {
                    ImageUri = imageUri,
                    Caption = (match.Groups["alt"].Value ?? string.Empty).Trim()
                });
            }

            return items;
        }

        private IEnumerator ImportCardPackFromWebCoroutine()
        {
            if (cardPackImportUrlInput == null)
            {
                yield break;
            }

            string rawUrl = NormalizeWebImportUrl(cardPackImportUrlInput.text ?? string.Empty);
            if (string.IsNullOrEmpty(rawUrl))
            {
                if (cardPackImportStatusText != null) cardPackImportStatusText.text = "请输入网页网址。";
                yield break;
            }

            int importLimit = 24;
            if (cardPackImportLimitInput != null)
            {
                int.TryParse((cardPackImportLimitInput.text ?? string.Empty).Trim(), out importLimit);
            }
            importLimit = Mathf.Clamp(importLimit <= 0 ? 24 : importLimit, 1, CardPackImportMaxImages);

            if (!Uri.TryCreate(rawUrl, UriKind.Absolute, out var pageUri))
            {
                if (cardPackImportStatusText != null) cardPackImportStatusText.text = "网址格式无效。";
                yield break;
            }

            if (cardPackImportUrlInput != null)
            {
                cardPackImportUrlInput.SetTextWithoutNotify(rawUrl);
            }

            bool upgradedPageToHttps = string.Equals(pageUri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase);
            pageUri = ForceHttpsUri(pageUri);

            if (cardPackImportStatusText != null)
            {
                cardPackImportStatusText.text = upgradedPageToHttps ? "检测到 http，已自动尝试 https 抓取网页..." : "正在抓取网页...";
            }
            using (var request = UnityWebRequest.Get(pageUri.AbsoluteUri))
            {
                UnityWebRequestAsyncOperation requestOp;
                try
                {
                    requestOp = request.SendWebRequest();
                }
                catch (InvalidOperationException)
                {
                    if (cardPackImportStatusText != null)
                    {
                        cardPackImportStatusText.text = "当前 Unity 禁止非安全 http 请求。请改用 https 地址，或在 Player Settings 里允许非安全网络连接。";
                    }
                    yield break;
                }

                yield return requestOp;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    if (cardPackImportStatusText != null) cardPackImportStatusText.text = "网页抓取失败: " + request.error;
                    yield break;
                }

                string html = request.downloadHandler.text ?? string.Empty;
                var matches = Regex.Matches(html, "<img[^>]+(?:src|data-src|data-original)=[\"'](?<src>[^\"'#>]+)[\"']", RegexOptions.IgnoreCase);
                var imageUris = new List<Uri>();
                foreach (Match match in matches)
                {
                    string src = match.Groups["src"].Value.Trim();
                    if (string.IsNullOrEmpty(src) || src.StartsWith("data:", System.StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (!Uri.TryCreate(pageUri, src, out var imgUri))
                    {
                        continue;
                    }

                    imgUri = ForceHttpsUri(imgUri);

                    string ext = Path.GetExtension(imgUri.AbsolutePath).ToLowerInvariant();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                    {
                        continue;
                    }

                    if (!imageUris.Any(existing => existing.AbsoluteUri == imgUri.AbsoluteUri))
                    {
                        imageUris.Add(imgUri);
                    }

                    if (imageUris.Count >= importLimit)
                    {
                        break;
                    }
                }

                if (imageUris.Count == 0)
                {
                    if (cardPackImportStatusText != null) cardPackImportStatusText.text = "网页中未找到可导入的 jpg/png 图片。";
                    yield break;
                }

                if (cardPackImportStatusText != null)
                {
                    cardPackImportStatusText.text = $"已检测到 {imageUris.Count} 张可导入图片，本次最多导入 {importLimit} 张，开始创建卡牌包...";
                }
                yield return null;

                string packId = System.Guid.NewGuid().ToString("N");
                string packName = (cardPackImportNameInput != null ? cardPackImportNameInput.text : string.Empty)?.Trim();
                if (string.IsNullOrWhiteSpace(packName))
                {
                    packName = pageUri.Host;
                }

                string dir = ImportedCardPackDirectory(packId);
                Directory.CreateDirectory(dir);
                var files = new List<string>();

                for (int i = 0; i < imageUris.Count; i++)
                {
                    if (cardPackImportStatusText != null) cardPackImportStatusText.text = $"正在下载 {i + 1}/{imageUris.Count}...";
                    using (var imgReq = UnityWebRequest.Get(imageUris[i].AbsoluteUri))
                    {
                        UnityWebRequestAsyncOperation imgOp;
                        try
                        {
                            imgOp = imgReq.SendWebRequest();
                        }
                        catch (InvalidOperationException)
                        {
                            continue;
                        }

                        yield return imgOp;
                        if (imgReq.result != UnityWebRequest.Result.Success || imgReq.downloadHandler?.data == null || imgReq.downloadHandler.data.Length < 4096)
                        {
                            continue;
                        }

                        string ext = Path.GetExtension(imageUris[i].AbsolutePath).ToLowerInvariant();
                        if (ext != ".png")
                        {
                            ext = ".jpg";
                        }
                        string fileName = $"img_{files.Count + 1:D3}{ext}";
                        string path = Path.Combine(dir, fileName);
                        File.WriteAllBytes(path, imgReq.downloadHandler.data);
                        files.Add(fileName);
                    }
                }

                if (files.Count == 0)
                {
                    if (cardPackImportStatusText != null) cardPackImportStatusText.text = "未成功下载任何图片。";
                    if (Directory.Exists(dir))
                    {
                        Directory.Delete(dir, true);
                    }
                    yield break;
                }

                importedCardPacksById[packId] = new ImportedCardPackRecord
                {
                    Id = packId,
                    Name = packName,
                    Files = files
                };
                SaveImportedCardPacks();
                cardPacksLoaded = false;
                EnsureCardPacksLoaded();
                MarkCardPackGridDirty();
                if (cardPackImportStatusText != null) cardPackImportStatusText.text = $"导入完成，创建卡牌包: {packName} ({files.Count} 张)";
            }
        }

        private void StartCardPackOnlinePreviewLoad()
        {
            if (cardPackOnlineLoadCoroutine != null)
            {
                StopCoroutine(cardPackOnlineLoadCoroutine);
                cardPackOnlineLoadCoroutine = null;
            }

            if (cardPackOnlineLoadButton != null)
            {
                cardPackOnlineLoadButton.interactable = false;
            }
            cardPackOnlineLoadCoroutine = StartCoroutine(LoadCardPackOnlinePreviewCoroutine());
        }

        private IEnumerator LoadCardPackOnlinePreviewCoroutine()
        {
            if (cardPackOnlineUrlInput == null || cardPackOnlineStatusText == null)
            {
                yield break;
            }

            string rawUrl = NormalizeWebImportUrl(cardPackOnlineUrlInput.text ?? string.Empty);
            if (string.IsNullOrEmpty(rawUrl))
            {
                cardPackOnlineStatusText.text = "请输入网址。";
                if (cardPackOnlineLoadButton != null) cardPackOnlineLoadButton.interactable = true;
                cardPackOnlineLoadCoroutine = null;
                yield break;
            }

            if (!Uri.TryCreate(rawUrl, UriKind.Absolute, out var pageUri))
            {
                cardPackOnlineStatusText.text = "网址格式无效。";
                if (cardPackOnlineLoadButton != null) cardPackOnlineLoadButton.interactable = true;
                cardPackOnlineLoadCoroutine = null;
                yield break;
            }

            pageUri = ForceHttpsUri(pageUri);
            cardPackOnlineUrlInput.SetTextWithoutNotify(pageUri.AbsoluteUri);
            cardPackOnlineStatusText.text = "正在加载页面...";
            ClearCardPackOnlinePreviewItems();

            using (var request = UnityWebRequest.Get(pageUri.AbsoluteUri))
            {
                UnityWebRequestAsyncOperation op;
                try
                {
                    op = request.SendWebRequest();
                }
                catch (InvalidOperationException)
                {
                    cardPackOnlineStatusText.text = "当前 Unity 禁止非安全 http 请求，请改用 https。";
                    if (cardPackOnlineLoadButton != null) cardPackOnlineLoadButton.interactable = true;
                    cardPackOnlineLoadCoroutine = null;
                    yield break;
                }

                yield return op;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    cardPackOnlineStatusText.text = "页面加载失败: " + request.error;
                    if (cardPackOnlineLoadButton != null) cardPackOnlineLoadButton.interactable = true;
                    cardPackOnlineLoadCoroutine = null;
                    yield break;
                }

                string html = request.downloadHandler.text ?? string.Empty;
                string pageTitle = "在线预览";
                var titleMatch = Regex.Match(html, "<title>(?<title>.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (titleMatch.Success)
                {
                    pageTitle = Regex.Replace(titleMatch.Groups["title"].Value, "\\s+", " ").Trim();
                }
                if (cardPackOnlinePageTitleText != null)
                {
                    cardPackOnlinePageTitleText.text = string.IsNullOrEmpty(pageTitle) ? "在线预览" : pageTitle;
                }

                var imageItems = ExtractOnlinePreviewItems(html, pageUri, 36);

                if (imageItems.Count == 0)
                {
                    cardPackOnlineStatusText.text = "页面中没有找到可预览的 jpg/png 图片。";
                    if (cardPackOnlineLoadButton != null) cardPackOnlineLoadButton.interactable = true;
                    cardPackOnlineLoadCoroutine = null;
                    yield break;
                }

                cardPackOnlineStatusText.text = $"已解析 {imageItems.Count} 张图片，正在渲染预览...";
                cardPackOnlinePreviewItems.AddRange(imageItems);
                for (int i = 0; i < cardPackOnlinePreviewItems.Count; i++)
                {
                    BuildOnlinePreviewItem(cardPackOnlinePreviewItems[i], i);
                    if (i % 4 == 3)
                    {
                        yield return null;
                    }
                }

                for (int i = 0; i < cardPackOnlinePreviewItems.Count; i++)
                {
                    yield return StartCoroutine(LoadOnlinePreviewItemSprite(cardPackOnlinePreviewItems[i]));
                    if (i % 2 == 1)
                    {
                        yield return null;
                    }
                }

                UpdateOnlinePreviewSelectionState();
            }

            if (cardPackOnlineLoadButton != null)
            {
                cardPackOnlineLoadButton.interactable = true;
            }
            cardPackOnlineLoadCoroutine = null;
        }

        private void BuildOnlinePreviewItem(OnlinePreviewImageItem item, int index)
        {
            if (item == null || cardPackOnlinePreviewContent == null)
            {
                return;
            }

            var root = new GameObject("OnlinePreviewItem" + index, typeof(RectTransform), typeof(Image), typeof(Button));
            root.transform.SetParent(cardPackOnlinePreviewContent, false);
            item.RootObject = root;
            var bg = root.GetComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.06f);

            var image = CreateImage("Image", root.transform, new Color(1f, 1f, 1f, 0.14f));
            item.PreviewImage = image;
            var imageRt = image.rectTransform;
            imageRt.anchorMin = new Vector2(0f, 0f);
            imageRt.anchorMax = new Vector2(1f, 1f);
            imageRt.pivot = new Vector2(0.5f, 0.5f);
            imageRt.offsetMin = new Vector2(0f, 84f);
            imageRt.offsetMax = Vector2.zero;
            image.preserveAspect = true;

            var selection = CreateText("Selection", root.transform, "未选中", 22, TextAnchor.UpperRight);
            item.SelectionText = selection;
            selection.rectTransform.anchorMin = new Vector2(1f, 1f);
            selection.rectTransform.anchorMax = new Vector2(1f, 1f);
            selection.rectTransform.pivot = new Vector2(1f, 1f);
            selection.rectTransform.anchoredPosition = new Vector2(-12f, -10f);
            selection.rectTransform.sizeDelta = new Vector2(110f, 24f);
            selection.raycastTarget = false;
            RegisterText(selection);
            RegisterMutedText(selection);

            var caption = CreateText("Caption", root.transform, string.IsNullOrEmpty(item.Caption) ? item.ImageUri.AbsoluteUri : item.Caption, 22, TextAnchor.UpperLeft);
            item.CaptionText = caption;
            caption.rectTransform.anchorMin = new Vector2(0f, 0f);
            caption.rectTransform.anchorMax = new Vector2(1f, 0f);
            caption.rectTransform.pivot = new Vector2(0.5f, 0f);
            caption.rectTransform.offsetMin = new Vector2(10f, 36f);
            caption.rectTransform.offsetMax = new Vector2(-10f, 76f);
            caption.horizontalOverflow = HorizontalWrapMode.Wrap;
            caption.verticalOverflow = VerticalWrapMode.Truncate;
            caption.alignment = TextAnchor.UpperLeft;
            caption.raycastTarget = false;
            RegisterText(caption);

            var urlText = CreateText("Url", root.transform, item.ImageUri.AbsoluteUri, 18, TextAnchor.UpperLeft);
            urlText.rectTransform.anchorMin = new Vector2(0f, 0f);
            urlText.rectTransform.anchorMax = new Vector2(1f, 0f);
            urlText.rectTransform.pivot = new Vector2(0.5f, 0f);
            urlText.rectTransform.offsetMin = new Vector2(10f, 8f);
            urlText.rectTransform.offsetMax = new Vector2(-10f, 34f);
            urlText.horizontalOverflow = HorizontalWrapMode.Wrap;
            urlText.verticalOverflow = VerticalWrapMode.Truncate;
            urlText.raycastTarget = false;
            RegisterText(urlText);
            RegisterMutedText(urlText);

            var button = root.GetComponent<Button>();
            button.targetGraphic = bg;
            bool suppressClick = false;
            button.onClick.AddListener(() =>
            {
                if (suppressClick)
                {
                    suppressClick = false;
                    return;
                }
                if (cardPackOnlineInteractionMode == OnlinePreviewInteractionMode.Browse)
                {
                    if (item.LinkUri != null && !string.IsNullOrEmpty(item.LinkUri.AbsoluteUri))
                    {
                        if (cardPackOnlineUrlInput != null)
                        {
                            cardPackOnlineUrlInput.SetTextWithoutNotify(item.LinkUri.AbsoluteUri);
                        }
                        StartCardPackOnlinePreviewLoad();
                        return;
                    }

                    if (item.Sprite != null)
                    {
                        ShowPreview(item.Sprite);
                    }
                    return;
                }

                if (cardPackOnlineInteractionMode == OnlinePreviewInteractionMode.SingleSelect)
                {
                    for (int i = 0; i < cardPackOnlinePreviewItems.Count; i++)
                    {
                        if (cardPackOnlinePreviewItems[i] != null)
                        {
                            cardPackOnlinePreviewItems[i].IsSelected = false;
                            RefreshOnlinePreviewItemSelection(cardPackOnlinePreviewItems[i]);
                        }
                    }
                    item.IsSelected = true;
                }
                else
                {
                    item.IsSelected = !item.IsSelected;
                }

                RefreshOnlinePreviewItemSelection(item);
                UpdateOnlinePreviewSelectionState();
            });

            var trigger = root.AddComponent<EventTrigger>();
            Coroutine pressCoroutine = null;
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(data =>
            {
                ForwardOnlinePreviewScrollEvent(data, (scroll, ped) => scroll.OnInitializePotentialDrag(ped));
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                }
                pressCoroutine = StartCoroutine(LongPressPreviewCoroutine(() =>
                {
                    if (item.Sprite != null)
                    {
                        suppressClick = true;
                        ShowPreview(item.Sprite);
                    }
                }));
            });
            trigger.triggers.Add(down);

            var beginDrag = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
            beginDrag.callback.AddListener(data =>
            {
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                    pressCoroutine = null;
                }
                suppressClick = true;
                ForwardOnlinePreviewScrollEvent(data, (scroll, ped) => scroll.OnBeginDrag(ped));
            });
            trigger.triggers.Add(beginDrag);

            var drag = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
            drag.callback.AddListener(data =>
            {
                if (pressCoroutine != null)
                {
                    StopCoroutine(pressCoroutine);
                    pressCoroutine = null;
                }
                ForwardOnlinePreviewScrollEvent(data, (scroll, ped) => scroll.OnDrag(ped));
            });
            trigger.triggers.Add(drag);

            var endDrag = new EventTrigger.Entry { eventID = EventTriggerType.EndDrag };
            endDrag.callback.AddListener(data =>
            {
                ForwardOnlinePreviewScrollEvent(data, (scroll, ped) => scroll.OnEndDrag(ped));
            });
            trigger.triggers.Add(endDrag);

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

            RefreshOnlinePreviewItemSelection(item);
        }

        private IEnumerator LoadOnlinePreviewItemSprite(OnlinePreviewImageItem item)
        {
            if (item == null || item.ImageUri == null)
            {
                yield break;
            }

            using (var request = UnityWebRequestTexture.GetTexture(item.ImageUri.AbsoluteUri))
            {
                UnityWebRequestAsyncOperation op;
                try
                {
                    op = request.SendWebRequest();
                }
                catch (InvalidOperationException)
                {
                    yield break;
                }

                yield return op;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    yield break;
                }

                var texture = DownloadHandlerTexture.GetContent(request);
                if (texture == null)
                {
                    yield break;
                }

                item.Texture = texture;
                item.Sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                if (item.PreviewImage != null)
                {
                    item.PreviewImage.sprite = item.Sprite;
                    item.PreviewImage.color = Color.white;
                }
            }
        }

        private void StartSaveSelectedOnlinePreviewImages()
        {
            if (cardPackOnlineSaveCoroutine != null)
            {
                return;
            }

            cardPackOnlineSaveCoroutine = StartCoroutine(SaveSelectedOnlinePreviewImagesCoroutine());
        }

        private void RefreshOnlinePreviewItemSelection(OnlinePreviewImageItem item)
        {
            if (item == null || item.RootObject == null)
            {
                return;
            }

            if (item.RootObject.TryGetComponent<Image>(out var bg))
            {
                bg.color = item.IsSelected ? new Color(0f, 0.54f, 0.82f, 0.24f) : new Color(1f, 1f, 1f, 0.06f);
            }
            if (item.SelectionText != null)
            {
                item.SelectionText.text = cardPackOnlineInteractionMode == OnlinePreviewInteractionMode.Browse
                    ? (item.LinkUri != null ? "进入链接" : "预览")
                    : (item.IsSelected ? "已选中" : "未选中");
                item.SelectionText.raycastTarget = false;
            }
        }

        private void ForwardOnlinePreviewScrollEvent(BaseEventData data, Action<ScrollRect, PointerEventData> forwarder)
        {
            if (cardPackOnlinePreviewScroll == null || data == null || forwarder == null)
            {
                return;
            }

            if (data is PointerEventData ped)
            {
                forwarder(cardPackOnlinePreviewScroll, ped);
            }
        }

        private void UpdateOnlinePreviewSelectionState()
        {
            int selected = cardPackOnlinePreviewItems.Count(item => item != null && item.IsSelected);
            if (cardPackOnlineStatusText != null)
            {
                string modeText = cardPackOnlineInteractionMode == OnlinePreviewInteractionMode.Browse
                    ? "浏览模式"
                    : (cardPackOnlineInteractionMode == OnlinePreviewInteractionMode.SingleSelect ? "单选模式" : "多选模式");
                cardPackOnlineStatusText.text = $"已加载 {cardPackOnlinePreviewItems.Count} 张图片，{modeText}，当前选中 {selected} 张。";
            }
            if (cardPackOnlineSaveButton != null)
            {
                bool showSave = cardPackOnlineInteractionMode != OnlinePreviewInteractionMode.Browse && (selected > 0 || cardPackOnlineSaveCoroutine != null);
                cardPackOnlineSaveButton.gameObject.SetActive(showSave);
                cardPackOnlineSaveButton.interactable = selected > 0 && cardPackOnlineSaveCoroutine == null;
            }
        }

        private void ClearCardPackOnlinePreviewItems()
        {
            for (int i = 0; i < cardPackOnlinePreviewItems.Count; i++)
            {
                var item = cardPackOnlinePreviewItems[i];
                if (item?.RootObject != null)
                {
                    Destroy(item.RootObject);
                }
                if (item?.Sprite != null)
                {
                    Destroy(item.Sprite);
                }
                if (item?.Texture != null)
                {
                    Destroy(item.Texture);
                }
            }
            cardPackOnlinePreviewItems.Clear();
        }

        private IEnumerator SaveSelectedOnlinePreviewImagesCoroutine()
        {
            if (cardPackOnlineSaveButton != null)
            {
                cardPackOnlineSaveButton.interactable = false;
            }

            var selectedItems = cardPackOnlinePreviewItems.Where(item => item != null && item.IsSelected && item.Texture != null).ToList();
            if (selectedItems.Count == 0)
            {
                if (cardPackOnlineStatusText != null)
                {
                    cardPackOnlineStatusText.text = "请先选择要保存的图片。";
                }
                cardPackOnlineSaveCoroutine = null;
                UpdateOnlinePreviewSelectionState();
                yield break;
            }

            string packId = Guid.NewGuid().ToString("N");
            string packName = string.IsNullOrWhiteSpace(cardPackOnlinePageTitleText != null ? cardPackOnlinePageTitleText.text : string.Empty)
                ? "在线预览导入"
                : cardPackOnlinePageTitleText.text.Trim();
            string dir = ImportedCardPackDirectory(packId);
            Directory.CreateDirectory(dir);
            var files = new List<string>();

            for (int i = 0; i < selectedItems.Count; i++)
            {
                if (cardPackOnlineStatusText != null)
                {
                    cardPackOnlineStatusText.text = $"正在保存 {i + 1}/{selectedItems.Count}...";
                }

                byte[] png = selectedItems[i].Texture.EncodeToPNG();
                if (png == null || png.Length == 0)
                {
                    continue;
                }

                string fileName = $"img_{files.Count + 1:D3}.png";
                File.WriteAllBytes(Path.Combine(dir, fileName), png);
                files.Add(fileName);
                yield return null;
            }

            if (files.Count == 0)
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
                if (cardPackOnlineStatusText != null)
                {
                    cardPackOnlineStatusText.text = "保存失败，没有可写入的图片。";
                }
                cardPackOnlineSaveCoroutine = null;
                UpdateOnlinePreviewSelectionState();
                yield break;
            }

            importedCardPacksById[packId] = new ImportedCardPackRecord
            {
                Id = packId,
                Name = packName,
                Files = files
            };
            SaveImportedCardPacks();
            cardPacksLoaded = false;
            EnsureCardPacksLoaded();
            MarkCardPackGridDirty();
            SetCardPackModuleTab(CardPackModuleTab.Local);
            if (cardPackOnlineStatusText != null)
            {
                cardPackOnlineStatusText.text = $"已保存到本地卡包: {packName} ({files.Count} 张)";
            }
            cardPackOnlineSaveCoroutine = null;
            UpdateOnlinePreviewSelectionState();
        }

        private void ResetLinkGame()
        {
            linkCurrentLevel = 1;
            linkScore = 0;
            StartLinkGame();
        }

        private void ShuffleLinkBoard()
        {
            if (linkBoard == null)
            {
                return;
            }

            var remaining = new List<int>();
            for (int r = 0; r < linkRows; r++)
            {
                for (int c = 0; c < linkCols; c++)
                {
                    if (linkBoard[r, c] >= 0)
                    {
                        remaining.Add(linkBoard[r, c]);
                    }
                }
            }

            if (remaining.Count <= 1)
            {
                if (linkStatusText != null)
                {
                    linkStatusText.text = "当前剩余卡牌过少，无需洗牌";
                }
                return;
            }

            const int maxAttempts = 24;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                for (int i = remaining.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    int tmp = remaining[i];
                    remaining[i] = remaining[j];
                    remaining[j] = tmp;
                }

                int write = 0;
                for (int r = 0; r < linkRows; r++)
                {
                    for (int c = 0; c < linkCols; c++)
                    {
                        if (linkBoard[r, c] >= 0)
                        {
                            linkBoard[r, c] = remaining[write++];
                        }
                    }
                }

                if (HasLinkMove())
                {
                    selectedLinkIndex = -1;
                    ClearLinkLineOverlay();
                    UpdateLinkBoardUI();
                    RefreshLinkCellScales(true);
                    if (linkStatusText != null)
                    {
                        linkStatusText.text = "已洗牌";
                    }
                    return;
                }
            }

            if (linkStatusText != null)
            {
                linkStatusText.text = "洗牌失败，请重新开始";
            }
            UpdateLinkBoardUI();
            RefreshLinkCellScales(true);
        }

        private void ResetStarGame()
        {
            starScore = 0;
            StartStarGame();
        }

        private void StopMiniGameTransientState()
        {
            if (linkLineAnimationCoroutine != null)
            {
                StopCoroutine(linkLineAnimationCoroutine);
                linkLineAnimationCoroutine = null;
            }
            if (linkLevelAdvanceCoroutine != null)
            {
                StopCoroutine(linkLevelAdvanceCoroutine);
                linkLevelAdvanceCoroutine = null;
            }
            ClearLinkLineOverlay();
            selectedLinkIndex = -1;
            RefreshLinkCellScales(true);
        }

        private void StartLinkGame()
        {
            EnsureCardPacksLoaded();
            if (linkLineAnimationCoroutine != null)
            {
                StopCoroutine(linkLineAnimationCoroutine);
                linkLineAnimationCoroutine = null;
            }
            if (linkLevelAdvanceCoroutine != null)
            {
                StopCoroutine(linkLevelAdvanceCoroutine);
                linkLevelAdvanceCoroutine = null;
            }
            ClearLinkLineOverlay();
            int pairs = linkRows * linkCols / 2;
            const int maxAttempts = 24;
            bool hasMove = false;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                linkBoard = new int[linkRows, linkCols];
                List<int> values = new List<int>();
                for (int i = 0; i < pairs; i++)
                {
                    int v = i % Mathf.Max(1, pairs);
                    values.Add(v);
                    values.Add(v);
                }
                for (int i = values.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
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

                if (HasLinkMove())
                {
                    hasMove = true;
                    break;
                }
            }

            linkTypeImagePaths.Clear();
            for (int t = 0; t < pairs; t++)
            {
                string path = ResolveLinkLevelImagePath(t, pairs);
                if (!string.IsNullOrEmpty(path))
                {
                    linkTypeImagePaths[t] = path;
                }
            }

            selectedLinkIndex = -1;
            if (linkStatusText != null)
            {
                linkStatusText.text = hasMove
                    ? $"第 {linkCurrentLevel} 关：点击两个相同图案进行消除"
                    : "当前牌局无解，请重新开始";
            }
            if (linkLevelText != null) linkLevelText.text = $"第 {linkCurrentLevel}/{LinkMaxLevels} 关";
            UpdateLinkBoardUI();
            RefreshLinkCellScales(true);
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
                RefreshLinkCellScales();
                return;
            }

            if (selectedLinkIndex == idx)
            {
                selectedLinkIndex = -1;
                UpdateLinkBoardUI();
                RefreshLinkCellScales();
                return;
            }

            int r1 = selectedLinkIndex / linkCols;
            int c1 = selectedLinkIndex % linkCols;
            List<Vector2Int> linkPath = null;
            bool matched = linkBoard[r1, c1] == linkBoard[r, c] && TryGetLinkPath(r1, c1, r, c, out linkPath);
            if (matched)
            {
                if (linkLineAnimationCoroutine != null)
                {
                    StopCoroutine(linkLineAnimationCoroutine);
                }
                linkLineAnimationCoroutine = StartCoroutine(AnimateLinkPath(linkPath));
                linkBoard[r1, c1] = -1;
                linkBoard[r, c] = -1;
                linkScore += 10;
                if (linkStatusText != null) linkStatusText.text = "消除成功";
                if (IsLinkCleared() && linkStatusText != null)
                {
                    if (linkCurrentLevel >= LinkMaxLevels)
                    {
                        linkStatusText.text = "第 80 关完成，全部通关";
                    }
                    else
                    {
                        linkStatusText.text = $"第 {linkCurrentLevel} 关完成，准备进入下一关";
                        if (linkLevelAdvanceCoroutine != null)
                        {
                            StopCoroutine(linkLevelAdvanceCoroutine);
                        }
                        linkLevelAdvanceCoroutine = StartCoroutine(AdvanceLinkLevelAfterDelay());
                    }
                }
            }
            else if (linkStatusText != null)
            {
                linkStatusText.text = "无法连接，换一对试试";
            }

            selectedLinkIndex = -1;
            UpdateLinkBoardUI();
            RefreshLinkCellScales();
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
            return TryGetLinkPath(r1, c1, r2, c2, out _);
        }

        private bool TryGetLinkPath(int r1, int c1, int r2, int c2, out List<Vector2Int> path)
        {
            path = null;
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

            if (ClearLine(occupied, aR, aC, bR, bC))
            {
                path = new List<Vector2Int> { new Vector2Int(aR, aC), new Vector2Int(bR, bC) };
                return true;
            }
            if (!occupied[aR, bC] && ClearLine(occupied, aR, aC, aR, bC) && ClearLine(occupied, aR, bC, bR, bC))
            {
                path = new List<Vector2Int> { new Vector2Int(aR, aC), new Vector2Int(aR, bC), new Vector2Int(bR, bC) };
                return true;
            }
            if (!occupied[bR, aC] && ClearLine(occupied, aR, aC, bR, aC) && ClearLine(occupied, bR, aC, bR, bC))
            {
                path = new List<Vector2Int> { new Vector2Int(aR, aC), new Vector2Int(bR, aC), new Vector2Int(bR, bC) };
                return true;
            }

            for (int row = 0; row < exRows; row++)
            {
                if (!occupied[row, aC] && !occupied[row, bC]
                    && ClearLine(occupied, aR, aC, row, aC)
                    && ClearLine(occupied, row, aC, row, bC)
                    && ClearLine(occupied, row, bC, bR, bC))
                {
                    path = new List<Vector2Int> { new Vector2Int(aR, aC), new Vector2Int(row, aC), new Vector2Int(row, bC), new Vector2Int(bR, bC) };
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
                    path = new List<Vector2Int> { new Vector2Int(aR, aC), new Vector2Int(aR, col), new Vector2Int(bR, col), new Vector2Int(bR, bC) };
                    return true;
                }
            }
            return false;
        }

        private bool HasLinkMove()
        {
            if (linkBoard == null)
            {
                return false;
            }

            for (int r1 = 0; r1 < linkRows; r1++)
            {
                for (int c1 = 0; c1 < linkCols; c1++)
                {
                    int value = linkBoard[r1, c1];
                    if (value < 0)
                    {
                        continue;
                    }

                    for (int r2 = 0; r2 < linkRows; r2++)
                    {
                        for (int c2 = 0; c2 < linkCols; c2++)
                        {
                            if (r1 == r2 && c1 == c2)
                            {
                                continue;
                            }
                            if (linkBoard[r2, c2] != value)
                            {
                                continue;
                            }
                            if (CanLinkConnect(r1, c1, r2, c2))
                            {
                                return true;
                            }
                        }
                    }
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
            if (linkLevelText != null) linkLevelText.text = $"第 {linkCurrentLevel}/{LinkMaxLevels} 关";
        }

        private void RefreshLinkCellScales(bool immediate = false)
        {
            for (int i = 0; i < linkCellRects.Count; i++)
            {
                bool active = linkBoard != null && i < linkRows * linkCols && linkBoard[i / linkCols, i % linkCols] >= 0;
                float targetScale = active && i == selectedLinkIndex ? 1.14f : 1f;
                AnimateLinkCellScale(i, targetScale, immediate ? 0f : 0.14f);
            }
        }

        private void AnimateLinkCellScale(int idx, float targetScale, float duration)
        {
            if (idx < 0 || idx >= linkCellRects.Count || linkCellRects[idx] == null)
            {
                return;
            }

            if (linkCellScaleCoroutines[idx] != null)
            {
                StopCoroutine(linkCellScaleCoroutines[idx]);
                linkCellScaleCoroutines[idx] = null;
            }

            if (duration <= 0f)
            {
                linkCellRects[idx].localScale = Vector3.one * targetScale;
                return;
            }

            linkCellScaleCoroutines[idx] = StartCoroutine(AnimateLinkCellScaleCoroutine(idx, targetScale, duration));
        }

        private IEnumerator AnimateLinkCellScaleCoroutine(int idx, float targetScale, float duration)
        {
            if (idx < 0 || idx >= linkCellRects.Count || linkCellRects[idx] == null)
            {
                yield break;
            }

            var rect = linkCellRects[idx];
            Vector3 from = rect.localScale;
            Vector3 to = Vector3.one * targetScale;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                rect.localScale = Vector3.LerpUnclamped(from, to, EaseWpTurnstile(t));
                yield return null;
            }

            rect.localScale = to;
            linkCellScaleCoroutines[idx] = null;
        }

        private IEnumerator AdvanceLinkLevelAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.6f);
            linkCurrentLevel = Mathf.Min(LinkMaxLevels, linkCurrentLevel + 1);
            linkLevelAdvanceCoroutine = null;
            StartLinkGame();
        }

        private string ResolveLinkLevelImagePath(int typeIndex, int pairCount)
        {
            if (allCardImagePaths.Count <= 0)
            {
                return null;
            }

            int pool = Mathf.Max(1, Mathf.Min(pairCount, allCardImagePaths.Count));
            int levelOffset = ((linkCurrentLevel - 1) * pool) % allCardImagePaths.Count;
            int index = (levelOffset + typeIndex) % allCardImagePaths.Count;
            return allCardImagePaths[index];
        }

        private IEnumerator AnimateLinkPath(List<Vector2Int> path)
        {
            if (path == null || path.Count < 2 || linkLineOverlay == null)
            {
                yield break;
            }

            ClearLinkLineOverlay();
            const float thickness = 8f;
            for (int i = 1; i < path.Count; i++)
            {
                Vector2 start = GetLinkPathLocalPoint(path[i - 1]);
                Vector2 end = GetLinkPathLocalPoint(path[i]);
                Vector2 delta = end - start;
                float length = delta.magnitude;
                if (length < 1f)
                {
                    continue;
                }

                var segment = CreateImage("LinkSegment" + i, linkLineOverlay, accentColor);
                var segmentRt = segment.rectTransform;
                segment.raycastTarget = false;
                segmentRt.anchorMin = new Vector2(0.5f, 0.5f);
                segmentRt.anchorMax = new Vector2(0.5f, 0.5f);
                segmentRt.pivot = new Vector2(0f, 0.5f);
                segmentRt.anchoredPosition = start;
                segmentRt.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
                segmentRt.sizeDelta = new Vector2(0f, thickness);

                float elapsed = 0f;
                const float duration = 0.1f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    segmentRt.sizeDelta = new Vector2(Mathf.Lerp(0f, length, t), thickness);
                    yield return null;
                }
                segmentRt.sizeDelta = new Vector2(length, thickness);
            }

            yield return new WaitForSecondsRealtime(0.16f);

            float fade = 0f;
            const float fadeDuration = 0.18f;
            while (fade < fadeDuration)
            {
                fade += Time.unscaledDeltaTime;
                float alpha = Mathf.Lerp(1f, 0f, fade / fadeDuration);
                for (int i = 0; i < linkLineOverlay.childCount; i++)
                {
                    var image = linkLineOverlay.GetChild(i).GetComponent<Image>();
                    if (image != null)
                    {
                        image.color = new Color(accentColor.r, accentColor.g, accentColor.b, alpha);
                    }
                }
                yield return null;
            }

            ClearLinkLineOverlay();
            linkLineAnimationCoroutine = null;
        }

        private Vector2 GetLinkPathLocalPoint(Vector2Int extCell)
        {
            if (linkLineOverlay == null || linkCellRects.Count <= 0)
            {
                return Vector2.zero;
            }

            var sampleRect = linkCellRects[0];
            float cellWidth = sampleRect.rect.width;
            float cellHeight = sampleRect.rect.height;
            float spacingX = 8f;
            float spacingY = 8f;
            if (linkGridRoot != null)
            {
                var grid = linkGridRoot.Find("LinkGrid");
                if (grid != null && grid.TryGetComponent<GridLayoutGroup>(out var layout))
                {
                    spacingX = layout.spacing.x;
                    spacingY = layout.spacing.y;
                }
            }

            float stepX = cellWidth + spacingX;
            float stepY = cellHeight + spacingY;
            float left = -linkLineOverlay.rect.width * 0.5f + cellWidth * 0.5f;
            float top = linkLineOverlay.rect.height * 0.5f - cellHeight * 0.5f;

            float x = left + (extCell.y - 1) * stepX;
            float y = top - (extCell.x - 1) * stepY;
            return new Vector2(x, y);
        }

        private void ClearLinkLineOverlay()
        {
            if (linkLineOverlay == null)
            {
                return;
            }

            for (int i = linkLineOverlay.childCount - 1; i >= 0; i--)
            {
                Destroy(linkLineOverlay.GetChild(i).gameObject);
            }
        }

        private void StartStarGame()
        {
            EnsureCardPacksLoaded();
            const int maxAttempts = 24;
            bool hasMove = false;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                starBoard = new int[starRows, starCols];
                for (int r = 0; r < starRows; r++)
                {
                    for (int c = 0; c < starCols; c++)
                    {
                        starBoard[r, c] = UnityEngine.Random.Range(0, 5);
                    }
                }

                if (HasStarMove())
                {
                    hasMove = true;
                    break;
                }
            }
            starTypeImagePaths.Clear();
            for (int t = 0; t < 5; t++)
            {
                if (allCardImagePaths.Count > 0)
                {
                    starTypeImagePaths[t] = allCardImagePaths[UnityEngine.Random.Range(0, allCardImagePaths.Count)];
                }
            }
            if (starStatusText != null)
            {
                starStatusText.text = hasMove ? "点击相邻同色星星进行消除" : "当前棋盘无可消除组合，请重新开始";
            }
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
            if (TryParsePersistentSpritePath(resPath, out var packId, out var fileName))
            {
                string path = ToPersistentCardPath(packId, fileName);
                if (!File.Exists(path))
                {
                    cardPackSpriteLoadFailCount++;
                    return null;
                }

                byte[] bytes = File.ReadAllBytes(path);
                if (bytes == null || bytes.Length == 0)
                {
                    cardPackSpriteLoadFailCount++;
                    return null;
                }

                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(bytes, false))
                {
                    cardPackSpriteLoadFailCount++;
                    Destroy(tex);
                    return null;
                }

                var persistentSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                cardPackSpriteLoadSuccessCount++;
                spriteCache[resPath] = persistentSprite;
                spriteCacheOrder.Enqueue(resPath);
                while (spriteCacheOrder.Count > SpriteCacheLimit)
                {
                    string oldest = spriteCacheOrder.Dequeue();
                    if (oldest != resPath)
                    {
                        spriteCache.Remove(oldest);
                    }
                }
                return persistentSprite;
            }
            var resourceTex = Resources.Load<Texture2D>(resPath);
            if (resourceTex == null)
            {
                cardPackSpriteLoadFailCount++;
                return null;
            }
            var sp = Sprite.Create(resourceTex, new Rect(0f, 0f, resourceTex.width, resourceTex.height), new Vector2(0.5f, 0.5f));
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

            cardPackHintText.text = string.Empty;
            cardPackHintText.gameObject.SetActive(false);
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

        private GameObject CreateButton(string name, Transform parent, string label, Color color)
        {
            var btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(parent, false);
            var img = btnObj.GetComponent<Image>();
            img.color = color;

            var button = btnObj.GetComponent<Button>();
            button.targetGraphic = img;

            var text = CreateText("Label", btnObj.transform, label, 34, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            AttachWpButtonFeedback(button);
            return btnObj;
        }

        private void AttachWpButtonFeedback(Button button)
        {
            if (button == null || button.TryGetComponent<EventTrigger>(out _))
            {
                return;
            }

            var rect = button.GetComponent<RectTransform>();
            if (rect == null)
            {
                return;
            }

            var trigger = button.gameObject.AddComponent<EventTrigger>();
            Coroutine motionCoroutine = null;

            void AnimateTo(Vector3 targetScale, float targetZ, float duration)
            {
                if (!gameObject.activeInHierarchy)
                {
                    rect.localScale = targetScale;
                    Vector3 p = rect.localPosition;
                    rect.localPosition = new Vector3(p.x, p.y, targetZ);
                    return;
                }

                if (motionCoroutine != null)
                {
                    StopCoroutine(motionCoroutine);
                }

                motionCoroutine = StartCoroutine(AnimateButtonFeedback(rect, targetScale, targetZ, duration, () => motionCoroutine = null));
            }

            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ =>
            {
                if (button.interactable)
                {
                    AnimateTo(new Vector3(0.965f, 0.965f, 1f), -8f, 0.08f);
                }
            });
            trigger.triggers.Add(down);

            void AddRelease(EventTriggerType type)
            {
                var entry = new EventTrigger.Entry { eventID = type };
                entry.callback.AddListener(_ => AnimateTo(Vector3.one, 0f, 0.16f));
                trigger.triggers.Add(entry);
            }

            AddRelease(EventTriggerType.PointerUp);
            AddRelease(EventTriggerType.PointerExit);
            AddRelease(EventTriggerType.Cancel);
        }

        private IEnumerator AnimateButtonFeedback(RectTransform rect, Vector3 targetScale, float targetZ, float duration, Action onComplete)
        {
            Vector3 fromScale = rect.localScale;
            Vector3 fromPos = rect.localPosition;
            Vector3 toPos = new Vector3(fromPos.x, fromPos.y, targetZ);

            if (duration <= 0f)
            {
                rect.localScale = targetScale;
                rect.localPosition = toPos;
                onComplete?.Invoke();
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float eased = EaseWpTurnstile(Mathf.Clamp01(elapsed / duration));
                rect.localScale = Vector3.LerpUnclamped(fromScale, targetScale, eased);
                rect.localPosition = Vector3.LerpUnclamped(fromPos, toPos, eased);
                yield return null;
            }

            rect.localScale = targetScale;
            rect.localPosition = toPos;
            onComplete?.Invoke();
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
