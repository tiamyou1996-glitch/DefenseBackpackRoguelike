# 02 - Unity 安装与项目创建

**用途**：还没装 Unity 时，按此文档从零安装，并在 D 盘本项目目录里创建/打开 Unity 项目。

---

## 一、安装 Unity Hub（必装）

1. **下载 Unity Hub**
   - 官方下载页：**https://unity.com/download**
   - 或：**https://unity3d.com/download**
   - 下载并运行安装程序，按提示完成安装。

2. **注册 / 登录 Unity ID**
   - 打开：**https://id.unity.com**（或 Unity Hub 内登录）
   - 没有账号就注册一个，后续安装编辑器需要登录。

---

## 二、安装 Unity 编辑器（推荐版本）

- **做微信小游戏**：建议用 **Unity 2022.3 LTS**（如 2022.3.6 或 2022.3.x 最新补丁）。
  - 官方适配文档推荐：2022.3.1～2022.3.14 已验证；小游戏包体、压缩纹理支持更好。
- **若暂时不做小游戏**：也可先用 2022.3 LTS，方便以后接小游戏。

**在 Unity Hub 里安装编辑器：**

1. 打开 **Unity Hub**。
2. 左侧选 **「安装」**。
3. 点击 **「安装编辑器」**。
4. 选择版本：**2022.3.x**（建议选 2022.3.6 或当前最新 2022.3.x）。
5. 勾选模块（建议至少）：
   - **Windows Build Support (IL2CPP)**（若要做 PC 或小游戏构建）
   - **WebGL Build Support**（微信小游戏基于 WebGL 转换，需要）
6. 选择安装路径（默认即可），等待安装完成。

---

## 三、在本项目目录创建 / 打开 Unity 项目

**目标**：让 Unity 项目就建在 `D:\DefenseBackpackRoguelike` 里（和现有 README、docs、.gitignore 在一起）。

**做法一：已有本文件夹，让 Unity 在这里建项目**

1. 在 Unity Hub 左侧选 **「项目」**。
2. 点击 **「新建项目」**。
3. 选择模板：**2D** 或 **2D (URP)** 或 **3D**，按你游戏视角选。
4. 设置：
   - **项目名称**：`DefenseBackpackRoguelike`（或与文件夹名一致）。
   - **位置**：选 **`D:\`**，不要选到 `D:\DefenseBackpackRoguelike` 下面。
5. 若 `D:\DefenseBackpackRoguelike` 已存在且里面有 README、docs 等：
   - 要么把「位置」选为 `D:\`，项目名称填 `DefenseBackpackRoguelike`，看 Hub 是否提示「文件夹已存在，是否使用」；
   - 要么先**把该文件夹里已有文件备份**，再在 Hub 里位置选 `D:\`、名称 `DefenseBackpackRoguelike`，让 Unity 创建；创建好后把备份的 README、docs、.gitignore、CHANGELOG 复制回项目根目录。

**做法二：先建空白项目，再迁到本目录（更稳妥）**

1. 在 Hub 里 **新建项目**，位置先选 `D:\`，名称如 `DefenseBackpackRoguelike_temp`，让 Unity 生成一次。
2. 关闭 Unity，把 `D:\DefenseBackpackRoguelike_temp` 里的 **Assets、ProjectSettings、Packages（若有）** 等 Unity 生成的内容**剪切**到 `D:\DefenseBackpackRoguelike`（已存在 README、docs 的目录）。
3. 删除空文件夹 `DefenseBackpackRoguelike_temp`。
4. 在 Unity Hub 选 **「添加」**，浏览到 `D:\DefenseBackpackRoguelike`，添加为项目；之后都从这里打开。

**打开已有项目（以后每次）：**

- Unity Hub → 项目 → 点击 `DefenseBackpackRoguelike` 打开。

---

## 四、确认项目结构（创建完成后）

项目根目录应大致为：

```
D:\DefenseBackpackRoguelike\
├── Assets/           ← Unity 生成
├── ProjectSettings/  ← Unity 生成
├── Packages/         ← Unity 生成（若有）
├── .gitignore
├── README.md
├── CHANGELOG.md
└── docs/
```

---

## 五、微信小游戏相关（后续再做）

- 导出小游戏会用到 **Weixin Mini Game** 构建目标与适配工具（如 minigame-unity-webgl-transform）。
- 当前先以「能正常用 2022.3 打开项目、能跑场景」为主；小游戏导出可等核心玩法搭好再按官方文档配置。

---

完成后建议：在 [CHANGELOG.md](../CHANGELOG.md) 里加一条「已安装 Unity 并在 D:\DefenseBackpackRoguelike 创建/打开项目」。
