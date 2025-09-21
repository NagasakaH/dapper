using System;
using DapperDI.Core.Interfaces;

namespace DapperDI.Core.ConnectionManagement
{
    /// <summary>
    /// データベース接続情報を保持するクラス
    /// </summary>
    public class DatabaseConnectionInfo
    {
        /// <summary>
        /// データベース名
        /// </summary>
        public string DatabaseName { get; set; } = string.Empty;

        /// <summary>
        /// 接続文字列
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// データベースプロバイダ
        /// </summary>
        public DatabaseProvider Provider { get; set; }

        /// <summary>
        /// 最大リトライ回数（デフォルト: 3回）
        /// </summary>
        public int MaxRetryCount { get; set; } = 3;

        /// <summary>
        /// リトライ間隔（デフォルト: 1秒）
        /// </summary>
        public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);

        /// <summary>
        /// コマンドタイムアウト（デフォルト: 30秒）
        /// </summary>
        public TimeSpan CommandTimeout { get; set; } = TimeSpan.FromSeconds(30);
    }
}
