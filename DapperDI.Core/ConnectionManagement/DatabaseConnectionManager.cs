using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using DapperDI.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace DapperDI.Core.ConnectionManagement
{
    /// <summary>
    /// データベース接続を管理するクラス
    /// </summary>
    public class DatabaseConnectionManager : IDatabaseConnectionManager
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseConnectionManager> _logger;
        private readonly Dictionary<string, DatabaseConnectionInfo> _connections;
        private readonly SemaphoreSlim _semaphore;
        private bool _disposed;

        /// <summary>
        /// DatabaseConnectionManagerの新しいインスタンスを初期化します
        /// </summary>
        /// <param name="configuration">設定</param>
        /// <param name="logger">ロガー</param>
        public DatabaseConnectionManager(
            IConfiguration configuration,
            ILogger<DatabaseConnectionManager> logger)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _connections = new Dictionary<string, DatabaseConnectionInfo>();
            _semaphore = new SemaphoreSlim(1, 1);
            
            LoadConnectionsFromConfiguration();
        }

        /// <inheritdoc/>
        public async Task<IDbConnection> GetConnectionAsync(string databaseName)
        {
            return await GetConnectionAsync(databaseName, CancellationToken.None);
        }

        /// <inheritdoc/>
        public async Task<IDbConnection> GetConnectionAsync(string databaseName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new ArgumentException("Database name cannot be null or empty", nameof(databaseName));

            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                if (!_connections.TryGetValue(databaseName, out var connectionInfo))
                {
                    throw new InvalidOperationException($"Database connection '{databaseName}' is not registered");
                }

                var connection = CreateConnection(connectionInfo);
                
                _logger.LogDebug("Opening connection to database: {DatabaseName}", databaseName);
                
                if (connection is SqlConnection sqlConnection)
                {
                    await sqlConnection.OpenAsync(cancellationToken);
                }
                else if (connection is NpgsqlConnection npgsqlConnection)
                {
                    await npgsqlConnection.OpenAsync(cancellationToken);
                }
                else
                {
                    connection.Open();
                }
                
                return connection;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <inheritdoc/>
        public void RegisterConnectionString(string databaseName, string connectionString, DatabaseProvider provider)
        {
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new ArgumentException("Database name cannot be null or empty", nameof(databaseName));
            
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            var connectionInfo = new DatabaseConnectionInfo
            {
                DatabaseName = databaseName,
                ConnectionString = connectionString,
                Provider = provider
            };

            _connections[databaseName] = connectionInfo;
            
            _logger.LogInformation("Registered database connection: {DatabaseName} ({Provider})", 
                databaseName, provider);
        }

        /// <inheritdoc/>
        public bool IsConnectionRegistered(string databaseName)
        {
            return _connections.ContainsKey(databaseName);
        }

        /// <inheritdoc/>
        public async Task<bool> TestConnectionAsync(string databaseName)
        {
            try
            {
                using var connection = await GetConnectionAsync(databaseName);
                
                // 簡単なクエリでテスト
                var testQuery = GetTestQuery(_connections[databaseName].Provider);
                var result = await connection.QueryFirstOrDefaultAsync<int>(testQuery);
                
                _logger.LogDebug("Connection test successful for database: {DatabaseName}", databaseName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Connection test failed for database: {DatabaseName}", databaseName);
                return false;
            }
        }

        /// <summary>
        /// 設定からデータベース接続情報を読み込みます
        /// </summary>
        private void LoadConnectionsFromConfiguration()
        {
            var connectionsSection = _configuration.GetSection("DatabaseConnections");
            
            foreach (var connectionSection in connectionsSection.GetChildren())
            {
                var databaseName = connectionSection.Key;
                var connectionInfo = new DatabaseConnectionInfo
                {
                    DatabaseName = databaseName
                };

                // appsettings.jsonから基本設定を読み込み
                connectionSection.Bind(connectionInfo);

                // 環境変数での上書きチェック
                var envConnectionString = Environment.GetEnvironmentVariable(
                    $"DatabaseConnections__{databaseName}__ConnectionString");
                
                if (!string.IsNullOrWhiteSpace(envConnectionString))
                {
                    connectionInfo.ConnectionString = envConnectionString;
                    _logger.LogInformation("Connection string for {DatabaseName} overridden by environment variable", 
                        databaseName);
                }

                // プロバイダーの環境変数チェック
                var envProvider = Environment.GetEnvironmentVariable(
                    $"DatabaseConnections__{databaseName}__Provider");
                
                if (!string.IsNullOrWhiteSpace(envProvider) && 
                    Enum.TryParse<DatabaseProvider>(envProvider, true, out var provider))
                {
                    connectionInfo.Provider = provider;
                }

                if (!string.IsNullOrWhiteSpace(connectionInfo.ConnectionString))
                {
                    RegisterConnectionString(databaseName, connectionInfo.ConnectionString, connectionInfo.Provider);
                }
            }
        }

        /// <summary>
        /// 接続情報に基づいてデータベース接続を作成します
        /// </summary>
        /// <param name="connectionInfo">接続情報</param>
        /// <returns>データベース接続</returns>
        private IDbConnection CreateConnection(DatabaseConnectionInfo connectionInfo)
        {
            return connectionInfo.Provider switch
            {
                DatabaseProvider.SqlServer => new SqlConnection(connectionInfo.ConnectionString),
                DatabaseProvider.PostgreSQL => new NpgsqlConnection(connectionInfo.ConnectionString),
                _ => throw new NotSupportedException($"Database provider '{connectionInfo.Provider}' is not supported")
            };
        }

        /// <summary>
        /// テスト用のクエリを取得します
        /// </summary>
        /// <param name="provider">データベースプロバイダ</param>
        /// <returns>テストクエリ</returns>
        private static string GetTestQuery(DatabaseProvider provider)
        {
            return provider switch
            {
                DatabaseProvider.SqlServer => "SELECT 1",
                DatabaseProvider.PostgreSQL => "SELECT 1",
                _ => throw new NotSupportedException($"Provider {provider} is not supported")
            };
        }

        /// <summary>
        /// リソースを解放します
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// リソースを解放します
        /// </summary>
        /// <param name="disposing">マネージドリソースを解放するかどうか</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _semaphore?.Dispose();
                }
                
                _disposed = true;
            }
        }
    }
}
