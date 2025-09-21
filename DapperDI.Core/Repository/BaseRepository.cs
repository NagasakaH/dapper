using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using DapperDI.Core.Configuration;
using DapperDI.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace DapperDI.Core.Repository
{
    /// <summary>
    /// リポジトリの基本実装クラス
    /// </summary>
    /// <typeparam name="T">エンティティの型</typeparam>
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly IDatabaseConnectionManager _connectionManager;
        protected readonly EntityConfiguration _config;
        protected readonly ILogger<BaseRepository<T>> _logger;

        /// <summary>
        /// BaseRepositoryの新しいインスタンスを初期化します
        /// </summary>
        /// <param name="connectionManager">データベース接続マネージャー</param>
        /// <param name="logger">ロガー</param>
        public BaseRepository(
            IDatabaseConnectionManager connectionManager,
            ILogger<BaseRepository<T>> logger)
        {
            _connectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _config = EntityConfigurationCache.GetConfiguration<T>();
        }


        /// <inheritdoc/>
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            var sql = $"SELECT * FROM {_config.FullTableName}";
            
            _logger.LogDebug("Executing GetAllAsync: {Sql}", sql);
            
            return await connection.QueryAsync<T>(sql);
        }

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<T>> FindAsync(string whereClause, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            var sql = $"SELECT * FROM {_config.FullTableName} WHERE {whereClause}";
            
            _logger.LogDebug("Executing FindAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.QueryAsync<T>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<T?> FirstOrDefaultAsync(string whereClause, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            var sql = $"SELECT * FROM {_config.FullTableName} WHERE {whereClause}";
            
            _logger.LogDebug("Executing FirstOrDefaultAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.QueryFirstOrDefaultAsync<T>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<T> InsertAsync(T entity)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            var properties = GetInsertableProperties(entity);
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var values = string.Join(", ", properties.Select(p => $"@{p.Name}"));
            
            var sql = $"INSERT INTO {_config.FullTableName} ({columns}) VALUES ({values})";
            
            _logger.LogDebug("Executing InsertAsync: {Sql}", sql);
            
            await connection.ExecuteAsync(sql, entity);
            return entity;
        }

        /// <inheritdoc/>
        public virtual async Task<int> BulkInsertAsync(IEnumerable<T> entities)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            var entityList = entities.ToList();
            if (!entityList.Any())
                return 0;

            var properties = GetInsertableProperties(entityList.First());
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var values = string.Join(", ", properties.Select(p => $"@{p.Name}"));
            
            var sql = $"INSERT INTO {_config.FullTableName} ({columns}) VALUES ({values})";
            
            _logger.LogDebug("Executing BulkInsertAsync for {Count} entities: {Sql}", entityList.Count, sql);
            
            return await connection.ExecuteAsync(sql, entityList);
        }

        /// <inheritdoc/>
        public virtual async Task<bool> UpdateAsync(T entity)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            var properties = GetUpdatableProperties(entity);
            var setClause = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
            
            var sql = $"UPDATE {_config.FullTableName} SET {setClause} WHERE Id = @Id";
            
            _logger.LogDebug("Executing UpdateAsync: {Sql}", sql);
            
            var rowsAffected = await connection.ExecuteAsync(sql, entity);
            return rowsAffected > 0;
        }


        /// <inheritdoc/>
        public virtual async Task<int> BulkDeleteAsync(string whereClause, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            var sql = $"DELETE FROM {_config.FullTableName} WHERE {whereClause}";
            
            _logger.LogDebug("Executing BulkDeleteAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.ExecuteAsync(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<int> CountAsync(string? whereClause = null, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            var sql = string.IsNullOrWhiteSpace(whereClause) 
                ? $"SELECT COUNT(*) FROM {_config.FullTableName}"
                : $"SELECT COUNT(*) FROM {_config.FullTableName} WHERE {whereClause}";
            
            _logger.LogDebug("Executing CountAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.QuerySingleAsync<int>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<bool> ExistsAsync(string whereClause, object? parameters = null)
        {
            var count = await CountAsync(whereClause, parameters);
            return count > 0;
        }

        /// <summary>
        /// INSERT可能なプロパティを取得します（自動生成IDやデータベース生成値を除く）
        /// </summary>
        /// <param name="entity">エンティティ</param>
        /// <returns>プロパティ情報のコレクション</returns>
        protected virtual IEnumerable<PropertyInfo> GetInsertableProperties(T entity)
        {
            var properties = typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite)
                .Where(p => !IsIdProperty(p))
                .Where(p => !IsDatabaseGeneratedProperty(p))
                .Where(p => !IsComputedProperty(p));
                
            return properties;
        }

        /// <summary>
        /// UPDATE可能なプロパティを取得します（ID、データベース生成値を除く）
        /// </summary>
        /// <param name="entity">エンティティ</param>
        /// <returns>プロパティ情報のコレクション</returns>
        protected virtual IEnumerable<PropertyInfo> GetUpdatableProperties(T entity)
        {
            var properties = typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite)
                .Where(p => !IsIdProperty(p))
                .Where(p => !IsDatabaseGeneratedProperty(p))
                .Where(p => !IsComputedProperty(p));
                
            return properties;
        }

        // 任意クエリ実行メソッドの実装

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<T>> QueryAsync(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing QueryAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.QueryAsync<T>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<TResult>> QueryAsync<TResult>(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing QueryAsync<{ResultType}>: {Sql} with Parameters: {Parameters}", 
                typeof(TResult).Name, sql, parameters);
            
            return await connection.QueryAsync<TResult>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<int> ExecuteAsync(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing ExecuteAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.ExecuteAsync(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing QuerySingleOrDefaultAsync: {Sql} with Parameters: {Parameters}", sql, parameters);
            
            return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<TResult?> QuerySingleOrDefaultAsync<TResult>(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing QuerySingleOrDefaultAsync<{ResultType}>: {Sql} with Parameters: {Parameters}", 
                typeof(TResult).Name, sql, parameters);
            
            return await connection.QuerySingleOrDefaultAsync<TResult>(sql, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<TResult> QuerySingleAsync<TResult>(string sql, object? parameters = null)
        {
            using var connection = await _connectionManager.GetConnectionAsync(_config.DatabaseName);
            
            _logger.LogDebug("Executing QuerySingleAsync<{ResultType}>: {Sql} with Parameters: {Parameters}", 
                typeof(TResult).Name, sql, parameters);
            
            return await connection.QuerySingleAsync<TResult>(sql, parameters);
        }

        /// <summary>
        /// プロパティがIDプロパティかどうかを判定します
        /// </summary>
        /// <param name="property">プロパティ情報</param>
        /// <returns>IDプロパティの場合はtrue</returns>
        protected virtual bool IsIdProperty(PropertyInfo property)
        {
            return property.Name == "Id" || property.GetCustomAttribute<KeyAttribute>() != null;
        }

        /// <summary>
        /// プロパティがデータベース生成プロパティかどうかを判定します
        /// </summary>
        /// <param name="property">プロパティ情報</param>
        /// <returns>データベース生成プロパティの場合はtrue</returns>
        protected virtual bool IsDatabaseGeneratedProperty(PropertyInfo property)
        {
            var attr = property.GetCustomAttribute<DatabaseGeneratedAttribute>();
            return attr != null && attr.DatabaseGeneratedOption == DatabaseGeneratedOption.Identity;
        }

        /// <summary>
        /// プロパティが計算列かどうかを判定します
        /// </summary>
        /// <param name="property">プロパティ情報</param>
        /// <returns>計算列の場合はtrue</returns>
        protected virtual bool IsComputedProperty(PropertyInfo property)
        {
            var attr = property.GetCustomAttribute<DatabaseGeneratedAttribute>();
            return attr != null && attr.DatabaseGeneratedOption == DatabaseGeneratedOption.Computed;
        }
    }
}
