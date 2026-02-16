namespace molz.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Спецификация
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int СпецификацияID { get; set; }

        public int? ПродукцияID { get; set; }

        public int? Количество { get; set; }

        public int? ИзготовительID { get; set; }

        public int? МатериалыID { get; set; }

        public int? ЕдИзмID { get; set; }

        public int? Колво { get; set; }

        public virtual ЕдИзм ЕдИзм { get; set; }

        public virtual Изготовитель Изготовитель { get; set; }

        public virtual Материалы Материалы { get; set; }

        public virtual Продукция Продукция { get; set; }
    }
}
