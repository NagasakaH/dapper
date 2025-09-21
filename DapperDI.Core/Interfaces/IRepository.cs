using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperDI.Core.Interfaces
{
    /// <summary>
    /// 基本的なCRUD操作を提供するリポジトリインターフェース
    /// </summary>
    /// <typeparam name="T">エンティティの型</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// すべてのエンティティを取得します
        /// </summary>
        /// <returns>エンティティのコレクション</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// WHERE句を指定してエンティティを検索します
        /// </summary>
        /// <param name="whereClause">WHERE句（例: "Age > @Age"）</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>エンティティのコレクション</returns>
        Task<IEnumerable<T>> FindAsync(string whereClause, object? parameters = null);

        /// <summary>
        /// WHERE句を指定して最初のエンティティを取得します
        /// </summary>
        /// <param name="whereClause">WHERE句</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>エンティティ、見つからない場合はnull</returns>
        Task<T?> FirstOrDefaultAsync(string whereClause, object? parameters = null);

        /// <summary>
        /// 新しいエンティティを挿入します
        /// </summary>
        /// <param name="entity">挿入するエンティティ</param>
        /// <returns>挿入されたエンティティ</returns>
        Task<T> InsertAsync(T entity);

        /// <summary>
        /// 複数のエンティティを一括挿入します
        /// </summary>
        /// <param name="entities">挿入するエンティティのコレクション</param>
        /// <returns>影響を受けた行数</returns>
        Task<int> BulkInsertAsync(IEnumerable<T> entities);

        /// <summary>
        /// エンティティを更新します
        /// </summary>
        /// <param name="entity">更新するエンティティ</param>
        /// <returns>更新が成功した場合はtrue</returns>
        Task<bool> UpdateAsync(T entity);

        /// <summary>
        /// WHERE句を指定して複数のエンティティを削除します
        /// </summary>
        /// <param name="whereClause">WHERE句</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>削除された行数</returns>
        Task<int> BulkDeleteAsync(string whereClause, object? parameters = null);

        /// <summary>
        /// WHERE句を指定してエンティティの数をカウントします
        /// </summary>
        /// <param name="whereClause">WHERE句（nullの場合は全件）</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>エンティティの数</returns>
        Task<int> CountAsync(string? whereClause = null, object? parameters = null);

        /// <summary>
        /// WHERE句を指定してエンティティが存在するか確認します
        /// </summary>
        /// <param name="whereClause">WHERE句</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>存在する場合はtrue</returns>
        Task<bool> ExistsAsync(string whereClause, object? parameters = null);

        // 任意クエリ実行メソッド

        /// <summary>
        /// 任意のSELECTクエリを実行してエンティティを取得します
        /// </summary>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>エンティティのコレクション</returns>
        Task<IEnumerable<T>> QueryAsync(string sql, object? parameters = null);

        /// <summary>
        /// 任意のSELECTクエリを実行して指定された型の結果を取得します
        /// </summary>
        /// <typeparam name="TResult">結果の型</typeparam>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>結果のコレクション</returns>
        Task<IEnumerable<TResult>> QueryAsync<TResult>(string sql, object? parameters = null);

        /// <summary>
        /// 任意のクエリを実行します（INSERT/UPDATE/DELETE等）
        /// </summary>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>影響を受けた行数</returns>
        Task<int> ExecuteAsync(string sql, object? parameters = null);

        /// <summary>
        /// 任意のSELECTクエリを実行して単一結果を取得します
        /// </summary>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>エンティティ、見つからない場合はnull</returns>
        Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null);

        /// <summary>
        /// 任意のSELECTクエリを実行して指定された型の単一結果を取得します
        /// </summary>
        /// <typeparam name="TResult">結果の型</typeparam>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>結果、見つからない場合はdefault</returns>
        Task<TResult?> QuerySingleOrDefaultAsync<TResult>(string sql, object? parameters = null);

        /// <summary>
        /// 任意のSELECTクエリを実行してスカラー値を取得します
        /// </summary>
        /// <typeparam name="TResult">結果の型</typeparam>
        /// <param name="sql">実行するSQLクエリ</param>
        /// <param name="parameters">パラメータオブジェクト</param>
        /// <returns>スカラー値</returns>
        Task<TResult> QuerySingleAsync<TResult>(string sql, object? parameters = null);
    }
}
