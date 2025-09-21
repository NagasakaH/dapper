using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DapperDI.Core.ConnectionManagement;
using DapperDI.Core.Interfaces;
using DapperDI.Core.Repository;

namespace DapperDI.Core.DependencyInjection
{
    /// <summary>
    /// DI コンテナへの登録を簡素化するための拡張メソッド
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// DapperDIの基本サービスを登録します
        /// </summary>
        /// <param name="services">サービスコレクション</param>
        /// <param name="configuration">設定</param>
        /// <returns>サービスコレクション</returns>
        public static IServiceCollection AddDapperDI(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDapperDI(configuration, options => { });
        }

        /// <summary>
        /// DapperDIの基本サービスを登録します（設定オプション付き）
        /// </summary>
        /// <param name="services">サービスコレクション</param>
        /// <param name="configuration">設定</param>
        /// <param name="configure">設定アクション</param>
        /// <returns>サービスコレクション</returns>
        public static IServiceCollection AddDapperDI(
            this IServiceCollection services, 
            IConfiguration configuration,
            Action<DapperDIOptions> configure)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            var options = new DapperDIOptions();
            configure?.Invoke(options);

            // データベース接続マネージャーの登録
            services.AddSingleton<IDatabaseConnectionManager, DatabaseConnectionManager>();

            // ジェネリックリポジトリの登録
            services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

            return services;
        }

        /// <summary>
        /// 特定のエンティティ用のリポジトリを登録します
        /// </summary>
        /// <typeparam name="T">エンティティの型</typeparam>
        /// <param name="services">サービスコレクション</param>
        /// <returns>サービスコレクション</returns>
        public static IServiceCollection AddRepository<T>(this IServiceCollection services) where T : class
        {
            services.AddScoped<IRepository<T>, BaseRepository<T>>();
            return services;
        }

        /// <summary>
        /// カスタムリポジトリを登録します
        /// </summary>
        /// <typeparam name="TInterface">リポジトリインターフェース</typeparam>
        /// <typeparam name="TImplementation">リポジトリ実装</typeparam>
        /// <param name="services">サービスコレクション</param>
        /// <returns>サービスコレクション</returns>
        public static IServiceCollection AddCustomRepository<TInterface, TImplementation>(this IServiceCollection services)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddScoped<TInterface, TImplementation>();
            return services;
        }
    }

    /// <summary>
    /// DapperDIの設定オプション
    /// </summary>
    public class DapperDIOptions
    {
        /// <summary>
        /// 接続タイムアウト（秒）
        /// </summary>
        public int ConnectionTimeout { get; set; } = 30;

        /// <summary>
        /// リトライ回数
        /// </summary>
        public int MaxRetryCount { get; set; } = 3;

        /// <summary>
        /// リトライ間隔（ミリ秒）
        /// </summary>
        public int RetryDelayMilliseconds { get; set; } = 1000;

        /// <summary>
        /// デバッグログを有効にするかどうか
        /// </summary>
        public bool EnableDebugLogging { get; set; } = false;
    }
}
