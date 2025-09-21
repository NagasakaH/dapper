using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using DapperDI.Core.DependencyInjection;
using DapperDI.Core.Entities;
using DapperDI.Core.Interfaces;

namespace DapperDI.Sample
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // 設定ファイルの読み込み
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            // DIコンテナの設定
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);

            // サービスプロバイダーの構築
            var serviceProvider = services.BuildServiceProvider();

            try
            {
                // サンプル実行
                await RunSampleAsync(serviceProvider);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"エラーが発生しました: {ex.Message}");
                Console.WriteLine($"詳細: {ex}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // ログの設定
            services.AddLogging(builder =>
            {
                builder.AddConfiguration(configuration.GetSection("Logging"));
                builder.AddConsole();
            });

            // DapperDIの設定
            services.AddDapperDI(configuration, options =>
            {
                options.EnableDebugLogging = true;
                options.MaxRetryCount = 3;
                options.ConnectionTimeout = 30;
            });

            // リポジトリの登録
            services.AddRepository<User>();
            services.AddRepository<ApplicationLog>();
            services.AddRepository<Product>();

            // 設定を追加
            services.AddSingleton<IConfiguration>(configuration);
        }

        private static async Task RunSampleAsync(IServiceProvider serviceProvider)
        {
            var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
            var connectionManager = serviceProvider.GetRequiredService<IDatabaseConnectionManager>();
            var userRepository = serviceProvider.GetRequiredService<IRepository<User>>();
            var logRepository = serviceProvider.GetRequiredService<IRepository<ApplicationLog>>();
            var productRepository = serviceProvider.GetRequiredService<IRepository<Product>>();

            logger.LogInformation("=== DapperDI サンプル開始 ===");

            // 接続テスト
            logger.LogInformation("データベース接続テストを開始します...");
            
            try
            {
                // MainDb接続テスト
                var mainDbConnected = await connectionManager.TestConnectionAsync("MainDb");
                logger.LogInformation($"MainDb (SQL Server) 接続テスト: {(mainDbConnected ? "成功" : "失敗")}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "MainDb接続テストでエラーが発生しました");
            }

            try
            {
                // LogDb接続テスト
                var logDbConnected = await connectionManager.TestConnectionAsync("LogDb");
                logger.LogInformation($"LogDb (PostgreSQL) 接続テスト: {(logDbConnected ? "成功" : "失敗")}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "LogDb接続テストでエラーが発生しました");
            }

            try
            {
                // ProductDb接続テスト
                var productDbConnected = await connectionManager.TestConnectionAsync("ProductDb");
                logger.LogInformation($"ProductDb (SQL Server) 接続テスト: {(productDbConnected ? "成功" : "失敗")}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "ProductDb接続テストでエラーが発生しました");
            }

            // エンティティ設定の確認
            logger.LogInformation("\n=== エンティティ設定の確認 ===");
            
            var userConfig = DapperDI.Core.Configuration.EntityConfigurationCache.GetConfiguration<User>();
            logger.LogInformation($"User Entity:");
            logger.LogInformation($"  Database: {userConfig.DatabaseName}");
            logger.LogInformation($"  Table: {userConfig.FullTableName}");
            
            var logConfig = DapperDI.Core.Configuration.EntityConfigurationCache.GetConfiguration<ApplicationLog>();
            logger.LogInformation($"ApplicationLog Entity:");
            logger.LogInformation($"  Database: {logConfig.DatabaseName}");
            logger.LogInformation($"  Table: {logConfig.FullTableName}");
            
            var productConfig = DapperDI.Core.Configuration.EntityConfigurationCache.GetConfiguration<Product>();
            logger.LogInformation($"Product Entity:");
            logger.LogInformation($"  Database: {productConfig.DatabaseName}");
            logger.LogInformation($"  Table: {productConfig.FullTableName}");

            // サンプルデータの作成（実際のDBが存在する場合のみ動作）
            logger.LogInformation("\n=== サンプルデータ操作 ===");
            
            // ユーザーの作成例
            var newUser = new User
            {
                Name = "山田太郎",
                Email = "yamada@example.com",
                IsActive = true,
                Age = 30
            };
            logger.LogInformation($"新しいユーザーを作成: {newUser.Name} ({newUser.Email})");

            // アプリケーションログの作成例
            var newLog = new ApplicationLog
            {
                Level = "Info",
                Message = "サンプルアプリケーションが起動しました",
                Source = "DapperDI.Sample",
                Timestamp = DateTime.UtcNow
            };
            logger.LogInformation($"新しいログエントリを作成: {newLog.Level} - {newLog.Message}");

            // 製品の作成例
            var newProduct = new Product
            {
                Name = "サンプル製品",
                Description = "これはテスト用の製品です",
                Price = 1980.00m,
                Category = "テスト",
                StockQuantity = 100
            };
            logger.LogInformation($"新しい製品を作成: {newProduct.Name} (¥{newProduct.Price:N0})");

            // 実際のデータベース操作（DBが存在する場合のみ）
            logger.LogInformation("\n=== データベース操作のデモ ===");
            logger.LogInformation("注: 実際のデータベース操作を行うには、適切なデータベースとテーブルが必要です。");
            logger.LogInformation("以下は、リポジトリメソッドの使用例です：");
            logger.LogInformation("");
            
            // 基本的なCRUD操作
            logger.LogInformation("=== 基本的なCRUD操作 ===");
            logger.LogInformation("// すべてのユーザーを取得");
            logger.LogInformation("var users = await userRepository.GetAllAsync();");
            logger.LogInformation("");
            logger.LogInformation("// 条件でユーザーを検索");
            logger.LogInformation("var activeUsers = await userRepository.FindAsync(\"IsActive = @IsActive\", new {{ IsActive = true }});");
            logger.LogInformation("");
            logger.LogInformation("// ユーザーを挿入");
            logger.LogInformation("await userRepository.InsertAsync(newUser);");
            logger.LogInformation("");
            logger.LogInformation("// ユーザーを更新");
            logger.LogInformation("await userRepository.UpdateAsync(user);");
            logger.LogInformation("");
            logger.LogInformation("// 件数を取得");
            logger.LogInformation("var count = await userRepository.CountAsync();");
            logger.LogInformation("");
            logger.LogInformation("// 存在確認");
            logger.LogInformation("var exists = await userRepository.ExistsAsync(\"Email = @Email\", new {{ Email = \"test@example.com\" }});");
            logger.LogInformation("");
            logger.LogInformation("// 条件で一括削除");
            logger.LogInformation("await userRepository.BulkDeleteAsync(\"IsActive = @IsActive\", new {{ IsActive = false }});");
            logger.LogInformation("");
            
            // 任意クエリ実行メソッドのデモ
            logger.LogInformation("=== 新機能：任意クエリ実行メソッド ===");
            logger.LogInformation("// カスタムSELECTクエリでユーザー検索");
            logger.LogInformation("var customUsers = await userRepository.QueryAsync(");
            logger.LogInformation("    \"SELECT * FROM dbo.Users WHERE Age > @MinAge AND IsActive = 1\",");
            logger.LogInformation("    new {{ MinAge = 20 }});");
            logger.LogInformation("");
            logger.LogInformation("// 集計クエリ（アクティブユーザー数）");
            logger.LogInformation("var activeUserCount = await userRepository.QuerySingleAsync<int>(");
            logger.LogInformation("    \"SELECT COUNT(*) FROM dbo.Users WHERE IsActive = 1\");");
            logger.LogInformation("");
            logger.LogInformation("// 複雑な結合クエリ（匿名型での結果取得）");
            logger.LogInformation("var userStats = await userRepository.QueryAsync<dynamic>(");
            logger.LogInformation("    \"SELECT Name, Email, Age, CreatedAt FROM dbo.Users WHERE Age BETWEEN @MinAge AND @MaxAge\",");
            logger.LogInformation("    new {{ MinAge = 18, MaxAge = 65 }});");
            logger.LogInformation("");
            logger.LogInformation("// 特定ユーザーの詳細情報取得");
            logger.LogInformation("var userDetail = await userRepository.QuerySingleOrDefaultAsync(");
            logger.LogInformation("    \"SELECT * FROM dbo.Users WHERE Email = @Email\",");
            logger.LogInformation("    new {{ Email = \"yamada@example.com\" }});");
            logger.LogInformation("");
            logger.LogInformation("// カスタムUPDATEクエリ");
            logger.LogInformation("var rowsUpdated = await userRepository.ExecuteAsync(");
            logger.LogInformation("    \"UPDATE dbo.Users SET LastLoginAt = @Now WHERE Id = @UserId\",");
            logger.LogInformation("    new {{ Now = DateTime.UtcNow, UserId = 1 }});");
            logger.LogInformation("");
            logger.LogInformation("// 複数テーブルからの情報取得");
            logger.LogInformation("var userWithLogs = await logRepository.QueryAsync<dynamic>(");
            logger.LogInformation("    \"SELECT u.Name, l.Message, l.Timestamp \" +");
            logger.LogInformation("    \"FROM dbo.Users u \" +");
            logger.LogInformation("    \"JOIN public.application_logs l ON u.Id = l.UserId \" +");
            logger.LogInformation("    \"WHERE u.IsActive = 1 ORDER BY l.Timestamp DESC\");");
            logger.LogInformation("");
            logger.LogInformation("// バッチ処理（複数行のINSERT）");
            logger.LogInformation("var insertCount = await userRepository.ExecuteAsync(");
            logger.LogInformation("    \"INSERT INTO dbo.Users (Name, Email, IsActive, CreatedAt) \" +");
            logger.LogInformation("    \"VALUES (@Name1, @Email1, 1, @Now), (@Name2, @Email2, 1, @Now)\",");
            logger.LogInformation("    new {{ Name1 = \"田中\", Email1 = \"tanaka@example.com\", Name2 = \"佐藤\", Email2 = \"sato@example.com\", Now = DateTime.UtcNow }});");

            logger.LogInformation("\n=== DapperDI サンプル終了 ===");
        }
    }
}
