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
    public class SessionStorageService : ISessionStorageService
    {
        private readonly string _dbPath;

        public SessionStorageService(IConfiguration configuration)
        {
            _dbPath = configuration.GetConnectionString("LocalDB") ?? "session.db";
        }
        private ILiteDatabase GetDatabase()
        {
            return new LiteDatabase(_dbPath);
        }
        #region Sync
        public string? GetParameter(string sessionId, string key)
        {

            using var db = GetDatabase();
            var col = db.GetCollection<SessionParameter>("sessionParameters");

            // Créer un index sur SessionId et ParameterKey
            col.EnsureIndex(x => x.SessionId);
            col.EnsureIndex(x => x.ParameterKey);

            var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
            return param?.ParameterValue;
        }
        public void SetParameter(string sessionId, string key, string value)
        {
            using var db = GetDatabase();
            var col = db.GetCollection<SessionParameter>("sessionParameters");

            // Créer des index
            col.EnsureIndex(x => x.SessionId);
            col.EnsureIndex(x => x.ParameterKey);

            var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);

            if (param != null)
            {
                param.ParameterValue = value;
                param.UpdatedAt = DateTime.UtcNow;
                col.Update(param);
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
                col.Insert(param);
            }
        }
        public void DeleteParameter(string sessionId, string key)
        {
            using var db = GetDatabase();
            var col = db.GetCollection<SessionParameter>("sessionParameters");

            var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
            if (param != null)
            {
                col.Delete(param.Id);
            }
        }
        #endregion //Sync

        public Task<string?> GetParameterAsync(string sessionId, string key)
        {
            return Task.Run(() =>
            {
                using var db = GetDatabase();
                var col = db.GetCollection<SessionParameter>("sessionParameters");

                // Créer un index sur SessionId et ParameterKey
                col.EnsureIndex(x => x.SessionId);
                col.EnsureIndex(x => x.ParameterKey);

                var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
                return param?.ParameterValue;
            });
        }

        public Task SetParameterAsync(string sessionId, string key, string value)
        {
            return Task.Run(() =>
            {
                using var db = GetDatabase();
                var col = db.GetCollection<SessionParameter>("sessionParameters");

                // Créer des index
                col.EnsureIndex(x => x.SessionId);
                col.EnsureIndex(x => x.ParameterKey);

                var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);

                if (param != null)
                {
                    param.ParameterValue = value;
                    param.UpdatedAt = DateTime.UtcNow;
                    col.Update(param);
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
                    col.Insert(param);
                }
            });
        }

        public Task DeleteParameterAsync(string sessionId, string key)
        {
            return Task.Run(() =>
            {
                using var db = GetDatabase();
                var col = db.GetCollection<SessionParameter>("sessionParameters");

                var param = col.FindOne(p => p.SessionId == sessionId && p.ParameterKey == key);
                if (param != null)
                {
                    col.Delete(param.Id);
                }
            });
        }

        public Task ClearSessionAsync(string sessionId)
        {
            return Task.Run(() =>
            {
                using var db = GetDatabase();
                var col = db.GetCollection<SessionParameter>("sessionParameters");

                col.DeleteMany(p => p.SessionId == sessionId);
            });
        }
        public Task<Dictionary<string, string>> GetAllParametersAsync(string sessionId)
        {
            return Task.Run(() =>
            {
                using var db = GetDatabase();
                var col = db.GetCollection<SessionParameter>("sessionParameters");

                var parameters = col.Find(p => p.SessionId == sessionId);
                return parameters.ToDictionary(p => p.ParameterKey, p => p.ParameterValue);
            });
        }
    }
}
