using System.Net.Http.Headers;
using System;
//using ApsExternPortal.Models;
using eHONO.Tools;
using System.Text.Json;
using System.Collections.Generic;
using ApsExternPortal.ApsWeb;
using System.Security.Policy;
using eHONO.Services;
using System.Text.Json.Serialization;

namespace eHONO.Data
{
    public class QueryHttpService
    {
        #region private Fields
        private HttpClient _QueryClient;
        private ApsConnectionString _CnxInfo;
        private string _Name;
        #endregion //private Fields

        #region Properties
        /// <summary>
        /// Client Http pour exécuter les requêtes
        /// </summary>
        protected HttpClient QueryClient
        {
            get { return _QueryClient; }
        }
        public string Name { get { return _Name; } }
        #endregion Properties

        #region Constructor
        public QueryHttpService(string name,ApsConnectionString cnx)
        {
            _Name = name;
            _CnxInfo = cnx;
            _QueryClient = new HttpClient
            {
                BaseAddress = new Uri(cnx.UrlApp),
            };
            _QueryClient.DefaultRequestHeaders.Accept.Clear();
            _QueryClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            #region UserAgent
            _QueryClient.DefaultRequestHeaders.UserAgent.TryParseAdd(string.Format("Avanteam Extern Portal/{0} ({1})", "1.0.0", "AspNetCore"));
            #endregion UserAgent

            #region Set Token
            _QueryClient.DefaultRequestHeaders.Remove("ApsAccessToken");
            _QueryClient.DefaultRequestHeaders.Add("ApsAccessToken", cnx.Token);
            #endregion //Set Token
        }
        #endregion //Constructor

        #region Public Methods

        #region Security and Login
        /// <summary>
        /// Find role by id
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<string> FindRoleById(string id)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;

                ApsAction apsAct = new ApsAction { Action = "GetRoleById" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdRole", Value = id });
                //string json = JsonSerializer.Serialize(apsAct);

                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("json", json),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());
                //HttpResponseMessage response = await QueryClient.PostAsync("?GetRoleById", content).ConfigureAwait(false);
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return apsResp.ReturnValue;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<string> FindRoleByName(string name)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;

                ApsAction apsAct = new ApsAction { Action = "GetRoleByName" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameRole", Value = name });

                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("NameRole", name),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetRoleByName", content).ConfigureAwait(false);
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return apsResp.ReturnValue;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser> FindUserById(string userId, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserById" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdUser", Value = userId });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("IdUser", userId),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetUserById", content, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser> FindUserByName(string userName, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserByName" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("UserName", userName),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetUserByName", content, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        ApplicationUser u = JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                        return u;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser> FindUserByEmail(string email, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserByEmail" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Email", Value = email });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("Email", email),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetUserByEmail", content, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public async Task<IList<string>> GetUserRoles(string nameUser, CancellationToken cancellationToken)
        {
            List<string> list = new List<string>();
            try
            {
                if (QueryClient == null)
                    return list;
                ApsAction apsAct = new ApsAction { Action = "GetUserRoles" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = nameUser });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("UserName", nameUser),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetUserRoles", content, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<string>>(apsResp.ReturnValue);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public async Task<IList<ApplicationUser>> GetUsersInRoles(string roleName, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUsersInRoles" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "RoleName", Value = roleName });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("RoleName", roleName),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?GetUsersInRoles", content, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<ApplicationUser>>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> Login(string userName, string password)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "Login" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Password", Value = password });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);

                //List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>
                //{
                //    new KeyValuePair<string, string>("UserName", userName),
                //    new KeyValuePair<string, string>("Password", password),
                //};
                //HttpContent content = new FormUrlEncodedContent(data.ToArray());

                //HttpResponseMessage response = await QueryClient.PostAsync("?Login", content).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> ChangePassword(string userName, string password, string hashPassword)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "ChangePassword" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Password", Value = password });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "HashPassword", Value = hashPassword });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> UpdateUserInfo(ApplicationUser apsUser)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "UpdateUserInfo" };
                apsAct.Author = apsUser.Email;
                //if (apsUser.PhoneNumber != apsUser.GetNewValueFor("NewPhoneNumber"))
                //    apsAct.KeyValues.Add(new ApsKeyValue { Name = "PhoneNumber", Value = apsUser.GetNewValueFor("NewPhoneNumber") });
                //if (null != apsUser.GetNewValueFor("NewPassword"))
                //    apsAct.KeyValues.Add(new ApsKeyValue { Name = "Password", Value = apsUser.GetNewValueFor("NewPassword") });
                //if (apsUser.PasswordHash != apsUser.GetNewValueFor("NewHashPassword"))
                //    apsAct.KeyValues.Add(new ApsKeyValue { Name = "HashPassword", Value = apsUser.GetNewValueFor("NewHashPassword") });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "PhoneNumber", Value = apsUser.PhoneNumber });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "HashPassword", Value = apsUser.PasswordHash });


                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
        #endregion Security and Login

        /// <summary>
        /// Send Email
        /// </summary>
        /// <returns>success or failure</returns>
        public async Task<bool> SendEmail(string email, string subject, string htmlMessage)
        {
            try
            {
                if (QueryClient == null)
                    return false;
                ApsAction apsAct = new ApsAction { Action = "SendEmail" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Email", Value = email });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Subject", Value = subject });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Message", Value = htmlMessage });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return false;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue== "Success";
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #region Facture
        public async Task<List<ApsDoc>> GetListDocs(string userName, string codeFour, string nameList)
        {
            List<ApsDoc> list = new List<ApsDoc>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction { Action = "GetListDocs" };
                apsAct.Author = userName;
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "CodeFournisseur", Value = codeFour });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameListDocs", Value = nameList });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<ApsDoc>>(apsResp.ReturnValue);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public async Task<List<string>> GetListNumeroCommande(string userName)
        {
            List<string> list = new List<string>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListCommande",
                    Author = userName
                };
                //apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<string>>(apsResp.ReturnValue);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }

        public async Task<bool> SaveDocument(string userName, List<ApsKeyValue> valeurs, List<ApsFileToField> files)
        {
            try
            {
                if (QueryClient == null)
                    return false;

                ApsAction apsAct = new ApsAction
                {
                    Action = "SaveDoc",
                    Author = userName,
                };
                apsAct.KeyValues.AddRange(valeurs);
                
                HttpResponseMessage response;
                if (files != null && files.Count > 0)
                {
                    foreach(ApsFileToField f in  files)
                    {
                        //TODO clean filename
                        apsAct.KeyValues.Add(new ApsKeyValue { Name = "FILE_" + f.KeyFileName, Value = string.Format("{0}|{1}", f.FieldName, f.FileName) });
                    }
                    using (var formData = new MultipartFormDataContent())
                    {
                        formData.Add(new StringContent(JsonSerializer.Serialize(apsAct)), "json");
                        foreach (ApsFileToField f in files)
                        {
                            formData.Add(new StreamContent(f.FileValue.OpenReadStream()), f.KeyFileName, f.KeyFileName);
                        }
                        response = await QueryClient.PostAsync("?Run", formData).ConfigureAwait(false);
                    }
                }
                else
                {
                    response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                }
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return false;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<bool>(apsResp.ReturnValue);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<ApsDoc> GetDoc(string userName, string idDoc, string nameModelDoc)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetDoc",
                    Author = userName
                };
                //apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdDoc", Value = idDoc });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameModelDoc", Value = nameModelDoc });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApsDoc>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<byte[]> GetFile(string userName, string idObj, string fieldNames)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetFile",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdObj", Value = idObj });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "FieldNames", Value = fieldNames });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    //response.Content.
                    //string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    //if (string.IsNullOrEmpty(resultat))
                    //    return null;
                    //ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    //if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    //{
                    //    return JsonSerializer.Deserialize<ApsDoc>(apsResp.ReturnValue);
                    //}
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<ApsTable> RunQuery(string userName, string nameQuery, int start, int max, string filter)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction { 
                    Action = "RunQuery",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameQuery", Value = nameQuery });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Max", Value = max.ToString() });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Start", Value = start.ToString() });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Filter", Value = filter });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApsTable>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion //Facture

        #endregion //Public Methods

        #region Private Methods

        #endregion //Private Methods
    }
}
