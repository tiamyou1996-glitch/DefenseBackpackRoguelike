# 03 - Git 与多设备协作

**用途**：用 Git 管理项目，在台式机和笔记本之间同步，保证「换设备也能接着开发」。

---

## 一、安装 Git（本机还没装的话）

1. **下载**
   - 官网：**https://git-scm.com/download/win**
   - 选 64-bit 安装包，下载并运行。

2. **安装**
   - 一路「下一步」即可，默认选项就够用。
   - 安装完成后，在 PowerShell 或 CMD 里执行：`git --version`，能显示版本即成功。

---

## 二、在项目目录初始化仓库（台式机，只做一次）

1. 打开 PowerShell 或 CMD，进入项目根目录：
   ```bash
   cd /d D:\DefenseBackpackRoguelike
   ```
2. 初始化 Git 并做第一次提交（若还没 init）：
   ```bash
   git init
   git add .
   git commit -m "chore: 项目初始化，文档与 .gitignore"
   ```
   - 根目录已有 `.gitignore`，会排除 Unity 的 Library、Temp 等，避免提交大文件。

---

## 三、配置用户信息（若从未配置过）

只需做一次（本机或每台机器各配一次均可）：

```bash
git config --global user.name "你的名字或昵称"
git config --global user.email "你的邮箱（建议与远程仓库账号一致）"
```

---

## 四、远程仓库（推荐：方便笔记本同步）

任选其一即可。

**方式 A：GitHub**

1. 注册：https://github.com
2. 新建仓库：New repository，名字如 `DefenseBackpackRoguelike`，**不要**勾选「Initialize with README」（本地已有）。
3. 在本地执行（把 `你的用户名` 换成你的 GitHub 用户名）：
   ```bash
   cd D:\DefenseBackpackRoguelike
   git remote add origin https://github.com/你的用户名/DefenseBackpackRoguelike.git
   git branch -M main
   git push -u origin main
   ```
   - 若提示要登录，按提示用浏览器或 Personal Access Token 认证。

**方式 B：Gitee（国内访问通常更快）**

1. 注册：https://gitee.com
2. 新建仓库：名字如 `DefenseBackpackRoguelike`，不初始化 README。
3. 在本地执行（把 `你的用户名` 换成你的 Gitee 用户名）：
   ```bash
   cd D:\DefenseBackpackRoguelike
   git remote add origin https://gitee.com/你的用户名/DefenseBackpackRoguelike.git
   git branch -M main
   git push -u origin main
   ```

---

## 五、日常在台式机上的流程

- **做完一块功能后**：
  ```bash
  cd D:\DefenseBackpackRoguelike
  git add .
  git status   # 看一眼有没有误加不该提交的
  git commit -m "feat: 简短描述做了什么"
  git push
  ```
- **先更新 CHANGELOG，再 commit**，这样「做了什么」在日志和 Git 里都有记录。

---

## 六、在笔记本上「接着开发」

1. **克隆项目**（首次在笔记本用）：
   ```bash
   # 选一个你用的远程地址
   git clone https://github.com/你的用户名/DefenseBackpackRoguelike.git
   # 或
   git clone https://gitee.com/你的用户名/DefenseBackpackRoguelike.git
   ```
   克隆到你想放的目录（如 `E:\DefenseBackpackRoguelike`）。

2. **用 Unity 打开**：Unity Hub → 添加 → 选克隆下来的文件夹。

3. **开发前先拉最新**：
   ```bash
   cd E:\DefenseBackpackRoguelike   # 你的克隆路径
   git pull
   ```
   再在 Unity 里打开项目。

4. **做完改动后**：和台式机一样 `git add` → `git commit -m "..."` → `git push`；回台式机时在台式机执行 `git pull` 再继续。

---

## 七、多设备注意点

- **两台机器都用同一 Unity 版本**（建议 2022.3.x），避免项目不兼容。
- **不要同时在同一分支改同一批文件**，避免冲突；一人多机时，尽量「一台机一个时段改，改完就 push，另一台 pull 再改」。
- 若出现冲突：`git status` 会提示冲突文件，用编辑器解决冲突后 `git add` 再 `git commit`。

---

## 八、常用命令速查

| 操作           | 命令 |
|----------------|------|
| 看状态         | `git status` |
| 拉取远程最新   | `git pull` |
| 提交并推送     | `git add .` → `git commit -m "说明"` → `git push` |
| 看远程地址     | `git remote -v` |

---

完成后建议：在 CHANGELOG 里记一条「已配置 Git 与远程仓库」。
