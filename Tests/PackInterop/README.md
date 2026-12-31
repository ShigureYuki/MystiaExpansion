# ResourceExample 联机回归

从 [官方发布页](https://github.com/MetaMystia/MetaMystia-ResourceExample/releases) 获取 ZIP，原样放置，每个版本单独一个文件夹。需要同级 SgrMystia 仓库及其本机 BepInEx 配置。以本目录为工作目录运行下列命令。

    dotnet run -c Release -- <0.7.3 的 ZIP> <0.10.3 的 ZIP> <0.14.4 的 ZIP>

测试链接扩展的包加载、ID 范围校验、模型和素材读取源码，使用本机游戏的枚举。测试替代日志、通知和配置，签名检查固定开启。验证角色 9002 的旧版单个符卡引用，以及新版列表优先规则。对每个包启动临时回环 TCP 服务器，让两个客户端握手，检查客机收到的房主版本、食材、食谱、料理、酒水和稀客 ID。

0.7.3、0.10.3、0.14.4 实测分别读取 451、563、721 个非空 ZIP 条目。ID 签名只覆盖标签和 ID 范围。示例包的发行公钥取自 MetaMystia 37a7d28，仅用于 ResourceExample 的 9000–12999。保留原有发行公钥。

该测试按加载后的模型组装联机清单，不执行 Unity 实例化、插件反射注册、剧情和符卡。 实机检查另行覆盖 0.14.4 的游戏数据库和礼物对话，详见 SgrMystia 的 docs/coop-acceptance.md。
