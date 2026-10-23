using ApsExternPortal.ApsWeb;
using eHONO.Data;
using eHONO.Models;

namespace eHONO.Services
{
    public class FactureService
    {
        private readonly AppQueryService _AppQueryService;

        public FactureService(AppQueryService appQueryService) {
            _AppQueryService = appQueryService;
        }

        public async Task<List<ApsKeyValue>> GetCodeFournisseurs(string userName)
        {
            return await _AppQueryService.GetListCodeFournisseursAsync(userName);
        }
        public async Task<string> GetDefaultDevise(string userName)
        {
            return await _AppQueryService.GetDefaultDeviseAsync(userName);
        }
        public async Task<List<string>> GetListDevise(string userName)
        {
            return await _AppQueryService.GetListDeviseAsync(userName);
        }
        public async Task<List<FactureModel>> GetAllFactures(string userName, string view)
        {
            List<FactureModel> factures = new List<FactureModel>();
            List<ApsDoc> docs = await _AppQueryService.GetListDocsAsync(userName, view); //JR 2025-10-30 "Factures"
            if (docs != null && docs.Count > 0)
            {
                foreach (ApsDoc doc in docs)
                {
                    FactureModel facture = new FactureModel();
                    facture.IdDoc = doc.IdDoc;
                    facture.CanEdit = doc.CanWrite;
                    //facture.NomFournisseur = doc.GetStringValue("Fournisseur");
                    //facture.CodeFournisseur = doc.GetStringValue("CodeFournisseur");
                    facture.NumeroFacture = doc.GetStringValue("ReferenceExterne");
                    string referenceContrat = doc.GetStringValue("ReferenceContrat");
                    if (!string.IsNullOrEmpty(referenceContrat))
                        facture.NumeroCommande = referenceContrat;
                    else
                        facture.NumeroCommande = doc.GetStringValue("ReferenceCACX3");
                    facture.DateReception = doc.GetDateValue("DateReception");
                    facture.DateFacture = doc.GetDateValue("DateFacture");
                    facture.Devise = doc.GetStringValue("Devise");
                    facture.MontantHT = doc.GetDoubleValue("MontantHTDevise") ?? 0;
                    facture.MontantTTC = doc.GetDoubleValue("MontantTTCDevise") ?? 0;
                    facture.StatutExterne = doc.GetStringValue("StatutExterne");
                    facture.PortailExt_DateRelance = doc.GetDateValue("PortailExt_DateRelance");
                    factures.Add(facture);
                }
            }

            return factures;
        }
        public async Task<string> SaveFacture(string userName, FactureModel facture, string? wkfAction=null, string? wkfComment=null)
        {
            List<ApsKeyValue> values = new List<ApsKeyValue>();
            //Header Fields
            values.Add(new ApsKeyValue { Name = "IdDoc", Value = facture.IdDoc });
            values.Add(new ApsKeyValue { Name = "IdForm", Value = "Facture_____________________________" });
            values.Add(new ApsKeyValue { Name = "ProcessName", Value = "Facture" });
            values.Add(new ApsKeyValue { Name = "UserName", Value = userName });
            if(!string.IsNullOrEmpty(wkfAction))
                values.Add(new ApsKeyValue { Name = "WkfAction", Value = wkfAction });
            if (!string.IsNullOrEmpty(wkfComment))
                values.Add(new ApsKeyValue { Name = "WkfComment", Value = wkfComment });
            //Document Fields
            values.Add(new ApsKeyValue { Name = "FLD_ReferenceCACX3", Value = facture.NumeroCommande });
            values.Add(new ApsKeyValue { Name = "FLD_ReferenceExterne", Value = facture.NumeroFacture });
            values.Add(new ApsKeyValue { Name = "FLD_DateReception", Value = DateTime.Now.ToString("dd/MM/yyyy") });
            values.Add(new ApsKeyValue { Name = "FLD_DateFacture", Value = facture.DateFacture.HasValue ? facture.DateFacture.Value.ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy") });
            values.Add(new ApsKeyValue { Name = "FLD_Devise", Value = facture.Devise });
            values.Add(new ApsKeyValue { Name = "FLD_MontantHTDevise", Value = facture.MontantHT.ToString() });
            values.Add(new ApsKeyValue { Name = "FLD_MontantTTCDevise", Value = facture.MontantTTC.ToString() });
            

            //List<ApsFileToField> files = new List<ApsFileToField>();
            //if (facture.FactureFile != null)
            //{
            //    files.Add(new ApsFileToField
            //    {
            //        KeyFileName = "File1.dat",
            //        FieldName = "FactureFichier",
            //        FileName = Path.GetFileName(facture.FactureFile.FileName),
            //        FileValue = facture.FactureFile
            //    });
            //}
            return await _AppQueryService.SaveDocumentAsync(userName, values, facture.UploadFiles);
        }
        public async Task<FactureModel?> GetFacture(string userName, string idDoc)
        {
            ApsDoc? apsDoc = await _AppQueryService.GetDocAsync(userName, idDoc, "Facture");
            if (apsDoc != null)
            {
                FactureModel facture = new FactureModel();
                facture.IdDoc = apsDoc.IdDoc;
                facture.IdForm = apsDoc.IdForm;
                facture.CanEdit = apsDoc.CanWrite;
                if (apsDoc.EditableFields != null)
                    facture.EditableFields.AddRange(apsDoc.EditableFields);
                facture.PortailMessage = apsDoc.GetStringValue("PortailExt_Msg");
                //facture.NomFournisseur = apsDoc.GetStringValue("Fournisseur");
                //facture.CodeFournisseur = apsDoc.GetStringValue("CodeFournisseur");
                facture.NumeroFacture = apsDoc.GetStringValue("ReferenceExterne");
                string referenceContrat = apsDoc.GetStringValue("ReferenceContrat");
                if (!string.IsNullOrEmpty(referenceContrat))
                    facture.NumeroCommande = referenceContrat;
                else
                    facture.NumeroCommande = apsDoc.GetStringValue("ReferenceCACX3");
                facture.DateFacture = apsDoc.GetDateValue("DateReception");
                //facture.DateReception = doc.GetDateValue("DateReception");
                facture.Devise = apsDoc.GetStringValue("Devise");
                facture.MontantHT = apsDoc.GetDoubleValue("MontantHTDevise") ?? 0;
                facture.MontantTTC = apsDoc.GetDoubleValue("MontantTTCDevise") ?? 0;
                facture.StatutExterne = apsDoc.GetStringValue("StatutExterne");
                if (apsDoc.Files != null)
                    facture.SetFiles(apsDoc.Files);
                return facture;
            }
            return null;
        }
        public async Task<bool> RelancerFacture(string userName, string idDoc)
        {
            return await _AppQueryService.RelancePortailAsync(userName, idDoc,"");
        }
        public async Task<byte[]?> GetFile(string userName, string idFile)
        {
            return await _AppQueryService.GetFileAsync(userName, idFile, "FactureFichier");
        }
        public async Task<List<ApsKeyValue>> GetListNumeroCommande(string userName)
        {
            return await _AppQueryService.GetListNumeroCommandeAsync(userName);
        }
        public async Task<List<ApsKeyValue>> GetListContrat(string userName)
        {
            return await _AppQueryService.GetListContratAsync(userName);
        }
        public async Task<List<ApsKeyValue>> GetListSansReference(string userName)
        {
            return await _AppQueryService.GetListSansReferenceAsync(userName);
        }
    }
}
