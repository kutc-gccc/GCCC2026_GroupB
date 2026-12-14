using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public partial class JikkenCommentStream
{
    [Serializable]
    public class MainStoryLine
    {
        [TextArea] public string text;
        [InspectorName("プレイヤー発言")] public bool player;
        [Min(0.01f), InspectorName("表示秒数")] public float seconds = 3f;
        [InspectorName("この後に配信開始を表示")] public bool showBroadcastTitle;
        [InspectorName("送り主名（空欄なら自動）")] public string senderName;
        [Min(0), InspectorName("表示時に追加するタスクID（0は通常発言）")] public int taskId;
        [InspectorName("追加したタスクの選択を待つ")] public bool waitForTaskSelection;
        [Min(0), InspectorName("発言前に達成を待つタスクID（0は待機なし）")] public int waitForCompletedTaskId;
        [Min(0), InspectorName("発言前に操作開始を待つタスクID（0は待機なし）")] public int waitForStartedTaskId;
        [InspectorName("汽笛で出現した敵から逃げ切るまで待つ")] public bool waitForWhistleEscape;
        [InspectorName("脱出せよとゴールを表示")] public bool showEscapeGoal;

        public MainStoryLine(string text, bool player, float seconds, bool title = false)
        {
            this.text = text;
            this.player = player;
            this.seconds = seconds;
            showBroadcastTitle = title;
        }
    }

    [Header("本編開始コメント（仮・オフで従来の開始に戻す）")]
    [InspectorName("本編開始コメントを再生")]
    public bool playMainStoryIntro = true;
    [InspectorName("デバッグ：Spaceでコメント送り")] public bool debugSpaceSkipComments = true;
    [Min(0.01f), InspectorName("配信開始の表示秒数")] public float broadcastTitleSeconds = 2f;
    [SerializeField, Min(0.1f), InspectorName("流れるコメントの文字サイズ倍率")]
    private float scrollingCommentFontScale = 1.6f;
    [SerializeField, Min(0.01f), InspectorName("流れるコメントの通過秒数")]
    private float scrollingCommentTravelSeconds = 4f;
    [SerializeField, Min(0f), InspectorName("流れるコメントの上端からの距離")]
    [Tooltip("数値を大きくすると下に移動します。再生中の変更は流れているコメントにも反映されます。")]
    private float scrollingCommentTopOffset = 154f;
    public MainStoryLine[] mainStoryLines =
    {
        new MainStoryLine("なんとか遊園地に忍ことが出来た", true, 2f),
        new MainStoryLine("まだ登録者は100人だけどこの配信で人生一発逆転人気配信者の仲間入りだ", true, 2f),
        new MainStoryLine("よし配信を始めよう。", true, 3f, true),
        new MainStoryLine("はい！配信始まりました。", true, 2.5f),
        new MainStoryLine("うぽつです", false, 0.5f),
        new MainStoryLine("初見です", false, 0.5f),
        new MainStoryLine("今日はいつもと雰囲気が違うね,ここどこ？", false, 1f),
        new MainStoryLine("本日はなんと閉園中のL遊園地に潜入しています", true, 2.5f),
        new MainStoryLine("e", false, 0.5f),
        new MainStoryLine("え", false, 0.5f),
        new MainStoryLine("やば", false, 0.5f),
        new MainStoryLine("許可取っているの？", false, 0.5f),
        new MainStoryLine("取ってないよ？でもばればきゃ大丈夫", true, 1.5f),
        new MainStoryLine("企画説明するよ題して遊園地でバスってみた！", true, 1.5f),
        new MainStoryLine("視聴者のリクエストに応えて遊園地でバズっていくよ", true, 1.5f),
        new MainStoryLine("ただの犯罪で草", false, 0.5f),
        new MainStoryLine("面白そう！", false, 0.5f),
        new MainStoryLine("すご", false, 0.5f),
        new MainStoryLine("リクエストどしどしくださいな", true, 1.5f),
        new MainStoryLine("警備員とかいないのかな", false, 0.5f),
        new MainStoryLine("それ遊園地に本当にいるの？", false, 0.5f),
        new MainStoryLine("嘘くさいな", false, 0.5f),
        new MainStoryLine("確かに", false, 0.5f),
        new MainStoryLine("そんな皆を騙すこと私はしないよ", true, 1.5f),
        new MainStoryLine("L遊園地には有名な噴水広場があるそこにいって本当にいるのか証明して欲しい", false, 3f)
            { senderName = "リスナーA", taskId = 1, waitForTaskSelection = true },
        // No.26 is the shared task-selection reminder, not a timed story line.
        new MainStoryLine("じゃあその噴水公園に行ってみるよ。", true, 1.5f),
        new MainStoryLine("これで嘘つきかわかるな", false, 0.5f),
        new MainStoryLine("うぽつです", false, 0.5f),
        new MainStoryLine("これどういう状況？", false, 0.5f),
        new MainStoryLine("閉園後の遊園地初めて", false, 0.5f),
        new MainStoryLine("ちょっと怖いな", false, 0.5f),
        new MainStoryLine("到着暗くて見ずらいけど確かにきれいだね", true, 1.5f)
            { waitForCompletedTaskId = 1 },
        new MainStoryLine("すご", false, 0.5f),
        new MainStoryLine("ほんまに来てるんや", false, 0.5f),
        new MainStoryLine("疑ってすみません", false, 0.5f),
        new MainStoryLine("ガチで草", false, 0.5f),
        new MainStoryLine("家近いし行こうかな", false, 0.5f),
        new MainStoryLine("こんな感じでやっていくからリクエスト待ってるよ", true, 1.5f),
        new MainStoryLine("この遊園地は設備が古く揺らし続けたら飲み物が落ちてくるらしいそれを試してみて", false, 3f)
            { senderName = "リスナーB", taskId = 2, waitForTaskSelection = true },
        new MainStoryLine("へーそんな自販機が存在するんだ、やってみるよ", true, 1f),
        new MainStoryLine("行ったことあるけど知らなかった", false, 0.5f),
        new MainStoryLine("流石に直されてそうだけど", false, 0.5f),
        new MainStoryLine("いやこの遊園地は古いから治ってないな", false, 0.5f),
        new MainStoryLine("今北産業", false, 0.5f),
        new MainStoryLine("学校にばれたら退学まったなしだな", false, 0.5f),
        new MainStoryLine("やっとでたー", true, 1.5f) { waitForCompletedTaskId = 2 },
        new MainStoryLine("おぉぉぉぉ", false, 0.5f),
        new MainStoryLine("88888888888", false, 0.5f),
        new MainStoryLine("それ今話題の足が速くなるエナジードリンクじゃん", false, 1.0f),
        new MainStoryLine("そうなんだこれさえあれば警備員に追われても大丈夫だな", true, 1.0f),
        new MainStoryLine("100人からいい調子で登録者も増えているしここで一発かましたいな", true, 1.0f),
        new MainStoryLine("すご", false, 0.5f),
        new MainStoryLine("半年やって102人だったのが", false, 0.5f),
        new MainStoryLine("このまま1万人までいきたいな", false, 0.5f),
        new MainStoryLine("tkuterから来ました", false, 0.5f),
        new MainStoryLine("汽車の汽笛を鳴らしまくって車掌さんごっこをして", false, 3f) { senderName = "リスナーC", taskId = 8, waitForTaskSelection = true },
        new MainStoryLine("ok次はこのリクエストに答えていくよ", true, 1.5f),
        new MainStoryLine("すごい幼稚なリクエストで草", false, 0.5f),
        new MainStoryLine("ガキの頃を思い出す", false, 0.5f),
        new MainStoryLine("久しぶりに来たら登録者伸びててどしたん", false, 0.5f),
        new MainStoryLine("騒音被害で通報されそう", false, 0.5f),
        new MainStoryLine("うわすごいうるさい", true, 0.5f) { waitForStartedTaskId = 8 },
        new MainStoryLine("音えぐい", false, 0.5f),
        new MainStoryLine("耳破壊されそう", false, 0.5f),
        new MainStoryLine("ガチでうるさい", false, 0.5f),
        new MainStoryLine("警備員に絶対バレるw", false, 0.5f),
        new MainStoryLine("うるさ", false, 0.5f),
        new MainStoryLine("うるさ", false, 0.5f),
        new MainStoryLine("止めてくれ", false, 0.5f),
        new MainStoryLine("リクエスト完了だけど警備員にばれたやばい！！", true, 1f) { waitForCompletedTaskId = 8 },
        new MainStoryLine("ついにばれたw", false, 0.25f),
        new MainStoryLine("やばい", false, 0.25f),
        new MainStoryLine("やばい", false, 0.25f),
        new MainStoryLine("人生終了のお知らせ", false, 0.25f),
        new MainStoryLine("終わった", false, 0.25f),
        new MainStoryLine("流石にやりすぎた", false, 0.25f),
        new MainStoryLine("お前のことは忘れない", false, 0.25f),
        new MainStoryLine("wwww", false, 0.25f),
        new MainStoryLine("これは万バズ待ったなし", false, 0.25f),
        new MainStoryLine("やばすぎ", false, 0.25f),
        new MainStoryLine("うぉぉぉぉ", false, 0.25f),
        new MainStoryLine("なんとか逃げ切れたよみんな", true, 1.5f) { waitForWhistleEscape = true },
        new MainStoryLine("流石に疲れた", true, 1.0f),
        new MainStoryLine("tkuterのトレンドに乗ってるよ", false, 0.5f),
        new MainStoryLine("あそこから逃げ切れるんだ", false, 0.5f),
        new MainStoryLine("これは伝説の配信や", false, 0.5f),
        new MainStoryLine("伝説を見に来ました", false, 0.5f),
        new MainStoryLine("こんなことになるなんて思ってもなかった", false, 0.5f),
        new MainStoryLine("100%バレたし盛大に大きいのやって逃げようかな", true, 1.0f),
        new MainStoryLine("そもそもこっから逃げることはできるのか？", false, 0.25f),
        new MainStoryLine("まだまだ見たいのに", false, 0.25f),
        new MainStoryLine("実は週末に花火大会があっておそらく城付近にあるはずだからフライング花火大会をしよう", false, 3.0f) { senderName = "リスナーZ", taskId = 12, waitForTaskSelection = true },
        new MainStoryLine("それいいねラストに花火大会", true, 1.0f),
        new MainStoryLine("いいわけなくて草", false, 0.5f),
        new MainStoryLine("本当にするの？W", false, 0.5f),
        new MainStoryLine("さっきの比にならないやばさ", false, 0.5f),
        new MainStoryLine("すごいことしてますね", false, 0.5f),
        new MainStoryLine("ここまで来たら止められないこれが成功したら鬼バズ間違いなし", true, 1.0f),
        new MainStoryLine("かっけぇ", false, 0.5f),
        new MainStoryLine("ダメだこりゃ", false, 0.5f),
        new MainStoryLine("いいぞもっとやれ", false, 0.5f),
        new MainStoryLine("これで導線に火が付いたはずだよしこっから脱出や", true, 1.0f) { waitForCompletedTaskId = 12, showEscapeGoal = true },
        new MainStoryLine("マジでやりやがった", false, 0.5f),
        new MainStoryLine("wwww", false, 0.5f),
        new MainStoryLine("最高", false, 0.5f),
        new MainStoryLine("ベランダで眺めとくわ", false, 0.5f)
    };

    [InspectorName("自販機失敗時のランダムコメント")]
    public MainStoryLine[] vendingFailureLines =
    {
        new MainStoryLine("でないな", true, 0.5f),
        new MainStoryLine("運悪", false, 0.5f)
    };
    private MainStoryLine mainStoryReaction;
    private float mainStoryReactionTimer;
    private readonly HashSet<int> mainStoryStartedTasks = new HashSet<int>();
    private bool mainStoryIntroRunning;
    private bool mainStoryTaskOffered;
    private readonly HashSet<int> mainStorySelectedTasks = new HashSet<int>();
    private readonly HashSet<int> mainStoryCompletedTasks = new HashSet<int>();
    private int mainStoryWaitingSelection;
    private bool mainStoryWaitingCompletion;
    private int mainStoryDeferredNextTask;
    private int mainStoryLineIndex;
    private float mainStoryTimer;
    private float vendingFailureUntil;
    private TextMeshProUGUI vendingFailureLabel;
    private TextMeshProUGUI storyDebugHint;
    private bool mainStoryTitleVisible;
    private TextMeshProUGUI broadcastTitle;
    private Image mainStoryPopupImage;
    private Sprite mainStoryDefaultSprite;
    private Sprite mainStoryPlayerSprite;

    // Optional story progression; task selection, completion and rewards remain shared.
    private void UpdateStoryDebugControls()
    {
        if (IsTutorialScene) return;
        if (storyDebugHint == null && popupRoot != null)
        {
            storyDebugHint = CreateTextObject("Story Debug Hint", popupRoot.transform.parent,
                "Spaceでコメント送り", 24f, Color.white).GetComponent<TextMeshProUGUI>();
            RectTransform rect = storyDebugHint.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 140f);
            rect.sizeDelta = new Vector2(600f, 40f);
            storyDebugHint.alignment = TextAlignmentOptions.Center;
            storyDebugHint.fontStyle = FontStyles.Bold;
            storyDebugHint.outlineColor = Color.black;
            storyDebugHint.outlineWidth = 0.15f;
            storyDebugHint.raycastTarget = false;
        }
        if (storyDebugHint != null)
            storyDebugHint.gameObject.SetActive(!isOpen && debugSpaceSkipComments && mainStoryIntroRunning);
    }
    private bool BeginMainStoryIntro()
    {
        if (IsTutorialScene || !playMainStoryIntro || mainStoryLines == null || mainStoryLines.Length == 0)
            return false;
        mainStoryPopupImage = popupRoot.GetComponent<Image>();
        mainStoryDefaultSprite = mainStoryPopupImage.sprite;
        Sprite[] sprites = Resources.LoadAll<Sprite>("playercomment");
        mainStoryPlayerSprite = sprites.Length > 0 ? sprites[0] : mainStoryDefaultSprite;
        GameObject titleObject = CreateTextObject("Broadcast Start Title", popupRoot.transform.parent,
            "配信開始", 80f, Color.white);
        broadcastTitle = titleObject.GetComponent<TextMeshProUGUI>();
        Stretch(broadcastTitle.rectTransform, 0.1f, 0.35f, 0.9f, 0.65f, 0f);
        broadcastTitle.alignment = TextAlignmentOptions.Center;
        broadcastTitle.raycastTarget = false;
        broadcastTitle.fontStyle = FontStyles.Bold;
        titleObject.SetActive(false);
        mainStoryIntroRunning = true;
        mainStoryTaskOffered = false;
        mainStorySelectedTasks.Clear();
        mainStoryCompletedTasks.Clear();
        mainStoryStartedTasks.Clear();
        mainStoryReaction = null;
        mainStoryWaitingSelection = 0;
        mainStoryWaitingCompletion = false;
        mainStoryDeferredNextTask = 0;
        mainStoryLineIndex = -1;
        AdvanceMainStoryIntro();
        return true;
    }

    private bool UpdateMainStoryIntro()
    {
        if (!mainStoryIntroRunning) return false;
        if (mainStoryReaction != null)
        {
            if (isOpen) return true;
            mainStoryReactionTimer -= Time.deltaTime;
            if (mainStoryReactionTimer <= 0f || (debugSpaceSkipComments && Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame))
            {
                mainStoryReaction = null;
                if (mainStoryWaitingCompletion) popupRoot.SetActive(false);
            }
            return true;
        }
        if (mainStoryWaitingSelection > 0)
        {
            if (isOpen) return true;
            mainStoryAutoAcceptTimer -= Time.deltaTime;
            if (mainStoryAutoAcceptTimer > 0f) return true;
            if (!mainStorySelectedTasks.Contains(mainStoryWaitingSelection) && !HasActiveTask())
                AcceptPhaseTask(mainStoryPendingTaskComment, mainStoryWaitingSelection);
            if (mainStorySelectedTasks.Contains(mainStoryWaitingSelection))
            {
                if (scrollingTaskCommentCount > 0) return true;
                mainStoryWaitingSelection = 0;
                popupPersistent = false;
                if (!isOpen) AdvanceMainStoryIntro();
                else mainStoryTimer = 0f;
            }
            return true;
        }
        if (isOpen) return true;
        if (mainStoryWaitingCompletion)
        {
            if (CanPresentMainStoryLine(mainStoryLines[mainStoryLineIndex]))
            {
                mainStoryWaitingCompletion = false;
                PresentMainStoryLine();
            }
            return true;
        }
        if (!mainStoryTitleVisible && mainStoryLines[mainStoryLineIndex].player &&
            !popupRoot.activeSelf && mainStoryTimer > 0f)
            ShowMainStoryLinePopup(mainStoryLines[mainStoryLineIndex]);
        if (debugSpaceSkipComments && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AdvanceMainStoryIntro();
            return true;
        }
        mainStoryTimer -= Time.deltaTime;
        if (mainStoryTimer <= 0f) AdvanceMainStoryIntro();
        return true;
    }

    private void AdvanceMainStoryIntro()
    {
        if (!mainStoryTitleVisible && mainStoryLineIndex >= 0 &&
            mainStoryLines[mainStoryLineIndex] != null && mainStoryLines[mainStoryLineIndex].showBroadcastTitle)
        {
            popupRoot.SetActive(false);
            broadcastTitle.gameObject.SetActive(true);
            mainStoryTitleVisible = true;
            mainStoryTimer = Mathf.Max(0.01f, broadcastTitleSeconds);
            return;
        }
        mainStoryTitleVisible = false;
        broadcastTitle.gameObject.SetActive(false);
        do { mainStoryLineIndex++; }
        while (mainStoryLineIndex < mainStoryLines.Length && mainStoryLines[mainStoryLineIndex] == null);
        if (mainStoryLineIndex >= mainStoryLines.Length)
        {
            mainStoryIntroRunning = false;
            popupPersistent = false;
            mainStoryPopupImage.sprite = mainStoryDefaultSprite;
            popupSenderLabel.text = string.Empty;
            popupRoot.SetActive(false);
            Destroy(broadcastTitle.gameObject);
            if (mainStoryDeferredNextTask > 0 && autoAdvancePhaseTasks) OfferPhaseTask(mainStoryDeferredNextTask);
            else if (!playIntroTutorial && !mainStoryTaskOffered) OfferPhaseTask(1);
            return;
        }
        MainStoryLine nextLine = mainStoryLines[mainStoryLineIndex];
        if (!CanPresentMainStoryLine(nextLine))
        {
            mainStoryWaitingCompletion = true;
            popupRoot.SetActive(false);
            return;
        }
        PresentMainStoryLine();
    }

    private bool CanPresentMainStoryLine(MainStoryLine line) =>
        (!line.showEscapeGoal || playerMovement == null || !playerMovement.IsTaskCompleteMessageVisible) &&
        (line.waitForCompletedTaskId == 0 || mainStoryCompletedTasks.Contains(line.waitForCompletedTaskId)) &&
        (line.waitForStartedTaskId == 0 || mainStoryStartedTasks.Contains(line.waitForStartedTaskId)) &&
        (!line.waitForWhistleEscape || (whistlePursuitSeen && whistleEnemiesClearSince >= 0f &&
            Time.time - whistleEnemiesClearSince >= whistleEscapeSeconds));

    private void PresentMainStoryLine()
    {
        MainStoryLine line = mainStoryLines[mainStoryLineIndex];
        mainStoryTimer = Mathf.Max(0.01f, line.seconds);
        string sender = !string.IsNullOrEmpty(line.senderName) ? line.senderName :
            line.player ? "プレイヤー" : "リスナー";
        bool isTask = line.taskId > 0;
        if (isTask)
        {
            mainStoryPendingTaskComment = CreateSelectableTaskComment(line.text, rect => AcceptPhaseTask(rect, line.taskId));
            mainStoryPendingTaskComment.GetComponent<Button>().interactable = false;
            mainStoryTaskOffered = true;
            introPhaseStep = 5;
            mainStoryWaitingSelection = line.taskId;
            mainStoryAutoAcceptTimer = 0.5f;
        }
        else
            AddTutorialHistoryComment(sender + "：" + line.text, normalTextColor);
        ShowMainStoryLinePopup(line);
        if (line.showEscapeGoal && ActivateEscapeGoal())
        {
            activeWorldTaskGuidance = "脱出せよ";
            worldTaskGuidanceTimer = tutorialMessageInterval;
            AddTutorialHistoryComment("脱出せよ", normalTextColor);
            GameObject escapeTitle = Instantiate(broadcastTitle.gameObject, broadcastTitle.transform.parent);
            escapeTitle.name = "Escape Title";
            escapeTitle.GetComponent<TextMeshProUGUI>().text = "脱出せよ";
            escapeTitle.SetActive(true);
            Destroy(escapeTitle, mainStoryTimer);
        }
    }

    private RectTransform mainStoryPendingTaskComment;
    private float mainStoryAutoAcceptTimer;
    private int scrollingCommentRow;
    private int scrollingTaskCommentCount;

    private IEnumerator ScrollViewerComment(string message, int row, Color color, bool isTaskComment = false)
    {
        float travelSeconds = Mathf.Max(0.01f, scrollingCommentTravelSeconds);
        float scrollingFontSize = fontSize * scrollingCommentFontScale;
        RectTransform canvasRect = (RectTransform)popupRoot.transform.parent;
        TextMeshProUGUI label = CreateTextObject("Scrolling Viewer Comment", canvasRect,
            message, scrollingFontSize, color).GetComponent<TextMeshProUGUI>();
        label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.fontStyle = FontStyles.Bold;
        label.outlineWidth = 0f;
        Material fontMaterial = label.fontMaterial;
        if (fontMaterial.HasProperty(ShaderUtilities.ID_FaceDilate))
        {
            float faceDilate = fontMaterial.GetFloat(ShaderUtilities.ID_FaceDilate);
            fontMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, faceDilate + 0.02f);
            label.UpdateMeshPadding();
        }

        RectTransform rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(label.preferredWidth + 16f, scrollingFontSize * 1.5f);
        if (isTaskComment) scrollingTaskCommentCount++;
        float elapsed = 0f;
        while (elapsed < travelSeconds)
        {
            label.gameObject.SetActive(!isOpen);
            float travelWidth = canvasRect.rect.width + rect.sizeDelta.x + 16f;
            float y = -scrollingCommentTopOffset - row * rect.sizeDelta.y;
            rect.anchoredPosition = new Vector2(8f - travelWidth * (elapsed / travelSeconds), y);
            yield return null;
            if (!isOpen) elapsed += Time.deltaTime;
        }
        Destroy(label.gameObject);
        if (isTaskComment) scrollingTaskCommentCount--;
    }

    private void ShowMainStoryLinePopup(MainStoryLine line, float duration = -1f)
    {
        bool isTask = line.taskId > 0;
        ShowPopup(line.text, popupTextColor, duration >= 0f ? duration : mainStoryTimer,
            isTaskComment: isTask,
            frame: isTask ? null : line.player ? mainStoryPlayerSprite : mainStoryDefaultSprite,
            keepVisible: mainStoryWaitingSelection > 0, scroll: !line.player);
        popupSenderLabel.text = !string.IsNullOrEmpty(line.senderName) ? line.senderName :
            line.player ? "プレイヤー" : "リスナー";
    }

    private bool HandleMainStoryTaskCompletion(int taskId)
    {
        if (!mainStoryIntroRunning) return false;
        mainStoryCompletedTasks.Add(taskId);
        if (taskId == 2 || taskId == 8 || taskId == 12) return true;
        if (taskId != 1) return false;
        mainStoryDeferredNextTask = 2;
        return true;
    }

    private bool MainStoryOwnsPopup => mainStoryIntroRunning &&
        (!mainStoryWaitingCompletion || mainStoryReaction != null);

    private void ShowVendingFailure()
    {
        if (!enablePhaseTwoTasks) return;
        if (mainStoryIntroRunning && selectedTask?.designTaskId == 2 &&
            vendingFailureLines != null && vendingFailureLines.Length > 0)
        {
            MainStoryLine reaction = vendingFailureLines[UnityEngine.Random.Range(0, vendingFailureLines.Length)];
            if (reaction != null)
            {
                mainStoryReaction = reaction;
                mainStoryReactionTimer = Mathf.Max(0.01f, reaction.seconds);
                string sender = !string.IsNullOrEmpty(reaction.senderName) ? reaction.senderName :
                    reaction.player ? "プレイヤー" : "リスナー";
                AddTutorialHistoryComment(sender + "：" + reaction.text, normalTextColor);
                ShowMainStoryLinePopup(reaction, mainStoryReactionTimer);
            }
        }
        AddTutorialHistoryComment(vendingFailureMessage, normalTextColor);
        if (vendingFailureLabel == null && drinkItemController != null)
        {
            RectTransform bar = drinkItemController.transform as RectTransform;
            if (bar == null) return;
            float top = float.NegativeInfinity;
            float left = float.PositiveInfinity, right = float.NegativeInfinity;
            Vector3[] corners = new Vector3[4];
            foreach (RectTransform slot in bar)
            {
                slot.GetWorldCorners(corners);
                foreach (Vector3 corner in corners)
                {
                    Vector3 local = bar.InverseTransformPoint(corner);
                    top = Mathf.Max(top, local.y);
                    left = Mathf.Min(left, local.x);
                    right = Mathf.Max(right, local.x);
                }
            }
            if (float.IsInfinity(top)) top = bar.rect.yMax;
            float center = float.IsInfinity(left) ? bar.rect.center.x : (left + right) * 0.5f;
            vendingFailureLabel = CreateTextObject("Vending Failure Hint", bar,
                vendingFailureMessage, 26f, Color.white).GetComponent<TextMeshProUGUI>();
            RectTransform rect = vendingFailureLabel.rectTransform;
            rect.anchorMin = rect.anchorMax = bar.pivot;
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(center, top + 16f);
            rect.sizeDelta = new Vector2(900f, 80f);
            vendingFailureLabel.alignment = TextAlignmentOptions.Center;
            vendingFailureLabel.fontStyle = FontStyles.Bold;
            vendingFailureLabel.outlineColor = Color.black;
            vendingFailureLabel.outlineWidth = 0.3f;
            vendingFailureLabel.raycastTarget = false;
        }
        if (vendingFailureLabel == null) return;
        vendingFailureLabel.text = vendingFailureMessage;
        vendingFailureLabel.gameObject.SetActive(true);
        vendingFailureUntil = Time.time + vendingFailureSeconds;
    }
}
