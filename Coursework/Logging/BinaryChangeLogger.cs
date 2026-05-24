// Logging/BinaryChangeLogger.cs
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace Coursework.Logging
{
    public class BinaryChangeLogger : IDisposable
    {
        private static readonly int _recordSize = Marshal.SizeOf<ChangeRecord>();
        private readonly string _filePath;
        private readonly int _flushIntervalMs;
        private bool _disposed = false;

        private readonly ConcurrentQueue<ChangeRecord> _queue = new();
        private readonly CancellationTokenSource _cts = new();
        private readonly Task _workerTask;
        private readonly Lock _fileLock = new Lock();

        public BinaryChangeLogger(string filePath, int flushIntervalMs = 5000)
        {
            _filePath = filePath;
            _flushIntervalMs = flushIntervalMs;

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            _workerTask = Task.Run(WorkerLoop);
        }

        public void LogChange(ChangeType type, ModelType entity, int entityId)
        {
            if (_disposed) return;

            _queue.Enqueue(new ChangeRecord
            {
                TimestampTicks = DateTime.UtcNow.Ticks,
                EntityId = entityId,
                Type = type,
                Model = entity
            });
        }

        private async Task WorkerLoop()
        {
            var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_flushIntervalMs));

            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        await timer.WaitForNextTickAsync(_cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }

                    var records = DequeueAll();
                    if (records.Count > 0)
                        WriteRecordsToFile(records);
                }
            }
            finally
            {
                var remaining = DequeueAll();
                if (remaining.Count > 0)
                    WriteRecordsToFile(remaining);
            }
        }

        private List<ChangeRecord> DequeueAll()
        {
            var records = new List<ChangeRecord>();
            while (_queue.TryDequeue(out var record))
                records.Add(record);
            return records;
        }

        private void WriteRecordsToFile(List<ChangeRecord> records)
        {
            lock (_fileLock)
            {
                try
                {
                    using var fs = new FileStream(_filePath, FileMode.Append, FileAccess.Write, FileShare.Read);

                    foreach (var record in records)
                    {
                        byte[] buffer = new byte[_recordSize];
                        IntPtr ptr = Marshal.AllocHGlobal(_recordSize);

                        try
                        {
                            Marshal.StructureToPtr(record, ptr, false);
                            Marshal.Copy(ptr, buffer, 0, _recordSize);
                            fs.Write(buffer, 0, _recordSize);
                        }
                        finally
                        {
                            Marshal.FreeHGlobal(ptr);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[BinaryChangeLogger] Не удалось записать в файл: {ex.Message}");
                }
            }
        }

        public List<ChangeRecord> ReadLastRecords(int count)
        {
            var result = new List<ChangeRecord>();

            lock (_fileLock)
            {
                if (!File.Exists(_filePath))
                    return result;

                try
                {
                    using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                    var totalRecords = (int)(fs.Length / _recordSize);
                    if (totalRecords == 0) return result;

                    var startIndex = Math.Max(0, totalRecords - count);
                    fs.Seek(startIndex * _recordSize, SeekOrigin.Begin);

                    byte[] buffer = new byte[_recordSize];
                    
                    for (int i = startIndex; i < totalRecords; i++)
                    {
                        fs.ReadExactly(buffer);

                        IntPtr ptr = Marshal.AllocHGlobal(_recordSize);
                        try
                        {
                            Marshal.Copy(buffer, 0, ptr, _recordSize);
                            ChangeRecord record = Marshal.PtrToStructure<ChangeRecord>(ptr);
                            result.Add(record);
                        }
                        finally
                        {
                            Marshal.FreeHGlobal(ptr);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[BinaryChangeLogger] Ошибка чтения файла: {ex.Message}");
                }
            }

            return result;
        }

        public List<ChangeRecord> ReadAllRecords()
        {
            return ReadLastRecords(int.MaxValue);
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _cts.Cancel();

            try
            {
                _workerTask.Wait(TimeSpan.FromSeconds(5));
            }
            catch (AggregateException) { } // Игнор ошибок при завершении

            _cts.Dispose();
        }
    }
}
