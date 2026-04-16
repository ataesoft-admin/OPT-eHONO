using Microsoft.AspNetCore.Components;

namespace eHONO.Components.Grid
{
    public class GridColumn<TItem>
    {
        public string PropertyName { get; set; } = "";
        public string Header { get; set; } = "";
        public bool Filterable { get; set; } = true;
        public bool Sortable { get; set; } = true;
        public ColumnFilterType FilterType { get; set; } = ColumnFilterType.Text;
        public List<string>? SelectOptions { get; set; }
        public string? Width { get; set; }
        public string? CssClass { get; set; }
        public RenderFragment<TItem>? Template { get; set; }
        public bool IsActionColumn { get; set; } = false;
    }

    public enum ColumnFilterType
    {
        Text,
        Number,
        Select,
        Date
    }
}
