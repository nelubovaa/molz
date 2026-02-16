namespace molz.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Заказчик
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Заказчик()
        {
            ЗаказПокупателя = new HashSet<ЗаказПокупателя>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ЗаказчикID { get; set; }

        [StringLength(255)]
        public string Название { get; set; }

        public int? ИНН { get; set; }

        [StringLength(100)]
        public string Адрес { get; set; }

        [StringLength(30)]
        public string Телефон { get; set; }

        [StringLength(30)]
        public string Продавец { get; set; }

        [StringLength(30)]
        public string Покупатель { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ЗаказПокупателя> ЗаказПокупателя { get; set; }
    }
}
