namespace molz.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Цены
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Цены()
        {
            ЗаказПокупателя = new HashSet<ЗаказПокупателя>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ЦеныID { get; set; }

        [StringLength(255)]
        public string ПродукцияМатериалы { get; set; }

        public decimal? Цена { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ЗаказПокупателя> ЗаказПокупателя { get; set; }
    }
}
