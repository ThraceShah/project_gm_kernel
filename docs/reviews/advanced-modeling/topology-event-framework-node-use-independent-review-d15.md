# d15 node/cyclic局部gate独立复审

**有限接受日志内已完成的node/cyclic位置与局部finite-use数学证据；原外部进程exit未确认。** 这两项结论分列，不把本轮checker exit0补作原进程exit0。Live owner、生产绑定/输出、材料和PK/Boolean仍未通过；剩余89次未使用，也没有新增查询授权。

固定结果提交 `d15df915b1c242888522eb1f8aa85cf6600e88dc`，入口 `e4ff4754ed1a1405a6ec44223c67fb4394574844`。对638仅新增node-use脚本/helper、条件include和文档，Native `src` tree仍为 `93e64aa744d1532fed895cf478aa40b734590d16`。继承 [638/80d3e4f条件P/S合同](https://github.com/ThraceShah/project_gm_kernel/blob/80d3e4ff0c860754d2bd98c7d43cd562d04cf3bd/docs/reviews/advanced-modeling/topology-event-framework-frozen-p-s-independent-review-638.md) 和原383证据，不重做。

## 原始证据与本轮执行

原log及其记录的实际file-app DLL/PDB只读复制到 `temp_docs/node-use-d15-review/`。固定身份独立核对如下：

| 对象 | SHA256 / 身份 |
| --- | --- |
| `logs/generated-node-use-once.log` | `cb6d30529fb74af508c1459fa26f528f0651e56daaa0a45e8dbdb4c54a9dab34` |
| node entry / helper | `ca9ff85aaab27f515c5a3b649bca47c37a2c1506b81c3ff3e765ee3e625584d5` / `3e824e719133301d1a313b68652b0fe64ddaab202ff475d1e034eaa1288ff4ce` |
| candidate | `5135cc556419076d65544f249f2f7fd3078ca2aa5798797992c55104eb0a0b26` |
| loaded Native DLL / PDB | `693b48ee45d2d0a018227649a66fee1b586e745e04a57c55163986e0819763a3` / `1d8b66a589cd6dcb0375802bf8eccef89c3da0e2f70e71bfef06ae6d7e34c939` |
| MVID | `2f3e3377-0a8a-40c2-981c-f96fc27721e6` |

新入口先核原187与196两个固定log及383连续计数、39覆盖日志、P/S/trace及原entry/helper/continuation；候选/support身份与原有限Ellipse不变。本轮又独立核上述产物MVID、CodeView/PDB content ID配对和326个固定Native源checksum。未以另一构建配置的DLL代替。

本轮只运行 [BCL evidence checker](node-use-d15-evidence-check.cs)，**exit0，零Joint/proof操作、无Native assembly load或Native build**：

```sh
MSBUILDDISABLENODEREUSE=1 dotnet run --no-cache --file docs/reviews/advanced-modeling/node-use-d15-evidence-check.cs -c Release -p:BuildInParallel=false -p:UseSharedCompilation=false
```

它核连续384…423、两full7打印区间重建digest、四个整cell域与严格负partial、20个use状态及正反sense的参数侧、全局/live限制和产物身份。checker源码hash `3a2dfaaf9d6dd2d42de66d8dd636fa225f869b74276e20b9e3a052e8f043851d`，执行log `temp_docs/node-use-d15-review/evidence-check.log` hash `62e2e224af1ab2febeed109b6f2ed113e33108c1bbf862cba6004c0f2704bce3`。这里的exit0仅属这条零proof检查命令。

## 数学接受范围

`GeneratedNodeUseProof.Certify`从真实Joint node capture取得full7，校验有限child，再比较共享key/N/d/N'/d'并在peer侧以同方程完整full7 `require`关联同根。存在性来自该node Joint证明，不是box residual含0、chart Position或近点吸附。node38 full7 digest为 `d47b553825763fd4244b037fdb3be243b68cdbaac84b18c64219054114b21fde`，cyclic0为 `f6380058e42804a585663d680439da310ad56d86d5a744a3606687d697a4f7a2`，本轮由日志七组double区间重建一致。

node38 fixture不是P/S事件：它在固定K，P/S的已证根在K之前；不得借本fixture将P/S吸附到节点。新node存在性是未发布数学程序的证明，也不是对原P/S source程序重新签证。

`fixedPoint=new IntervalVector(source[0],source[1],source[2])`实际通过 `IntervalNumber → IntervalDual(x,0)` 转换令XYZ source导数为0；T dual导数为1。因此下表是同一generated实残差的partial-T，不混入source总导数。每项depth0、一片完整闭cell域，没有少算端点或外推采样：

| node/参数侧 | cell / 全域 | partial-T |
| --- | --- | --- |
| 38/Right | 38 / `[2.5498703951611956,2.653063227875798]` | `[-1.0025709773827511,-0.9900018101022839]` |
| 38/Left | 37 / `[2.4549933296261197,2.5498703951611956]` | `[-1.0094393802972683,-0.9909622331187427]` |
| cyclic0/Right | 0 / `[0,0.10659595004413476]` | `[-1.0052787686384321,-0.9806153484073731]` |
| cyclic0/Left | 38 / `[2.5498703951611956,2.653063227875798]` | `[-1.0034808770852301,-0.9925765557640406]` |

受证端点加整个fixed-XYZ域内严格单调，证明这个物理node的native根只在指定局部域端点；不削弱原严格interior Inverse，也不证明任意其他点的端点存在。child U都留在原 `[π/2,3π/2]` Terminator/Terminator有限Ellipse内，parent闭合不触发child周期lift。C1共享记录身份链可复用，不冒称C2。

20个use结果与固定数学定义相符：8项左右/start/end各±sense为LocalUseResolved；4项错误参数侧为ParameterSideRejected；4项排除已证node为NoPreimageInProvenUse；2项0/end互冒为AliasRejected；同时含0/end为KnownRepresentativesAmbiguous；远域为ScopeUnproven。递增参数界、IncludeFirst/Last和Left/Right不随sense换名。排除结论只在已经证明局部唯一的use域内；remote没有被说成无根。

`LocalUseScope/ProvenUseDomain`恒保 `CompleteCarrierEnumeration=false`，没有调用全39 Locate。cyclic大use在Covered检查之前因至少两个已证native代表而拒绝唯一选择是合理的：已知多代表足够证明歧义，并未证明全carrier仅有这两个。当前固定20例接受，不把helper当一般owner注册器或全部别名枚举器。

## 执行状态的缺口

原日志有两fixture、四整域、20项NODE_USE及最终 `NODE_GATE_COMPLETE`，没有STOP。固定源码的 `Test`逐项对比预期，完成marker在全部检查之后，支持上述内部数学执行证据。其后终端session回收，**外部进程退出码未单独保留，当前仍未确认**；自然控制流可能结束不等于外部退出状态已观察，不能写“原命令exit0”或“完整CLI gate通过”。

这不使已经记录的区间证明、节点关联和use检查消失，也不需要为补一个退出码重跑40次。以后新执行由外层一次性保存command/SHA、进程exit与proof ledger；本轮未补跑、未推断exit。原inspection exit0和本checker exit0均不能替代缺失记录。

384–393、402–411各10项node证明/准备，另20项use，共40个显式操作；423/512累计，89未用。原source存在前提仍是固定trace certificate，独立source程序/livecommand表仍缺；新数学fixture不补齐这些身份。

## 下一最小生产范围：先live注册preview，再逐项开能力

建议下一固定candidate先做**真实command内的未发布owner/provenance preview**，不是直接解除新kind拒绝。冻结数学已足够推动这一步；当前主要缺口是数据生命周期和身份合同，不应继续无界加节点fixture。

最小实现可新增 `KernelRuntime.GeneratedCarrierOwner.cs` 的internal command-scoped descriptor/validator，并在 `KernelRuntime.NativeCutLocator.cs` 的真实root/use入口只创建preview。来源必须是当前 `RegularBoundaryRoot`、当前编译support program和实际有限use，不接受JSON/tag自声明替代。至少绑定：

- 实际curve与support当前tag/slot及generation、source witness/certificate/input edge/coedge；当前program/node payload的值定义、finite child、sense和source全状态来源；必要时从本次真实source编译结果取得证明，不能把旧target801快照改名成source程序。
- 有限owner的face/edge/fin及各generation、First/Last、端点包含及parameter-side/alias策略、方向和surface/face/curve sense。可复用 `FiniteBoundaryUse.Create` 及 `AddFiniteBoundaryHalfedge` 已有真实pool存活、generation、fin→edge→loop→face关联检查；不能只拿冻结generation文本匹配替代。
- command生命周期与rollback失效。可先用受限borrow/scoped descriptor不逃逸；若需要登记可复用handle，必须由runtime生成命令生命周期标识并检查失效，不能用caller提供数字或可复用scratch地址自证。`SupportChartCertificate.Current`可复用当前支持检查，但不覆盖完整command/owner关联。

该preview应在真实内核命令/受控managed fixture上验证：合法注册、实际slot回收/支持generation改变、错误source occurrence、错误finite trim/sense/alias、rollback后引用均在对应层拒绝；记录真实注册输入身份及失效原因。只返回typed preview/失败，不分配可对外使用的generated曲线tag，不改Boolean材料决定，也不调用PK。此处描述的是下一待实现/独审scope，本轮没有新采source或执行这些测试。

### 明确拒绝与存储/输出缺口

| 现有路径 | 接新kind前必须补齐；preview阶段处理 |
| --- | --- |
| `KernelRuntime.NestedBlend.cs`：`BindNestedBlend`、`BindNestedBlendSpine` | 两入口目前明确HasGeneratedMaps→not_implemented。保留拒绝；以后仅允许经真实live身份/coverage/use验证的有限provider进入，不能一删了之。 |
| 同文件 `NestedBlendProgramBytes`、Bind command/core、`GetNestedBlendProgram` | 当前持久block只存surfaces/spines/charts/scalars，根本不存GeneratedNodes。需版本/数量/边界/ownership、分配失败与rollback/free完整往返，保持node key/参数/side关联；在完成前不得让新kind注册成可消费实体。 |
| `KernelRuntime.NestedBlendCompilation.cs`：`Spine`、`CopyChartSpine` | 当前只复制spine/chart，不复制generated-node payload；必须保留MapKind对应数据及offset重映射，或在未适配时显式拒绝。 |
| `KernelRuntime.NativeCutLocator.cs`：`LocateCertifiedChart` | 当前明确只接受OriginalChart。将来独立generated dispatch须接真实source存在/支持/finite-use身份，完整枚举适用域、fixed-XYZ逆和全状态同根，不能直接把局部fixture的Resolve当公共locator。旧路径保持。 |
| `KernelRuntime.SupportCertificate.cs`：`SameBlendSupportProgram` | 当前遇generated直接false。新增受控值定义/节点/有限child/current generation证明后才能独立分支支持；不能以忽略MapKind/节点比较通过。 |
| `KernelRuntime.GeneralIntersections.cs` producer | 当前closed走旧ChartSpine，只有open触发RefinePlaneRollingChart。新provider仅限已定义的plane/显式finite conic rolling闭SSI，需在当前command生成并附coverage/identity receipt，不能把本例5135文件硬接到任意live曲线。 |
| `KernelRuntime.Copy.cs`、`NestedBlendTransform.cs` | 当前block尺寸/变换不含generated nodes。持久绑定开放前至少加明确reject，后续再独审复制、变换、generation及证书失效/重建；不得因旧曲线复制正常而假定新kind已支持。 |
| `XtWriter.IntersectionNode/ChartNode`、`NestedBlendXt.cs` | 当前写入/重建旧CHART、LIMIT和UV结构，未承载共享Hermite N/d。绑定若可见时先拒绝不支持的transmit/receive，不准静默降成旧Chord/Scale或只导出近点。输出表示、有限trim/sense和误差合同独审后，才做真实XT receive/full/compare与同输入PK单操作验证。 |

因此第一个reviewable生产candidate应是“live command注册preview及原拒绝保持”的小改；下一步才是同一有限provider的versioned payload往返和受控internal bind/locator。输出、copy/transform及consumer能力逐项开关，未适配路径明确拒绝。不要一次把所有guard删掉，也不要求现在重写一般曲面或所有API。未来若改公共ABI结构/ownership，再按实际diff决定ABI/AOT gate；本轮无ABI改动不跑AOT。

实际carrier D2仍NotRun。它不是位置/finite-use或preview的前置；实际加速度/曲率consumer接入时，须用同一存储/身份后的carrier验证左右named-side D2和moving-gauge RHS，不能由C1推出C2或平均两侧。生产实体消费者、输出与最终PK Boolean各自另验，不自动消耗剩余89。

本轮未花proof预算、未改生产/正式tests、未跑PK/Nativebuild/fullsuite/Mac；未合main、未部署。已接受blend/root→Clip、39有限层和条件P/S范围保持；material、Boolean157及注入901未到仍开。
