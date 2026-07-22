//using ApsExternPortal.Models;
using eHONO.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace eHONO.Data
{
    public class RoleStore : IRoleStore<AvanteamRole>
    {
        //private readonly ApsConnectionString _aspConnectionString;
        //private readonly QueryHttpService apsQueryService;
        private readonly AppQueryService _AppQueryService;

        public RoleStore(AppQueryService appQueryService)
        {
            //_aspConnectionString = new ApsConnectionString(configuration.GetConnectionString("AvanteamConnection") ?? "");
            //apsQueryService = _aspConnectionString.BuildQueryHttpService();
            _AppQueryService = appQueryService;
        }

        public async Task<IdentityResult> CreateAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    await connection.OpenAsync(cancellationToken);
            //    role.Id = await connection.QuerySingleAsync<int>($@"INSERT INTO [ApplicationRole] ([Name], [NormalizedName])
            //        VALUES (@{nameof(ApplicationRole.Name)}, @{nameof(ApplicationRole.NormalizedName)});
            //        SELECT CAST(SCOPE_IDENTITY() as int)", role);
            //}
            
            //Ne rien faire : oppération non authorisée
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    await connection.OpenAsync(cancellationToken);
            //    await connection.ExecuteAsync($@"UPDATE [ApplicationRole] SET
            //        [Name] = @{nameof(ApplicationRole.Name)},
            //        [NormalizedName] = @{nameof(ApplicationRole.NormalizedName)}
            //        WHERE [Id] = @{nameof(ApplicationRole.Id)}", role);
            //}

            //Ne rien faire : oppération non authorisée
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    await connection.OpenAsync(cancellationToken);
            //    await connection.ExecuteAsync($"DELETE FROM [ApplicationRole] WHERE [Id] = @{nameof(ApplicationRole.Id)}", role);
            //}

            //Ne rien faire : oppération non authorisée
            return IdentityResult.Success;
        }

        public Task<string> GetRoleIdAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            return Task.FromResult(role.Id.ToString());
        }

        public Task<string?> GetRoleNameAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            return Task.FromResult<string?>(role.Name);
        }

        public Task SetRoleNameAsync(AvanteamRole role, string? roleName, CancellationToken cancellationToken)
        {
            role.Name = roleName ?? string.Empty;
            return Task.FromResult(0);
        }

        public Task<string?> GetNormalizedRoleNameAsync(AvanteamRole role, CancellationToken cancellationToken)
        {
            return Task.FromResult<string?>(role.NormalizedName);
        }

        public Task SetNormalizedRoleNameAsync(AvanteamRole role, string? normalizedName, CancellationToken cancellationToken)
        {
            role.NormalizedName = normalizedName ?? string.Empty;
            return Task.FromResult(0);
        }

        public async Task<AvanteamRole?> FindByIdAsync(string roleId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    await connection.OpenAsync(cancellationToken);
            //    return await connection.QuerySingleOrDefaultAsync<ApplicationRole>($@"SELECT * FROM [ApplicationRole]
            //        WHERE [Id] = @{nameof(roleId)}", new { roleId });
            //}
            string s = await _AppQueryService.FindRoleByIdAsync(roleId);
            return new AvanteamRole { Id = roleId, Name = s, NormalizedName = s };
        }

        public async Task<AvanteamRole?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    await connection.OpenAsync(cancellationToken);
            //    return await connection.QuerySingleOrDefaultAsync<ApplicationRole>($@"SELECT * FROM [ApplicationRole]
            //        WHERE [NormalizedName] = @{nameof(normalizedRoleName)}", new { normalizedRoleName });
            //}
            string s = await _AppQueryService.FindRoleByIdAsync(normalizedRoleName);
            return new AvanteamRole { Id = s, Name = normalizedRoleName, NormalizedName = normalizedRoleName };
        }

        public void Dispose()
        {
            // Nothing to dispose.
        }
    }
}
