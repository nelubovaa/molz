namespace molz.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ЗаказПокупателя
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ЗаказПокупателяID { get; set; }

        public int? ИсполнительID { get; set; }

        public int? ЗаказчикID { get; set; }

        public int? ПродукцияID { get; set; }

        public int? Колво { get; set; }

        public int? ЕдИзмID { get; set; }

        public int? ЦеныID { get; set; }

        public decimal? Сумма { get; set; }

        public decimal? Итого { get; set; }

        public virtual ЕдИзм ЕдИзм { get; set; }

        public virtual Заказчик Заказчик { get; set; }

        public virtual Исполнитель Исполнитель { get; set; }

        public virtual Продукция Продукция { get; set; }

        public virtual Цены Цены { get; set; }
    }
}
