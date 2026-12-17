# 确定性帧同步系统（Lockstep Frame Sync Demo）

基于 Fantasy 服务器框架的 Unity 确定性帧同步 Demo，包含**预测回滚、追帧补帧、本地回放**三个模块。

- Unity 2022.3.55f1c1 / C#
- 服务器框架：Fantasy
- 网络协议：KCP

## 功能介绍

### Fantasy 服务器帧同步管理
基于 Fantasy 服务器框架独立设计帧同步管理器，以固定步长收集各客户端输入指令并统一下发。

### 确定性架构：渲染 / 逻辑分离
逻辑层按固定步长运行，渲染层通过插值平滑表现；通过简单定点数处理（坐标放大为整数）保证多端逻辑一致。

### 预测与回滚（ClientPredictionManager）
通过 `InputRecord` 封装玩家输入并分配 `InputSequence`；在服务器指令下发前提前运行本地预测指令。服务器确认帧到达后，比对输入编号、帧号与指令内容：一致则确认本次预测；不一致则恢复状态快照，按服务器权威帧重放并重跑预测窗口，降低网络延迟带来的影响。

### 追帧补帧
服务器设计补帧机制，每 66ms 最多补发 128 帧数据，实现客户端快速重回对局。

### 回放（ReplayManager）
使用 JSON 封装玩家输入指令与关键信息，回放时按固定步长重放，并支持调节回放速度。

## 目录结构

- `Assets/Scripts/Prediction` —— 预测回滚管理器（ClientPredictionManager）
- `Assets/Scripts/Replay` —— 回放管理器与回放菜单 UI
- `Assets/Scripts/Unit` —— 单位管理组件
- `Assets/Scripts` —— 帧同步管理器、移动逻辑 / 表现分离、网络连接与登录
- `Assets/Scripts/Generate/NetworkProtocol` —— 网络协议生成代码
- `Packages` / `ProjectSettings` —— Unity 工程配置

## 说明

本项目为学习与求职作品集 Demo；服务端基于 Fantasy 框架运行，仓库中只包含客户端工程与帧同步相关逻辑代码。
