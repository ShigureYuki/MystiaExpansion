# MystiaExpansion

为[《东方夜雀食堂》](https://store.steampowered.com/app/1584090/)加载自定义资源包。资源包可以添加食材、料理、酒水、服装和稀客，也可以包含剧情、任务、礼物信箱、符卡与特效。单机即可使用。

**[下载 MystiaExpansion-v1.1.0-rc.2.dll](https://github.com/ShigureYuki/MystiaExpansion/releases/download/v1.1.0-rc.2/MystiaExpansion-v1.1.0-rc.2.dll) · [更新说明](https://github.com/ShigureYuki/MystiaExpansion/releases/tag/v1.1.0-rc.2)**

## 安装

当前为预发布版，适配 Windows x64 版《东方夜雀食堂》RELEASE 4.4.0e 和 BepInEx Unity IL2CPP 6.0.0-be.788。

1. 已安装对应版本的 BepInEx 可直接跳到下一步。首次安装请在 [BepInEx 构建页](https://builds.bepinex.dev/projects/bepinex_be) 选择 **Unity IL2CPP / Windows x64**，解压到游戏根目录。启动一次游戏，等主菜单出现后退出。
2. 关闭游戏，将 `MystiaExpansion-v1.1.0-rc.2.dll` 放入游戏目录下的 `BepInEx/plugins`。升级时把旧版 DLL 移出插件目录及其子目录。
3. 下载[官方示例包 ResourceExample 0.14.4](https://github.com/MetaMystia/MetaMystia-ResourceExample/releases/tag/v0.14.4) 或其他兼容资源包。将资源包 **ZIP 原样**放到游戏根目录的 `ResourceEx` 文件夹中。没有这个文件夹时可自行创建。
4. 启动游戏，查看资源包加载提示。游戏里会出现哪些新内容，取决于资源包和当前进度。

### 安装后的目录

```text
Touhou Mystia Izakaya/
├── BepInEx/
│   └── plugins/
│       └── MystiaExpansion-v1.1.0-rc.2.dll
└── ResourceEx/
    └── ResourceExample-v0.14.4.zip
```

如果没有加载提示，先确认 ZIP 直接放在 `ResourceEx` 下。插件只扫描这一层，每个包建议只保留一个版本。再打开 `BepInEx/LogOutput.log`，搜索资源包文件名，查看扫描结果和 ID 段校验信息。

## 和朋友一起玩

每位玩家安装 [SgrMystia v2.0.0-rc.2](https://github.com/ShigureYuki/SgrMystia/releases/tag/v2.0.0-rc.2)、MystiaExpansion 和相同版本的资源包。等加载完成后再进房，可在联机菜单的成员详情里核对版本。独立服务端不分发素材。

想在营业时查看稀客的口味，可以另装 [SgrMystiaAssistant](https://github.com/ShigureYuki/SgrMystiaAssistant)。

## 自定义稀客的点单设置

首次运行后，退出游戏，编辑 `BepInEx/config/MystiaExpansion.cfg` 的 `[General]` 部分，再启动游戏。

| 配置项 | 默认值 | 作用 |
| --- | --- | --- |
| `FoodRequestMode` | `FollowPackage` | 按资源包设置启用料理点单条目 |
| `BevRequestMode` | `ForceDisable` | 默认关闭自定义酒水点单条目 |
| `SignatureCheck` | `true` | 校验资源包的 ID 段签名 |

两项点单设置都可选 `FollowPackage`、`ForceEnable` 或 `ForceDisable`。例如，想让酒水点单也遵循包作者的设置，可将 `BevRequestMode` 改为 `FollowPackage`。

## 制作资源包

MystiaExpansion 源自 [MetaMystia](https://github.com/MetaMikuAI/MetaMystia) 的 ResourceEx 模块。可参考 [ResourceEx 使用说明](https://doc.meta-mystia.izakaya.cc/resource_ex/use_resource-ex.html) 和示例包，结合本项目的[数据模型](ResourceEx/Models.cs)、[加载逻辑](ResourceEx/AssetManagement/ResourcePackageLoader.cs)与[资源包互通测试](Tests/PackInterop/Program.cs)核对兼容性。

## 从源码构建

使用 .NET 10 SDK，目标框架为 .NET 6。先启动一次装有 BepInEx 的游戏，生成 `BepInEx/interop`。在仓库根目录执行以下命令，将 `GamePath` 换成自己的游戏目录。

```powershell
dotnet build MystiaExpansion.csproj -c Release -p:DeployToGame=false -p:GamePath="D:\SteamLibrary\steamapps\common\Touhou Mystia Izakaya"
```

构建产物为 `bin/Release/MystiaExpansion-v1.1.0-rc.2.dll`。省略 `-p:DeployToGame=false` 时，项目会直接输出到游戏的插件目录。

## 鸣谢

- 第一原作：**ZUN@上海アリス幻樂団**
- 第二原作：**[东方夜雀食堂 / Touhou Mystia’s Izakaya](https://store.steampowered.com/app/1584090/)**
