using System;

namespace DapperDI.Core.Configuration
{
    /// <summary>
    /// エンティティの設定情報を保持するクラス
    /// </summary>
    public class EntityConfiguration
    {
        /// <summary>
        /// データベース接続名
        /// </summary>
        public string DatabaseName { get; set; } = string.Empty;

        /// <summary>
        /// テーブル名
        /// </summary>
        public string TableName { get; set; } = string.Empty;

        /// <summary>
        /// スキーマ名
        /// </summary>
        public string Schema { get; set; } = "dbo";

        /// <summary>
        /// エンティティのタイプ
        /// </summary>
        public Type EntityType { get; set; } = typeof(object);

        /// <summary>
        /// 完全修飾テーブル名を取得します（スキーマ.テーブル名）
        /// </summary>
        public string FullTableName => 
            string.IsNullOrWhiteSpace(Schema) ? TableName : $"{Schema}.{TableName}";
    }
}
