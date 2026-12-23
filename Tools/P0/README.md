# P0 | Perception 与 Task Parsing

Quest 3 的按需相机采集、深度采样、实测步骤和 JSONL 回放见 [Physical Scene](SceneScan.md)。默认启动仍进入原来的 SliceLab。

在 `QuestSliceDevice` 目录运行下面的命令。核心代码在 [Assets/TangibleInput](../../Assets/TangibleInput)，Unity 通过 `TangibleInput.asmdef` 引用。独立测试用 .NET 11 SDK 把同一份源码编译到 .NET Standard 2.1。核心库没有 Unity、OpenCV、LLM、场景文件或题库依赖。

## 各模块的边界

| 模块 | 公共入口 | 输出 |
| --- | --- | --- |
| Physical Scene | `PhysicalScene.Capture(previous, atMs, observations, relations)` | 新的只读 `SceneSnapshot`，包括实体表与关系 |
| Task Input | `TaskInput.Append(edit)`、`TaskInput.Replay(events)` | 单个请求的 `History`、`Latest`、`Active` |
| Task Parsing | `ITaskParser.Parse(events)`，当前实现为 `RuleTaskParser` | `TaskDraft` 包含请求 ID、修订号和可定位原文的断言。空日志或已撤回请求返回 null |

Physical Scene 和 Task Input 是 Perception 的两个独立入口。Task Parsing 只读任务事件。任何模块都可以从保存的样本启动，均无需先选择实体、标定桌面、创建 Unity 场景或绑定命令。

## 独立运行

每条命令都可单独运行。`all` 一次执行三组测试，失败时返回非零退出码。首次运行需要 .NET 11 SDK，无需第三方包。

```powershell
dotnet run --project Tools/P0/Replay.csproj -- scene
dotnet run --project Tools/P0/Replay.csproj -- input
dotnet run --project Tools/P0/Replay.csproj -- parser
dotnet run --project Tools/P0/Replay.csproj -- all
```

用自己的记录替换 [Examples](Examples) 里的示例路径。文件输入为 UTF-8 JSON 数组。指定文件时输出该模块的结果，不要求提供标准答案。临时文本可直接传给 `inspect`，首句提交，后续每句作为一次补充或纠正。

```powershell
dotnet run --project Tools/P0/Replay.csproj -- scene Tools/P0/Examples/desk.json
dotnet run --project Tools/P0/Replay.csproj -- input Tools/P0/Examples/request.json
dotnet run --project Tools/P0/Replay.csproj -- parser Tools/P0/Examples/request.json
dotnet run --project Tools/P0/Replay.csproj -- inspect "Compare layer thickness at A and B at 20 cm" "Make that 25 cm and avoid the phone"
```

最后一例应保留第 1 轮的比较目标、厚度和 A、B，写入第 2 轮的 25 cm 和排除手机，不引入 62 mm 或默认工具。原地层 Study 仍单独判断 20/35 cm 和 62 mm 的限制。旧对话只与新模块共享厘米和毫米的词法规则，已有的 `SliceLab/Check task dialogue` 可单独回归。

## Physical Scene

- 一帧是一个完整观测批次。`atMs` 为同一会话内严格递增的毫秒数，首帧传 null 作为 previous。换会话时重新开始。
- `Observation` 使用稳定的 `id` 识别 Object 或 Surface。ID 由标注者或适配器提供。同一物体增加、失去或更改 `markerId` 不会自动改变身份。0 是有效标记号。当前模块不推断跨帧身份，也不处理重复标记的绑定冲突。
- `visibility` 为 Visible、OutOfView 或 Unknown。只有 Visible 更新实体的 `lastSeenAtMs`。没有看到过的实体该值为空。失去追踪但没有出视野的证据时用 Unknown。省略已知实体只会将其置为 Unknown。
- 可选的 `measurements` 每项都有 channel、value、unit、frame。0 是实测数值，缺测时省略通道。离开视野后不复用上一帧的测量。示例中的位置为演示数据。
- `Relation` 使用 subject、predicate、target 描述有向关系。比如手机 supportedBy 桌面。状态 Present、Absent、Unknown 分别表示有证据成立、有证据不成立、缺乏证据。任一端不可见、关系漏报或仅恢复可见时，关系保持 Unknown，直到再次明确观测。实体与关系的 source 分开记录。标记可见本身无法证明物体接触桌面。

## Task Input

`TaskEvent` 保留 requestId、revision、kind 和原始 text。每个请求使用一条日志，revision 从 1 连续递增。Submit 开始，Amend 部分修改，Replace 整段覆盖，Cancel 终止。整段覆盖仍保留早先原文供追溯。撤回后再提交需新建请求。重复投递同一事件会返回 false。冲突、跳号及跨请求混写都会抛出参数错误。调用方负责标明编辑类型。

## Task Parsing

每条 Claim 的 field、value、unit、operator 表达抽取的内容。revision、start、length 和 quote 对应原始事件的 UTF-16 区间。多轮纠正后每条结果仍指向各自的来源。默认没有推测的命令、类别、推荐工具、增益或判题阈值。

- goal、avoidGoal、target 保留动作及所指对象。use、prefer、exclude 表示显式提到的偏好或排除项。unknown 保留识别到的未解指代、歧义修订或整句未识别的文本。
- length、duration、angle 保留给出的数值和单位。first.duration 与 last.duration 区分窗口方向。limit.length 等字段带原文比较词。跨单位改口保留新单位，不做自动换算。
- Amend 默认替换同一字段的单个数量。遇到多个可能被改写的值时，撤下该组数值，把新片段标为 unknown 供澄清。若要改变整个目标或清除全部旧条件，请传 Replace。
- 当前实现是有限的中英文规则基线。它不能完整理解任意句式、多词工具名、复杂否定、跨句指代或多目标与参数的一一对应，部分未识别片段可能漏掉。后续解析器可实现同一接口。保留事件原文以便重放。

[Caldera 文本样例](Examples/request.json) 将区域 A、B 和 endpoint density 留在任务里。修改时间窗口只改变 first.duration。数据区域边界、分区加载、单位变换与统计属于后续应用适配器，不进入现实场景表。

## 扩展回归样本

[Fixtures](Fixtures) 和 Examples 分开放置。input.json 检查历史重放、重复修订、撤回和拒绝非法输入。scene.json 检查逐帧的身份、可见性、最后可见时间及支撑关系。parser.json 中的 expected 列出全部预期断言，stale 标识已失效的旧值。测试逐条核对原文区间，并分别报告遗漏、误填和旧值残留。通过样例仅说明符合这些预期，不能据此推断实机精度或自然语言泛化能力。
