# 更新日志（Changelog）

约定：**每完成一块可交付内容就追加一条**，便于换设备、隔很久后快速恢复上下文。格式参考下方。

---

## [未发布]

### 已做
- 在 D 盘创建项目根目录 `D:\DefenseBackpackRoguelike`
- 建立文档结构（README、docs 下 01～06）
- 约定「每完成一块内容就更新本日志」
- 添加 Unity 用 .gitignore，并编写 Git 与多设备协作引导
- 安装 Tuanjie Hub（团结引擎），使用 1.8.2-x86_64，含 WebGL / Mini Game Build Support
- 初始化 Git、配置远程 GitHub（tiamyou1996-glitch/DefenseBackpackRoguelike），首次推送成功
- 用 Tuanjie Hub 新建项目并合并到本目录，工程可在 Hub 中正常打开
- 新增防守最小闭环脚本：`DefenseTarget`（目标血量/受伤/死亡）、`Enemy`（移动+碰目标扣血）、`SimpleWaveSpawner`（一波生成）；新增 [07-防守最小闭环-操作步骤](docs/07-防守最小闭环-操作步骤.md)，按步骤在编辑器里搭场景即可运行测试
- 完成防守最小闭环场景测试，敌人可正常移动并攻击目标（**注意**：SpawnPoint 需与 DefenseTarget 在 X 轴拉开距离，如 X=8 或 X=-8，否则敌人会站在原地不动）

### 待做
- 血条 UI、胜利条件（清完一波）、玩家攻击

---

## 格式说明（之后按此写）

```markdown
## [0.0.1] - 2025-02-14

### 新增
- 具体功能或资源描述

### 修改
- 改动了什么

### 修复
- 修了什么问题
```

日期用实际完成日期，版本号可随你习惯（如 0.0.1、0.1.0）。
