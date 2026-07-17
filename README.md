# WeTalk

WeTalk 是 React + TypeScript + Vite 前端与 ASP.NET Core 分层后端组成的单仓库工程。后端目标框架为当前 LTS `.NET 10`，分为 Domain、Application、Infrastructure 和 API；本地依赖为 MySQL 8.4、Redis 7.4，并提供 SignalR 实时通信。

## 前置条件

- .NET 10 SDK
- Node.js 22+ 与 npm
- Docker Desktop / Docker Engine（运行完整环境时）

## 首次启动（推荐：Docker Compose）

```bash
cp .env.example .env
# 编辑 .env，将示例密码替换为仅供本机使用的密码
docker compose up --build -d
docker compose ps
```

访问：前端 <http://localhost:5173>，API <http://localhost:8080/api>，依赖健康检查 <http://localhost:8080/health/ready>。

`.env` 已被忽略；仓库中没有真实密码或密钥。Compose 将配置通过环境变量传给 API，ASP.NET Core 使用双下划线映射嵌套配置。

## 分别在本机运行

先安装前端依赖：

```bash
npm --prefix src/frontend install
```

MySQL 和 Redis 可单独启动：

```bash
docker compose up -d mysql redis
```

将 `.env.example` 的示例值用于开发依赖后，分别用单条命令启动：

```bash
npm run dev:frontend
npm run dev:backend
```

如修改连接信息，可在启动 API 前设置 `Dependencies__MySql`、`Dependencies__Redis` 和 `Cors__Origins__0`。默认开发值仅为公开的本机示例值，不用于生产。

## 数据库迁移

首次创建 MySQL 数据卷时，Compose 自动按文件名顺序执行 `database/migrations/*.sql`。已有数据卷不会重复执行初始化脚本。开发阶段应用新迁移可执行：

```bash
docker compose exec -T mysql sh -c 'mysql -u root -p"$MYSQL_ROOT_PASSWORD" "$MYSQL_DATABASE"' < database/migrations/001_initial.sql
```

新增迁移应创建下一个有序 SQL 文件（例如 `002_add_users.sql`），并在目标环境中按顺序执行。

## 构建

前后端分别为单条命令：

```bash
npm run build:frontend
npm run build:backend
```

一次构建全部工程：

```bash
npm run build
```

## 测试

前后端分别为单条命令：

```bash
npm run test:frontend
npm run test:backend
```

一次测试全部工程：

```bash
npm test
```

后端烟雾测试使用进程内测试服务器，不要求 MySQL 或 Redis；`/health/live` 检查 API 进程，`/health/ready` 会实际执行 MySQL `SELECT 1` 和 Redis `PING` 并返回逐项状态。

## 停止与清理

```bash
docker compose down
```

同时删除本地数据库与 Redis 数据（不可恢复）：

```bash
docker compose down -v
```

## 目录

```text
src/frontend/                 React + TypeScript + Vite
src/backend/WeTalk.Domain/    领域模型
src/backend/WeTalk.Application/ 应用服务与用例
src/backend/WeTalk.Infrastructure/ MySQL、Redis 等基础设施
src/backend/WeTalk.Api/       HTTP API、SignalR、CORS、日志、健康检查
tests/backend/                后端测试
database/migrations/          版本化 SQL 迁移
```
