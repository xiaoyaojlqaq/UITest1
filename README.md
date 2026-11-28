# UI 交互原型 · UITest1

一套游戏**主界面 UI 与交互动效**原型，用来验证"科幻题材游戏大厅"的完整交互流程：
加载 → 开场演出 → 主菜单 → 组队 / 角色详情 → 公告与活动。

个人项目，负责 UI 搭建、交互逻辑、动效与 Shader。

- Unity **2022.3 LTS** · URP 2D（14.0.12）· UGUI + TextMeshPro · Timeline · DOTween · Shader Graph
- 4 个场景 / 20 个自研脚本 / 8 个自写 Shader Graph / 5 条 Timeline 演出
- 不含玩法逻辑，全部精力放在**界面层级、动效节奏与交互状态管理**上

---

## 演示

<!--
  视频放这里：在 GitHub 网页的编辑器里把这个 README 打开，
  把 mp4 直接拖进编辑框，会得到一条 https://github.com/user-attachments/assets/xxxx 的链接。
  把那条链接单独粘在下面这行（前后要空行），README 里就会渲染成播放器。
  免费账号单个视频上限 10 MB，建议 720p / 20 秒内 / 无声，转成 mp4（H.264）。

  https://github.com/user-attachments/assets/替换成你的链接
-->

> 演示视频待补充。建议录制内容：加载进度条 → 开场动画 → 主菜单悬停 → 组队界面切角色 → 角色详情打字机。

---

## 页面流程

```
LoadingScene  ──►  StartScene  ──►  MainNemu  ──►  TestScene
   加载进度          开场演出         主菜单大厅       测试场景
   （进度条）      （点击进入枢纽）   （菜单/组队/公告）
```

| 场景 | 内容 |
|---|---|
| `LoadingScene` | 异步加载 + 自定义进度条与百分比文本 |
| `StartScene` | 开场动画，点击任意处进入 |
| `MainNemu` | 主菜单：顶部导航、左侧菜单、公告轮播、组队入口 |
| `TestScene` | 跳转测试用 |

---

## 技术实现

### 1. 异步加载：进度条不能直接读 progress

`Assets/Script/LoadingManager.cs`

`SceneManager.LoadSceneAsync` 的问题是——**加载往往在零点几秒内就完成，进度条的 `progress` 会瞬间跳到 0.9，玩家看到的是一个闪一下的假进度条**。

处理方式是关掉自动跳转，手动接管放行时机：

```csharp
AsyncOperation async = SceneManager.LoadSceneAsync(sceneIndex);
async.allowSceneActivation = false;      // 关键：不让它自动进场景

while (!async.isDone)
{
    loadText.text = Mathf.RoundToInt(loadImage.fillAmount * 100) + "%";
    if (loadImage.fillAmount < async.progress + 0.1f)
        loadImage.fillAmount += Time.deltaTime * 0.2f;   // 自己控制填充速度
    else
        loadImage.fillAmount = 1;

    if (loadImage.fillAmount == 1f)
        async.allowSceneActivation = true;               // 进度条满了才放行

    yield return null;
}
```

`fillAmount` 用自己的速度追赶 `progress + 0.1` 这个上限，追不上就停在原地等加载，追上了就继续涨。这样进度条的节奏是**可控且连贯**的，加载快的时候也不会一跳到底。

`LoadingManager` 是单例 + `DontDestroyOnLoad`（连 `loadingCanvas` 一起），跨场景常驻，所以每个场景都能直接调用 `SkipScene(index)`。

### 2. 入场编排：5 条 Timeline，播放期间锁住交互

`Assets/TimeLine/`

| Timeline | 用途 |
|---|---|
| `LoadingCanvasTimeline` | 加载界面进出 |
| `startAnima` | 开场演出 |
| `MainNemuStartAnima` | 主菜单入场 |
| `SoloCanvasStartTimeline` | 角色详情面板入场 |
| `FormationCanvasTimeline` | 组队编队面板入场 |

UI 入场动画用 Timeline 而不是代码 Tween，是因为**节奏需要反复调**——位移、缩放、透明度、音效点的相对关系在 Timeline 里能直接拖时间轴看效果，改一行代码试一次的循环太慢。

代价是：演出期间玩家如果去点按钮，会跟动画抢同一批 `RectTransform`，导致位置错乱。所以在每个悬停交互里都加了门控：

```csharp
public void OnPointerEnter(PointerEventData eventData)
{
    if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
    rectTransform.DOScale(chooseScale, 0.5f);
}
```

`PlayState.Playing` 判断插入在所有悬停/点击响应之前，**演出期间整个界面对鼠标是"冷"的**，播完自然恢复。

### 3. 悬停动效：状态残留是最容易踩的坑

`Assets/Script/button/BasicButton.cs`、`AvatarAnimation.cs`

悬停/离开用 `IPointerEnterHandler` + `IPointerExitHandler` 配合 DOTween 做缩放、旋转与颜色过渡。

坑在于：**DOTween 的缩放动画如果在中途被打断（比如面板关闭、对象被禁用），`localScale` 会停在 1.1 这种非 1 的值上**。下次打开面板，元素莫名其妙是放大的。

解法是在生命周期里强制复位：

```csharp
private void OnEnable()  => rectTransform.localScale = Vector3.one;
private void OnDisable() => rectTransform.localScale = Vector3.one;
```

同理，按钮的悬停动效还额外判断了 `director.state == PlayState.Paused`——只在面板静止时才允许放大，避免和入场动画叠加。

### 4. 公告轮播：入场、退场与点击穿透

`Assets/Script/announcementImage.cs`

`InvokeRepeating("IndexChange", 3, 5)`——首次延迟 3 秒，之后每 5 秒切换一条。

切换时两张图同时动，方向相反：

```csharp
// 退场：向下滑出 + 淡出
announcementImages[i].DOAnchorPosY(offsetY, 1f);
announcementImages[i].DOFade(0, 0.5f);
announcementImages[i].raycastTarget = false;      // 关键

// 入场：从预备位置滑入 + 淡入
announcementImages[i].anchoredPosition = preparePos;
announcementImages[i].DOAnchorPos(choosePos, 0.8f);
announcementImages[i].DOFade(1, 1.5f);
announcementImages[i].raycastTarget = true;
```

**`raycastTarget` 必须跟着可见性一起开关**。否则那条已经淡出、肉眼看不见的图仍然挡在最上层，玩家点主菜单按钮会点不动——这是 UI 里最典型的"看不见但能挡住"的问题。

同时当前选中的指示条用 `DOColor` 过渡 0.2 秒，比瞬间变色柔和。

### 5. Shader 联动：悬停驱动材质参数

`Assets/Script/teamImage/TeamImage.cs`

角色卡的悬停效果不只是缩放，还要让卡片边缘亮起来。做法是给 `Image` 挂一份自写 Shader Graph 材质，悬停时改材质参数：

```csharp
material = GetComponent<Image>().material;

public void OnPointerEnter(PointerEventData e) {
    rectTransform.DOScale(1.05f, 0.5f);
    material.SetFloat("_Boolean", 1);      // 高亮 / 流光开
}
public void OnPointerExit(PointerEventData e) {
    rectTransform.DOScale(1.0f, 0.5f);
    material.SetFloat("_Boolean", 0);
}
```

`_Boolean` 是 Shader 里一个 0/1 开关，控制是否叠加流光与边缘描边。**用参数驱动而不是换材质**，避免了运行时生成材质实例、也避开了材质球泄漏。

项目里另外 7 个 Shader Graph 分别负责：灰烬边缘溶解（`AshesShader`）、流光（`Flow`）、光影（`LightAndShadow`）、开场演出（`startScene`）、音频律动（`AudioAnima`）、粒子与纯黑背景。

### 6. 角色详情：数据驱动 + 打字机

`Assets/Script/teamImage/ShowTeamCancvas.cs`

`TeamImage` 上挂着角色数据（编号、星数、立绘、名字、描述），点击时把自己的数据传进详情面板：

```csharp
button.onClick.AddListener(() => {
    ShowTeamCancvas.Instance.ShowSoloCanvas(numb, characterName, characterDescription, starNumb, characterSprite);
});
```

详情面板收到后：

- 清空旧的星级图标 → 按 `starNumb` 从 `Resources/StartImage` 实例化对应数量（**先销毁再生成**，避免反复打开叠加）
- 描述文字用 `DOText(characterDescription, 1.5f)` 做打字机
- 立绘用 `RawImage.texture = characterSprite.texture` 直接给纹理，避免 `Image` 的图集依赖
- 打开前调 `SkipBGManager.Instance.SkipPanel()` 压一层黑幕，把注意力收到面板上

### 7. 编辑器工具：批量换字体

`Assets/Script/Others/FontReplace.cs`

项目里同时用了三套字体（正黑、MiSans、机械体），美术改风格时要替换全场景所有 `Text` 的字体引用——手动点几百个组件是不现实的。

写了个 `[CustomEditor]` 扩展，在 Inspector 上直接加一个按钮：

```csharp
[CustomEditor(typeof(FontReplace))]
public class FontReplaceEditor : Editor
{
    override public void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Replace Font"))
            ((FontReplace)target).Implement();   // FindObjectsOfType<Text>() 全量替换
    }
}
```

---

## 目录结构

```
Assets/
├─ Script/
│  ├─ LoadingManager.cs           异步加载 + 自定义进度条
│  ├─ announcementImage.cs        公告轮播（入场/退场/点击穿透）
│  ├─ AvatarAnimation.cs          头像悬停旋转缩放
│  ├─ TopNemuStart.cs, MainNemuButton.cs, UnderNemuButton.cs, LeftNemuAnima.cs
│  ├─ button/BasicButton.cs       通用按钮悬停动效
│  ├─ teamImage/
│  │  ├─ TeamImage.cs             角色卡（悬停驱动材质参数）
│  │  └─ ShowTeamCancvas.cs       角色详情面板
│  ├─ Others/
│  │  ├─ FontReplace.cs           批量换字体（运行时）
│  │  ├─ FontReplaceEditor.cs     Inspector 扩展按钮
│  │  ├─ SkipBGManager.cs         黑幕过渡
│  │  └─ Ashes.cs                 灰烬效果
│  └─ startScript/                开场演出相关（按钮动效、入场导演）
├─ Scenes/                        LoadingScene、StartScene、MainNemu、TestScene
├─ TimeLine/                      5 条 .playable 演出
├─ Shaders/                       8 个 Shader Graph
├─ Prefabs/                       StartImage、teamImage × 6
├─ StartUI/ LoadingUI/ soloUI/ teamUI/ UIR/   各页面切图资源
└─ DOTween_1_2_825/               DOTween 插件
```

---

## 如何运行

1. Unity Hub 安装 **2022.3 LTS**（项目基于 2022.3.62f3c1）
2. 打开仓库根目录，等待资源导入
3. 打开 `Assets/Scenes/LoadingScene.unity`
4. 进入 Play 模式，会依次走完加载 → 开场 → 主菜单

> 场景跳转依赖 `LoadingManager` 的 `SkipScene(sceneIndex)`，场景索引需要和 Build Settings 里的顺序一致。如果跳转后黑屏，检查 `File → Build Settings` 里场景是否按 Loading → Start → MainNemu → Test 排序。

---

## 已知限制

- 这是**交互原型**，没有接游戏逻辑与网络层，组队界面里的角色数据是预制体上写死的。
- 分辨率与全屏设置尚未接入，UI 目前按 1920×1080 参考分辨率布局，`CanvasScaler` 用的是 `Scale With Screen Size`，超宽屏下部分装饰元素会露边。
- 键盘/手柄导航（`EventSystem` 的方向键选焦）没有做，只支持鼠标。
- 字体替换是运行时全量查找，只适合编辑器里用；真机上应该走 TextMeshPro 的 Font Asset 切换。
- `TestScene` 里保留了若干未清理的测试对象。

---

## 后续计划

- [ ] 补键盘 / 手柄导航，接 `EventSystem` 的显式选焦
- [ ] 抽一套通用的 UI 动效组件（弹入、淡出、数值滚动），替换现在散落在各脚本里的 Tween 调用
- [ ] 角色数据改成 ScriptableObject 驱动，去掉预制体上的写死字段
- [ ] 加 UI 层级管理（弹窗栈），支持返回键逐层关闭
- [ ] 分辨率自适应补齐：装饰元素改用锚点相对布局
