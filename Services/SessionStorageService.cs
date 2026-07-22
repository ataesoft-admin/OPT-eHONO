using eHONO.Data;
using eHONO.Models;
using LiteDB;

namespace eHONO.Services
{
    public interface ISessionStorageService
    {
        #region Sync
        string? GetParameter(string sessionId, string key);
        void SetParameter(string sessionId, string key, string value);
        void DeleteParameter(string sessionId, string key);
        #endregion //Sync

        Task<string?> GetParameterAsync(string sessionId, string key);
        Task SetParameterAsync(string sessionId, string key, string value);
        Task DeleteParameterAsync(string sessionId, string key);
        Task ClearSessionAsync(string sessionId);
        Task<Dictionary<string, string>> GetAllParametersAsync(string sessionId);
    }
    public class SessionStorageService : ISessionStorageService, IDisposable
    {
        // LiteDatabase est thread-safe et conçu pour être partagé sur toute la durée de vie
        // de l'application plutôt que réouvert à chaque appel (coût I/O + recréation d'index).
        private readonly ILiteDatabase _db;
        private readonly ILiteCollection<SessionParameter> _col;

        public SessionStorageService(IConfiguration configuration)
        {
            string dbPath = configuration.GetConnectionString("LocalDB") ?? "session.db";
            _db = new LiteDatabase(dbPath);
            _col = _db.GetCollection<SessionParameter>("sessionParameters");
            _col.EnsureIndex(x => x.SessionId);
            _col.EnsureIndex(x => x.ParameterKey);
        }

        #region Sync
        public string? GetParameter(string sessionId, string key)
        {
            var param = _col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
            return param?.ParameterValue;
        }
        public void SetParameter(string sessionId, string key, string value)
        {
            var param = _col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);

            if (param != null)
            {
                param.ParameterValue = value;
                param.UpdatedAt = DateTime.UtcNow;
                _col.Update(param);
            }
            else
            {
                param = new SessionParameter
                {
                    SessionId = sessionId,
                    ParameterKey = key,
                    ParameterValue = value,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _col.Insert(param);
            }
        }
        public void DeleteParameter(string sessionId, string key)
        {
            var param = _col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
            if (param != null)
            {
                _col.Delete(param.Id);
            }
        }
        #endregion //Sync

        public Task<string?> GetParameterAsync(string sessionId, string key)
        {
            return Task.Run(() => GetParameter(sessionId, key));
        }

        public Task SetParameterAsync(string sessionId, string key, string value)
        {
            return Task.Run(() => SetParameter(sessionId, key, value));
        }

        public Task DeleteParameterAsync(string sessionId, string key)
        {
            return Task.Run(() => DeleteParameter(sessionId, key));
        }

        public Task ClearSessionAsync(string sessionId)
        {
            return Task.Run(() =>
            {
                _col.DeleteMany(p => p.SessionId == sessionId);
            });
        }
        public Task<Dictionary<string, string>> GetAllParametersAsync(string sessionId)
        {
            return Task.Run(() =>
            {
                var parameters = _col.Find(p => p.SessionId == sessionId);
                return parameters.ToDictionary(p => p.ParameterKey, p => p.ParameterValue);
            });
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
