# WeTalk

WeTalk 是一个单仓库应用：`frontend` 为 React + TypeScript + Vite，`backend` 为基于 .NET 10 LTS 的 ASP.NET Core API。后端遵循 Domain、Application、Infrastructure、API 分层，并提供 MySQL、Redis、SignalR、CORS、结构化控制台日志和健康检查。

## 前置要求

- .NET 10 SDK
- Node.js 22+ 与 npm 10+
- Docker Engine（含 Docker Compose v2）

## 首次启动（推荐：Docker Compose）

配置不包含密码或密钥。先从示例创建仅供本机使用的配置，并替换所有 `replace_with_...` 值：

```bash
cp .env.example .env
docker compose up --build -d
```

打开 `http://localhost:5173`。API 位于 `http://localhost:8080`：

- `GET /health/live`：进程存活状态
- `GET /health/ready`：MySQL 与 Redis 的逐项依赖状态
- `/hubs/chat`：SignalR Hub

查看状态与日志：

```bash
docker compose ps
docker compose logs -f api
```

## 分别在本机运行

先从 `.env.example` 创建 `.env`，再启动依赖：

```bash
docker compose up -d mysql redis
```

后端单条命令启动、构建、测试：

```bash
ConnectionStrings__MySql='Server=localhost;Port=3306;Database=wetalk;User=wetalk;Password=your_local_password' ConnectionStrings__Redis='localhost:6379,abortConnect=false' dotnet run --project backend/src/WeTalk.Api
dotnet build WeTalk.slnx
dotnet test WeTalk.slnx
```

PowerShell 请用 `$env:ConnectionStrings__MySql='...'` 和 `$env:ConnectionStrings__Redis='...'` 设置变量后运行。环境变量中的双下划线对应 .NET 配置层级。

前端首次安装及单条命令启动、构建、测试：

```bash
npm install
npm run dev
npm run build
npm test
```

也可以在 `frontend` 目录执行同名命令。如需改变 API 地址，复制 `frontend/.env.example` 为 `frontend/.env.local` 后修改；该文件被 Git 忽略。

## 数据库迁移

创建迁移（模型变化时）：

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project backend/src/WeTalk.Infrastructure --startup-project backend/src/WeTalk.Api --output-dir Persistence/Migrations
```

应用迁移（先确保 MySQL 已启动，并通过 `ConnectionStrings__MySql` 提供连接字符串）：

```bash
dotnet ef database update --project backend/src/WeTalk.Infrastructure --startup-project backend/src/WeTalk.Api
```

## 停止与清理

停止服务并保留数据：

```bash
docker compose down
```

停止并删除 MySQL/Redis 本地数据卷（不可恢复）：

```bash
docker compose down -v
```

## 仓库结构

```text
frontend/                          React + TypeScript + Vite
backend/src/WeTalk.Domain/         领域实体与规则
backend/src/WeTalk.Application/    应用用例与契约
backend/src/WeTalk.Infrastructure/ 数据库、缓存及外部依赖
backend/src/WeTalk.Api/            HTTP、SignalR 与宿主配置
backend/tests/                     后端测试
```
