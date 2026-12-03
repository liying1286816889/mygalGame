# 最后最后的回响

一个 Unity **视觉小说（Galgame）** 短篇 —— 教室与公园两幕，逐字对话、立绘演出、片尾名单。

> 拾真游戏工作室

| 项目 | 说明 |
|---|---|
| 引擎 | Unity 2022.3.56f1c1（中国版） |
| 类型 | 视觉小说 / 文字冒险 |
| 美术 | 2D 立绘 + 背景 + UI（123 个角色素材 / 14 张背景） |
| 音频 | 36 个音频资源（BGM 与音效） |
| 脚本规模 | 6 个 C# 脚本 |
| 平台 | Windows |

---

## 一、怎么玩

| 操作 | 说明 |
|---|---|
| `鼠标左键` / `空格` | 推进对话（正在逐字显示时会先补全整句） |
| `Esc` | 返回主菜单 |

没有分支选择，是一条线读完的短篇。

---

## 二、流程

```
SplashScreen（工作室 Logo）
      ↓
MainMenu（主菜单）
      ↓
ClassScene01（教室）  →  Scene01Event 触发剧情
      ↓
ParkScene01（公园）   →  Scene02Event 触发剧情
      ↓
Cridits（片尾名单）   →  自动回到主菜单
```

---

## 三、脚本职责

一共 6 个脚本，每个负责一层：

| 脚本 | 职责 |
|---|---|
| `SplashControl` | 开场的启动画面：Loga 淡入淡出，播完自动进主菜单 |
| `MainMenu` | 主菜单按钮（开始 / 退出）与场景跳转 |
| `TextCreator` | **逐字显示**：把一句话按字符逐个吐到 TMP 文本上，支持「点击直接补全」 |
| `Scene01Event` | 第一幕（教室）的剧情流程：谁出场、说什么、什么时候换立绘 |
| `Scene02Event` | 第二幕（公园）的剧情流程，结构同上 |
| `CriditsToMenu` | 片尾名单播放结束后自动回主菜单 |

**对话内容与演出分离**：`TextCreator` 只管「把文字显示出来」，剧情脚本只管「下一步显示谁、说什么」。加新剧情不用碰显示逻辑。

---

## 四、资源组织

```
Assets/
├── Characters1/     123 个角色立绘与表情差分
├── BackgroundImg/   14 张场景背景
├── Audio/           36 个 BGM 与音效
├── Animations/      66 个动画（淡入淡出、立绘位移等）
├── Fonts/           中文字体
├── Textures/        UI 贴图
├── Scripts/
│   ├── SplashControl · MainMenu · TextCreator · CriditsToMenu
│   └── Scene01Event · Scene02Event
└── Scenes/
    ├── SplashScreen · MainMenu · Cridits
    └── ClassScene01 · ParkScene01
```

---

## 五、运行

用 Unity `2022.3.56f1c1` 打开，从 `Scenes/SplashScreen` 开始 Play（也可以直接从 `MainMenu` 进）。

---

## 六、说明

个人作品，仅用于学习交流。美术 / 音频素材版权归原作者所有，请勿商用。
