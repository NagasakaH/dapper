using System;

namespace DapperDI.Core.Attributes
{
    /// <summary>
    /// エンティティが対応するテーブル名とスキーマを指定するための属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class TableAttribute : Attribute
    {
        /// <summary>
        /// テーブル名
        /// </summary>
        public string TableName { get; }

        /// <summary>
        /// スキーマ名（デフォルト: dbo）
        /// </summary>
        public string Schema { get; set; } = "dbo";

        /// <summary>
        /// TableAttributeの新しいインスタンスを初期化します
        /// </summary>
        /// <param name="tableName">テーブル名</param>
        /// <exception cref="ArgumentException">tableNameがnullまたは空文字の場合</exception>
        public TableAttribute(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be null or empty", nameof(tableName));
            
            TableName = tableName;
        }

        /// <summary>
        /// 完全修飾テーブル名を取得します（スキーマ.テーブル名）
        /// </summary>
        public string FullTableName => 
            string.IsNullOrWhiteSpace(Schema) ? TableName : $"{Schema}.{TableName}";
    }
}
