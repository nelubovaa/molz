namespace molz.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Продукция
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Продукция()
        {
            ЗаказПокупателя = new HashSet<ЗаказПокупателя>();
            Спецификация = new HashSet<Спецификация>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ПродукцияID { get; set; }

        [StringLength(255)]
        public string НаименованиеПродукции { get; set; }

        [StringLength(50)]
        public string Код { get; set; }

        public int? Колво { get; set; }

        public int? ЕдИзмID { get; set; }

        public virtual ЕдИзм ЕдИзм { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ЗаказПокупателя> ЗаказПокупателя { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Спецификация> Спецификация { get; set; }
    }
}
