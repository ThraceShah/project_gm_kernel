# 私有环境统一 prepare/check（gm-private-env）

## 问题

新 worktree 反复缺失私有依赖（Parasolid schema、本平台 PK runtime、PKToy 子模块等），
历史上靠手工 symlink 到主树或其它 worktree（会被别的 tree 清理/换版本），不可靠。

## 方案

- `orca.yaml`（仓库根）声明 repo setup hook：`sh scripts/gm-private-env-setup.sh`，
  并设置 `setupAgentStartupPolicy: wait-for-setup`（setup 失败时 Orca 会门控 agent
  就绪与任务输入，agent 不会先跑完整测试）。
- `scripts/gm-private-env-setup.sh`：通用入口，不含私有内容/凭证；仅调用本机专用工具
  `gm-private-env`（默认 `~/code/orca-worker/workspace/gm-private-worktree-env/gm-private-env.sh`，
  可用环境变量 `GM_PRIVATE_ENV_TOOL` 覆盖；每机配置文件 `~/.config/gm-private-env/config`
  只含本机路径/版本参数）。失败时输出 `ENV_NOT_READY: <原因>` 并非零退出。
- 工具行为（幂等）：
  - 版本化只读 cache：`~/code/orca-worker/cache/gm-private-env/<os>-<arch>-pk<版本>/`，
    按 白名单 从已核实 source 逐文件 sha256 导入，schema（P_SCHEMA 共同集）与平台
    二进制分 manifest 存储；填充走 staging+原子 rename+flock，不覆盖已存在的异版本 cache。
  - 目标 worktree 内 `third_party/parasolid` 以 symlink 指向 cache（或校验已有副本后保留），
    `bin/parasolid-xt-corpus`（可再生成派生产物）按需复制；`third_party/PKToy` 以固定
    submodule commit 初始化（复用已有 git 认证）。
  - 已存在的用户修改/不同版本文件一律不覆盖，报 `ENV_NOT_READY` 由人处理。
  - 架构守卫：runtime 二进制头（ELF machine / Mach-O cputype）必须匹配本机平台，
    禁止 x64 库于 ARM 主机加载；版本不匹配同样 `ENV_NOT_READY`。

## 能力档（profile）

- `native`：schema + 匹配平台 runtime + PKToy（完整 PK 动态验证所需；q2/macOS 默认）。
- `light`：仅工具链（git/dotnet/python3），供 BCL/静态任务（如 k20 当前状态）；
  `GM_PRIVATE_ENV_PROFILE=light` 或 `--profile light`。native 缺口下不得伪报 full ready。

## 生效范围（如实）

- hook 定义在 `orca.yaml`，**随分支走**：只对检出包含本文件的分支的 worktree 自动生效。
  本文件合入某分支前，该分支的新 worktree 不会自动 prepare；此时派发前显式运行：
  `bash ~/code/orca-worker/workspace/gm-private-worktree-env/gm-private-env.sh ensure --worktree <worktree路径>`
- Orca CLI 无 repo 级 hook metadata 写入口（`orca repo set` 仅外显 worktree 可见性）；
  App UI 创建 workspace 时首次会出现 OrcaYamlTrustDialog，需用户一次性信任 setup 脚本
  （内容 hash 变化会再次询问）。不修改全局 trustedOrcaHooks，不跳过确认。

## 手动使用

```sh
bash <工具路径>/gm-private-env.sh doctor
bash <工具路径>/gm-private-env.sh prepare --worktree .
bash <工具路径>/gm-private-env.sh check   --worktree .          # 0=ready 3=ENV_NOT_READY
bash <工具路径>/gm-private-env.sh ensure  --worktree . --profile native
bash <工具路径>/run-fixtures.sh                                 # 受控失败/幂等场景验证
```
