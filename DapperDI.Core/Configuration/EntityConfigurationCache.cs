using System;
using System.Collections.Concurrent;
using System.Reflection;
using DapperDI.Core.Attributes;

namespace DapperDI.Core.Configuration
{
    /// <summary>
    /// エンティティの設定情報をキャッシュして管理するクラス
    /// </summary>
    public static class EntityConfigurationCache
    {
        private static readonly ConcurrentDictionary<Type, EntityConfiguration> _cache = new();

        /// <summary>
        /// 指定された型のエンティティ設定を取得します
        /// </summary>
        /// <typeparam name="T">エンティティの型</typeparam>
        /// <returns>エンティティの設定情報</returns>
        public static EntityConfiguration GetConfiguration<T>() where T : class
        {
            return GetConfiguration(typeof(T));
        }

        /// <summary>
        /// 指定された型のエンティティ設定を取得します
        /// </summary>
        /// <param name="entityType">エンティティの型</param>
        /// <returns>エンティティの設定情報</returns>
        /// <exception cref="InvalidOperationException">必要な属性が設定されていない場合</exception>
        public static EntityConfiguration GetConfiguration(Type entityType)
        {
            return _cache.GetOrAdd(entityType, type =>
            {
                var databaseAttr = type.GetCustomAttribute<DatabaseAttribute>();
                var tableAttr = type.GetCustomAttribute<TableAttribute>();
                
                if (databaseAttr == null)
                    throw new InvalidOperationException(
                        $"Entity '{type.Name}' must have [Database] attribute");
                
                if (tableAttr == null)
                    throw new InvalidOperationException(
                        $"Entity '{type.Name}' must have [Table] attribute");

                return new EntityConfiguration
                {
                    DatabaseName = databaseAttr.DatabaseName,
                    TableName = tableAttr.TableName,
                    Schema = tableAttr.Schema,
                    EntityType = type
                };
            });
        }

        /// <summary>
        /// キャッシュをクリアします
        /// </summary>
        public static void ClearCache()
        {
            _cache.Clear();
        }
    }
}
