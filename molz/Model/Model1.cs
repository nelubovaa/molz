using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace molz.Model
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<ЕдИзм> ЕдИзм { get; set; }
        public virtual DbSet<ЗаказПокупателя> ЗаказПокупателя { get; set; }
        public virtual DbSet<Заказчик> Заказчик { get; set; }
        public virtual DbSet<Изготовитель> Изготовитель { get; set; }
        public virtual DbSet<Исполнитель> Исполнитель { get; set; }
        public virtual DbSet<Материалы> Материалы { get; set; }
        public virtual DbSet<Пользователь> Пользователь { get; set; }
        public virtual DbSet<Продукция> Продукция { get; set; }
        public virtual DbSet<Роли> Роли { get; set; }
        public virtual DbSet<Спецификация> Спецификация { get; set; }
        public virtual DbSet<Цены> Цены { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ЕдИзм>()
                .Property(e => e.Значение)
                .IsUnicode(false);

            modelBuilder.Entity<ЗаказПокупателя>()
                .Property(e => e.Сумма)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ЗаказПокупателя>()
                .Property(e => e.Итого)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Заказчик>()
                .Property(e => e.Название)
                .IsUnicode(false);

            modelBuilder.Entity<Заказчик>()
                .Property(e => e.Адрес)
                .IsUnicode(false);

            modelBuilder.Entity<Заказчик>()
                .Property(e => e.Телефон)
                .IsUnicode(false);

            modelBuilder.Entity<Заказчик>()
                .Property(e => e.Продавец)
                .IsUnicode(false);

            modelBuilder.Entity<Заказчик>()
                .Property(e => e.Покупатель)
                .IsUnicode(false);

            modelBuilder.Entity<Изготовитель>()
                .Property(e => e.Название)
                .IsUnicode(false);

            modelBuilder.Entity<Исполнитель>()
                .Property(e => e.Название)
                .IsUnicode(false);

            modelBuilder.Entity<Материалы>()
                .Property(e => e.НаименованиеМатериала)
                .IsUnicode(false);

            modelBuilder.Entity<Продукция>()
                .Property(e => e.НаименованиеПродукции)
                .IsUnicode(false);

            modelBuilder.Entity<Роли>()
                .HasMany(e => e.Пользователь)
                .WithRequired(e => e.Роли)
                .HasForeignKey(e => e.Роль)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Цены>()
                .Property(e => e.ПродукцияМатериалы)
                .IsUnicode(false);

            modelBuilder.Entity<Цены>()
                .Property(e => e.Цена)
                .HasPrecision(10, 2);
        }
    }
}
