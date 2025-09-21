# DapperDI - Dapper + DI コンテナを使ったDB管理ライブラリ

## 概要

DapperDIは、Dapperと依存性注入（DI）コンテナを組み合わせた、.NET向けの軽量で柔軟なデータベース管理ライブラリです。

### 主な特徴

- 🔄 **複数データベース対応**: SQL ServerとPostgreSQLを同時に使用可能
- 🏷️ **属性ベース設定**: エンティティクラスに属性を付けるだけで、データベースとテーブルを指定
- ⚙️ **設定の柔軟性**: appsettings.jsonと環境変数による設定管理
- 💉 **DIコンテナ統合**: Microsoft.Extensions.DependencyInjectionとのシームレスな統合
- 🚀 **高性能**: Dapperベースの高速なデータアクセス
- 📦 **Repository パターン**: 汎用的なCRUD操作を提供

## インストール

```bash
# プロジェクトに追加
dotnet add reference path/to/DapperDI.Core.csproj
```

## 使用方法

### 1. エンティティの定義

```csharp
using DapperDI.Core.Attributes;
using DapperDI.Core.Entities;

[Database("MainDb")]
[Table("Users", Schema = "dbo")]
public class User : BaseEntity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public int? Age { get; set; }
}

[Database("LogDb")]
[Table("application_logs", Schema = "public")]
public class ApplicationLog : BaseEntity
{
    public string Level { get; set; }
    public string Message { get; set; }
    public string Source { get; set; }
    public DateTime Timestamp { get; set; }
}
```

### 2. appsettings.json の設定

```json
{
  "DatabaseConnections": {
    "MainDb": {
      "Provider": "SqlServer",
      "ConnectionString": "Server=localhost;Database=MainDB;...",
      "MaxRetryCount": 3,
      "CommandTimeout": "00:00:30"
    },
    "LogDb": {
      "Provider": "PostgreSQL",
      "ConnectionString": "Host=localhost;Database=LogDB;...",
      "MaxRetryCount": 5,
      "CommandTimeout": "00:01:00"
    }
  }
}
```

### 3. DIコンテナの設定

```csharp
using DapperDI.Core.DependencyInjection;

// Program.cs または Startup.cs
services.AddDapperDI(configuration, options =>
{
    options.EnableDebugLogging = true;
    options.MaxRetryCount = 3;
    options.ConnectionTimeout = 30;
});

// リポジトリの登録
services.AddRepository<User>();
services.AddRepository<ApplicationLog>();
```

### 4. リポジトリの使用

```csharp
public class UserService
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<ApplicationLog> _logRepository;

    public UserService(
        IRepository<User> userRepository,
        IRepository<ApplicationLog> logRepository)
    {
        _userRepository = userRepository;
        _logRepository = logRepository;
    }

    public async Task<User> GetUserAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await _userRepository.FindAsync(
            "IsActive = @IsActive", 
            new { IsActive = true });
    }

    public async Task CreateUserAsync(User user)
    {
        await _userRepository.InsertAsync(user);
        
        // ログ記録（別のDB）
        await _logRepository.InsertAsync(new ApplicationLog
        {
            Level = "Info",
            Message = $"User {user.Name} created",
            Source = "UserService",
            Timestamp = DateTime.UtcNow
        });
    }
}
```

## 環境変数による設定の上書き

接続文字列を環境変数で上書きできます：

```bash
# Linux/macOS
export DatabaseConnections__MainDb__ConnectionString="Server=prod-server;..."

# Windows
set DatabaseConnections__MainDb__ConnectionString=Server=prod-server;...
```

## 主要なインターフェース

### IRepository<T>

基本的なCRUD操作を提供：

- `GetByIdAsync(id)` - IDでエンティティを取得
- `GetAllAsync()` - 全エンティティを取得
- `FindAsync(whereClause, parameters)` - 条件検索
- `InsertAsync(entity)` - 挿入
- `UpdateAsync(entity)` - 更新
- `DeleteAsync(id)` - 削除
- `CountAsync(whereClause, parameters)` - カウント
- `ExistsAsync(whereClause, parameters)` - 存在確認

### IDatabaseConnectionManager

データベース接続を管理：

- `GetConnectionAsync(databaseName)` - 接続取得
- `TestConnectionAsync(databaseName)` - 接続テスト
- `RegisterConnectionString(...)` - 接続情報の登録

## カスタムリポジトリの作成

```csharp
public interface IUserRepository : IRepository<User>
{
    Task<User> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetActiveUsersAsync();
}

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(
        IDatabaseConnectionManager connectionManager,
        ILogger<UserRepository> logger) 
        : base(connectionManager, logger)
    {
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return await FirstOrDefaultAsync(
            "Email = @Email", 
            new { Email = email });
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await FindAsync(
            "IsActive = @IsActive", 
            new { IsActive = true });
    }
}
```

## サンプルプロジェクト

`DapperDI.Sample`プロジェクトを参照してください。以下のコマンドで実行できます：

```bash
cd DapperDI.Sample
dotnet run
```

## 必要な環境

- .NET 8.0以上
- SQL Server および/または PostgreSQL（実際のDB操作を行う場合）

## 依存関係

- Dapper
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Logging
- System.Data.SqlClient (SQL Server用)
- Npgsql (PostgreSQL用)

## アーキテクチャ

```
DapperDI.Core/
├── Attributes/           # Database, Table属性
├── Configuration/        # Entity設定管理
├── ConnectionManagement/ # DB接続管理
├── DependencyInjection/  # DI統合
├── Entities/            # 基底エンティティクラス
├── Interfaces/          # インターフェース定義
└── Repository/          # Repositoryパターン実装
```

## ライセンス

このプロジェクトはMITライセンスの下で公開されています。

## 貢献

プルリクエストを歓迎します！バグレポートや機能要望は、GitHubのIssuesにお願いします。

## 今後の機能追加予定

- [ ] トランザクション管理（UnitOfWorkパターン）
- [ ] キャッシュ機能
- [ ] 監査機能（作成者、更新者の自動記録）
- [ ] バッチ操作の最適化
- [ ] より多くのデータベースプロバイダのサポート
