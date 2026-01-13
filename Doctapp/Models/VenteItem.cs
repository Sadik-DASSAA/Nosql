public class VenteItem
{
    public string id { get; set; } = Guid.NewGuid().ToString();
    public string venteId { get; set; } = string.Empty;
    public string medicamentId { get; set; } = string.Empty;
    public int quantite { get; set; }
    public decimal prixUnitaireHT { get; set; }
    public decimal sousTotalHT { get; set; }

    // --- Méthode du diagramme ---
    public decimal calculerSousTotal()
    {
        this.sousTotalHT = this.quantite * this.prixUnitaireHT;
        return this.sousTotalHT;
    }
}