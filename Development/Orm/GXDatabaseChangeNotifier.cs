// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using Gurux.Service.Orm.Common.Enums;
using Gurux.Service.Orm.Enums;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
namespace Gurux.Service.Orm
{
    /// <summary>
    /// Database change notifier is used to monitor database changes. 
    /// It supports multiple database types and provides a 
    /// unified interface for change notifications.
    /// </summary>
    public class GXDatabaseChangeNotifier : IDisposable, IAsyncDisposable
    {
        private readonly IGXDatabaseChangeNotifier _notifier;

        /// <inheritdoc/>
        public event Action<object?, GXDatabaseChangedEventArgs>? Changed;

        /// <summary>Raised when background change monitoring fails.</summary>
        public event Action<object?, Exception>? Error;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="connection">Database connection.</param>
        /// <param name="tablePrefix">Table prefix.</param>
        /// <param name="createdColumns">Tables and columns to monitor for insert.</param>
        /// <param name="updatedColumns">Tables and columns to monitor for update.</param>
        /// <param name="deletedColumns">Tables and columns to monitor for delete.</param>
        /// <param name="interval">Polling interval.</param>
        public GXDatabaseChangeNotifier(DbConnection connection, string? tablePrefix,
            IEnumerable<DatabaseMonitor>? createdColumns,
            IEnumerable<DatabaseMonitor>? updatedColumns,
            IEnumerable<DatabaseMonitor>? deletedColumns,
            TimeSpan interval)
        {
            var c = new GXDbConnection(connection, tablePrefix);
            _notifier = Init(c, createdColumns, updatedColumns, deletedColumns, interval);
            _notifier.Changed += OnChanged;
            _notifier.Error += OnError;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="connection">Database connection.</param>
        /// <param name="createdColumns">Tables and columns to monitor for insert.</param>
        /// <param name="updatedColumns">Tables and columns to monitor for update.</param>
        /// <param name="deletedColumns">Tables and columns to monitor for delete.</param>
        /// <param name="interval">Polling interval.</param>
        /// <exception cref="ArgumentException">The connection uses an unsupported database provider.</exception>
        public GXDatabaseChangeNotifier(GXDbConnection connection,
            IEnumerable<DatabaseMonitor>? createdColumns,
            IEnumerable<DatabaseMonitor>? updatedColumns,
            IEnumerable<DatabaseMonitor>? deletedColumns,
            TimeSpan interval)
        {
            _notifier = Init(connection, createdColumns, updatedColumns, deletedColumns, interval);
            _notifier.Changed += OnChanged;
            _notifier.Error += OnError;
        }

        private void OnChanged(object? sender, GXDatabaseChangedEventArgs args)
        {
            Changed?.Invoke(sender, args);
        }

        private void OnError(object? sender, Exception error) => Error?.Invoke(sender, error);

        private static IGXDatabaseChangeNotifier Init(GXDbConnection connection,
            IEnumerable<DatabaseMonitor>? createdColumns,
            IEnumerable<DatabaseMonitor>? updatedColumns,
            IEnumerable<DatabaseMonitor>? deletedColumns,
            TimeSpan interval)
        {
            switch (connection.DatabaseType)
            {
                case DatabaseType.MySQL:
                    return new GXMySqlChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.MSSQL:
                    return new GXMSSqlChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.SqLite:
                    return new GXSqliteChangeNotifier(connection, interval);
                case DatabaseType.Oracle:
                    return new GXOracleSqlChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.PostgreSQL:
                    return new GXPostgreSqlChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.MariaDB:
                    return new GXMariaDbChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.DB2:
                    return new GXDb2ChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
                case DatabaseType.SapHana:
                    return new GXSapHanaChangeNotifier(connection, createdColumns, updatedColumns, deletedColumns, interval);
            }
            throw new ArgumentException($"Database type {connection.DatabaseType} is not supported.");
        }

        /// <inheritdoc/>
        public async ValueTask DisposeAsync()
        {
            await StopAsync().ConfigureAwait(false);
            _notifier.Changed -= OnChanged;
            _notifier.Error -= OnError;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        /// <inheritdoc/>
        public Task StartAsync(CancellationToken cancellationToken = default)
        {
            return _notifier.StartAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public Task StopAsync(CancellationToken cancellationToken = default)
        {
            return _notifier.StopAsync(cancellationToken);
        }
    }
}
