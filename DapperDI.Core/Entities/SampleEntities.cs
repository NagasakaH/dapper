using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DapperDI.Core.Attributes;

namespace DapperDI.Core.Entities
{
    /// <summary>
    /// ユーザーエンティティのサンプル
    /// </summary>
    [Database("MainDb")]
    [DapperDI.Core.Attributes.Table("Users", Schema = "dbo")]
    public class User : BaseEntity
    {
        /// <summary>
        /// エンティティのID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 作成日時
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 削除フラグ（ソフトデリート用）
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 削除日時
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// ユーザー名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// メールアドレス
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// アクティブフラグ
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 年齢
        /// </summary>
        public int? Age { get; set; }
    }

    /// <summary>
    /// アプリケーションログエンティティのサンプル
    /// </summary>
    [Database("LogDb")]
    [DapperDI.Core.Attributes.Table("application_logs", Schema = "public")]
    public class ApplicationLog : BaseEntity
    {
        /// <summary>
        /// エンティティのID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 作成日時
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 削除フラグ（ソフトデリート用）
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 削除日時
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// ログレベル
        /// </summary>
        public string Level { get; set; } = string.Empty;

        /// <summary>
        /// ログメッセージ
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 例外情報
        /// </summary>
        public string? Exception { get; set; }

        /// <summary>
        /// ソース
        /// </summary>
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// タイムスタンプ
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// 製品エンティティのサンプル（GUID ID使用）
    /// </summary>
    [Database("ProductDb")]
    [DapperDI.Core.Attributes.Table("Products")]
    public class Product : BaseEntity
    {
        /// <summary>
        /// エンティティのID (GUID)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// 作成日時
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 削除フラグ（ソフトデリート用）
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 削除日時
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// 製品名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 説明
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 価格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// カテゴリ
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// 在庫数
        /// </summary>
        public int StockQuantity { get; set; }
    }
}
