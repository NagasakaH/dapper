using System;

namespace DapperDI.Core.Attributes
{
    /// <summary>
    /// エンティティが使用するデータベース接続を指定するための属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DatabaseAttribute : Attribute
    {
        /// <summary>
        /// データベース接続名
        /// </summary>
        public string DatabaseName { get; }

        /// <summary>
        /// DatabaseAttributeの新しいインスタンスを初期化します
        /// </summary>
        /// <param name="databaseName">データベース接続名</param>
        /// <exception cref="ArgumentException">databaseNameがnullまたは空文字の場合</exception>
        public DatabaseAttribute(string databaseName)
        {
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new ArgumentException("Database name cannot be null or empty", nameof(databaseName));
            
            DatabaseName = databaseName;
        }
    }
}
