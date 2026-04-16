using System.Net.Http.Headers;
using System;
using eHONO.Tools;
using System.Text.Json;
using System.Collections.Generic;
using ApsExternPortal.ApsWeb;
using System.Security.Policy;
using eHONO.Services;
using System.Text.Json.Serialization;
using eHONO.Data;

namespace eHONO.Services
{
    public interface IQueryHttpService
    {
        
        public string Name { get; }


        #region Security and Login
        /// <summary>
        /// Find role by id
        /// </summary>
        /// <returns>Nom du role</returns>
        public Task<string> FindRoleByIdAsync(string id);

        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public Task<string> FindRoleByNameAsync(string name);

        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public Task<ApplicationUser> FindUserByIdAsync(string userId, CancellationToken cancellationToken);
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public Task<ApplicationUser> FindUserByNameAsync(string userName, CancellationToken cancellationToken);
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public Task<ApplicationUser> FindUserByEmailAsync(string email, CancellationToken cancellationToken);
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public Task<IList<string>> GetUserRolesAsync(string nameUser, CancellationToken cancellationToken);
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public Task<IList<ApplicationUser>> GetUsersInRolesAsync(string roleName, CancellationToken cancellationToken);
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<string> LoginAsync(string userName, string password);
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<string> ChangePasswordAsync(string userName, string password, string hashPassword);
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<string?> UpdateUserInfoAsync(ApplicationUser apsUser);
        #endregion Security and Login

        /// <summary>
        /// Send Email
        /// </summary>
        /// <returns>success or failure</returns>
        public Task<bool> SendEmailAsync(string email, string subject, string htmlMessage);

        #region Facture
        public Task<List<ApsDoc>> GetListDocsAsync(string userName, string nameList);
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public Task<List<string>> GetListNumeroCommandeAsync(string userName);
        public Task<bool> SaveDocumentAsync(string userName, List<ApsKeyValue> valeurs, List<ApsFileToField> files);
        public Task<ApsDoc?> GetDocAsync(string userName, string idDoc, string nameModelDoc);
        public Task<byte[]?> GetFileAsync(string userName, string idObj, string fieldNames);
        public Task<ApsTable?> RunQueryAsync(string userName, string nameQuery, int start, int max, string filter);
        #endregion //Facture

    }
}
