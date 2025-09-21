using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DapperDI.Core.Interfaces
{
    /// <summary>
    /// データベース接続を管理するためのインターフェース
    /// </summary>
    public interface IDatabaseConnectionManager : IDisposable
    {
        /// <summary>
        /// 指定されたデータベース名の接続を取得します
        /// </summary>
        /// <param name="databaseName">データベース名</param>
        /// <returns>データベース接続</returns>
        Task<IDbConnection> GetConnectionAsync(string databaseName);

        /// <summary>
        /// 指定されたデータベース名の接続を取得します（キャンセル可能）
        /// </summary>
        /// <param name="databaseName">データベース名</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>データベース接続</returns>
        Task<IDbConnection> GetConnectionAsync(string databaseName, CancellationToken cancellationToken);

        /// <summary>
        /// データベース接続情報を登録します
        /// </summary>
        /// <param name="databaseName">データベース名</param>
        /// <param name="connectionString">接続文字列</param>
        /// <param name="provider">データベースプロバイダ</param>
        void RegisterConnectionString(string databaseName, string connectionString, DatabaseProvider provider);

        /// <summary>
        /// 指定されたデータベース名の接続が登録されているか確認します
        /// </summary>
        /// <param name="databaseName">データベース名</param>
        /// <returns>登録されている場合はtrue</returns>
        bool IsConnectionRegistered(string databaseName);

        /// <summary>
        /// 指定されたデータベースへの接続をテストします
        /// </summary>
        /// <param name="databaseName">データベース名</param>
        /// <returns>接続成功の場合はtrue</returns>
        Task<bool> TestConnectionAsync(string databaseName);
    }

    /// <summary>
    /// データベースプロバイダの種類
    /// </summary>
    public enum DatabaseProvider
    {
        /// <summary>
        /// Microsoft SQL Server
        /// </summary>
        SqlServer,

        /// <summary>
        /// PostgreSQL
        /// </summary>
        PostgreSQL
    }
}
