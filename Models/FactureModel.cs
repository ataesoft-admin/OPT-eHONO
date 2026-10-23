using ApsExternPortal.ApsWeb;
using eHONO.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace eHONO.Models
{
    [PrimaryKey("IdDoc")]
    public class FactureModel
    {
        private List<ApsFile> _Files=new List<ApsFile>();
        private List<ApsFileToField> _UploadFiles = new List<ApsFileToField>();
        public string IdDoc { get; set; } = Guid.NewGuid().ToString();
        public string IdForm { get; set; } = string.Empty;
        public bool CanEdit { get; set; } = false;
        private List<string> _EditableFields = new List<string>();
        public List<string> EditableFields { get {  return _EditableFields; } }
        public string? PortailMessage {  get; set; }

        [Display(Name ="Statut")]
        [ReadOnly(true)]
        [DefaultValue("")]
        public string StatutExterne { get; set; } = string.Empty;

        public DateTime? PortailExt_DateRelance { get; set; }

        [Display(Name = "N° de commande (CACxxxxOTITxxxxxx)")]
        [Required]
        public string NumeroCommande { get; set; } = string.Empty;

        //public string NomFournisseur { get; set; }

        [Display(Name = "Réference de la facture")]
        [Required]
        public string NumeroFacture { get; set; } = string.Empty;

        [Display(Name = "Date facture")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime? DateFacture { get; set; } = DateTime.Today;

        [Display(Name = "Montant HT")]
        [Required]
        public double MontantHT { get; set; } = 0;

        [Display(Name = "Montant TTC")]
        [Required]
        public double MontantTTC { get; set; } = 0;

        [Display(Name = "Devise")]
        [Required]
        public string Devise { get; set; } = "XPF";

        [Display(Name = "Date réception")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime? DateReception { get; set; } = DateTime.Today;

        [Display(Name = "Fichier")]
        [Required]
        public IFormFile? FactureFile { get; set; }
        public List<ApsFileToField> UploadFiles { get { return _UploadFiles; } }

        public void AddFile(ApsFile file)
        {
            if (file != null)
                _Files.Add(file);
        }
        public void SetFiles(ApsFile[] files)
        {
            _Files.Clear();
            if (files != null && files.Length > 0)
                _Files.AddRange(files);
        }
        public ApsFile[] GetFiles(){
            return _Files.ToArray();    
        }
        public List<ApsFile> Files { get { return _Files; } }
    }
}
